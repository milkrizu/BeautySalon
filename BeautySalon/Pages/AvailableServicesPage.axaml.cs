using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BeautySalon.Data;
using BeautySalon.Services;
using System;
using System.Linq;

namespace BeautySalon;

public partial class AvailableServicesPage : UserControl
{
    public AvailableServicesPage()
    {
        InitializeComponent();
        LoadData();
    }
    private void LoadData()
    {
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

    private async void OnBookClick(object? sender, RoutedEventArgs e)
    {
        if (ServicesGrid.SelectedItem == null)
        {
            await MessageBox.Show("Выберите услугу для записи.", (Window)this.VisualRoot!);
            return;
        }

        var idProp = ServicesGrid.SelectedItem.GetType().GetProperty("ServiceId");
        if (idProp == null) return;

        int serviceId = (int)idProp.GetValue(ServicesGrid.SelectedItem)!;
        var clientId = Session.ClientId;

        if (clientId == null)
        {
            await MessageBox.Show("Ошибка: клиент не найден.", (Window)this.VisualRoot!);
            return;
        }

        var slotWindow = new SelectSlotWindow();
        var selectedSlot = await slotWindow.ShowDialog<MasterSchedule>((Window)this.VisualRoot!);

        if (selectedSlot == null)
        {
            await MessageBox.Show("Вы не выбрали время.", (Window)this.VisualRoot!);
            return;
        }

        var service = App.dbContext.Services.FirstOrDefault(s => s.ServiceId == serviceId);
        if (service == null)
        {
            await MessageBox.Show("Ошибка: услуга не найдена.", (Window)this.VisualRoot!);
            return;
        }

        var appointment = new Appointment
        {
            ClientId = clientId.Value,
            EmployeeId = selectedSlot.EmployeeId,
            AppointmentDate = new DateTime(
                selectedSlot.SlotDate.Year,
                selectedSlot.SlotDate.Month,
                selectedSlot.SlotDate.Day,
                int.Parse(selectedSlot.SlotTime.Split(':')[0]),
                int.Parse(selectedSlot.SlotTime.Split(':')[1]), 0),
            Status = "Запланировано",
            TotalPrice = service.Price
        };
        App.dbContext.Appointments.Add(appointment);
        App.dbContext.SaveChanges();
        App.dbContext.AppointmentsServices.Add(new AppointmentsService
        {
            AppointmentId = appointment.AppointmentId,
            ServiceId = serviceId,
            Quantity = 1
        });

        selectedSlot.IsBooked = true;
        App.dbContext.SaveChanges();

        await MessageBox.Show("Вы успешно записались на услугу!", (Window)this.VisualRoot!);
    }

}