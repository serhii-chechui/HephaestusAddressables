using Zenject;

namespace WTFGames.Hephaestus.AddressablesSystem
{
    public class HephaestusAddressablesManagerInstaller : Installer<HephaestusAddressablesManagerInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<AddressablesManager>().AsSingle();
        }
    }
}
