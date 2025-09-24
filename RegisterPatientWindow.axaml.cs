using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using pacient4.Models;
using System;

namespace pacient4
{
    public partial class RegisterPatientWindow : Window
    {
        public RegisterPatientWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private async void OnRegisterClick(object sender, RoutedEventArgs e)
        {
            var firstName = this.FindControl<TextBox>("FirstNameBox").Text;
            var lastName = this.FindControl<TextBox>("LastNameBox").Text;
            var dobStr = this.FindControl<TextBox>("DobBox").Text;
            var phone = this.FindControl<TextBox>("PhoneBox").Text;
            var email = this.FindControl<TextBox>("EmailBox").Text;

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(dobStr))
            {
                this.FindControl<TextBlock>("StatusText").Text = "Заполните обязательные поля!";
                return;
            }

            if (!DateOnly.TryParse(dobStr, out var dob))
            {
                this.FindControl<TextBlock>("StatusText").Text = "Неверный формат даты (YYYY-MM-DD)!";
                return;
            }

            try
            {
                using var context = new MendaliyevContext();
                var patient = new Patient
                {
                    Firstname = firstName,
                    Lastname = lastName,
                    Dateofbirth = dob,
                    Phonenumber = phone,
                    Email = email
                };

                context.Patients.Add(patient);
                await context.SaveChangesAsync();

                this.FindControl<TextBlock>("StatusText").Text = "Пациент зарегистрирован!";
            }
            catch (Exception ex)
            {
                this.FindControl<TextBlock>("StatusText").Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}
