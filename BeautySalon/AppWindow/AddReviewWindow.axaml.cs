using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BeautySalon.Data;
using BeautySalon.Services;
using System;
using System.Linq;

namespace BeautySalon;

public partial class AddReviewWindow : Window
{
    private readonly int _appointmentId;
    private int _rating = 0;

    public AddReviewWindow(int appointmentId)
    {
        InitializeComponent();
        _appointmentId = appointmentId;
    }

    private void OnStarClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not ToggleButton clicked)
            return;

        int clickedIndex = clicked.Name switch
        {
            "Star1" => 1,
            "Star2" => 2,
            "Star3" => 3,
            "Star4" => 4,
            "Star5" => 5,
            _ => 0
        };

        _rating = clickedIndex;

        UpdateStars();
    }

    private void UpdateStars()
    {
        var gold = "#FFD700";
        var gray = "#D1D5DB";

        Star1.Foreground = _rating >= 1 ? Avalonia.Media.Brushes.Gold : Avalonia.Media.Brushes.Gray;
        Star2.Foreground = _rating >= 2 ? Avalonia.Media.Brushes.Gold : Avalonia.Media.Brushes.Gray;
        Star3.Foreground = _rating >= 3 ? Avalonia.Media.Brushes.Gold : Avalonia.Media.Brushes.Gray;
        Star4.Foreground = _rating >= 4 ? Avalonia.Media.Brushes.Gold : Avalonia.Media.Brushes.Gray;
        Star5.Foreground = _rating >= 5 ? Avalonia.Media.Brushes.Gold : Avalonia.Media.Brushes.Gray;
    }

    private async void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (_rating == 0)
        {
            await MessageBox.Show("Пожалуйста, поставьте оценку!", this);
            return;
        }

        string comment = CommentBox.Text?.Trim() ?? "";

        var appointment = App.dbContext.Appointments.FirstOrDefault(a => a.AppointmentId == _appointmentId);
        if (appointment == null)
        {
            await MessageBox.Show("Ошибка: запись не найдена!", this);
            return;
        }

        var review = new Review
        {
            AppointmentId = appointment.AppointmentId,
            ClientId = appointment.ClientId,
            EmployeeId = appointment.EmployeeId,
            Rating = _rating,
            Comment = comment,
            CreatedAt = DateTime.Now
        };

        App.dbContext.Reviews.Add(review);
        App.dbContext.SaveChanges();

        await MessageBox.Show("Спасибо! Ваш отзыв отправлен.", this);
        Close();
    }
}