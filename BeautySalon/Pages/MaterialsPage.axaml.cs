using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using BeautySalon.Data;
using BeautySalon.Services;
using System;
using System.Linq;

namespace BeautySalon;

public partial class MaterialsPage : UserControl
{
    public MaterialsPage()
    {
        InitializeComponent();
        LoadData();
        ApplyRoleRestrictions();
    }
    private void LoadData()
    {
        App.dbContext.ChangeTracker.Clear();
        var materials = App.dbContext.Materials.ToList();
        MaterialsGrid.ItemsSource = materials;

        UpdateStats(materials);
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
            AddButton.IsVisible = false;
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
        var win = new AddEditMaterialWindow();
        await win.ShowDialog((Window)this.VisualRoot!);
        LoadData();
    }
    private async void OnEditClick(object? sender, RoutedEventArgs e)
    {
        if (MaterialsGrid.SelectedItem is Material selected)
        {
            var win = new AddEditMaterialWindow(selected.MaterialId);
            await win.ShowDialog((Window)this.VisualRoot!);
            LoadData();
        }
        else
        {
            await MessageBox.Show("Выберите материал для редактирования.", (Window)this.VisualRoot!);
        }
    }
    private async void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        if (MaterialsGrid.SelectedItem is Material selected)
        {
            App.dbContext.Materials.Remove(selected);
            App.dbContext.SaveChanges();
            LoadData();
        }
        else
        {
            await MessageBox.Show("Выберите материал для удаления.", (Window)this.VisualRoot!);
        }
    }
    private void UpdateStats(System.Collections.Generic.List<Material> materials)
    {
        int totalQuantity = materials.Sum(m => m.Quantity ?? 0);
        int low = materials.Count(m => (m.Quantity ?? 0) < 5);

        TotalCountText.Text = $"Всего материалов: {totalQuantity}";
        LowStockText.Text = low > 0
            ? $"На исходе: {low}"
            : "Все материалы в норме";

        var lastCompleted = App.dbContext.Appointments
            .Where(a => a.Status == "Выполнено")
            .OrderByDescending(a => a.AppointmentDate)
            .Select(a => a.AppointmentDate)
            .FirstOrDefault();

        if (lastCompleted != default(DateTime))
            LastWriteOffText.Text = $"Последнее списание: {lastCompleted:dd.MM.yyyy}";
        else
            LastWriteOffText.Text = "Ещё не было списаний";
    }


}
