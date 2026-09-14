using UnityEngine;
using Zenject;

namespace WTFGames.Hephaestus.AddressablesSystem
{
    [CreateAssetMenu(
        fileName = "HephaestusAddressablesManagerSOInstaller",
        menuName = "HephaestusMobile/Core/Addressables/HephaestusAddressablesManagerSOInstaller")]
    public class HephaestusAddressablesManagerSOInstaller : ScriptableObjectInstaller<HephaestusAddressablesManagerSOInstaller>
    {
        [SerializeField]
        private AddressablesManagerConfig _config;

        public override void InstallBindings()
        {
            if (_config != null) Container.BindInstance(_config);
        }
    }
}
