# Legend of Mir 3 Zircon

Visit our forum at [LOMCN](http://www.lomcn.org/forum/forumdisplay.php?735) for discussions, help, and updates.

## Building the client and server

Build both projects from the same source revision and configuration:

```powershell
dotnet build Client\Client.csproj -c Release -p:Platform=AnyCPU
dotnet build Server\Server.csproj -c Release -p:Platform=AnyCPU
```

Release output is written to `..\Release\Client` and `..\Release\Server`;
Debug output is written to `..\Debug\Client` and `..\Debug\Server`.
Run each application from its output directory to retain its local configuration
and data paths.

Launcher shares the client output directory. ServerCore and PluginStandalone
use their own directories under `..\Release` or `..\Debug`. Shared libraries
retain their own build paths and are copied into consuming application outputs.

Keep the client and server `LibraryCore.dll` files in sync. Packet IDs are
generated from the packet types in that assembly, so mismatched versions can
decode a packet as an unrelated type and disconnect repeatedly. Rebuild and
deploy the complete client output, not just `Zircon.exe` or `LibraryCore.dll`.
