# Change log

All notable changes to `com.riseon.remoteconfig` are recorded here, following [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and [Semantic Versioning](https://semver.org/).

## [6.0.1] - 2026-12-25

- A checkout that changes line endings, which Git does on Windows, no longer makes the generated keys look edited or out of date.

## [6.0.0] - 2026-12-23

- **Breaking:** needs RiseOn.Bootstrap 9. What happens when the step fails is now chosen in the step's own settings on the Bootstrap page. By default the game continues with the stored values and the defaults. Other failures than a failed fetch do so too.

## [5.0.0] - 2026-12-23

- A setup action that fails after it wrote a file reports `changed` and the written files, with the cause.
- **Breaking:** needs RiseOn.Bootstrap 7, whose boot steps return `UniTask`.
- **Breaking:** `RemoteConfigSdk.WaitUntilCompleteAsync` is removed: `await RemoteConfigSdk.Boot.WhenReady(token)` and check `RemoteConfigSdk.IsReady`.
- A JSON value that does not parse keeps the previous value and logs a warning; a float that is NaN or infinite is rejected.
- The menu item is no longer separated from other packs by a line.
- An exception a game's Changed handler throws is logged in full and no longer stops the other values from applying.
- The link to Bootstrap is the shared one, in the same place on every settings page.

## [4.0.16] - 2026-12-20

- Match CLI preview to the actual generator transaction for empty catalogs, include new metadata, and verify written files before reporting success.

## [4.0.15] - 2026-12-20

### Fixed

- Reconcile canonical RemoteConfigSdk/FirebaseSdk and Utility API names with the served runtime; retain current settings UI folding and balanced GUI state fixes.
- Restore Unity 6.7 scene-handle validation with ulong identities and compile the actual RemoteKeys runtime contract in generator checks.
- Retain the default branch's detailed setup, recovery and console workflow documentation and complete release history in English.

### Added

- Add typed Core headless actions for creating Remote Config settings and previewing or applying generated key definitions. Preview is read-only; Apply rechecks the exact output diff and rejects stale or conflicting plans.

## [4.0.14] - 2026-12-20

- Retarget to Unity 6000.7 and publish the canonical `com.riseon.remoteconfig` / `RiseOn.RemoteConfig` identity and RemoteConfigSdk startup.
- Pin the Firebase 8.0.9, Core 8.0.19 and Bootstrap 6.0.11 dependency closure.

## [4.0.12] - 2026-12-19

- Publish the Unity 6.7 Firebase Remote Config package line.

## [3.0.0] - 2026-12-08

### Changed

- Configure Boot scheduling through Bootstrap 4.0.0 profiles; declare defaults through CreateDefaults and keep business settings in this package.
- Waiting before activation or for a disabled step reports a clear error. RiseOn dependencies match the versions checked in the local sandbox.

## [2.0.2] - 2026-12-08

### Fixed

- Use Core 6.0.0 for shared test helpers and rename coordination, removing private copies of FileGuard and the compiler runner.

## [2.0.1] - 2026-12-07

### Changed

- Require Bootstrap 3.0.1 and Core 5.1.3; Core bounds CodeRename analysis used by Apply key names.
- Report startup failure once when Boot exposes Failed/Retry; WaitUntilCompleteAsync still propagates the exception.

## [2.0.0] - 2026-12-06

- Configure error title/message through Bootstrap while preserving the SDK exception; Editor simulation is configured under Fetch. This wave was checked with Firebase Core 5.0.0.
- Integrate RemoteConfigSdk.Boot through Bootstrap, enabled and blocking by default with BootResult outcomes. Replace PopResultAsync and result Retry/Continue callbacks with Bootstrap recovery, obtaining a new WhenReady task after Retry.
- Require Bootstrap 3.0.0 and Core 5.1.1. Calls before Boot report errors instead of waiting implicitly.
- Create settings in `Assets/RiseOn/RemoteConfig/Resources/`; move older assets from `Assets/RiseOn/Resources/` with their metas before mobile builds.
- Require Firebase 5.0.0 from the same wave. Boot declares Requires(FirebaseSdk.Boot); Native mode requires Firebase Native startup.
- Use Project/RiseOn/RemoteConfig and move key input to `Assets/RiseOn/RemoteConfig/Generated/` with its meta, then Apply generated keys.
- Leaving unapplied keys offers Apply or Discard. Revert parameter edits restores defaults/Live while preserving Fetch/Boot and refactored source.
- Continue accepts cache/defaults with Degraded; invalid activation or defaults still fail. Desktop/WebGL keeps defaults, returns NotApplicable and logs once at Boot.

## [1.0.1] - 2026-12-05

### Fixed

- Desktop/WebGL builds can retain this package without mobile Firebase setup. Startup returns an unsupported result, keeps defaults and logs once per launch without repeated fetch attempts or read errors.
- Require Firebase Core 4.1.0 for platform-aware validation and Core 4.2.0 for current CodeRename APIs. Mobile/Editor startup still awaits Firebase readiness, including after a failed initialization attempt.

## [1.0.0] - 2026-12-05

### Fixed

- Invalid launch values fail and wait for Retry or Continue. Invalid live batches preserve every prior value and report the error. Invalid defaults must be fixed; only explicit Continue accepts defaults for invalid remote data.
- Pull validates the full batch before editing the asset, flags fractional NUMBER/Int conflicts, preserves IDs/Live, supports Undo and requires explicit key Apply afterward.
- Import/merge and deletion never generate files or assign IDs automatically. The settings page shows pending changes and stale keys block builds.

### Migration from Firebase Remote Config

- Install `com.riseon.remoteconfig` from RemoteConfig and remove the former `com.riseon.firebase.remoteconfig` dependency. Replace `RiseOn.Firebase.RemoteConfig` namespaces and assembly references, including Editor, with `RiseOn.RemoteConfig`; GUID references remain stable. Typed key/value contracts retain their names.
- Open Project Settings > RiseOn > Remote Config or RiseOn > Remote Config. Firebase retains app, App Check and shared console access settings.
- Preserve settings assets and metas: script GUIDs and resource names stay stable. Update serialized assembly/namespace type strings, including SerializeReference, to RiseOn.RemoteConfig; no shim or MovedFrom is supplied.
- Use Firebase Core 4.0.1 and Core 4.1.0 from the registry. Generator builds use SDK 8.0.408, locked NuGet and CI source/DLL parity checks.
