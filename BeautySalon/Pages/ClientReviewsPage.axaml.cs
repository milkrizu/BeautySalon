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

public partial class ClientReviewsPage : UserControl
{
    private int _rating = 0;
    public ClientReviewsPage()
    {
        InitializeComponent();
        LoadCompletedAppointments();
    }

    private void LoadCompletedAppointments()
    {
        if (Session.ClientId == null)
            return;

        var completed = App.dbContext.Appointments
            .Where(a => a.ClientId == Session.ClientId && a.Status == "Выполнено")
            .OrderByDescending(a => a.AppointmentDate)
            .Select(a => new
            {
                a.AppointmentId,
                Display = $"{a.AppointmentDate:dd.MM.yyyy HH:mm} — {a.Employee.FullName}"
            })
            .ToList();

        CompletedAppointmentsBox.ItemsSource = completed;
        if (completed.Count > 0)
            CompletedAppointmentsBox.SelectedIndex = 0;
    }

    private void OnStarClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button clicked)
            return;

        _rating = clicked.Name switch
        {
            "Star1" => 1,
            "Star2" => 2,
            "Star3" => 3,
            "Star4" => 4,
            "Star5" => 5,
            _ => 0
        };

        UpdateStars();
    }

    private void UpdateStars()
    {
        var gold = Avalonia.Media.Brushes.Gold;
        var gray = Avalonia.Media.Brushes.Gray;

        Star1.Foreground = _rating >= 1 ? gold : gray;
        Star2.Foreground = _rating >= 2 ? gold : gray;
        Star3.Foreground = _rating >= 3 ? gold : gray;
        Star4.Foreground = _rating >= 4 ? gold : gray;
        Star5.Foreground = _rating >= 5 ? gold : gray;
    }

    private async void OnSubmitClick(object? sender, RoutedEventArgs e)
    {
        if (CompletedAppointmentsBox.SelectedItem == null)
        {
            await MessageBox.Show("Выберите запись для отзыва.", (Window)this.VisualRoot!);
            return;
        }

        if (_rating == 0)
        {
            await MessageBox.Show("Пожалуйста, поставьте оценку.", (Window)this.VisualRoot!);
            return;
        }

        var idProp = CompletedAppointmentsBox.SelectedItem.GetType().GetProperty("AppointmentId");
        if (idProp == null)
            return;

        int appointmentId = (int)idProp.GetValue(CompletedAppointmentsBox.SelectedItem)!;

        var appointment = App.dbContext.Appointments.FirstOrDefault(a => a.AppointmentId == appointmentId);
        if (appointment == null)
            return;

        var review = new Review
        {
            AppointmentId = appointment.AppointmentId,
            ClientId = appointment.ClientId,
            EmployeeId = appointment.EmployeeId,
            Rating = _rating,
            Comment = CommentBox.Text?.Trim(),
            CreatedAt = DateTime.Now
        };

        App.dbContext.Reviews.Add(review);
        App.dbContext.SaveChanges();

        await MessageBox.Show("Спасибо за ваш отзыв!", (Window)this.VisualRoot!);

        CommentBox.Text = string.Empty;
        _rating = 0;
        UpdateStars();
    }
}