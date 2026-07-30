using CMPG212App.Data;
using System;

namespace CMPG212App;

public partial class AddMarkPage : ContentPage
{
    private string userEmail;

    public AddMarkPage(string email)
    {
        InitializeComponent();
        userEmail = email;

        // Only allow today's date
        datePicker.MinimumDate = DateTime.Today;
        datePicker.MaximumDate = DateTime.Today;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            string subject = subjectEntry.Text?.Trim() ?? "";
            bool validMark = int.TryParse(markEntry.Text, out int mark);
            string date = datePicker.Date.ToString("yyyy-MM-dd");

            if (string.IsNullOrEmpty(subject) || !validMark || mark < 0 || mark > 100)
            {
                await DisplayAlert("Error", "Please enter a valid subject and a mark between 0 and 100.", "OK");
                return;
            }

            bool success = DatabaseHelper.AddMark(userEmail, subject, mark, date);
            if (success)
            {
                await DisplayAlert("Success", "Mark saved.", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Error", "Could not save mark.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An error occurred while saving.\n{ex.Message}", "OK");
        }
    }

}
