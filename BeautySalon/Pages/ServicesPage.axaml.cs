using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using BeautySalon.Data;
using BeautySalon.Services;
using System.Linq;

namespace BeautySalon;

public partial class ServicesPage : UserControl
{
    public ServicesPage()
    {
        InitializeComponent();
        LoadData();
        ApplyRoleRestrictions();
    }
    private void LoadData()
    {
        App.dbContext.ChangeTracker.Clear();

        var data = App.dbContext.Services
            .Select(s => new
            {
                s.ServiceId,
                s.ServiceName,
                CategoryName = s.Category != null ? s.Category.CategoryName : "(Без категории)",
                s.Price,
                s.DurationMin
            })
            .ToList();

        ServicesGrid.ItemsSource = data;
    }

    private void ApplyRoleRestrictions()
    {
        if (Session.IsAdmin)
        {
            AddButton.IsVisible = true;
            EditButton.IsVisible = true;
            DeleteButton.IsVisible = true;
        }
        else if (Session.IsMaster)
        {
            AddButton.IsVisible = true;
            EditButton.IsVisible = true;
            DeleteButton.IsVisible = false;
        }
        else
        {
            AddButton.IsVisible = false;
            EditButton.IsVisible = false;
            DeleteButton.IsVisible = false;
        }
    }
    private async void OnAddClick(object? sender, RoutedEventArgs e)
    {
        var win = new AddEditServiceWindow();
        await win.ShowDialog((Window)this.VisualRoot!);
        LoadData();
    }
    private async void OnEditClick(object? sender, RoutedEventArgs e)
    {
        if (ServicesGrid.SelectedItem is null)
        {
            await MessageBox.Show("Выберите услугу для редактирования.", (Window)this.VisualRoot!);
            return;
        }

        var idProp = ServicesGrid.SelectedItem.GetType().GetProperty("ServiceId");
        if (idProp == null) return;

        int id = (int)idProp.GetValue(ServicesGrid.SelectedItem)!;
        var editWindow = new AddEditServiceWindow(id);
        await editWindow.ShowDialog((Window)this.VisualRoot!);
        LoadData();
    }

    private async void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        if (ServicesGrid.SelectedItem is null)
        {
            await MessageBox.Show("Выберите услугу для удаления.", (Window)this.VisualRoot!);
            return;
        }

        var idProp = ServicesGrid.SelectedItem.GetType().GetProperty("ServiceId");
        if (idProp == null) return;

        int id = (int)idProp.GetValue(ServicesGrid.SelectedItem)!;
        var service = App.dbContext.Services.FirstOrDefault(s => s.ServiceId == id);
        if (service == null) return;

        App.dbContext.Services.Remove(service);
        App.dbContext.SaveChanges();
        await MessageBox.Show("Услуга удалена.", (Window)this.VisualRoot!);
        LoadData();
    }
}
