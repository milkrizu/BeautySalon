using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BeautySalon.Data;
using BeautySalon.Services;
using System;
using System.Linq;

namespace BeautySalon;

public partial class MasterSchedulePage : UserControl
{
    public MasterSchedulePage()
    {
        InitializeComponent();
        LoadData();
    }
    private void LoadData()
    {
        if (Session.EmployeeId == null)
            return;

        var slots = App.dbContext.MasterSchedules
            .Where(s => s.EmployeeId == Session.EmployeeId)
            .OrderBy(s => s.SlotDate)
            .ThenBy(s => s.SlotTime)
            .Select(s => new
            {
                s.ScheduleId,
                s.SlotDate,
                s.SlotTime,
                StatusText = s.IsBooked == true ? "Занято" : "Свободно"
            })
            .ToList();

        ScheduleGrid.ItemsSource = slots;
    }

    private async void OnAddSlotClick(object? sender, RoutedEventArgs e)
    {
        if (Session.EmployeeId == null)
            return;

        if (DatePicker.SelectedDate == null || string.IsNullOrWhiteSpace(TimeBox.Text))
        {
            await MessageBox.Show("Выберите дату и введите время!", (Window)this.VisualRoot!);
            return;
        }

        var selectedDate = DateOnly.FromDateTime(DatePicker.SelectedDate.Value.DateTime);
        var time = TimeBox.Text.Trim();

        bool exists = App.dbContext.MasterSchedules
            .Any(s => s.EmployeeId == Session.EmployeeId &&
                      s.SlotDate == selectedDate &&
                      s.SlotTime == time);

        if (exists)
        {
            await MessageBox.Show("Такой слот уже существует!", (Window)this.VisualRoot!);
            return;
        }

        var slot = new MasterSchedule
        {
            EmployeeId = Session.EmployeeId,
            SlotDate = selectedDate,
            SlotTime = time,
            IsBooked = false
        };

        App.dbContext.MasterSchedules.Add(slot);
        App.dbContext.SaveChanges();

        await MessageBox.Show("Слот успешно добавлен!", (Window)this.VisualRoot!);
        LoadData();
    }

    private async void OnDeleteSlotClick(object? sender, RoutedEventArgs e)
    {
        if (ScheduleGrid.SelectedItem is null)
        {
            await MessageBox.Show("Выберите слот для удаления!", (Window)this.VisualRoot!);
            return;
        }

        var idProp = ScheduleGrid.SelectedItem.GetType().GetProperty("ScheduleId");
        if (idProp == null)
            return;

        int id = (int)idProp.GetValue(ScheduleGrid.SelectedItem)!;
        var slot = App.dbContext.MasterSchedules.FirstOrDefault(s => s.ScheduleId == id);

        if (slot == null)
            return;

        if (slot.IsBooked == true)
        {
            await MessageBox.Show("Этот слот уже занят и не может быть удалён!", (Window)this.VisualRoot!);
            return;
        }

        await MessageBox.Show("Слот удалён!", (Window)this.VisualRoot!);

        App.dbContext.MasterSchedules.Remove(slot);
        App.dbContext.SaveChanges();
        LoadData();

    }
}