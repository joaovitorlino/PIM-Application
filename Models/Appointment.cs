namespace MeuApp.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CustomerPhone { get; set; } = string.Empty;

        public string PetName { get; set; } = string.Empty;

        public string PetType { get; set; } = string.Empty;

        public string ServiceType { get; set; } = string.Empty;

        public string Date { get; set; } = string.Empty;

        public string Time { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}