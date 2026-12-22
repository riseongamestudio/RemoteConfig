using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using RiseOn.Core.Editor;
using UnityEditor;

namespace RiseOn.RemoteConfig.Editor {
    /// <summary>
    /// Headless adapters for the same Remote Config authoring operations used by
    /// Project Settings. Preview is read-only; Apply rechecks the exact output
    /// allowlist before invoking the package's key generator.
    /// </summary>
    internal sealed class RemoteConfigSetupAction : ICoreAction {
        internal const string SettingsCreate = "remoteconfig.settings.create";
        internal const string KeysPreview = "remoteconfig.keys.preview";
        internal const string KeysApply = "remoteconfig.keys.apply";
        internal const string SettingsPath = "Assets/RiseOn/RemoteConfig/Resources/" + FirebaseRemoteConfigSettings.ResourceName + ".asset";

        readonly IRemoteConfigSetupBackend backend;
        public ActionDescriptor Descriptor { get; }

        internal RemoteConfigSetupAction(string id) : this(id, new RemoteConfigSetupBackend()) { }
        internal RemoteConfigSetupAction(string id, IRemoteConfigSetupBackend backend) {
            if (id is not (SettingsCreate or KeysPreview or KeysApply))
                throw new ArgumentException("Unknown Remote Config setup action.", nameof(id));
            this.backend = backend ?? throw new ArgumentNullException(nameof(backend));
            Descriptor = new ActionDescriptor {
                id = id,
                kind = id == KeysPreview ? ActionKind.Edit : ActionKind.Mutation,
                headless = true,
                requiresRequestId = id is SettingsCreate or KeysApply,
                requiresRecompile = id == KeysApply,
                description = id switch {
                    SettingsCreate => "Create Remote Config settings without replacing an existing asset",
                    KeysPreview => "Preview the generated Remote Config key definitions without writing",
                    _ => "Apply generated Remote Config key definitions"
                },
                sideEffects = id switch {
                    SettingsCreate => "Creates the Remote Config Resources settings asset and Unity metadata; never replaces an existing path",
                    KeysPreview => "None",
                    _ => "Writes the generated RemoteKeys input, Unity metadata and local Apply checkpoint; caller refactors remain an explicit production step"
                },
                undo = id is SettingsCreate or KeysApply
            };
        }

        internal static string AuthoringRevision() => RemoteConfigSetupBackend.AuthoringRevision();

        public ActionPlan Preview(string inputJson) {
            ActionInput.Parse<EmptyActionInput>(inputJson);
            var plan = new ActionPlan { actionId = Descriptor.id, inputJson = inputJson ?? "{}", revision = Revision.Current() };
            try {
                plan.changes = backend.Preview(Descriptor.id);
                plan.requiresRecompile = Descriptor.requiresRecompile && plan.changes.Any(change => string.Equals(change.path, RemoteKeysFile.FilePath, StringComparison.OrdinalIgnoreCase));
                plan.preparationJson = Preparation(plan.changes);
            } catch (InvalidOperationException error) {
                // Discovery must remain available when settings are absent or invalid;
                // Apply returns the typed error after the caller reviews this warning.
                plan.warnings = new[] { error.Message };
                plan.changes = new List<FileChange>();
                plan.preparationJson = Preparation(plan.changes);
            }
            return plan;
        }

