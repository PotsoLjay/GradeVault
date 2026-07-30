using CMPG212App.Data;
using System.Formats.Tar;

namespace CMPG212App;

public partial class EditMarkPage : ContentPage
{
    private int markId;
    private string userEmail;

    public EditMarkPage(int id, string subject, int mark, string date, string email)
    {
        InitializeComponent();

        markId = id;
        userEmail = email;

        subjectEntry.Text = subject;
        markEntry.Text = mark.ToString();
        datePicker.Date = DateTime.Parse(date);
    }

    private async void OnUpdateClicked(object sender, EventArgs e)
    {
        try
        {
            string subject = subjectEntry.Text!;
            bool validMark = int.TryParse(markEntry.Text, out int mark);
            string date = datePicker.Date.ToString("yyyy-MM-dd");

            if (string.IsNullOrEmpty(subject) || !validMark || mark < 0 || mark > 100)
            {
                await DisplayAlert("Error", "Please enter valid data.", "OK");
                return;
            }

            bool success = DatabaseHelper.UpdateMark(markId, subject, mark, date);
            if (success)
            {
                await DisplayAlert("Updated", "Mark updated successfully.", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Error", "Update failed.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to update mark.\n{ex.Message}", "OK");
        }
    }


    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        try
        {
            bool confirm = await DisplayAlert("Confirm", "Delete this mark?", "Yes", "No");
            if (!confirm) return;

            bool success = DatabaseHelper.DeleteMark(markId);
            if (success)
            {
                await DisplayAlert("Deleted", "Mark deleted successfully.", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Error", "Delete failed.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to delete mark.\n{ex.Message}", "OK");
        }
    }

}
