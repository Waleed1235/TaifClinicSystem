using System;

namespace TaifClinicSystem.Models
{
    // Doctor entity with encapsulation and constructors
    public class Doctor
    {
        private int _doctorId;
        private string _doctorName = string.Empty;
        private string _specialty = string.Empty;
        private decimal _consultationFee;

        public int DoctorID
        {
            get => _doctorId;
            set => _doctorId = value >= 0 ? value : throw new ArgumentException("Invalid doctor ID.");
        }

        public string DoctorName
        {
            get => _doctorName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Doctor name is required.");
                _doctorName = value.Trim();
            }
        }

        public string Specialty
        {
            get => _specialty;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Specialty is required.");
                _specialty = value.Trim();
            }
        }

        public decimal ConsultationFee
        {
            get => _consultationFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Consultation fee cannot be negative.");
                _consultationFee = value;
            }
        }

        // Default constructor
        public Doctor()
        {
        }

        // Parameterized constructor
        public Doctor(int doctorId, string doctorName, string specialty, decimal consultationFee)
        {
            DoctorID = doctorId;
            DoctorName = doctorName;
            Specialty = specialty;
            ConsultationFee = consultationFee;
        }

        public string DisplayLabel => $"{DoctorName} ({Specialty} - {ConsultationFee:N0} ر.س)";

        public override string ToString() => DisplayLabel;
    }
}
