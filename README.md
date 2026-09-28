# Hephaestus Addressables

Part of the Hephaestus Core framework. It wraps **Unity Addressables** behind a
Zenject-friendly manager so gameplay code depends on Hephaestus rather than on the
Unity Addressables API directly:

```
com.unity.addressables  ->  com.wtfgames.hephaestus.addressables  ->  client code
```

The package is portable: drop it into any project, install it through Zenject, and load
addressable assets by address/label without referencing `UnityEngine.AddressableAssets`
in your own assemblies.

## Dependencies

- Unity 6 (`6000.0`) or newer.
- `com.unity.addressables` `4.0.1`.
- `com.svermeulen.extenject` `9.2.0-stcf3`.

## Installation (Zenject)

Install the manager in your project context installer:

```csharp
public override void InstallBindings()
{
    // ... other Hephaestus installers
    HephaestusAddressablesManagerInstaller.Install(Container);
}
```

Optionally bind an `AddressablesManagerConfig` by adding a
`HephaestusAddressablesManagerSOInstaller` asset to your project/scene context
(`Create > HephaestusMobile > Core > Addressables`). Without a config the manager uses
its defaults (logging on in dev builds, release-all on dispose).

## Usage

```csharp
public class TrackLoader
{
    [Inject] private IAddressablesManager _addressables;

    public async Task<AudioClip> LoadClip(string address)
    {
        return await _addressables.LoadAssetAsync<AudioClip>(address);
    }

    public void Unload(AudioClip clip)
    {
        _addressables.Release(clip);
    }
}
```

`IAddressablesManager` exposes:

- `LoadAssetAsync<T>(key)` — load one asset by address.
- `LoadAssetsByLabelAsync<T>(label)` — load every asset for a label.
- `InstantiateAsync(key, parent, worldSpace)` — instantiate an addressable prefab.
- `Release<T>(asset)` / `ReleaseInstance(go)` / `ReleaseAll()` — release tracked handles.

The manager tracks the handle for every loaded asset and every instance, so releasing by
the asset/instance is enough; `ReleaseAll` runs automatically on dispose (configurable).

## License

Copyright (C) 2026-2026 Serhii Chechui (WTFGames).

Hephaestus Addressables is free software: you can redistribute it and/or modify it
under the terms of the GNU General Public License as published by the Free Software
Foundation, either version 3 of the License, or (at your option) any later version
(`GPL-3.0-or-later`). See [LICENSE.md](LICENSE.md) for the full text.
