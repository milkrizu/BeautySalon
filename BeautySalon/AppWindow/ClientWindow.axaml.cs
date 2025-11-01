using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using BeautySalon.Data;
using BeautySalon.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BeautySalon;

public partial class ClientWindow : Window
{
    public ClientWindow()
    {
        InitializeComponent();
        LoadBonusInfo();
        ContentArea.Content = new AvailableServicesPage();
    }
    private void LoadBonusInfo()
    {
        if (Session.ClientId == null)
            return;

        var client = App.dbContext.Clients.FirstOrDefault(c => c.ClientId == Session.ClientId);
        if (client != null)
        {
            BonusText.Text = $"💎 Ваши бонусы: {client.BonusPoints} баллов";
        }
    }

    private void OnOpenServicesClick(object? sender, RoutedEventArgs e)
    {
        ContentArea.Content = new AvailableServicesPage();
    }

    private void OnOpenAppointmentsClick(object? sender, RoutedEventArgs e)
    {
        ContentArea.Content = new MyAppointmentsPage();
    }

    private void OnOpenReviewsClick(object? sender, RoutedEventArgs e)
    {
        ContentArea.Content = new ClientReviewsPage();
    }

    private void OnLogoutClick(object? sender, RoutedEventArgs e)
    {
        Session.Clear();
        new LoginWindow().Show();
        Close();
    }
}
