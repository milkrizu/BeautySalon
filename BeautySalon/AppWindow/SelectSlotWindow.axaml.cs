using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BeautySalon.Data;
using System.Linq;

namespace BeautySalon;

public partial class SelectSlotWindow : Window
{
    public MasterSchedule? SelectedSlot { get; private set; }
    public SelectSlotWindow()
    {
        InitializeComponent();
        LoadSlots();
    }

    private void LoadSlots()
    {
        var slots = App.dbContext.MasterSchedules
            .Where(s => s.IsBooked == false)
            .OrderBy(s => s.SlotDate)
            .ThenBy(s => s.SlotTime)
            .Select(s => new
            {
                s.ScheduleId,
                Display = $"{s.SlotDate:dd.MM.yyyy} {s.SlotTime} — {s.Employee!.FullName}"
            })
            .ToList();

        SlotBox.ItemsSource = slots;
        SlotBox.SelectedIndex = slots.Count > 0 ? 0 : -1;
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }

    private void OnSelectClick(object? sender, RoutedEventArgs e)
    {
        if (SlotBox.SelectedItem == null)
        {
            Close(null);
            return;
        }

        var idProp = SlotBox.SelectedItem.GetType().GetProperty("ScheduleId");
        if (idProp == null)
        {
            Close(null);
            return;
        }

        int id = (int)idProp.GetValue(SlotBox.SelectedItem)!;
        SelectedSlot = App.dbContext.MasterSchedules.FirstOrDefault(s => s.ScheduleId == id);
        Close(SelectedSlot);
    }
}