        public ActionResult Apply(ActionPlan plan, string expectedRevision) {
            if (plan == null || string.IsNullOrEmpty(expectedRevision) || plan.actionId != Descriptor.id ||
                plan.revision != expectedRevision || expectedRevision != Revision.Current())
                return Error("stalePlan", "Remote Config authoring changed after preview. Preview again.");
            try { ActionInput.Parse<EmptyActionInput>(plan.inputJson); }
            catch (ArgumentException error) { return Error("invalidInput", error.Message); }

            if (Descriptor.id == KeysPreview) {
                try { return new ActionResult { status = "previewed", changes = backend.Preview(KeysPreview) }; }
                catch (InvalidOperationException error) { return Error("needsInput", error.Message); }
            }
            var changes = new List<FileChange>();
            try {
                changes = backend.Preview(Descriptor.id);
                if (plan.preparationJson != Preparation(changes) || !SameChanges(plan.changes, changes))
                    return Error("stalePlan", "Remote Config outputs changed after preview. Preview again.");
                if (changes.Count == 0) return new ActionResult { status = "noOp" };
                if (backend.Playing) return Error("unsupportedMode", "Apply Remote Config setup outside Play mode.");
                IssueService.RequireMutation();
                if (Descriptor.id == SettingsCreate) backend.Create(); else backend.ApplyKeys();
                foreach (var change in changes) {
                    if (!File.Exists(change.path)) return Failed("writeFailed", "Remote Config did not produce a planned output.");
                    var actual = Hash(change.path);
                    if (!string.IsNullOrEmpty(change.afterHash) && change.afterHash != actual)
                        return Failed("writeFailed", "Remote Config output differs from the reviewed preview.");
                    change.afterHash = actual;
                }
                return new ActionResult {
                    status = "applied", changed = true, changes = changes,
                    requiresRecompile = Descriptor.requiresRecompile && changes.Any(change => string.Equals(change.path, RemoteKeysFile.FilePath, StringComparison.OrdinalIgnoreCase)),
                    undo = Descriptor.undo
                };
            } catch (InvalidOperationException error) { return Failed("needsInput", error.Message); }
            catch (IOException error) { return Failed("writeFailed", "Remote Config setup files could not be written. Check file access and preview again. " + error.Message); }
            catch (UnauthorizedAccessException error) { return Failed("writeFailed", "Remote Config setup files are not writable. Check file access and preview again. " + error.Message); }

            // A step can fail after it wrote: report what is on disk now.
            ActionResult Failed(string code, string message) {
                var written = changes.Where(change => Hash(change.path) != change.beforeHash)
                    .Select(change => new FileChange(change.path, change.beforeHash, Hash(change.path), change.operation)).ToList();
                var result = Error(code, message);
                result.changed = written.Count > 0;
                result.changes = written;
                return result;
            }
        }

        string Preparation(IEnumerable<FileChange> changes) => HashText(
            Descriptor.id + "\n" + backend.Revision + "\n" + string.Join("\n", changes.Select(change => change.path + ":" + change.beforeHash + ":" + change.afterHash + ":" + change.operation)));

        static bool SameChanges(IReadOnlyList<FileChange> first, IReadOnlyList<FileChange> second) =>
            first != null && second != null && first.Count == second.Count && first.Zip(second, (a, b) =>
                a != null && b != null && a.path == b.path && a.beforeHash == b.beforeHash && a.afterHash == b.afterHash && a.operation == b.operation).All(equal => equal);

        static ActionResult Error(string code, string message) => new() { status = code, errorCode = code, message = message };

