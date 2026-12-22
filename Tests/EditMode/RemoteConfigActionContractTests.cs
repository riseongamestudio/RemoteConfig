using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using RiseOn.Core.Editor;
using RiseOn.RemoteConfig.Editor;

namespace RiseOn.RemoteConfig.Tests {
    public sealed class RemoteConfigActionContractTests {
        [Test]
        public void ActionsAreTypedHeadlessAndUseStableIds() {
            foreach (var id in new[] { RemoteConfigSetupAction.SettingsCreate, RemoteConfigSetupAction.KeysPreview, RemoteConfigSetupAction.KeysApply }) {
                var descriptor = new RemoteConfigSetupAction(id).Descriptor;
                Assert.That(descriptor.id, Is.EqualTo(id));
                Assert.That(descriptor.headless, Is.True);
                Assert.That(descriptor.inputSchema, Is.EqualTo("{}"));
                Assert.That(descriptor.kind, Is.EqualTo(id == RemoteConfigSetupAction.KeysPreview ? ActionKind.Edit : ActionKind.Mutation));
                Assert.That(descriptor.requiresRecompile, Is.EqualTo(id == RemoteConfigSetupAction.KeysApply));
            }
        }

        [Test]
        public void UnknownActionIsRejected() => Assert.Throws<ArgumentException>(() => new RemoteConfigSetupAction("remoteconfig.unknown"));

        [TestCase(RemoteConfigSetupAction.SettingsCreate, "{\"unexpected\":true}")]
        [TestCase(RemoteConfigSetupAction.KeysPreview, "{\"unexpected\":true}")]
        [TestCase(RemoteConfigSetupAction.KeysApply, "{\"unexpected\":true}")]
        public void InputIsStrictlyEmpty(string id, string json) {
            Assert.Throws<ArgumentException>(() => new RemoteConfigSetupAction(id).Preview(json));
        }

        [Test]
        public void MissingOrWrongPlanIsStaleBeforeMutation() {
            var action = new RemoteConfigSetupAction(RemoteConfigSetupAction.KeysApply, new FakeBackend());
            Assert.That(action.Apply(null, "revision").status, Is.EqualTo("stalePlan"));
            Assert.That(action.Apply(new ActionPlan { actionId = RemoteConfigSetupAction.SettingsCreate }, "revision").status, Is.EqualTo("stalePlan"));
        }

        [Test]
        public void AFailureAfterAWriteReportsWhatWasWritten() {
            const string Output = "Temp/riseon-remote-config-partial.txt";
            var backend = new PartialBackend(Output);
            var action = new RemoteConfigSetupAction(RemoteConfigSetupAction.KeysApply, backend);
            var applying = typeof(IssueService).GetField("applying", BindingFlags.NonPublic | BindingFlags.Static);
            try {
                File.Delete(Output);
                var plan = action.Preview("{}");
                applying.SetValue(null, true);
                var result = action.Apply(plan, plan.revision);
                Assert.That(result.status, Is.EqualTo("writeFailed"));
                Assert.That(result.message, Does.Contain("disk full"));
                Assert.That(result.changed, Is.True);
                Assert.That(result.changes.Select(change => change.path), Is.EqualTo(new[] { Output }));
                Assert.That(result.changes[0].afterHash, Is.Not.Empty);
            } finally {
                applying.SetValue(null, false);
                File.Delete(Output);
            }
        }

        sealed class PartialBackend : IRemoteConfigSetupBackend {
            readonly string output;
            public PartialBackend(string output) { this.output = output; }
            public string Revision => RiseOn.Core.Editor.Revision.Current();
            public bool Playing => false;
            public List<FileChange> Preview(string id) => new() { new FileChange(output, "", "", "create"), new FileChange(output + ".second", "", "", "create") };
            public void Create() { }
            public void ApplyKeys() { File.WriteAllText(output, "first"); throw new IOException("disk full"); }
        }

        sealed class FakeBackend : IRemoteConfigSetupBackend {
            public string Revision => RiseOn.Core.Editor.Revision.Current();
            public bool Playing => false;
            public int Writes { get; private set; }
            public List<FileChange> Preview(string id) => new() { new FileChange("Assets/RiseOn/RemoteConfig/Generated/Keys.RiseOnRemoteConfigGenerator.additionalfile", "before", "after", "write") };
            public void Create() => Writes++;
            public void ApplyKeys() => Writes++;
        }
    }
}