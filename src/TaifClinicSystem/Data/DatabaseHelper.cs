using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using TaifClinicSystem.Models;

namespace TaifClinicSystem.Data
{
    // ADO.NET data access helper for SQL Server CRUD operations
    public class DatabaseHelper
    {
        // SQL Server connection string (change server to .\SQLEXPRESS if needed)
        private readonly string _connectionString;

        public DatabaseHelper()
            : this(@"Server=(localdb)\MSSQLLocalDB;Database=ClinicDB;Integrated Security=True;TrustServerCertificate=True;")
        {
        }

        public DatabaseHelper(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Fetch all doctors (SELECT)
        public List<Doctor> GetAllDoctors()
        {
            var doctors = new List<Doctor>();
            const string query = "SELECT DoctorID, DoctorName, Specialty, ConsultationFee FROM Doctors ORDER BY DoctorID";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(query, conn);
                conn.Open();

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    doctors.Add(new Doctor(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetDecimal(3)
                    ));
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while loading doctors: {ex.Message}", ex);
            }

            return doctors;
        }

        // Fetch appointments joined with doctors and optional search filter (SELECT)
        public List<Appointment> GetAllAppointments(string searchKeyword = "")
        {
            var appointments = new List<Appointment>();
            const string query = @"
                SELECT a.AppointmentID, a.PatientName, a.Phone, a.AppointmentDate,
                       a.Fee, a.Status, a.DoctorID, d.DoctorName, d.Specialty
                FROM Appointments a
                INNER JOIN Doctors d ON a.DoctorID = d.DoctorID
                WHERE (@Keyword = N''
                       OR a.PatientName LIKE N'%' + @Keyword + N'%'
                       OR a.Phone LIKE N'%' + @Keyword + N'%'
                       OR d.DoctorName LIKE N'%' + @Keyword + N'%'
                       OR d.Specialty LIKE N'%' + @Keyword + N'%')
                ORDER BY a.AppointmentDate DESC, a.AppointmentID DESC";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Keyword", searchKeyword?.Trim() ?? string.Empty);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var appt = new Appointment(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetDateTime(3),
                        reader.GetDecimal(4),
                        reader.GetString(5),
                        reader.GetInt32(6)
                    )
                    {
                        DoctorName = reader.GetString(7),
                        Specialty = reader.GetString(8)
                    };

                    appointments.Add(appt);
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while loading appointments: {ex.Message}", ex);
            }

            return appointments;
        }

        // Insert a new appointment (INSERT)
        public bool AddAppointment(Appointment appointment)
        {
            const string query = @"
                INSERT INTO Appointments (PatientName, Phone, AppointmentDate, Fee, Status, DoctorID)
                VALUES (@PatientName, @Phone, @AppointmentDate, @Fee, @Status, @DoctorID)";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PatientName", appointment.PatientName);
                cmd.Parameters.AddWithValue("@Phone", appointment.Phone);
                cmd.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
                cmd.Parameters.AddWithValue("@Fee", appointment.Fee);
                cmd.Parameters.AddWithValue("@Status", appointment.Status);
                cmd.Parameters.AddWithValue("@DoctorID", appointment.DoctorID);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while adding appointment: {ex.Message}", ex);
            }
        }

        // Update an existing appointment (UPDATE)
        public bool UpdateAppointment(Appointment appointment)
        {
            const string query = @"
                UPDATE Appointments
                SET PatientName = @PatientName,
                    Phone = @Phone,
                    AppointmentDate = @AppointmentDate,
                    Fee = @Fee,
                    Status = @Status,
                    DoctorID = @DoctorID
                WHERE AppointmentID = @AppointmentID";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AppointmentID", appointment.AppointmentID);
                cmd.Parameters.AddWithValue("@PatientName", appointment.PatientName);
                cmd.Parameters.AddWithValue("@Phone", appointment.Phone);
                cmd.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
                cmd.Parameters.AddWithValue("@Fee", appointment.Fee);
                cmd.Parameters.AddWithValue("@Status", appointment.Status);
                cmd.Parameters.AddWithValue("@DoctorID", appointment.DoctorID);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while updating appointment: {ex.Message}", ex);
            }
        }

        // Delete an appointment by ID (DELETE)
        public bool DeleteAppointment(int appointmentId)
        {
            const string query = "DELETE FROM Appointments WHERE AppointmentID = @AppointmentID";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AppointmentID", appointmentId);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while deleting appointment: {ex.Message}", ex);
            }
        }
    }
}