        static string HashText(string value) {
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(value))).Replace("-", "").ToLowerInvariant();
        }

        internal static string Hash(string path) {
            if (!File.Exists(path)) return "";
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();
        }
    }

    internal interface IRemoteConfigSetupBackend {
        string Revision { get; }
        bool Playing { get; }
        List<FileChange> Preview(string id);
        void Create();
        void ApplyKeys();
    }

    internal sealed class RemoteConfigSetupBackend : IRemoteConfigSetupBackend {
        public string Revision => RiseOn.Core.Editor.Revision.Current();
        public bool Playing => EditorApplication.isPlayingOrWillChangePlaymode;

        internal static string AuthoringRevision() {
            var settings = RemoteConfigSettingsProvider.Find();
            return (settings ? AssetDatabase.GetAssetPath(settings) : "missing") + "\n" +
                (settings ? EditorJsonUtility.ToJson(settings) : "") + "\n" +
                (File.Exists(RemoteKeysFile.FilePath) ? RemoteConfigSetupAction.Hash(RemoteKeysFile.FilePath) : "missing") + "\n" +
                EditorApplication.isPlayingOrWillChangePlaymode;
        }

        public List<FileChange> Preview(string id) => id switch {
            RemoteConfigSetupAction.SettingsCreate => PreviewCreate(),
            RemoteConfigSetupAction.KeysPreview or RemoteConfigSetupAction.KeysApply => PreviewKeys(),
            _ => throw new ArgumentException("Unknown Remote Config setup action.", nameof(id))
        };

        public void Create() => RemoteConfigSettingsProvider.LoadOrCreate();

        public void ApplyKeys() {
            var settings = RequireSettings();
            ValidateKeys(settings);
            // Sync remembers a newly written generated file. If only the applied
            // checkpoint is stale, refresh that checkpoint once without duplicating
            // the Remember write performed by Sync.
            if (!RemoteKeysFile.Sync(settings)) RemoteKeysFile.Remember(settings);
        }

        List<FileChange> PreviewCreate() {
            if (RemoteConfigSettingsProvider.Find()) return new List<FileChange>();
            if (File.Exists(RemoteConfigSetupAction.SettingsPath) || Directory.Exists(RemoteConfigSetupAction.SettingsPath) || File.Exists(RemoteConfigSetupAction.SettingsPath + ".meta"))
                throw new InvalidOperationException("Remote Config settings destination already exists. Resolve the collision before creating settings.");
            var changes = new List<FileChange> { new(RemoteConfigSetupAction.SettingsPath, "", null, "create") };
            AddMetadata(changes, new[] { RemoteConfigSetupAction.SettingsPath });
            return changes.OrderBy(change => change.path, StringComparer.Ordinal).ToList();
        }

        List<FileChange> PreviewKeys() {
            var settings = RequireSettings();
            ValidateKeys(settings);
            if (RemoteKeysFile.HeadlessMutationProblem(settings) is { } problem) throw new InvalidOperationException(problem);
            var bytes = RemoteKeysFile.GeneratedBytes(settings);
            var changes = new List<FileChange>();
            // Match Sync exactly. An absent input represents an empty catalog and needs no file.
            if (RemoteKeysFile.IsPending(settings)) {
                changes.Add(Change(RemoteKeysFile.FilePath, bytes, "write"));
                AddMetadata(changes, new[] { RemoteKeysFile.FilePath });
            }
            var checkpoint = RemoteKeysFile.AppliedBytes(settings);
            if (!FileMatches(RemoteKeysFile.AppliedPath, checkpoint)) changes.Add(Change(RemoteKeysFile.AppliedPath, checkpoint, "write"));
            return changes.OrderBy(change => change.path, StringComparer.Ordinal).ToList();
        }

        static FirebaseRemoteConfigSettings RequireSettings() => RemoteConfigSettingsProvider.Find() ?? throw new InvalidOperationException("Create Remote Config settings before generating keys.");

        static void ValidateKeys(FirebaseRemoteConfigSettings settings) {
            if (!AssetDatabase.GetAssetPath(settings).StartsWith("Assets/", StringComparison.Ordinal) || EditorUtility.IsDirty(settings))
                throw new InvalidOperationException("Save the project Remote Config settings before generating keys.");
            var problems = RemoteParameterRules.Problems(settings);
            if (problems.Count > 0) throw new InvalidOperationException("Fix Remote Config parameters before generating keys:\n- " + string.Join("\n- ", problems));
            if (settings.Parameters.Any(parameter => parameter.Id <= 0)) throw new InvalidOperationException("Every Remote Config parameter needs a positive id. Open Project Settings > RiseOn > Remote Config once to number hand-authored parameters.");
        }

        static bool FileMatches(string path, byte[] bytes) => File.Exists(path) && File.ReadAllBytes(path).SequenceEqual(bytes);
        static FileChange Change(string path, byte[] bytes, string operation) => new(path, File.Exists(path) ? RemoteConfigSetupAction.Hash(path) : "", Hash(bytes), operation);
        static string Hash(byte[] bytes) { using var sha = SHA256.Create(); return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant(); }

        static void AddMetadata(List<FileChange> changes, IEnumerable<string> paths) {
            foreach (var output in paths) {
                var path = output;
                while (path.StartsWith("Assets/", StringComparison.Ordinal)) {
                    var meta = path + ".meta";
                    if (!File.Exists(meta) && !changes.Any(change => change.path == meta)) changes.Add(new FileChange(meta, "", null, "create"));
                    path = Path.GetDirectoryName(path)?.Replace('\\', '/') ?? "";
                }
            }
        }
    }
}