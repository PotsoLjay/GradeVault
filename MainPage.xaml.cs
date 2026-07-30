using CMPG212App.Data;

namespace CMPG212App;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        DatabaseHelper.InitializeDatabase();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            string email = emailEntry.Text?.Trim() ?? "";
            string password = passwordEntry.Text?.Trim() ?? "";

            // Checking if email or password is empty
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                await DisplayAlert("Error", "Please enter both email and password.", "OK");
                return;
            }

            // Validating email format
            if (!email.Contains("@") || !email.Contains("."))
            {
                await DisplayAlert("Error", "Please enter a valid email address.", "OK");
                return;
            }

            // Proceed with login 
            if (DatabaseHelper.ValidateUser(email, password))
            {
                Preferences.Set("loggedInEmail", email);
                await Navigation.PushAsync(new HomePage(email));
            }
            else
            {
                await DisplayAlert("Login Failed", "Invalid email or password.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Login failed.\n{ex.Message}", "OK");
        }
    }




    private async void OnRegisterPage(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }

    private async void OnForgotPasswordClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ResetPasswordPage());
    }

}
