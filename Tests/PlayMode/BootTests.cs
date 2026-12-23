using System;
using System.Collections;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using RiseOn.Bootstrap;
using RiseOn.Bootstrap.Testing;
using UnityEngine;
using UnityEngine.TestTools;

namespace RiseOn.RemoteConfig.Tests {
    internal sealed class BootTests {
        private EditorStartup previous;
        [SetUp] public void Setup() { previous = FirebaseRemoteConfigSettings.Current.editorStartup; RemoteConfigSdk.ResetStatics(); }
        [TearDown] public void Cleanup() { FirebaseRemoteConfigSettings.Current.editorStartup = previous; RemoteConfigSdk.ResetStatics(); }
        [Test] public void BeforeBootNothingIsReady() { Assert.That(RemoteConfigSdk.IsReady, Is.False); }
        [Test] public async Task SuccessComesFromSimulationAndBlocksByDefault() {
            FirebaseRemoteConfigSettings.Current.editorStartup = EditorStartup.Success;
            Assert.That(RemoteConfigSdk.Boot.CreateDefaults().Background, Is.False);
            var result = await RemoteConfigSdk.Boot.ExecuteAsync(null, default);
            Assert.That(result.Outcome, Is.EqualTo(BootOutcome.Succeeded));
            Assert.That(result.Source, Is.EqualTo("Editor simulation"));
            Assert.That(RemoteConfigSdk.IsReady, Is.True);
        }
        [Test] public async Task FailurePreservesExceptionAndRetryUsesNewAttempt() {
            FirebaseRemoteConfigSettings.Current.editorStartup = EditorStartup.Failure;
            var failed = await RemoteConfigSdk.Boot.ExecuteAsync(null, default);
            Assert.That(failed.Outcome, Is.EqualTo(BootOutcome.Failed));
            Assert.That(failed.Failure.Exception, Is.Not.Null);
            Assert.That(RemoteConfigSdk.IsReady, Is.False);
            FirebaseRemoteConfigSettings.Current.editorStartup = EditorStartup.Success;
            var retry = await RemoteConfigSdk.Boot.ExecuteAsync(null, default);
            Assert.That(retry.Outcome, Is.EqualTo(BootOutcome.Succeeded));
        }
        [Test] public async Task CanceledAttemptDoesNotInitialize() {
            using var source = new CancellationTokenSource(); source.Cancel();
            var result = await RemoteConfigSdk.Boot.ExecuteAsync(null, source.Token);
            Assert.That(result.Outcome, Is.EqualTo(BootOutcome.Canceled));
            Assert.That(RemoteConfigSdk.IsReady, Is.False);
        }
        [UnityTest] public IEnumerator FailureGoesOnWithDefaults() {
            FirebaseRemoteConfigSettings.Current.editorStartup = EditorStartup.Failure;
            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("Editor simulation failure"));
            using var boot = new BootHarness(RemoteConfigSdk.Boot);
            boot.Start();
            for (var i = 0; i < 100 && boot.Snapshot.State is not BootRunState.Completed; i++) { boot.Tick(); yield return null; }
            var result = boot.Snapshot.Steps.Single().Result;
            Assert.That(result.Outcome, Is.EqualTo(BootOutcome.Degraded));
            Assert.That(result.Source, Does.Contain("defaults"));
            Assert.That(RemoteConfigSdk.IsReady, Is.True);
        }
    }
}