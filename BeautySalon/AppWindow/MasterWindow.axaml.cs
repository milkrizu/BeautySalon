using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BeautySalon.Services;
using System.Linq;

namespace BeautySalon;

public partial class MasterWindow : Window
{
    public MasterWindow()
    {
        InitializeComponent();
        MainContent.Content = new MasterAppointmentsPage();
    }

    private void OnShowAppointmentsClick(object? sender, RoutedEventArgs e)
    {
        MainContent.Content = new MasterAppointmentsPage();
    }

    private void OnShowScheduleClick(object? sender, RoutedEventArgs e)
    {
        MainContent.Content = new MasterSchedulePage();
    }

    private void OnShowReviewsClick(object? sender, RoutedEventArgs e)
    {
        MainContent.Content = new MasterReviewsPage();
    }

    private void OnLogoutClick(object? sender, RoutedEventArgs e)
    {
        Session.Clear();
        new LoginWindow().Show();
        this.Close();
    }
}