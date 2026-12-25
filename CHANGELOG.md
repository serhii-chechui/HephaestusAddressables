# Changelog

All notable changes to this package are documented here.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).

## [1.0.2] - 2026-12-25

### Changed

- Relicensed from `GPL-3.0-or-later` to `MPL-2.0`.

## [1.0.1]

### Changed

- Minimum Unity version raised from `2019.2` to `6000.0` (Unity 6). The package depends on
  `com.unity.addressables` `4.0.1`, which requires Unity 6, and the code uses C# 9
  target-typed `new()`, so it never worked on 2019.2; the code is unchanged.
- Publish to `https://upm.wtfgames.com.ua/` instead of `http://18.195.169.73:4873/`.
- `LICENSE.md` now carries the package's copyright notice above the GPLv3 text.

### Added

- `"license": "GPL-3.0-or-later"` in `package.json` and a License section in the README.
- `.github/workflows/publish.yml`: publish to the registry when a GitHub release is published.
- `.npmignore` to keep local tooling files out of the published package.

## [1.0.0]

### Added

- `IAddressablesManager` / `AddressablesManager`: a Zenject-managed wrapper over Unity
  Addressables (load by address, load by label, instantiate, and release by asset /
  instance / all), keeping client code free of Unity Addressables types.
- `AddressablesManagerConfig` scriptable object (log operations, release-all-on-dispose).
- `HephaestusAddressablesManagerInstaller` and `HephaestusAddressablesManagerSOInstaller`.
