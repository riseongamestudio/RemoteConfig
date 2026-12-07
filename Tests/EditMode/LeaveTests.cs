using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using RiseOn.RemoteConfig.Editor;
using UnityEditor;
using UnityEngine;

namespace RiseOn.RemoteConfig.Tests {
    internal sealed class LeaveTests {
        [TestCase(true)]
        [TestCase(false)]
        public void LeavingPendingParametersUsesExplicitScopeAndSelectedAction(bool apply) {
            var settings = ScriptableObject.CreateInstance<FirebaseRemoteConfigSettings>();
            using var guard = new GeneratedFileGuard(RemoteKeysFile.FilePath);
            var confirm = RemoteConfigSettingsProvider.confirmLeave;
            try {
                settings.Parameters.Add(new RemoteParameter { id = 123, key = "before", type = RemoteValueType.Int, defaultValue = "20", live = true });
                RemoteKeysFile.Sync(settings);
                settings.Parameters[0].key = "after";
                settings.Parameters[0].defaultValue = "30";
                settings.fetchTimeoutSeconds = 7;
                var count = 0;
                RemoteConfigSettingsProvider.confirmLeave = (title, message, yes, no) => {
                    count++;
                    Assert.That(title, Does.Contain("Unapplied"));
                    Assert.That(yes, Is.EqualTo("Apply generated keys"));
                    Assert.That(no, Is.EqualTo("Discard parameter edits"));
                    Assert.That(message, Does.Contain("Neither action changes scripts already refactored"));
                    return apply;
                };
                RemoteConfigSettingsProvider.AskOnLeave(settings);
                Assert.That(count, Is.EqualTo(1));
                Assert.That(settings.Parameters[0].key, Is.EqualTo(apply ? "after" : "before"));
                Assert.That(settings.Parameters[0].defaultValue, Is.EqualTo(apply ? "30" : "20"));
                Assert.That(settings.fetchTimeoutSeconds, Is.EqualTo(7), "Fetch settings stay saved independently of key application.");
                Assert.That(RemoteKeysFile.IsCurrent(settings), Is.True);
            } finally {
                RemoteConfigSettingsProvider.confirmLeave = confirm;
                UnityEngine.Object.DestroyImmediate(settings);
            }
        }
        [Test]
        public void LeaveInvalidEditsStillOffersDiscard() {
            var settings = ScriptableObject.CreateInstance<FirebaseRemoteConfigSettings>();
            using var guard = new GeneratedFileGuard(RemoteKeysFile.FilePath);
            var confirm = RemoteConfigSettingsProvider.confirmLeave;
            try {
                settings.Parameters.Add(new RemoteParameter { id = 123, key = "before", type = RemoteValueType.Int, defaultValue = "20" });
                RemoteKeysFile.Sync(settings);
                settings.Parameters[0].defaultValue = "invalid";
                RemoteConfigSettingsProvider.confirmLeave = (title, message, yes, no) => {
                    Assert.That(yes, Is.EqualTo("Keep invalid edits"));
                    Assert.That(no, Is.EqualTo("Discard parameter edits"));
                    return false;
                };
                RemoteConfigSettingsProvider.AskOnLeave(settings);
                Assert.That(settings.Parameters[0].defaultValue, Is.EqualTo("20"));
            } finally {
                RemoteConfigSettingsProvider.confirmLeave = confirm;
                UnityEngine.Object.DestroyImmediate(settings);
            }
        }
    }

    // Makes the file's folders through the AssetDatabase and gives the project back as it was: the file's old bytes or none, and no folder the test made.
    internal sealed class GeneratedFileGuard : IDisposable {
        private readonly string path;
        private readonly byte[] before;
        private readonly string topmost;

        public GeneratedFileGuard(string path) {
            this.path = path;
            before = File.Exists(path) ? File.ReadAllBytes(path) : null;
            var missing = new Stack<string>();
            for (var folder = Parent(path); !AssetDatabase.IsValidFolder(folder); folder = Parent(folder)) missing.Push(folder);
            foreach (var folder in missing) {
                AssetDatabase.CreateFolder(Parent(folder), System.IO.Path.GetFileName(folder));
                Assert.That(AssetDatabase.IsValidFolder(folder), Is.True, $"{folder} exists on disk without the AssetDatabase knowing it; an earlier test left it.");
                topmost ??= folder;
            }
        }

        public void Dispose() {
            if (before != null) File.WriteAllBytes(path, before);
            else if (!AssetDatabase.DeleteAsset(path)) File.Delete(path);
            if (topmost != null) AssetDatabase.DeleteAsset(topmost);
        }

        private static string Parent(string path) => System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
    }
}