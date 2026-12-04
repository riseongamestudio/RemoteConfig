# Generator Remote Config

Người bảo trì cài .NET SDK 8.0.408 và chạy `powershell -File tools/build-generator.ps1` từ gốc repo sau khi sửa nguồn. `global.json` cố định SDK; NuGet dùng `packages.lock.json`.

Reviewer chạy `powershell -File tools/build-generator.ps1 -Check` để so SHA-256 DLL dựng lại với `Runtime/Generator/RiseOnRemoteConfigGenerator.dll`, rồi chạy `dotnet run --project Generator~/Tests/GeneratorChecks.csproj -c Release`. CI chạy cùng hai bước. Dev dùng pack giữ DLL và `.meta` có nhãn RoslynAnalyzer; nguồn dưới `Generator~` không được Unity import.