using System;
using System.Collections.Generic;
using RiseOn.Core.Editor;

namespace RiseOn.RemoteConfig.Editor {
    [UnityEditor.InitializeOnLoad]
    internal static class RemoteConfigIssueProviderRegistration {
        static RemoteConfigIssueProviderRegistration() {
            Revision.RegisterContext("remoteconfig.authoring", RemoteConfigSetupAction.AuthoringRevision);
            var actions = new List<ICoreAction>();
            ProviderRegistry.Register<EmptyActionInput>(new RemoteConfigSetupAction(RemoteConfigSetupAction.SettingsCreate), actions);
            ProviderRegistry.Register<EmptyActionInput>(new RemoteConfigSetupAction(RemoteConfigSetupAction.KeysPreview), actions);
            ProviderRegistry.Register<EmptyActionInput>(new RemoteConfigSetupAction(RemoteConfigSetupAction.KeysApply), actions);
            ProviderRegistry.Register(new RemoteConfigIssueProvider(), actions.ToArray());
        }
    }

    internal sealed class RemoteConfigIssueProvider : IIssueProvider {
        public string Id => "remoteconfig";
        public string DisplayName => "RiseOn Remote Config";

        public IEnumerable<IssueDescriptor> Collect(IssueCollectContext context) {
            var settings = RemoteConfigSettingsProvider.Find();
            if (!settings) yield return new IssueDescriptor(
                "remoteconfig/settings/missing", "remoteconfig.settings.missing", IssueSeverity.Error, true, "all",
                "Create Remote Config settings before generating typed keys.",
                fixes: new[] { new IssueFix(RemoteConfigSetupAction.SettingsCreate, IssueFixKind.Mutation) });
            else {
                var problems = RemoteParameterRules.Problems(settings);
                foreach (var problem in problems)
                    yield return new IssueDescriptor("remoteconfig/parameters/invalid/" + problem, "remoteconfig.parameters.invalid", IssueSeverity.Error, true, "all", problem);
                if (problems.Count > 0) yield break;
                if (RemoteKeysFile.IsCurrent(settings)) yield break;
                yield return new IssueDescriptor(
                    "remoteconfig/keys/stale", "remoteconfig.keys.stale", IssueSeverity.Error, true, "all",
                    "Generated Remote Config keys are out of date. Preview and apply the generated key definitions.",
                    fixes: new[] { new IssueFix(RemoteConfigSetupAction.KeysApply, IssueFixKind.Mutation) });
            }
        }
    }
}