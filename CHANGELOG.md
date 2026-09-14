# Changelog

All notable changes to this package are documented here.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).

## [1.0.0]

### Added

- `IAddressablesManager` / `AddressablesManager`: a Zenject-managed wrapper over Unity
  Addressables (load by address, load by label, instantiate, and release by asset /
  instance / all), keeping client code free of Unity Addressables types.
- `AddressablesManagerConfig` scriptable object (log operations, release-all-on-dispose).
- `HephaestusAddressablesManagerInstaller` and `HephaestusAddressablesManagerSOInstaller`.
