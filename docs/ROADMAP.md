# WardGame roadmap

## Foundation
- [x] WPF .NET 8 project and Dark Glass + Purple shell
- [x] Typed models for settings, display modes, and system snapshot
- [x] Local preferences persistence in LocalAppData
- [x] Read-only Windows display-mode enumeration service
- [x] Read-only startup Run-key inventory
- [x] Windows x64 GitHub Actions build workflow

## Next implementation slices
- [ ] Bind system snapshot and display modes to real UI states
- [ ] Add safe display-mode apply with confirmation and automatic rollback
- [ ] Add startup manager with explicit per-item confirmation and restore
- [ ] Add hardware telemetry through supported vendor/OS interfaces
- [ ] Add game discovery and official store links
- [ ] Add VPN profile integration through a supported installed client
- [ ] Add settings export/import and restore center
- [ ] Add branded uninstaller choice for preserving or removing preferences

## Release quality
- [ ] Unit tests for persistence and mode filtering
- [ ] Windows 10 and Windows 11 smoke tests
- [ ] Verify installer, uninstall registration, and data-preservation behavior
- [ ] Publish signed release only after signing credentials are configured securely
