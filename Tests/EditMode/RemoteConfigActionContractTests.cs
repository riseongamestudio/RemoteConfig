using System;
using System.Collections.Generic;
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