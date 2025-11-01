using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BeautySalon.Data;
using BeautySalon.Services;
using System.Linq;

namespace BeautySalon;

public partial class AddEditServiceMaterialWindow : Window
{
    private readonly int? _id;

    public AddEditServiceMaterialWindow(int? id = null)
    {
        InitializeComponent();
        _id = id;
        LoadData();

        if (id != null)
            LoadExistingData();
    }

    private void LoadData()
    {
        ServiceBox.ItemsSource = App.dbContext.Services
            .Select(s => new { s.ServiceId, s.ServiceName })
            .ToList();

        MaterialBox.ItemsSource = App.dbContext.Materials
            .Select(m => new { m.MaterialId, m.MaterialName })
            .ToList();
    }

    private void LoadExistingData()
    {
        var record = App.dbContext.ServiceMaterials.FirstOrDefault(x => x.Id == _id);
        if (record == null) return;

        QuantityBox.Text = record.QuantityPerService.ToString();

        var service = App.dbContext.Services.FirstOrDefault(s => s.ServiceId == record.ServiceId);
        var material = App.dbContext.Materials.FirstOrDefault(m => m.MaterialId == record.MaterialId);

        if (service != null)
            ServiceBox.SelectedItem = ServiceBox.ItemsSource.Cast<object>().FirstOrDefault(x =>
                (int)x.GetType().GetProperty("ServiceId")!.GetValue(x)! == service.ServiceId);

        if (material != null)
            MaterialBox.SelectedItem = MaterialBox.ItemsSource.Cast<object>().FirstOrDefault(x =>
                (int)x.GetType().GetProperty("MaterialId")!.GetValue(x)! == material.MaterialId);
    }

    private async void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (ServiceBox.SelectedItem == null || MaterialBox.SelectedItem == null)
        {
            await MessageBox.Show("Выберите услугу и материал!", this);
            return;
        }

        int serviceId = (int)ServiceBox.SelectedItem.GetType().GetProperty("ServiceId")!.GetValue(ServiceBox.SelectedItem)!;
        int materialId = (int)MaterialBox.SelectedItem.GetType().GetProperty("MaterialId")!.GetValue(MaterialBox.SelectedItem)!;

        if (!int.TryParse(QuantityBox.Text, out int qty) || qty <= 0)
        {
            await MessageBox.Show("Введите корректное количество!", this);
            return;
        }

        if (_id == null)
        {
            bool exists = App.dbContext.ServiceMaterials.Any(sm => sm.ServiceId == serviceId && sm.MaterialId == materialId);
            if (exists)
            {
                await MessageBox.Show("Эта связь уже существует!", this);
                return;
            }

            var newRecord = new ServiceMaterial
            {
                ServiceId = serviceId,
                MaterialId = materialId,
                QuantityPerService = qty
            };
            App.dbContext.ServiceMaterials.Add(newRecord);
        }
        else
        {
            var existing = App.dbContext.ServiceMaterials.FirstOrDefault(x => x.Id == _id);
            if (existing != null)
            {
                existing.ServiceId = serviceId;
                existing.MaterialId = materialId;
                existing.QuantityPerService = qty;
            }
        }

        App.dbContext.SaveChanges();
        await MessageBox.Show("Изменения сохранены!", this);
        Close();
    }
}