using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using pacient4.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace pacient4
{
    public partial class AppointmentWindow : Window
    {
        public AppointmentWindow()
        {
            InitializeComponent();
            LoadSpecialists();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private async void LoadSpecialists()
        {
            try
            {
                using var context = new MendaliyevContext();
                var specialists = await context.Specialists
                    .Select(s => new { s.Specialistid, Name = s.Firstname + " " + s.Lastname + " (" + s.Specialty + ")" })
                    .ToListAsync();

                var list = this.FindControl<ListBox>("SpecialistsList");
                var items = new ObservableCollection<string>();
                foreach (var specialist in specialists)
                {
                    items.Add($"{specialist.Specialistid}: {specialist.Name}");
                }
                list.ItemsSource = items;
            }
            catch (Exception ex)
            {
                this.FindControl<TextBlock>("StatusText").Text = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private async void OnAppointClick(object sender, RoutedEventArgs e)
        {
            var patientIdStr = this.FindControl<TextBox>("PatientIdBox").Text;
            var specialistIdStr = this.FindControl<TextBox>("SpecialistIdBox").Text;
            var dateStr = this.FindControl<TextBox>("AppointmentDateBox").Text;

            if (!int.TryParse(patientIdStr, out var patientId) || !int.TryParse(specialistIdStr, out var specialistId) || !DateTime.TryParse(dateStr, out var appointmentDate))
            {
                this.FindControl<TextBlock>("StatusText").Text = "Неверные данные!";
                return;
            }

            try
            {
                using var context = new MendaliyevContext();
                var appointment = new Appointment
                {
                    Patientid = patientId,
                    Specialistid = specialistId,
                    Appointmentdate = appointmentDate,
                    Status = "Scheduled"
                };

                context.Appointments.Add(appointment);
                await context.SaveChangesAsync();

                this.FindControl<TextBlock>("StatusText").Text = "Запись создана!";
            }
            catch (Exception ex)
            {
                this.FindControl<TextBlock>("StatusText").Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}
