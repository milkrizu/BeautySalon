using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using BeautySalon.Data;
using BeautySalon.Services;
using System.Linq;

namespace BeautySalon;

public partial class ClientsPage : UserControl
{
    public ClientsPage()
    {
        InitializeComponent();
        LoadData();
        ApplyRoleRestrictions();
    }

    private void LoadData()
    {
        App.dbContext.ChangeTracker.Clear();

        ClientsGrid.ItemsSource = App.dbContext.Clients
            .Select(c => new
            {
                c.ClientId,
                c.FullName,
                c.Phone,
                c.Email,
                c.CreatedAt,
                c.BonusPoints
            })
            .ToList();
    }

    private void ApplyRoleRestrictions()
    {
        bool isAdmin = Session.IsAdmin;

        AddButton.IsVisible = isAdmin;
        EditButton.IsVisible = isAdmin;
        DeleteButton.IsVisible = isAdmin;
    }

    private async void OnAddClick(object? sender, RoutedEventArgs e)
    {
        var win = new AddEditClientWindow();
        await win.ShowDialog((Window)this.VisualRoot!);
        LoadData();
    }

    private async void OnEditClick(object? sender, RoutedEventArgs e)
    {
        if (ClientsGrid.SelectedItem == null)
        {
            await MessageBox.Show("Выберите клиента для редактирования.", (Window)this.VisualRoot!);
            return;
        }

        var idProp = ClientsGrid.SelectedItem.GetType().GetProperty("ClientId");
        if (idProp == null) return;

        int id = (int)idProp.GetValue(ClientsGrid.SelectedItem)!;
        var win = new AddEditClientWindow(id);
        await win.ShowDialog((Window)this.VisualRoot!);
        LoadData();
    }

    private async void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        if (ClientsGrid.SelectedItem == null)
        {
            await MessageBox.Show("Выберите клиента для удаления.", (Window)this.VisualRoot!);
            return;
        }

        var idProp = ClientsGrid.SelectedItem.GetType().GetProperty("ClientId");
        if (idProp == null) return;

        int id = (int)idProp.GetValue(ClientsGrid.SelectedItem)!;
        var client = App.dbContext.Clients.FirstOrDefault(c => c.ClientId == id);

        if (client == null)
        {
            await MessageBox.Show("Ошибка: клиент не найден.", (Window)this.VisualRoot!);
            return;
        }

        if (App.dbContext.Appointments.Any(a => a.ClientId == client.ClientId))
        {
            await MessageBox.Show("Нельзя удалить клиента, у которого есть записи!", (Window)this.VisualRoot!);
            return;
        }

        App.dbContext.Clients.Remove(client);
        App.dbContext.SaveChanges();
        LoadData();
    }
}
