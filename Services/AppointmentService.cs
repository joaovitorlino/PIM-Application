using System.IO;
using System.Text.Json;
using MeuApp.Models;

namespace MeuApp.Services
{
    public class AppointmentService
    {
        private readonly string _appointmentsFilePath;

        public AppointmentService()
        {
            _appointmentsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "appointments.json");
        }

        public List<Appointment> GetAppointments()
        {
            if (!File.Exists(_appointmentsFilePath))
            {
                return new List<Appointment>();
            }

            string json = File.ReadAllText(_appointmentsFilePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Appointment>();
            }

            List<Appointment>? appointments = JsonSerializer.Deserialize<List<Appointment>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return appointments ?? new List<Appointment>();
        }

        public void SaveAppointments(List<Appointment> appointments)
        {
            string json = JsonSerializer.Serialize(appointments, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_appointmentsFilePath, json);
        }

        public List<Appointment> GetAppointmentsByDate(DateTime date)
        {
            string selectedDate = date.ToString("yyyy-MM-dd");

            return GetAppointments()
                .Where(appointment => appointment.Date == selectedDate)
                .OrderBy(appointment => appointment.Time)
                .ToList();
        }

        public void AddAppointment(Appointment appointment)
        {
            List<Appointment> appointments = GetAppointments();

            int nextId = appointments.Count == 0
                ? 2001
                : appointments.Max(item => item.Id) + 1;

            appointment.Id = nextId;

            appointments.Add(appointment);

            SaveAppointments(appointments);
        }

        public void UpdateAppointmentStatus(int appointmentId, string newStatus)
        {
            List<Appointment> appointments = GetAppointments();

            Appointment? appointment = appointments.FirstOrDefault(item => item.Id == appointmentId);

            if (appointment == null)
            {
                return;
            }

            appointment.Status = newStatus;

            SaveAppointments(appointments);
        }
    }
}