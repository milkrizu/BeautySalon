using Avalonia.Controls;
using BeautySalon.Data;
using System.Collections.Generic;
using System.Linq;

namespace BeautySalon;

public partial class AddEditEmployeeWindow : Window
{
    private readonly int? _employeeId;
    private readonly List<string> _roles = new() { "Администратор", "Мастер", "Менеджер" };

    public AddEditEmployeeWindow(int? employeeId = null)
    {
        InitializeComponent();
        _employeeId = employeeId;

        RoleBox.ItemsSource = _roles;
        if (_employeeId != null)
            LoadEmployee();
    }

    private void LoadEmployee()
    {
        var emp = App.dbContext.Employees.FirstOrDefault(e => e.EmployeeId == _employeeId);
        if (emp != null)
        {
            TitleText.Text = "Редактирование сотрудника";
            FullNameBox.Text = emp.FullName;
            PhoneBox.Text = emp.Phone;
            EmailBox.Text = emp.Email;
            PasswordBox.Text = emp.Password;
            RoleBox.SelectedItem = emp.RoleName;
            SalaryBox.Text = emp.Salary.ToString();
        }
    }

    private void OnSaveClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FullNameBox.Text))
        {
            Services.MessageBox.Show("Введите ФИО!", this);
            return;
        }

        var role = RoleBox.SelectedItem?.ToString() ?? "Мастер";

        if (_employeeId == null)
        {
            var emp = new Employee
            {
                FullName = FullNameBox.Text,
                Phone = PhoneBox.Text,
                Email = EmailBox.Text,
                Password = PasswordBox.Text,
                RoleName = role,
                Salary = decimal.TryParse(SalaryBox.Text, out var s) ? s : 0
            };
            App.dbContext.Employees.Add(emp);
        }
        else
        {
            var emp = App.dbContext.Employees.FirstOrDefault(e => e.EmployeeId == _employeeId);
            if (emp == null) return;

            emp.FullName = FullNameBox.Text;
            emp.Phone = PhoneBox.Text;
            emp.Email = EmailBox.Text;
            emp.Password = PasswordBox.Text;
            emp.RoleName = role;
            emp.Salary = decimal.TryParse(SalaryBox.Text, out var s) ? s : emp.Salary;
        }

        App.dbContext.SaveChanges();
        Services.MessageBox.Show("Данные сотрудника сохранены!", this);
        Close();
    }
}
