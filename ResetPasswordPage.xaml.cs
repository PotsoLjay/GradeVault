using CMPG212App.Data;

namespace CMPG212App;

public partial class ResetPasswordPage : ContentPage
{
    public ResetPasswordPage()
    {
        InitializeComponent();
    }

    // method to reset password
    private async void OnResetClicked(object sender, EventArgs e)
    {
        string email = emailEntry.Text!;
        string newPassword = newPasswordEntry.Text!;

        bool success = DatabaseHelper.ResetPassword(email, newPassword);
        if (success)
        {
            await DisplayAlert("Success", "Password updated successfully", "OK");
            await Navigation.PopAsync(); // Go back to login page
        }
        else
        {
            await DisplayAlert("Error", "Email not found", "OK");
        }
    }
}
