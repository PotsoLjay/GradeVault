using CMPG212App.Data;
using CMPG212App.Models;

namespace CMPG212App;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
    }

    // register method
    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        try
        {
            string name = nameEntry.Text?.Trim() ?? "";
            string email = emailEntry.Text?.Trim() ?? "";
            string password = passwordEntry.Text?.Trim() ?? "";

            // checking if all fields have been filled
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                await DisplayAlert("Oops", "Please fill in all fields.", "OK");
                return;
            }

            // checking for proper email
            if (!email.Contains("@") || !email.Contains("."))
            {
                await DisplayAlert("Oops", "Please enter a valid email address.", "OK");
                return;
            }

            // checking password lengths
            if (password.Length < 6)
            {
                await DisplayAlert("Oops", "Password must be at least 6 characters.", "OK");
                return;
            }

            var user = new User
            {
                Name = name,
                Email = email,
                Password = password
            };

            bool success = DatabaseHelper.RegisterUser(user);
            if (success)
            {
                await DisplayAlert("Success", "Registration successful! You can now log in.", "OK");

                // Navigating to the login page after registering
                await Navigation.PushAsync(new MainPage());
            }
            else
            {
                await DisplayAlert("Oops", "Email already exists or registration failed.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Exception", $"An error occurred:\n{ex.Message}", "OK");
        }
    }
}
