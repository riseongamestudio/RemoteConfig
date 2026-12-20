// Odin Inspector comes from the Asset Store, so package.json cannot pull it in.
// Without it the assemblies that use Odin are left out, and this one line says why.
#if !ODIN_INSPECTOR_4_1
#error RiseOn.RemoteConfig needs Odin Inspector. Install Odin Inspector 4.1 from the Asset Store and enable it for the current platform (ODIN_INSPECTOR_4_1).
#endif