using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BeautySalon.Services;
using System.Linq;

namespace BeautySalon;

public partial class ServiceMaterialsPage : UserControl
{
    public ServiceMaterialsPage()
    {
        InitializeComponent();
        LoadData();
    }
    private void LoadData()
    {
        var data = App.dbContext.ServiceMaterials
            .Select(sm => new
            {
                sm.Id,
                ServiceName = sm.Service.ServiceName,
                MaterialName = sm.Material.MaterialName,
                sm.QuantityPerService
            })
            .OrderBy(sm => sm.ServiceName)
            .ToList();

        LinksGrid.ItemsSource = data;
    }
    private async void OnAddClick(object? sender, RoutedEventArgs e)
    {
        var win = new AddEditServiceMaterialWindow();
        await win.ShowDialog((Window)this.VisualRoot!);
        LoadData();
    }
    private async void OnEditClick(object? sender, RoutedEventArgs e)
    {
        if (LinksGrid.SelectedItem == null)
        {
            await MessageBox.Show("Выберите связь для редактирования.", (Window)this.VisualRoot!);
            return;
        }

        var idProp = LinksGrid.SelectedItem.GetType().GetProperty("Id");
        int id = (int)idProp.GetValue(LinksGrid.SelectedItem)!;

        var win = new AddEditServiceMaterialWindow(id);
        await win.ShowDialog((Window)this.VisualRoot!);
        LoadData();
    }
    private async void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        if (LinksGrid.SelectedItem == null)
        {
            await MessageBox.Show("Выберите связь для удаления.", (Window)this.VisualRoot!);
            return;
        }

        var idProp = LinksGrid.SelectedItem.GetType().GetProperty("Id");
        int id = (int)idProp.GetValue(LinksGrid.SelectedItem)!;

        var link = App.dbContext.ServiceMaterials.FirstOrDefault(x => x.Id == id);
        if (link != null)
        {
            App.dbContext.ServiceMaterials.Remove(link);
            App.dbContext.SaveChanges();
            LoadData();
        }
    }
}