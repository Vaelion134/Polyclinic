using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Polyclinic
{
    public partial class RegistrarWindow : Window
    {
        public RegistrarWindow()
        {
            InitializeComponent();
            PatientBox.ItemsSource = Data.Patients;
            DoctorBox.ItemsSource = Data.Doctors;
            var times = new List<string>();
            for (var t = new TimeSpan(9, 0, 0); t < new TimeSpan(15, 0, 0); t += TimeSpan.FromMinutes(30))
                times.Add(t.ToString(@"hh\:mm"));
            TimeBox.ItemsSource = times;
            TimeBox.SelectedIndex = 0;
            PatientBox.SelectedIndex = 0;
            DoctorBox.SelectedIndex = 0;
            DateBox.SelectedDate = DateTime.Today;
            DateBox.DisplayDateStart = DateTime.Today;
            AppGrid.ItemsSource = Data.Appointments;
        }

        private void Search_Changed(object sender, TextChangedEventArgs e)
        {
            PatientBox.ItemsSource = Data.Patients
                .Where(p => p.FullName.Contains(SearchBox.Text.Trim(), StringComparison.CurrentCultureIgnoreCase)).ToList();
            PatientBox.SelectedIndex = 0;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!(PatientBox.SelectedItem is Patient patient) || !(DoctorBox.SelectedItem is Doctor doctor)
                || !(TimeBox.SelectedItem is string time) || DateBox.SelectedDate == null)
            {
                MessageBox.Show("Выберите пациента, врача, дату и время");
                return;
            }
            DateTime date = DateBox.SelectedDate.Value.Date;
            if (date < DateTime.Today || date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
            {
                MessageBox.Show("Запись возможна только на будние дни, начиная с сегодняшнего");
                return;
            }
            if (Data.Appointments.Any(a => a.Date == date && a.Time == time && (a.Doctor == doctor || a.Patient == patient)))
            {
                MessageBox.Show("Это время уже занято у врача или пациента");
                return;
            }
            Data.Appointments.Add(new Appointment { Patient = patient, Doctor = doctor, Date = date, Time = time });
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
