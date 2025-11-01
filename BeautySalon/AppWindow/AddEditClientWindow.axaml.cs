using Avalonia.Controls;
using BeautySalon.Data;
using BeautySalon.Services;
using System.Linq;

namespace BeautySalon;

public partial class AddEditClientWindow : Window
{
    private readonly int? _clientId;
    private readonly bool _isRegistration;

    public AddEditClientWindow(int? clientId = null, bool isRegistration = false)
    {
        InitializeComponent();
        _clientId = clientId;
        _isRegistration = isRegistration;

        if (_clientId != null)
            LoadClient();
        else if (_isRegistration)
            TitleText.Text = "Регистрация нового клиента";
    }

    private void LoadClient()
    {
        var client = App.dbContext.Clients.FirstOrDefault(c => c.ClientId == _clientId);
        if (client == null) return;

        TitleText.Text = "Редактирование клиента";
        FullNameBox.Text = client.FullName;
        PhoneBox.Text = client.Phone;
        EmailBox.Text = client.Email;
        PasswordBox.Text = client.Password;
    }

    private void OnSaveClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FullNameBox.Text) || string.IsNullOrWhiteSpace(EmailBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Text))
        {
            MessageBox.Show("Заполните все обязательные поля!", this);
            return;
        }

        if (_clientId == null)
        {
            var client = new Client
            {
                FullName = FullNameBox.Text,
                Phone = PhoneBox.Text,
                Email = EmailBox.Text,
                Password = PasswordBox.Text
            };
            App.dbContext.Clients.Add(client);
        }
        else
        {
            var client = App.dbContext.Clients.FirstOrDefault(c => c.ClientId == _clientId);
            if (client == null) return;

            client.FullName = FullNameBox.Text;
            client.Phone = PhoneBox.Text;
            client.Email = EmailBox.Text;
            client.Password = PasswordBox.Text;
        }

        App.dbContext.SaveChanges();
        MessageBox.Show(_isRegistration ? "Регистрация успешно завершена!" : "Данные клиента сохранены!", this);
        Close();
    }
}
