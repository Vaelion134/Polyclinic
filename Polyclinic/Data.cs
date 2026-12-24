using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace Polyclinic
{
    public class Doctor
    {
        public string FullName { get; set; }
        public string Speciality { get; set; }
        public string Room { get; set; }
        public string Schedule { get; set; }
        public string Title => $"{FullName} ({Speciality})";
    }
    public class Patient
    {
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Policy { get; set; }
        public string Phone { get; set; }
        public string Title => $"{FullName}, {BirthDate:dd.MM.yyyy}";
    }
    public class Appointment
    {
        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }
        public DateTime Date { get; set; }
        public string Time { get; set; }
        public string Status { get; set; } = "ожидает";
        public string Complaints { get; set; } = "";
        public string Diagnosis { get; set; } = "";
        public string Prescription { get; set; } = "";
    }
    public class HistoryRecord
    {
        public DateTime Date { get; set; }
        public Appointment Appointment { get; set; }
        public Doctor Doctor { get; set; }
        public string Complaints { get; set; }
        public string Diagnosis { get; set; }
        public string Prescription { get; set; }
    }
    public static class Data
    {
        public static List<HistoryRecord> History = new List<HistoryRecord>();

        public static List<Doctor> Doctors = new List<Doctor>
        {
            new Doctor { FullName="Егорова Нина Павловна", Speciality="Терапевт", Room="101", Schedule="Ежедневно 09:00-15:00" },
            new Doctor { FullName="Никитин Роман Олегович", Speciality="Хирург", Room="205", Schedule="Ежедневно 09:00-15:00" }
        };
        public static List<Patient> Patients = new List<Patient>
        {
            new Patient { FullName="Соколов Денис Андреевич", BirthDate=new DateTime(1995,4,12), Policy="0000000000000001", Phone="+7 900 000-20-01" },
            new Patient { FullName="Лебедева Алина Игоревна", BirthDate=new DateTime(2001,11,3), Policy="0000000000000002", Phone="+7 900 000-20-02" }
        };
        public static ObservableCollection<Appointment> Appointments = new ObservableCollection<Appointment>
        {
            new Appointment { Patient=Patients[0], Doctor=Doctors[0], Date=DateTime.Today, Time="09:00" }
        };
    }
}
