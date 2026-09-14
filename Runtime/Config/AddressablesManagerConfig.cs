using UnityEngine;

namespace WTFGames.Hephaestus.AddressablesSystem
{
    /// <summary>
    /// Optional configuration for <see cref="AddressablesManager"/>. Bind it through
    /// <see cref="HephaestusAddressablesManagerSOInstaller"/>; when absent the manager
    /// falls back to its defaults.
    /// </summary>
    [CreateAssetMenu(
        fileName = "AddressablesManagerConfig",
        menuName = "HephaestusMobile/Core/Addressables/AddressablesManagerConfig")]
    public class AddressablesManagerConfig : ScriptableObject
    {
        [Tooltip("Log load/release operations in editor and development builds.")]
        public bool logOperations = true;

        [Tooltip("Release all tracked handles and instances when the manager is disposed.")]
        public bool releaseAllOnDispose = true;
    }
}
