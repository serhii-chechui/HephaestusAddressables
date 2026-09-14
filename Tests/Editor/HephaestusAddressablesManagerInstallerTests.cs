using NUnit.Framework;
using Zenject;

namespace WTFGames.Hephaestus.AddressablesSystem.Tests
{
    public class HephaestusAddressablesManagerInstallerTests
    {
        private DiContainer _container;

        [SetUp]
        public void SetUp()
        {
            _container = new DiContainer();
            HephaestusAddressablesManagerInstaller.Install(_container);
        }

        [Test]
        public void InstallBindings_BindsIAddressablesManager()
        {
            var manager = _container.Resolve<IAddressablesManager>();

            Assert.IsInstanceOf<AddressablesManager>(manager);
        }

        [Test]
        public void InstallBindings_BindsAddressablesManagerAsSingle()
        {
            var first = _container.Resolve<IAddressablesManager>();
            var second = _container.Resolve<IAddressablesManager>();

            Assert.AreSame(first, second);
        }

        [Test]
        public void InstallBindings_BindsLifecycleInterfacesToSameInstance()
        {
            var manager = _container.Resolve<IAddressablesManager>();
            var initializables = _container.ResolveAll<IInitializable>();

            CollectionAssert.Contains(initializables, manager);
        }
    }
}
