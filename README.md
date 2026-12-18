# RiseOn Remote Config

Typed Firebase Remote Config values for Unity 6000.7.0f1. The package is `com.riseon.firebase.remoteconfig` and its namespace is `RiseOn.Firebase.RemoteConfig`.

## Contents

- [Requirements](#requirements)
- [Installation](#installation)
- [Overview](#overview)
- [Quick start](#quick-start)
- [Components](#components)
- [Change log](#change-log)
- [License](#license)

## Requirements

| Dependency | Version |
|---|---|
| Unity | 6000.7.0f1 |
| Odin Inspector | 4.1 |
| `com.riseon.firebase` | 8.0.9 |
| `com.riseon.core` | 8.0.19 |
| `com.riseon.bootstrap` | 6.0.11 |
| `com.google.firebase.remote-config` | 13.17.0 |
| `com.cysharp.unitask` | 2.5.11 |

## Installation

Install Odin Inspector 4.1, then add the registries required by the dependency table.

<!-- riseon:self-install -->
```json
{
  "scopedRegistries": [
    {"name":"RiseOn","url":"https://upm.riseongamestudio.com","scopes":["com.riseon","com.google.firebase"]},
    {"name":"OpenUPM","url":"https://package.openupm.com","scopes":["com.cysharp","com.google","com.annulusgames"]}
  ],
  "dependencies": {"com.riseon.firebase.remoteconfig":"4.0.12"}
}
```
<!-- /riseon:self-install -->

Git installation:

```text
https://github.com/riseongamestudio/RemoteConfig.git
```

Local installation:

```json
{"com.riseon.firebase.remoteconfig":"file:D:/path/to/RemoteConfig"}
```

## Overview

`FirebaseRemoteConfigSdk.Boot` loads defaults, fetches native values, applies live updates, and reports recovery through Bootstrap. Editor simulation supports Success, Failure, and Native modes.

## Quick start

```csharp
using RiseOn.Firebase.RemoteConfig;

var result = await FirebaseRemoteConfigSdk.Boot.WhenReady();
```

## Components

- `FirebaseRemoteConfigSdk` provides the boot contract and readiness state.
- `RemoteKeys` and `RemoteKey` expose generated typed parameters.
- `RemoteValue<T>` provides value and change notifications.
- Project Settings authoring and key generation are available in the Editor.

## Change log

See [CHANGELOG.md](CHANGELOG.md).

## License

See [LICENSE.md](LICENSE.md).
