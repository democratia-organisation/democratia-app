namespace com.koyok.democratia.test.ViewModels.internaute
{

    public class MainPageViewModelTest
    {
        private IServiceProvider? _serviceProvider;

        public MainPageViewModelTest()
        {
        }

        [Fact(DisplayName = "Cas de base")]
        public async Task ConnecterInternauteTest()
        {


        }

        [Theory(DisplayName = "En cas de renvoie inattendu du serveur")]
        [InlineData]
        [InlineData]
        public async Task NotTextExceptedError()
        {

        }


        [Fact(DisplayName = "Simulation d'erreur de connexion")]
        public async Task ConnecterInternauteErrorInternetTest()
        {


        }

        [Theory(DisplayName = "Différentes fautes de frappes possible")]
        [InlineData("Aucun internaute trouvé avec cette adresse mail")]
        [InlineData("Mot de passe incorrecte")]
        [InlineData("Veuillez saisir votre adresse mail")]
        [InlineData("Veuillez saisir votre mot de passe")]
        public async Task ConnecterInternauteErrorIdentificationTest()
        {
        }
    }
}
