using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using RiseOn.Bootstrap;

namespace RiseOn.RemoteConfig.Tests {
    internal sealed class BootTests {
        private EditorStartup previous;
        [SetUp] public void Setup() { previous = FirebaseRemoteConfigSettings.Current.editorStartup; RemoteConfigSdk.ResetStatics(); }
        [TearDown] public void Cleanup() { FirebaseRemoteConfigSettings.Current.editorStartup = previous; RemoteConfigSdk.ResetStatics(); }
        [Test] public void BeforeBootFailsWithoutStarting() { Assert.Throws<InvalidOperationException>(() => RemoteConfigSdk.WaitUntilCompleteAsync()); Assert.That(RemoteConfigSdk.IsReady, Is.False); }
        [Test] public async Task SuccessComesFromSimulationAndBlocksByDefault() {
            FirebaseRemoteConfigSettings.Current.editorStartup = EditorStartup.Success;
            Assert.That(RemoteConfigSdk.Boot.CreateDefaults().Background, Is.False);
            var result = await RemoteConfigSdk.Boot.ExecuteAsync(null, default);
            Assert.That(result.Outcome, Is.EqualTo(BootOutcome.Succeeded));
            Assert.That(result.Source, Is.EqualTo("Editor simulation"));
            Assert.That(RemoteConfigSdk.IsReady, Is.True);
            await RemoteConfigSdk.WaitUntilCompleteAsync();
        }
        [Test] public async Task FailurePreservesExceptionAndRetryUsesNewAttempt() {
            FirebaseRemoteConfigSettings.Current.editorStartup = EditorStartup.Failure;
            var failed = await RemoteConfigSdk.Boot.ExecuteAsync(null, default);
            Assert.That(failed.Outcome, Is.EqualTo(BootOutcome.Failed));
            Assert.That(failed.Failure.Exception, Is.Not.Null);
            Assert.That(RemoteConfigSdk.IsReady, Is.False);
            FirebaseRemoteConfigSettings.Current.editorStartup = EditorStartup.Success;
            var retry = await RemoteConfigSdk.Boot.RecoverAsync(BootAction.Retry, null, default);
            Assert.That(retry.Outcome, Is.EqualTo(BootOutcome.Succeeded));
        }
        [Test] public async Task CanceledAttemptDoesNotInitialize() {
            using var source = new CancellationTokenSource(); source.Cancel();
            var result = await RemoteConfigSdk.Boot.ExecuteAsync(null, source.Token);
            Assert.That(result.Outcome, Is.EqualTo(BootOutcome.Canceled));
            Assert.That(RemoteConfigSdk.IsReady, Is.False);
        }
        [Test] public async Task ContinueReportsDegradedDefaults() {
            FirebaseRemoteConfigSettings.Current.editorStartup = EditorStartup.Failure;
            await RemoteConfigSdk.Boot.ExecuteAsync(null, default);
            var result = await RemoteConfigSdk.Boot.RecoverAsync(BootAction.Continue, null, default);
            Assert.That(result.Outcome, Is.EqualTo(BootOutcome.Degraded));
            Assert.That(result.Source, Does.Contain("defaults"));
            Assert.That(RemoteConfigSdk.IsReady, Is.True);
        }
    }
}