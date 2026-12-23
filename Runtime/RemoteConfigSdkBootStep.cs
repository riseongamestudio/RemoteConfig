using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using RiseOn.Bootstrap;
using UnityEngine;
using RiseOn.Firebase;

namespace RiseOn.RemoteConfig {
    internal enum RemoteConfigBootStage { Load }

    internal sealed class RemoteConfigSdkBootStep : BootStep {
        private RemoteConfigSdkFailed failure;
        public override BootStepSettings CreateDefaults() {
            var result = new BootStepSettings {
                Options = new BootFailureOptions { Title = "Can't load the game settings", ContinueFromAttempt = 1 }
            };
            result.Stages.Add(new("Load", "Loading game settings"));
            return result;
        }
        public override string Name => "Remote Config";
        public override bool CanRetry => true;
        public override void Declare(BootDeclaration declaration) {
            // Not required: without Firebase the game still gets its in-app defaults.
            declaration.After(FirebaseSdk.Boot);
            declaration.Stages<RemoteConfigBootStage>();
        }
        public override async UniTask<BootResult> ExecuteAsync(BootContext context, CancellationToken token) {
            try {
                context?.Begin(RemoteConfigBootStage.Load);
                context?.Indeterminate();
                failure = null;
                var result = await RemoteConfigSdk.StartAsync(token);
                failure = result as RemoteConfigSdkFailed;
                return result switch {
                    RemoteConfigSdkUnsupported => BootResult.NotApplicable("RemoteConfig supports Android and iOS only", postcondition: true),
                    RemoteConfigSdkFailed failed => Failure(failed.Error, failed.Throttled),
                    RemoteConfigSdkSucceeded => BootResult.Succeeded(Application.isEditor && FirebaseRemoteConfigSettings.Current.editorStartup is not EditorStartup.Native ? "Editor simulation" : "Firebase SDK"),
                    _ => throw new InvalidOperationException("Unknown RemoteConfig result")
                };
            } catch (OperationCanceledException) { return BootResult.Canceled("RemoteConfig startup canceled"); }
            catch (Exception error) { return Failure(error); }
        }
        // The game goes on with the values stored on the device, or with the in-app defaults when those cannot be read.
        public override async UniTask<BootBranch> HandleFailureAsync(BootFailure problem, BootContext context, CancellationToken token) {
            var branch = await base.HandleFailureAsync(problem, context, token);
            if (!branch.Equals(BootBranch.Continue)) return branch;
            try {
                if (failure?.CanContinue is true) {
                    await failure.ContinueAsync().AttachExternalCancellation(token);
                    return BootBranch.ContinueWith(BootResult.Degraded("Stored values and in-app defaults: " + problem, postcondition: true));
                }
            } catch (Exception error) when (error is not OperationCanceledException) { Debug.LogException(error); }
            token.ThrowIfCancellationRequested();
            RemoteConfigSdk.UseDefaults();
            return BootBranch.ContinueWith(BootResult.Degraded("In-app defaults: " + problem, postcondition: true));
        }
        private static BootResult Failure(Exception error, bool throttled = false) {
            // Another attempt cannot help until Firebase runs.
            return BootResult.Failed(new BootFailure("RiseOn.RemoteConfig", throttled ? "Throttled" : error.GetType().Name, "Load", "Remote Config could not load",
                string.IsNullOrWhiteSpace(error.Message) ? error.GetType().Name : error.Message, canRetry: !FirebaseSdk.IsSupported || FirebaseSdk.IsReady, exception: error));
        }
    }
}