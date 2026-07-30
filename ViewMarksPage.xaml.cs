using CMPG212App.Data;
using Microsoft.Maui.Graphics;

namespace CMPG212App;

public partial class ViewMarksPage : ContentPage
{
    private string userEmail;

    public ViewMarksPage(string email)
    {
        InitializeComponent();
        userEmail = email;
        LoadMarks();
    }

    private async void LoadMarks()
    {
        try
        {
            var marks = DatabaseHelper.GetUserMarks(userEmail);

            if (marks.Count == 0)
            {
                averageLabel.Text = "No marks entered yet.";
                marksListView.ItemsSource = null;
                bestSubjectLabel.Text = "";
                worstSubjectLabel.Text = "";
                passFailLabel.Text = "";
                return;
            }

            var displayItems = new List<MarkDisplayModel>();
            int total = 0;
            int passCount = 0;
            int failCount = 0;
            var best = marks[0];
            var worst = marks[0];

            foreach (var mark in marks)
            {
                total += mark.Mark;
                if (mark.Mark >= 50) passCount++;
                else failCount++;

                if (mark.Mark > best.Mark) best = mark;
                if (mark.Mark < worst.Mark) worst = mark;

                displayItems.Add(new MarkDisplayModel
                {
                    Id = mark.Id,
                    Subject = mark.Subject,
                    MarkDisplay = $"Mark: {mark.Mark}",
                    MarkColor = mark.Mark < 50 ? Colors.Red : Colors.Green,
                    BackgroundColor = GetBackgroundColorForMark(mark.Mark),
                    Date = mark.Date
                });
            }

            marksListView.ItemsSource = displayItems;

            double average = (double)total / marks.Count;
            averageLabel.Text = $"Average Mark: {average:F1}";
            bestSubjectLabel.Text = $"🏆 Best: {best.Subject} ({best.Mark})";
            worstSubjectLabel.Text = $"⚠️ Lowest: {worst.Subject} ({worst.Mark})";
            passFailLabel.Text = $"🟩 Passed: {passCount} | 🟥 Failed: {failCount}";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Something went wrong while loading marks.\nDetails: {ex.Message}", "OK");
        }
    }


    // Helper to determine frame background color based on mark
    private Color GetBackgroundColorForMark(int mark)
    {
        if (mark >= 75)
            return Colors.DarkGreen;
        else if (mark >= 60)
            return Colors.MediumPurple;
        else if (mark >= 50)
            return Colors.Blue;
        else if (mark >= 40)
            return Colors.DarkOrange;
        else if (mark >= 30)
            return Colors.DarkRed;
        else if (mark >= 20)
            return Colors.Pink;
        else
            return Colors.RosyBrown;
    }

    private class MarkDisplayModel
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public string MarkDisplay { get; set; }
        public Color MarkColor { get; set; }
        public Color BackgroundColor { get; set; } // ? Added property
        public string Date { get; set; }
    }

    private async void OnItemTapped(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is MarkDisplayModel selected)
        {
            await Navigation.PushAsync(new EditMarkPage(
                selected.Id,
                selected.Subject,
                int.Parse(selected.MarkDisplay.Replace("Mark: ", "")),
                selected.Date,
                userEmail
            ));
        }

        marksListView.SelectedItem = null;
    }

    // replacing marks
    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is MarkDisplayModel selected)
        {
            await Navigation.PushAsync(new EditMarkPage(
                selected.Id,
                selected.Subject,
                int.Parse(selected.MarkDisplay.Replace("Mark: ", "")),
                selected.Date,
                userEmail
                ));
        }
    }

    // reload marks every time the page becomes visible
    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadMarks(); 
    }
}
