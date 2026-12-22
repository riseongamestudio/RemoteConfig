using System;
using System.Collections;
using System.Text.RegularExpressions;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace RiseOn.RemoteConfig.Tests {
    public sealed class RemoteValueTests {
        [UnityTest]
        public IEnumerator TypedValueKeepsDefaultAndEmitsOnlyChanges() {
            var value = (RemoteValue<int>)RemoteValue.Create(new RemoteParameter { id = 9, key = "coins", type = RemoteValueType.Int, defaultValue = "20", live = true });
            var changes = 0;
            value.Changed += _ => ++changes;
            Assert.That(value.Value, Is.EqualTo(20));
            value.Set("30");
            yield return null;
            value.Set("30");
            Assert.That(value.Value, Is.EqualTo(30));
            Assert.That(changes, Is.EqualTo(1));
            value.Set(null);
            Assert.That(value.Value, Is.EqualTo(20));
            Assert.That(changes, Is.EqualTo(2));
        }

        [Test]
        public void BrokenJsonKeepsThePreviousValueAndWarns() {
            var value = (RemoteValue<string>)RemoteValue.Create(new RemoteParameter { id = 10, key = "shop", type = RemoteValueType.Json, defaultValue = "{}", live = true });
            value.Set("[1]");
            LogAssert.Expect(LogType.Warning, new Regex("shop"));
            value.Set("{\"a\":");
            Assert.That(value.Value, Is.EqualTo("[1]"));
        }

        [Test]
        public void AThrowingHandlerIsLoggedInFull() {
            var value = (RemoteValue<int>)RemoteValue.Create(new RemoteParameter { id = 11, key = "lives", type = RemoteValueType.Int, defaultValue = "1" });
            value.Changed += _ => throw new InvalidOperationException("game handler broke");
            LogAssert.Expect(LogType.Exception, "InvalidOperationException: game handler broke");
            value.Set("2");
            Assert.That(value.Value, Is.EqualTo(2));
        }

        [Test]
        public void NonFiniteFloatIsNotAValue() {
            Assert.That(RemoteValue.ParseFloat("NaN", out _), Is.False);
            Assert.That(RemoteValue.ParseFloat("Infinity", out _), Is.False);
        }

        [Test]
        public void FailedFetchHandsRetryToOneOwner() {
            var count = 0;
            var failure = new RemoteConfigSdkFailed(new Exception("offline"), false,
                () => { ++count; return UniTask.FromResult<RemoteConfigSdkResult>(new RemoteConfigSdkSucceeded()); },
                () => UniTask.CompletedTask);
            Assert.That(failure.RetryAsync().GetAwaiter().GetResult(), Is.TypeOf<RemoteConfigSdkSucceeded>());
            Assert.That(count, Is.EqualTo(1));
            Assert.Throws<InvalidOperationException>(() => failure.RetryAsync());
        }

        [Test]
        public void FailedFetchCanContinueOnlyOnce() {
            var count = 0;
            var failure = new RemoteConfigSdkFailed(new Exception("offline"), true,
                () => UniTask.FromResult<RemoteConfigSdkResult>(new RemoteConfigSdkSucceeded()),
                () => { ++count; return UniTask.CompletedTask; });
            failure.ContinueAsync().GetAwaiter().GetResult();
            Assert.That(count, Is.EqualTo(1));
            Assert.That(failure.Throttled, Is.True);
            Assert.Throws<InvalidOperationException>(() => failure.ContinueAsync());
        }
    }
}