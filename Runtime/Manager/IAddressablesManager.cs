using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace WTFGames.Hephaestus.AddressablesSystem
{
    /// <summary>
    /// Abstraction over Unity Addressables. Client code depends on this interface
    /// instead of <c>UnityEngine.AddressableAssets</c> / <c>ResourceManagement</c>
    /// types, so a project can swap or upgrade the asset-delivery backend without
    /// touching gameplay code. Keys are Addressables addresses or labels (strings).
    /// </summary>
    public interface IAddressablesManager
    {
        /// <summary>Loads a single addressable asset by its address.</summary>
        Task<T> LoadAssetAsync<T>(string key) where T : Object;

        /// <summary>Loads every asset tagged with the given label.</summary>
        Task<IList<T>> LoadAssetsByLabelAsync<T>(string label) where T : Object;

        /// <summary>Instantiates an addressable prefab and tracks the instance for release.</summary>
        Task<GameObject> InstantiateAsync(string key, Transform parent = null, bool instantiateInWorldSpace = false);

        /// <summary>Releases the load handle associated with a previously loaded asset.</summary>
        /// <returns>True if a tracked handle was found and released.</returns>
        bool Release<T>(T asset) where T : Object;

        /// <summary>Releases an instance created via <see cref="InstantiateAsync"/>.</summary>
        bool ReleaseInstance(GameObject instance);

        /// <summary>Releases every tracked handle and instance.</summary>
        void ReleaseAll();
    }
}
