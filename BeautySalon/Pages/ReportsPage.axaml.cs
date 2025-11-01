using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System.Linq;

namespace BeautySalon;

public partial class ReportsPage : UserControl
{
    public ReportsPage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        var appointments = App.dbContext.Appointments.ToList();
        var reviews = App.dbContext.Reviews.ToList();
        var clients = App.dbContext.Clients.ToList();

        decimal totalRevenue = appointments
            .Where(a => a.Status == "Выполнено" && a.TotalPrice.HasValue)
            .Sum(a => a.TotalPrice!.Value);

        int totalAppointments = appointments.Count;
        int completed = appointments.Count(a => a.Status == "Выполнено");

        int cancelled = appointments.Count(a => a.Status != null && a.Status.Contains("Отменено"));

        double avgRating = reviews
            .Where(r => r.Rating != null)
            .Select(r => (double)r.Rating!)
            .DefaultIfEmpty(0)
            .Average();

        int totalBonus = clients
            .Where(c => c.BonusPoints != null)
            .Sum(c => c.BonusPoints!.Value);

        RevenueText.Text = $"Общая выручка: {totalRevenue:N2} руб.";
        AppointmentsText.Text = $"📅 Всего записей: {totalAppointments}";
        CompletedText.Text = $"✅ Выполнено: {completed}";
        CancelledText.Text = $"❌ Отменено: {cancelled}";
        RatingText.Text = $"Средняя оценка мастеров: {avgRating:F1}";
        BonusText.Text = $"Всего бонусов у клиентов: {totalBonus}";
    }

    private void OnRefreshClick(object? sender, RoutedEventArgs e)
    {
        LoadData();
    }
}