using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Zenject;

namespace WTFGames.Hephaestus.AddressablesSystem
{
    /// <inheritdoc cref="IAddressablesManager"/>
    public class AddressablesManager : IInitializable, IDisposable, IAddressablesManager
    {
        [Inject(Optional = true)]
        private AddressablesManagerConfig _config;

        // Loaded asset -> its handle, so callers can release by the asset instance.
        private readonly Dictionary<UnityEngine.Object, AsyncOperationHandle> _assetHandles = new();
        private readonly List<AsyncOperationHandle> _handles = new();
        private readonly HashSet<GameObject> _instances = new();

        private bool LogOperations => _config == null || _config.logOperations;
        private bool ReleaseAllOnDispose => _config == null || _config.releaseAllOnDispose;

        public void Initialize()
        {
            Log("Initialize");
        }

        public void Dispose()
        {
            Log("Dispose");
            if (ReleaseAllOnDispose) ReleaseAll();
        }

        /// <inheritdoc cref="IAddressablesManager"/>
        public async Task<T> LoadAssetAsync<T>(string key) where T : UnityEngine.Object
        {
            var handle = Addressables.LoadAssetAsync<T>(key);
            var result = await handle.Task;

            if (handle.Status == AsyncOperationStatus.Succeeded && result != null)
            {
                Track(handle, result);
            }
            else
            {
                Debug.LogError($"[Hephaestus Addressables] Failed to load asset '{key}'.");
            }

            return result;
        }

        /// <inheritdoc cref="IAddressablesManager"/>
        public async Task<IList<T>> LoadAssetsByLabelAsync<T>(string label) where T : UnityEngine.Object
        {
            var handle = Addressables.LoadAssetsAsync<T>(label, null);
            var result = await handle.Task;

            // The list is owned by a single handle; release via ReleaseAll.
            _handles.Add(handle);
            return result;
        }

        /// <inheritdoc cref="IAddressablesManager"/>
        public async Task<GameObject> InstantiateAsync(string key, Transform parent = null,
            bool instantiateInWorldSpace = false)
        {
            var handle = Addressables.InstantiateAsync(key, parent, instantiateInWorldSpace);
            var instance = await handle.Task;
            if (instance != null) _instances.Add(instance);
            return instance;
        }

        /// <inheritdoc cref="IAddressablesManager"/>
        public bool Release<T>(T asset) where T : UnityEngine.Object
        {
            if (asset == null) return false;
            if (!_assetHandles.TryGetValue(asset, out var handle)) return false;

            _assetHandles.Remove(asset);
            _handles.Remove(handle);
            Addressables.Release(handle);
            return true;
        }

        /// <inheritdoc cref="IAddressablesManager"/>
        public bool ReleaseInstance(GameObject instance)
        {
            if (instance == null) return false;
            _instances.Remove(instance);
            return Addressables.ReleaseInstance(instance);
        }

        /// <inheritdoc cref="IAddressablesManager"/>
        public void ReleaseAll()
        {
            foreach (var instance in _instances)
            {
                if (instance != null) Addressables.ReleaseInstance(instance);
            }
            _instances.Clear();

            foreach (var handle in _handles)
            {
                if (handle.IsValid()) Addressables.Release(handle);
            }
            _handles.Clear();
            _assetHandles.Clear();
        }

        private void Track(AsyncOperationHandle handle, UnityEngine.Object asset)
        {
            _handles.Add(handle);
            _assetHandles[asset] = handle;
        }

        private void Log(string message)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (LogOperations) Debug.Log($"[Hephaestus Addressables] {message}");
#endif
        }
    }
}
