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
    public partial class DoctorWindow : Window
    {
        public DoctorWindow()
        {
            InitializeComponent();
            DoctorBox.ItemsSource = Data.Doctors;
            // сразу открываем врача, у которого есть записи на сегодня
            DoctorBox.SelectedItem = Data.Doctors.FirstOrDefault(
                d => Data.Appointments.Any(a => a.Doctor == d && a.Date == DateTime.Today)) ?? Data.Doctors[0];
        }

        private void Doctor_Changed(object sender, SelectionChangedEventArgs e)
        {
            var doctor = DoctorBox.SelectedItem as Doctor;
            AppGrid.ItemsSource = Data.Appointments
                .Where(a => a.Doctor == doctor && a.Date == DateTime.Today)
                .OrderBy(a => a.Time).ToList();
            CardText.Text = AppGrid.Items.Count == 0
                ? $"На сегодня ({DateTime.Today:dd.MM.yyyy}) у этого врача записей нет"
                : "Выберите пациента";
        }

        private void App_Selected(object sender, SelectionChangedEventArgs e)
        {
            var app = AppGrid.SelectedItem as Appointment;
            CardText.Text = app == null ? "Выберите пациента" : app.Patient.Title;
            ComplaintsBox.Text = app?.Complaints ?? "";
            DiagnosisBox.Text = app?.Diagnosis ?? "";
            PrescriptionBox.Text = app?.Prescription ?? "";
            ShowHistory(app?.Patient);
        }

        private void ShowHistory(Patient patient)
        {
            // новые записи сверху
            HistoryGrid.ItemsSource = Data.History
                .Where(h => h.Appointment.Patient == patient)
                .OrderByDescending(h => h.Date).ToList();
        }

        private bool Save()
        {
            if (!(AppGrid.SelectedItem is Appointment app))
            {
                MessageBox.Show("Выберите пациента");
                return false;
            }
            if (string.IsNullOrWhiteSpace(DiagnosisBox.Text))
            {
                MessageBox.Show("Введите диагноз");
                return false;
            }
            app.Complaints = ComplaintsBox.Text;
            app.Diagnosis = DiagnosisBox.Text;
            app.Prescription = PrescriptionBox.Text;
            // добавляем новую строку, только если что-то изменилось
            var last = Data.History.LastOrDefault(h => h.Appointment == app);
            if (last == null || last.Complaints != app.Complaints
                || last.Diagnosis != app.Diagnosis || last.Prescription != app.Prescription)
            {
                Data.History.Add(new HistoryRecord
                {
                    Date = DateTime.Now, Appointment = app, Doctor = app.Doctor,
                    Complaints = app.Complaints, Diagnosis = app.Diagnosis, Prescription = app.Prescription
                });
            }
            ShowHistory(app.Patient);
            return true;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Save()) MessageBox.Show("Сохранено в историю");
        }

        private void Finish_Click(object sender, RoutedEventArgs e)
        {
            if (!Save()) return;
            ((Appointment)AppGrid.SelectedItem).Status = "завершён";
            AppGrid.Items.Refresh();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
