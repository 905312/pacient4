using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using pacient4.Models;
using System.Linq;
using System;

namespace pacient4
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadPatients();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private void LoadPatients()
        {
            try
            {
                using var context = new MendaliyevContext();
                var patients = context.Patients.ToList();
                this.FindControl<DataGrid>("PatientsGrid").ItemsSource = patients;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки пациентов: {ex.Message}");
            }
        }

        private void OnRegisterPatientClick(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterPatientWindow();
            registerWindow.Show();
        }

        private void OnMakeAppointmentClick(object sender, RoutedEventArgs e)
        {
            var appointmentWindow = new AppointmentWindow();
            appointmentWindow.Show();
        }
    }
}
