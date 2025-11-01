using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BeautySalon.Data;
using BeautySalon.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BeautySalon;

public partial class MasterAppointmentsPage : UserControl
{
    public MasterAppointmentsPage()
    {
        InitializeComponent();
        LoadAppointments();
    }
    private void LoadAppointments()
    {
        if (Session.EmployeeId == null) return;

        var data = App.dbContext.Appointments
            .Where(a => a.EmployeeId == Session.EmployeeId)
            .Select(a => new
            {
                a.AppointmentId,
                ClientName = a.Client.FullName,
                ServiceName = string.Join(", ", a.AppointmentsServices.Select(s => s.Service.ServiceName)),
                a.AppointmentDate,
                a.Status
            })
            .OrderBy(a => a.AppointmentDate)
            .ToList();

        AppointmentsGrid.ItemsSource = data;
    }

    private async void UpdateStatus(string newStatus, string message)
    {
        if (AppointmentsGrid.SelectedItem == null)
        {
            await MessageBox.Show("Выберите запись.", (Window)this.VisualRoot!);
            return;
        }

        var idProp = AppointmentsGrid.SelectedItem.GetType().GetProperty("AppointmentId");
        if (idProp == null) return;

        int id = (int)idProp.GetValue(AppointmentsGrid.SelectedItem)!;
        var appointment = App.dbContext.Appointments.FirstOrDefault(a => a.AppointmentId == id);

        if (appointment == null)
        {
            await MessageBox.Show("Ошибка: запись не найдена.", (Window)this.VisualRoot!);
            return;
        }

        if (newStatus == "Выполнено")
        {
            await CompleteAppointment(appointment);
            return;
        }

        appointment.Status = newStatus;
        App.dbContext.SaveChanges();
        await MessageBox.Show(message, (Window)this.VisualRoot!);
        LoadAppointments();
    }

    private async Task CompleteAppointment(Appointment appointment)
    {
        var appointmentServices = App.dbContext.AppointmentsServices
            .Where(x => x.AppointmentId == appointment.AppointmentId)
            .ToList();

        foreach (var appService in appointmentServices)
        {
            var usedMaterials = App.dbContext.ServiceMaterials
                .Where(sm => sm.ServiceId == appService.ServiceId)
                .ToList();

            foreach (var sm in usedMaterials)
            {
                var material = App.dbContext.Materials.FirstOrDefault(m => m.MaterialId == sm.MaterialId);
                if (material != null)
                {
                    material.Quantity -= sm.QuantityPerService * appService.Quantity;
                    if (material.Quantity < 0) material.Quantity = 0;

                    if (material.Quantity < 5)
                        await MessageBox.Show($"Внимание! Материал '{material.MaterialName}' почти закончился (осталось {material.Quantity} {material.Unit}).", (Window)this.VisualRoot!);
                }
            }
        }

        if (appointment.ClientId.HasValue && appointment.TotalPrice.HasValue)
        {
            var client = App.dbContext.Clients.FirstOrDefault(c => c.ClientId == appointment.ClientId);
            if (client != null)
            {
                int bonus = (int)Math.Round(appointment.TotalPrice.Value * 0.05m);
                client.BonusPoints += bonus;

                await MessageBox.Show($"Клиенту {client.FullName} начислено +{bonus} бонусов 💎", (Window)this.VisualRoot!);
            }
        }

        appointment.Status = "Выполнено";
        App.dbContext.SaveChanges();

        await MessageBox.Show("Запись завершена. Материалы списаны и бонусы начислены клиенту.", (Window)this.VisualRoot!);
        LoadAppointments();
    }

    private void OnApproveClick(object? sender, RoutedEventArgs e)
        => UpdateStatus("Подтверждено", "Запись подтверждена!");

    private void OnCancelClick(object? sender, RoutedEventArgs e)
        => UpdateStatus("Отменено мастером", "Запись отменена!");

    private void OnCompleteClick(object? sender, RoutedEventArgs e)
        => UpdateStatus("Выполнено", "Запись завершена!");

}