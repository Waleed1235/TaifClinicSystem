using System;

namespace TaifClinicSystem.Models
{
    // Appointment entity with encapsulation and input validation
    public class Appointment
    {
        private int _appointmentId;
        private string _patientName = string.Empty;
        private string _phone = string.Empty;
        private DateTime _appointmentDate;
        private decimal _fee;
        private string _status = "مؤكد";
        private int _doctorId;

        public int AppointmentID
        {
            get => _appointmentId;
            set => _appointmentId = value >= 0 ? value : throw new ArgumentException("Invalid appointment ID.");
        }

        public string PatientName
        {
            get => _patientName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Patient name is required.");
                _patientName = value.Trim();
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Phone number is required.");
                _phone = value.Trim();
            }
        }

        public DateTime AppointmentDate
        {
            get => _appointmentDate;
            set => _appointmentDate = value.Date;
        }

        public decimal Fee
        {
            get => _fee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Fee cannot be negative.");
                _fee = value;
            }
        }

        public string Status
        {
            get => _status;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Status is required.");
                _status = value.Trim();
            }
        }

        public int DoctorID
        {
            get => _doctorId;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Please select a doctor.");
                _doctorId = value;
            }
        }

        // Joined display fields
        public string DoctorName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;

        // Default constructor
        public Appointment()
        {
            _appointmentDate = DateTime.Today;
        }

        // Parameterized constructor
        public Appointment(int appointmentId, string patientName, string phone, DateTime appointmentDate, decimal fee, string status, int doctorId)
        {
            AppointmentID = appointmentId;
            PatientName = patientName;
            Phone = phone;
            AppointmentDate = appointmentDate;
            Fee = fee;
            Status = status;
            DoctorID = doctorId;
        }

        // Exclude cancelled appointments from revenue
        public bool IsRevenueCounted()
        {
            return !string.Equals(Status, "ملغي", StringComparison.OrdinalIgnoreCase);
        }
    }
}
