using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using RiseOn.Bootstrap;
using RiseOn.Firebase;
using UnityEngine.TestTools;

namespace RiseOn.RemoteConfig.Tests {
    internal sealed class BootTests {
        private EditorStartup previous;
        [SetUp] public void Setup() { previous = FirebaseRemoteConfigSettings.Current.editorStartup; RemoteConfigSdk.ResetStatics(); }
        [TearDown] public void Cleanup() { FirebaseRemoteConfigSettings.Current.editorStartup = previous; RemoteConfigSdk.ResetStatics(); }
        [TestCase(false)]
        [TestCase(true)]
        public async System.Threading.Tasks.Task FailureKeepsSdkDiagnostics(bool caughtException) {
            var step = RemoteConfigSdk.Boot;
            RiseOn.Bootstrap.BootContext context = null;
            if (caughtException) {
                // A context without a session makes Begin throw before the SDK runs.
                context = (RiseOn.Bootstrap.BootContext)Activator.CreateInstance(typeof(RiseOn.Bootstrap.BootContext), System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic, null, new object[] { null, null, System.Threading.CancellationToken.None }, null);
            } else {
                FirebaseRemoteConfigSettings.Current.editorStartup = EditorStartup.Failure;
            }
            var result = await step.ExecuteAsync(context, default);
            Assert.That(result.Outcome, Is.EqualTo(RiseOn.Bootstrap.BootOutcome.Failed));
            Assert.That(result.Failure.Domain, Is.EqualTo("RiseOn.RemoteConfig"));
            Assert.That(result.Failure.Phase, Is.EqualTo("Load"));
            Assert.That(result.Failure.Code, Is.EqualTo(caughtException ? nameof(NullReferenceException) : "InvalidOperationException"));
            Assert.That(result.Failure.Exception, Is.Not.Null);
            Assert.That(result.Failure.Message, Is.EqualTo(result.Failure.Exception.Message));
        }

        [Test] public void ReadingBeforeReadyThrows() { Assert.That(RemoteConfigSdk.IsReady, Is.False); Assert.Throws<InvalidOperationException>(() => RemoteValues.Get<int>(1)); }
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
        [Test] public void EmptySdkMessageStillPreservesCauseAndReason() {
            var error = new Exception("");
            var method = typeof(RemoteConfigSdkBootStep).GetMethod("Failure", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            var result = (BootResult)method.Invoke(null, new object[] { error, true });
            Assert.That(result.Failure.Exception, Is.SameAs(error));
            Assert.That(result.Failure.Code, Is.EqualTo("Throttled"));
            Assert.That(result.Failure.Message, Is.Not.Empty);
            Assert.That(result.Failure.CanRetry, Is.EqualTo(FirebaseSdk.IsReady));
        }

        [UnityTest] public IEnumerator FailedAttemptDroppedByRetryLeavesNoUnobservedException() {
            DropFailedAttempt();
            for (var i = 0; i < 2; i++) {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                yield return null;
            }
            LogAssert.NoUnexpectedReceived();
        }
        [Test] public void FailedAttemptStillFaultsItsAwaiters() {
            var attempt = new RemoteConfigSdk.Attempt();
            attempt.Fail(new InvalidOperationException("startup failed"));
            Assert.Throws<InvalidOperationException>(() => attempt.Result.Task.GetAwaiter().GetResult());
            Assert.Throws<InvalidOperationException>(() => attempt.Result.Task.GetAwaiter().GetResult());
        }
        [MethodImpl(MethodImplOptions.NoInlining)] private static void DropFailedAttempt() { new RemoteConfigSdk.Attempt().Fail(new InvalidOperationException("startup failed")); }
    }
}