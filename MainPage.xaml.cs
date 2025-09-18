namespace Benefix
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();


            Shell.Current.GoToAsync(nameof(Home));
        }

        private void Mercado_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync(nameof(Mercado));
        }

        private void Refeicao_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync(nameof(Refeicao));
        }

        private void Drogaria_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync(nameof(Drogaria));
        }

        private void Estudos_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync(nameof(Estudos));
        }

        private void Posto_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync(nameof(Postos));
        }

        private void Gym_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync(nameof(Gym));
        }

        private void Saude_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync(nameof(Saude));
        }

        private void Beleza_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync(nameof(Beleza));
        }

        private void Pets_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync(nameof(Pets));
        }
    }

}
