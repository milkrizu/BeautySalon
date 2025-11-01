using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BeautySalon.Data;
using BeautySalon.Services;
using System;
using System.Globalization;
using System.Linq;

namespace BeautySalon;

public partial class AddAppointmentWindow : Window
{
    public AddAppointmentWindow()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        ServiceBox.ItemsSource = App.dbContext.Services
            .Select(s => new { s.ServiceId, s.ServiceName })
            .ToList();

        EmployeeBox.ItemsSource = App.dbContext.Employees
            .Where(e => e.RoleName == "Мастер")
            .Select(e => new { e.EmployeeId, e.FullName })
            .ToList();
    }

    private async void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (ServiceBox.SelectedItem is null || EmployeeBox.SelectedItem is null || DatePicker.SelectedDate is null)
        {
            await MessageBox.Show("Пожалуйста, заполните все поля.", this);
            return;
        }

        var timeText = TimeBox.Text?.Trim();
        TimeSpan time;

        if (!TimeSpan.TryParse(timeText, out time))
        {
            await MessageBox.Show("Введите корректное время в формате ЧЧ:ММ", this);
            return;
        }

        var date = DatePicker.SelectedDate!.Value.Date; 
        var appointmentDate = date + time;

        int serviceId = (int)ServiceBox.SelectedItem.GetType().GetProperty("ServiceId")!.GetValue(ServiceBox.SelectedItem)!;
        int employeeId = (int)EmployeeBox.SelectedItem.GetType().GetProperty("EmployeeId")!.GetValue(EmployeeBox.SelectedItem)!;

        bool exists = App.dbContext.Appointments.Any(a =>
            a.EmployeeId == employeeId &&
            a.AppointmentDate == appointmentDate);

        if (exists)
        {
            await MessageBox.Show("На это время у мастера уже есть запись.", this);
            return;
        }

        var appt = new Appointment
        {
            ClientId = Session.ClientId,    
            EmployeeId = employeeId,
            AppointmentDate = appointmentDate,
            Status = "Запланировано"
        };

        App.dbContext.Appointments.Add(appt);
        App.dbContext.SaveChanges();

        App.dbContext.AppointmentsServices.Add(new AppointmentsService
        {
            AppointmentId = appt.AppointmentId,
            ServiceId = serviceId,
            Quantity = 1
        });

        App.dbContext.SaveChanges();

        await MessageBox.Show("Вы успешно записались на услугу!", this);
        Close();
    }
}