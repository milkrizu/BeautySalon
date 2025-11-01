using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BeautySalon.Services;
using System.Linq;

namespace BeautySalon;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }
    private void OnLoginClick(object? sender, RoutedEventArgs e)
    {
        var email = EmailBox.Text?.Trim();
        var password = PasswordBox.Text?.Trim();

        var employee = App.dbContext.Employees.FirstOrDefault(u => u.Email == email && u.Password == password);
        if (employee != null)
        {
            Session.RoleName = employee.RoleName;
            Session.EmployeeId = employee.EmployeeId;
            Session.ClientId = null;

            if (employee.RoleName == "Администратор")
                new MainWindow().Show();
            else
                new MasterWindow().Show();

            Close();
            return;
        }

        var client = App.dbContext.Clients.FirstOrDefault(c => c.Email == email && c.Password == password);
        if (client != null)
        {
            Session.RoleName = "Клиент";
            Session.ClientId = client.ClientId;
            Session.EmployeeId = null;

            new ClientWindow().Show();
            Close();
            return;
        }

        MessageBox.Show("Неверный логин или пароль!", this);
    }
    private void OnRegisterClick(object? sender, RoutedEventArgs e)
    {
        var register = new AddEditClientWindow(isRegistration: true);
        register.ShowDialog(this);
    }
}
