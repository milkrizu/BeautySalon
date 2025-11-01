using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using BeautySalon.Services;
using System.Linq;

namespace BeautySalon;

public partial class MasterReviewsPage : UserControl
{
    public MasterReviewsPage()
    {
        InitializeComponent();
        LoadReviews();
    }
    private void LoadReviews()
    {
        if (Session.EmployeeId == null)
            return;

        var reviews = App.dbContext.Reviews
            .Where(r => r.EmployeeId == Session.EmployeeId)
            .Select(r => new
            {
                r.CreatedAt,
                ClientName = r.Client.FullName,
                r.Rating,
                r.Comment
            })
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

        ReviewsGrid.ItemsSource = reviews;

        if (reviews.Count > 0)
        {
            double avg = reviews.Average(r => (double?)r.Rating) ?? 0; 
            AverageRatingText.Text = $"⭐ {avg:F1} / 5 ({reviews.Count} отзывов)";
        }
        else
        {
            AverageRatingText.Text = "⭐ Нет отзывов";
        }
    }
}