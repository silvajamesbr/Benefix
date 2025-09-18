namespace Benefix;

public partial class Home : ContentPage
{
	public Home()
	{
		InitializeComponent();

        Shell.SetNavBarIsVisible(this, false);

        Shell.SetTabBarIsVisible(this, false);

        Shell.SetFlyoutItemIsVisible(this, false);

        Shell.SetBackButtonBehavior(this, new BackButtonBehavior
        {
            IsVisible = false

        });
    }
    private void Login_Clicked(object sender, EventArgs e)
    {
        var Usuario = EntryUser.Text;
        var Password = EntrySenha.Text;

        if (string.IsNullOrEmpty(Usuario) || string.IsNullOrEmpty(Password))
        {
            DisplayAlert("Login", "Por favor digite seu usuário e sua senha", "OK");
            return;
        }
        else if (Usuario == "admin" && Password == "admin")
        {
            Shell.Current.GoToAsync("..");
            DisplayAlert("Login", "Login realizado com sucesso!", "OK");
        }
        else
        {
            DisplayAlert("Login", "Usuário ou senha incorretos", "OK");
            return;
        }
    }
}

