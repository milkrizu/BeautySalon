using Avalonia.Controls;
using Avalonia.Interactivity;
using BeautySalon.Data;
using BeautySalon.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BeautySalon;

public partial class AddEditMaterialWindow : Window
{
    private readonly int? _materialId;
    private readonly List<string> _units = new() { "шт", "мл", "гр", "см", "упак", "л", "м" };

    public AddEditMaterialWindow(int? materialId = null)
    {
        InitializeComponent();
        _materialId = materialId;
        UnitBox.ItemsSource = _units;

        if (_materialId != null)
            LoadMaterial();
    }

    private void LoadMaterial()
    {
        var material = App.dbContext.Materials.FirstOrDefault(m => m.MaterialId == _materialId);
        if (material == null)
            return;

        TitleText.Text = "Редактирование материала";
        MaterialNameBox.Text = material.MaterialName;
        QuantityBox.Text = material.Quantity.ToString();
        UnitBox.SelectedItem = material.Unit;
    }

    private async void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(MaterialNameBox.Text))
        {
            await MessageBox.Show("Введите название материала!", this);
            return;
        }

        var unit = UnitBox.SelectedItem?.ToString() ?? "шт";

        if (_materialId == null)
        {
            var newMat = new Material
            {
                MaterialName = MaterialNameBox.Text,
                Quantity = int.TryParse(QuantityBox.Text, out var q) ? q : 0,
                Unit = unit
            };

            App.dbContext.Materials.Add(newMat);
        }
        else
        {
            var mat = App.dbContext.Materials.FirstOrDefault(m => m.MaterialId == _materialId);
            if (mat == null)
                return;

            mat.MaterialName = MaterialNameBox.Text;
            mat.Quantity = int.TryParse(QuantityBox.Text, out var q) ? q : mat.Quantity;
            mat.Unit = unit;
        }

        App.dbContext.SaveChanges();
        await MessageBox.Show("Данные материала сохранены!", this);
        Close();
    }
}
