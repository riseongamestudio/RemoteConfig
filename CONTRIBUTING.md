# Contributing

Read the [RiseOn rules](https://github.com/riseongamestudio/upm/blob/f2dcb42dfeb35108ad7bb104513df4f76eb5b317/CONTRIBUTING.md), verify changes in an isolated sandbox and update CHANGELOG before release.

Use Unity 6000.7 and licensed Odin Inspector 4.1 with ODIN_INSPECTOR_4_1. Keep the source generator DLL aligned with its source as described in [Generator~/README.md](https://github.com/riseongamestudio/RemoteConfig/blob/main/Generator~/README.md). Test projects list this package in `testables`; check Editor, Android and iOS, and confirm the no-Odin configuration reports only the Requirements error.

The minimum dependency closure is Firebase 8.0.9, Core 8.0.19 and Bootstrap 6.0.11. A sandbox can use a local `file:` reference to the corresponding Firebase source while developing, but releases require served registry dependencies. Run generator contract tests, DLL parity and package lint before tagging. Online dependency closure and Unity/Player/device gates are separate from offline lint.
