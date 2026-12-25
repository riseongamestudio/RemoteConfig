# RiseOn Remote Config

Configure this package in **Project Settings > RiseOn > RemoteConfig** and startup in **RiseOn > Bootstrap**. Opening the page only reads existing state; choose **Create settings** to create the authoring asset.

## Contents

- [Requirements](#requirements)
- [Installation](#installation)
- [Overview](#overview)
- [Quick start](#quick-start)
- [Project settings](#project-settings)
- [Fetch failures](#fetch-failures)
- [Firebase console synchronization](#firebase-console-synchronization)
- [Components](#components)
- [Startup profiles](#startup-profiles)
- [Change log](#change-log)
- [License](#license)

## Requirements

| Dependency | Installation | Purpose |
|---|---|---|
| Unity 6000.7.0f1 or newer | Unity Hub | Editor and builds |
| [Odin Inspector](https://odininspector.com) 4.1 | By hand from the Asset Store, before this package | Settings page |
| `com.riseon.firebase` | Automatic, RiseOn registry | Firebase must be ready before Remote Config |
| `com.google.firebase.remote-config` | Automatic, RiseOn registry | Native fetch, activate and live updates |
| `com.cysharp.unitask` | Automatic, OpenUPM registry | Async API |
| `com.unity.nuget.newtonsoft-json` | Automatic, Unity registry | JSON |
| `com.riseon.core` | Automatic, RiseOn registry | Editor controls, tests and refactoring |
| `com.riseon.bootstrap` | Automatic, RiseOn registry | Boot steps and startup order |

## Installation

Install Odin Inspector first. Then add this to `Packages/manifest.json`. Keep the registries and packages the project already has.

<!-- riseon:self-install -->
```json
{
  "scopedRegistries": [
    { "name": "RiseOn", "url": "https://upm.riseongamestudio.com", "scopes": ["com.riseon", "com.google.firebase"] },
    { "name": "OpenUPM", "url": "https://package.openupm.com", "scopes": ["com.google", "com.cysharp", "com.annulusgames"] }
  ],
  "dependencies": {
    "com.riseon.remoteconfig": "6.0.1"
  }
}
```
<!-- /riseon:self-install -->

Git: in Package Manager, choose **Add package from git URL** and enter `https://github.com/riseongamestudio/RemoteConfig.git`. Keep the registries above: the dependencies come from them.

Local: set the dependency to a `file:` path, `"com.riseon.remoteconfig": "file:D:/path/to/RemoteConfig"`. Keep the registries above: the dependencies come from them.

## Overview

Declare typed parameters in Project Settings > RiseOn > RemoteConfig. Read them through generated `RemoteKeys` properties or `RemoteKey.Get<T>()`. Bootstrap discovers `RemoteConfigSdk.Boot`; by default it blocks gameplay and declares `Requires(FirebaseSdk.Boot)`.

Editor simulation **Success** uses in-app defaults, **Failure** exercises recovery, and **Native** fetches through Firebase. Native mode requires Firebase itself to use Native startup.

## Quick start

1. Choose Create settings, add parameters and fill Key, Type, Default, Live and Description.
2. Choose Apply generated keys to generate `RemoteKey` and typed `RemoteKeys` properties.
3. Await the Boot outcome before reading keys.

```csharp
using RiseOn.Bootstrap;
using RiseOn.RemoteConfig;
using UnityEngine;

public sealed class CoinSetting : MonoBehaviour {
    // RemoteKeys.coins is generated from your key "coins" (int).
    private async void Start() {
        var result = await RemoteConfigSdk.Boot.WhenReady();
        if (result.Outcome is BootOutcome.Succeeded or BootOutcome.Degraded) {
            int coins = RemoteKeys.coins;
            RemoteKeys.coins.Changed += value => Debug.Log(value);
        }
    }
}
```

Declare an Int key named `coins` for this example. Wrong types throw `InvalidCastException`; removed keys throw `KeyNotFoundException`. Reading a key before readiness throws `InvalidOperationException`: `await RemoteConfigSdk.Boot.WhenReady(token)` and check `RemoteConfigSdk.IsReady` first.

## Project settings

### Typed Core actions

The package registers three headless Core actions for automation and never opens a modal window:

- `remoteconfig.settings.create` creates the Resources settings asset when it is absent; an occupied path is reported instead of being replaced.
- `remoteconfig.keys.preview` validates the current parameters and returns the exact generated key-file and local Revert-checkpoint diff without writing.
- `remoteconfig.keys.apply` rechecks the preview revision, authoring state and output hashes before invoking the official key writer. Changed authoring state or generated output returns `stalePlan`; unchanged output returns `noOp`.

Key renames and removals still require the explicit Project Settings refactor workflow. Headless mutations require a Core request id and run outside Play mode.

Create settings writes `Assets/RiseOn/RemoteConfig/Resources/RiseOnRemoteConfigSettings.asset`. Fetch settings, Boot settings, defaults and Live flags save with Undo. Key definition changes require Apply generated keys.

Apply writes `Assets/RiseOn/RemoteConfig/Generated/Keys.RiseOnRemoteConfigGenerator.additionalfile`; Unity recompiles the enum and properties. To rename a key, preview caller changes and refactor RemoteKey/RemoteKeys before Apply. Revert parameter edits restores the parameter snapshot, including defaults and Live, while preserving Fetch/Boot edits and scripts already refactored.

Leaving the page with unapplied definitions offers Apply generated keys or Discard parameter edits. Fix invalid parameters before Apply. Import/merge and deletion do not silently generate keys or assign IDs; stale keys block builds. Deletion checks callers and serialized references, including loaded scenes and Prefab Stage.

The default strategy waits for fetch on the first launch, then activates the previous cache and fetches in the background for a later launch. A failed background fetch logs a warning and is not reported as success. Defaults are a 3-second timeout, a 720-minute production interval and a zero development interval. See [loading strategies](https://firebase.google.com/docs/remote-config/loading) and [Unity setup](https://firebase.google.com/docs/remote-config/unity/get-started).

Live parameters update together. If any value has an invalid type, the transaction keeps all previous values and reports the failure. A JSON parameter whose value does not parse is the exception: it alone keeps its previous value and logs a warning naming the key.

## Fetch failures

| Outcome | Meaning |
|---|---|
| Succeeded | Launch values are ready; Source distinguishes simulation from the Firebase SDK |
| Failed | The step ended without values. Failure preserves the SDK exception, code and phase |
| Degraded | The fetch or setup failed and the game went on with the stored values, or the defaults |
| NotApplicable | Unsupported desktop/WebGL startup keeps defaults, logs once and makes no native Firebase call |
| Skipped | The profile disabled the step; this is not readiness |

**On failure** in the Remote Config step on **Project Settings > RiseOn > Bootstrap** decides what follows a failure. By default the game continues with the stored values, or with the defaults if they cannot be read. Going on makes the values readable and `IsReady` true; the Boot result is Degraded and carries the exception. Desktop/WebGL builds are not blocked by mobile prebuild validation, and native readiness remains false there.

## Firebase console synchronization

Select the project and Console access in Firebase settings before Pull/Push. Requests run only after an explicit action. Pull previews console differences and applies the selected parameters; apply generated keys afterward when definitions changed. A valid Pull preserves ID/Live, supports Undo and validates the full batch before changing the asset. Fractional NUMBER values cannot be imported as Int.

Push previews differences and publishes only the selected template. Service Account access supports Validate without publishing and reports ETag conflicts; refresh if another writer published meanwhile. CLI access overwrites the latest template and has no separate Validate operation. Keep credentials outside the project and never commit them.

## Components

| API | Purpose |
|---|---|
| `RemoteConfigSdk.Boot` | Startup outcome with a declared Firebase prerequisite |
| `RemoteKeys` / `RemoteKey` | Generated typed parameter access |
| `RemoteValue<T>` | Value, DefaultValue and Changed notifications |
| `RemoteConfigSdk.IsReady` / `IsSimulated` | Readiness and simulation state |

Tests use `RiseOn.Core.TestSupport` to protect file/meta ownership and clean up folders they create. See [generator instructions](https://github.com/riseongamestudio/RemoteConfig/blob/main/Generator~/README.md) for source/DLL parity and contract checks.

## Startup profiles

Configure enabled/blocking/background state, predecessors, weight, text, failure actions and slow thresholds in **Project Settings > RiseOn > Bootstrap**, per profile. The pack declares defaults through `CreateDefaults()` and mandatory prerequisites; its business settings remain in its own asset.

Auto starts Boot once from the first scene, using Default when no profile is assigned. For explicit startup, disable Auto and call `BootstrapSdk.Start(BootProfiles.Gameplay)` after applying profile keys. Repeating the same profile returns the same `BootRun`. Await `BootstrapSdk.WhenReady()` for blocking steps or the relevant `BootStep.WhenReady()` for its outcome. Waiting before startup or for a disabled step reports a clear error. A different profile after activation is rejected. Snapshot/Report also expose background steps.

## Change log

See [CHANGELOG.md](CHANGELOG.md), including the migration notes under Unreleased.

## License

See the MIT license in [LICENSE.md](LICENSE.md).
