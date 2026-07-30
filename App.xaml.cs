namespace CMPG212App;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        Application.Current.UserAppTheme = AppTheme.Dark; // Locks app to dark mode

        var email = Preferences.Get("loggedInEmail", null);
        if (string.IsNullOrEmpty(email))
        {
            MainPage = new NavigationPage(new WelcomePage());
        }
        else
        {
            MainPage = new NavigationPage(new HomePage(email));
        }
    }

}
