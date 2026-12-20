# Remote Config generator

Use .NET SDK 8.0.408 and run `powershell -File tools/build-generator.ps1` from the repository root after changing generator source. `global.json` fixes the SDK and NuGet dependencies use `packages.lock.json`.

Run `powershell -File tools/build-generator.ps1 -Check` to compare the rebuilt DLL SHA-256 with `Runtime/Generator/RiseOnRemoteConfigGenerator.dll`, then run `dotnet run --project Generator~/Tests/GeneratorChecks.csproj -c Release`. CI runs both operations. Consumers keep the DLL and its RoslynAnalyzer-labeled `.meta`; Unity does not import source under `Generator~`.

Contract checks compile the actual runtime `RemoteKeys.cs` with generated enum/property definitions, verify escaped keywords and XML documentation, reject malformed input and ensure the generator only runs for `RiseOn.RemoteConfig`.
