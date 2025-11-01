using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using BeautySalon.Data;
using BeautySalon.Services;
using System.Linq;

namespace BeautySalon;

public partial class EmployeesPage : UserControl
{
    public EmployeesPage()
    {
        InitializeComponent();
        LoadData();
        ApplyRoleRestrictions();
    }
    private void LoadData()
    {
        App.dbContext.ChangeTracker.Clear();
        EmployeesGrid.ItemsSource = App.dbContext.Employees.ToList();
    }
    private void ApplyRoleRestrictions()
    {
        if (Session.IsAdmin)
        {
            AddButton.IsVisible = true;
            EditButton.IsVisible = true;
            DeleteButton.IsVisible = true;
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
        var win = new AddEditEmployeeWindow();
        await win.ShowDialog((Window)this.VisualRoot!);
        LoadData();
    }

    private async void OnEditClick(object? sender, RoutedEventArgs e)
    {
        if (EmployeesGrid.SelectedItem is Employee selected)
        {
            var win = new AddEditEmployeeWindow(selected.EmployeeId);
            await win.ShowDialog((Window)this.VisualRoot!);
            LoadData();
        }
        else
        {
            await MessageBox.Show("Выберите сотрудника для редактирования.", (Window)this.VisualRoot!);
        }
    }
    private async void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        if (EmployeesGrid.SelectedItem is Employee selected)
        {
            App.dbContext.Employees.Remove(selected);
            App.dbContext.SaveChanges();
            LoadData();
        }
        else
        {
            await MessageBox.Show("Выберите сотрудника для удаления.", (Window)this.VisualRoot!);
        }
    }
}
