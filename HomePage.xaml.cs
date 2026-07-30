using CMPG212App.Data;
using CMPG212App.Models;

namespace CMPG212App;

public partial class HomePage : ContentPage
{
    private string _email;
    private string _name;

    public HomePage(string email)
    {
        InitializeComponent();
        _email = email;
        _name = DatabaseHelper.GetNameByEmail(email);

        welcomeLabel.Text = $"Welcome, {_name}";
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        Preferences.Remove("loggedInEmail");
        await Navigation.PopToRootAsync();
    }

    //just added
    private async void OnAddMarkClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddMarkPage(_email));
    }

    //just added
    private async void OnViewMarksClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ViewMarksPage(_email));
    }

}
