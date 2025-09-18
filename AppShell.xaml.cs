using System.Threading.Tasks;

namespace Benefix
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Home), typeof(Home));
            Routing.RegisterRoute(nameof(Mercado), typeof(Mercado));
            Routing.RegisterRoute(nameof(Refeicao), typeof(Refeicao));
            Routing.RegisterRoute(nameof(Drogaria), typeof(Drogaria));
            Routing.RegisterRoute(nameof(Postos), typeof(Postos));
            Routing.RegisterRoute(nameof(Estudos), typeof(Estudos));
            Routing.RegisterRoute(nameof(Gym), typeof(Gym));
            Routing.RegisterRoute(nameof(Pets), typeof(Pets));
            Routing.RegisterRoute(nameof(Beleza), typeof(Beleza));
            Routing.RegisterRoute(nameof(Saude), typeof(Saude));
            Routing.RegisterRoute(nameof(Perfil), typeof(Perfil));
            Routing.RegisterRoute(nameof(Chat_IA), typeof(Chat_IA));


        }

        private void logoff_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync(nameof(Home));
        }

        private async void Perfil_Clicked(object sender, EventArgs e)
        {
          await  Shell.Current.GoToAsync(nameof(Perfil));
            FlyoutIsPresented = false;

        }

        private async void Chat_IA_Clicked(object sender, EventArgs e)
        {
          await  Shell.Current.GoToAsync(nameof(Chat_IA));
            FlyoutIsPresented = false;
        }
    }
}
