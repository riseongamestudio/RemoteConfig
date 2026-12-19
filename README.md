# RiseOn Remote Config

Typed Firebase Remote Config values for Unity 6000.7.

## Contents

- Requirements
- Installation
- Overview
- Quick start
- Components
- Change log
- License

## Requirements

Unity 6000.7, Odin Inspector 4.1, Firebase 8.0.9, Core 8.0.19, Bootstrap 6.0.11, UniTask 2.5.11, and Firebase Remote Config 13.17.0.

## Installation

```json
{"dependencies":{"com.riseon.remoteconfig":"4.0.13"}}
```

## Overview

Configure parameters in Project Settings > RiseOn > Remote Config. Start `RemoteConfigSdk.Boot` from Bootstrap and read typed values through `RemoteKeys`.

## Quick start

```csharp
await RemoteConfigSdk.WaitUntilCompleteAsync();
var value = RemoteKeys.some_key.Get<int>();
```

## Components

`RemoteConfigSdk` performs startup, fetch, activation, live updates, retry, and Continue recovery. The source generator emits `RemoteKey` and `RemoteKeys` from the generated additional file.

## Change log

See `CHANGELOG.md`.

## License

See `LICENSE.md`.

