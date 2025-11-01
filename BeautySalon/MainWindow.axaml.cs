using Avalonia.Controls;
using Avalonia.Interactivity;
using BeautySalon.Services;
using System.Linq;

namespace BeautySalon
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ContentArea.Content = new ClientsPage();
        }

        private void OpenClientsPage(object? sender, RoutedEventArgs e)
        {
            ContentArea.Content = new ClientsPage();
        }

        private void OpenEmployeesPage(object? sender, RoutedEventArgs e)
        {
            ContentArea.Content = new EmployeesPage();
        }

        private void OpenServicesPage(object? sender, RoutedEventArgs e)
        {
            ContentArea.Content = new ServicesPage();
        }

        private void OpenMaterialsPage(object? sender, RoutedEventArgs e)
        {
            ContentArea.Content = new MaterialsPage();
        }

        private void OpenServiceMaterialsPage(object? sender, RoutedEventArgs e)
        {
            ContentArea.Content = new ServiceMaterialsPage();
        }

        private void OpenReportsPage(object? sender, RoutedEventArgs e)
        {
            ContentArea.Content = new ReportsPage();
        }

        private void OnLogoutClick(object? sender, RoutedEventArgs e)
        {
            Session.Clear();
            new LoginWindow().Show();
            Close();
        }
    }
}
