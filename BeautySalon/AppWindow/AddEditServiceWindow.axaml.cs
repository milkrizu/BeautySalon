using Avalonia.Controls;
using BeautySalon.Data;
using System.Linq;

namespace BeautySalon;

public partial class AddEditServiceWindow : Window
{
    private readonly int? _serviceId;

    public AddEditServiceWindow(int? serviceId = null)
    {
        InitializeComponent();
        _serviceId = serviceId;

        LoadCategories();
        if (_serviceId != null)
            LoadService();
    }

    private void LoadCategories()
    {
        var categories = App.dbContext.ServiceCategories
            .Select(c => c.CategoryName)
            .ToList();

        CategoryBox.ItemsSource = categories;
    }

    private void LoadService()
    {
        var service = App.dbContext.Services.FirstOrDefault(s => s.ServiceId == _serviceId);
        if (service == null) return;

        TitleText.Text = "Редактирование услуги";
        ServiceNameBox.Text = service.ServiceName;
        CategoryBox.SelectedItem = service.Category?.CategoryName;
        PriceBox.Text = service.Price.ToString();
        DurationBox.Text = service.DurationMin.ToString();
    }

    private void OnSaveClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ServiceNameBox.Text))
        {
            Services.MessageBox.Show("Введите название услуги!", this);
            return;
        }

        var categoryName = CategoryBox.SelectedItem?.ToString() ?? "Без категории";
        var category = App.dbContext.ServiceCategories
            .FirstOrDefault(c => c.CategoryName == categoryName)
            ?? new ServiceCategory { CategoryName = categoryName };

        if (_serviceId == null)
        {
            var newService = new Service
            {
                ServiceName = ServiceNameBox.Text,
                Category = category,
                Price = decimal.TryParse(PriceBox.Text, out var p) ? p : 0,
                DurationMin = int.TryParse(DurationBox.Text, out var d) ? d : 0
            };
            App.dbContext.Services.Add(newService);
        }
        else
        {
            var service = App.dbContext.Services.FirstOrDefault(s => s.ServiceId == _serviceId);
            if (service == null) return;

            service.ServiceName = ServiceNameBox.Text;
            service.Category = category;
            service.Price = decimal.TryParse(PriceBox.Text, out var p) ? p : service.Price;
            service.DurationMin = int.TryParse(DurationBox.Text, out var d) ? d : service.DurationMin;
        }

        App.dbContext.SaveChanges();
        Services.MessageBox.Show("Данные услуги сохранены!", this);
        Close();
    }
}
