using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BeautySalon.Services;
using System.Linq;

namespace BeautySalon;

public partial class MyAppointmentsPage : UserControl
{
    public MyAppointmentsPage()
    {
        InitializeComponent();
        LoadData();
    }
    private void LoadData()
    {
        if (Session.ClientId == null) return;

        var data = App.dbContext.Appointments
            .Where(a => a.ClientId == Session.ClientId)
            .Select(a => new
            {
                a.AppointmentId,
                a.AppointmentDate,
                ServiceName = string.Join(", ", a.AppointmentsServices.Select(s => s.Service.ServiceName)),
                MasterName = a.Employee.FullName,
                a.Status
            })
            .ToList();

        AppointmentsGrid.ItemsSource = data;
    }

    private async void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        if (AppointmentsGrid.SelectedItem == null)
        {
            await MessageBox.Show("Выберите запись для отмены.", (Window)this.VisualRoot!);
            return;
        }

        var idProp = AppointmentsGrid.SelectedItem.GetType().GetProperty("AppointmentId");
        int id = (int)idProp!.GetValue(AppointmentsGrid.SelectedItem)!;

        var appt = App.dbContext.Appointments.FirstOrDefault(a => a.AppointmentId == id);
        if (appt != null)
        {
            appt.Status = "Отменено клиентом";
            App.dbContext.SaveChanges();
            await MessageBox.Show("Запись отменена.", (Window)this.VisualRoot!);
            LoadData();
        }
    }

}