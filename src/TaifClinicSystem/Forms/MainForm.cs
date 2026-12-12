using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TaifClinicSystem.Forms
{
    // Main form for viewing and adding clinic appointments
    public partial class MainForm : Form
    {
        // SQL Server connection string (change server to .\SQLEXPRESS if needed)
        private readonly string _connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=ClinicDB;Integrated Security=True;TrustServerCertificate=True;";

        private DataTable _doctorsTable = new();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            LoadDoctors();
            LoadAppointments();
        }

        // Load doctors from SQL Server (SELECT)
        private void LoadDoctors()
        {
            try
            {
                const string query = "SELECT DoctorID, DoctorName, Specialty, ConsultationFee FROM Doctors ORDER BY DoctorID";
                using var conn = new SqlConnection(_connectionString);
                using var adapter = new SqlDataAdapter(query, conn);

                _doctorsTable = new DataTable();
                adapter.Fill(_doctorsTable);

                cmbDoctor.DataSource = _doctorsTable;
                cmbDoctor.DisplayMember = "DoctorName";
                cmbDoctor.ValueMember = "DoctorID";

                if (_doctorsTable.Rows.Count > 0)
                {
                    cmbDoctor.SelectedIndex = 0;
                    numFee.Value = Convert.ToDecimal(_doctorsTable.Rows[0]["ConsultationFee"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تحميل قائمة الأطباء:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load appointments joined with doctors (SELECT + INNER JOIN)
        private void LoadAppointments()
        {
            try
            {
                const string query = @"
                    SELECT a.AppointmentID AS [الرقم],
                           a.PatientName AS [اسم المريض],
                           a.Phone AS [رقم الجوال],
                           d.DoctorName AS [الطبيب],
                           d.Specialty AS [التخصص],
                           a.AppointmentDate AS [تاريخ الموعد],
                           a.Fee AS [الرسوم (ر.س)],
                           a.Status AS [الحالة]
                    FROM Appointments a
                    INNER JOIN Doctors d ON a.DoctorID = d.DoctorID
                    ORDER BY a.AppointmentDate DESC, a.AppointmentID DESC";

                using var conn = new SqlConnection(_connectionString);
                using var adapter = new SqlDataAdapter(query, conn);

                var dt = new DataTable();
                adapter.Fill(dt);
                dgvAppointments.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر عرض المواعيد:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Auto-fill fee when doctor changes
        private void CmbDoctor_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbDoctor.SelectedItem is DataRowView row)
            {
                numFee.Value = Convert.ToDecimal(row["ConsultationFee"]);
            }
        }

        // Insert a new appointment into SQL Server (INSERT)
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPatientName.Text))
                {
                    MessageBox.Show("يرجى إدخال اسم المريض.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("يرجى إدخال رقم الجوال.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                const string query = @"
                    INSERT INTO Appointments (PatientName, Phone, AppointmentDate, Fee, Status, DoctorID)
                    VALUES (@PatientName, @Phone, @AppointmentDate, @Fee, @Status, @DoctorID)";

                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PatientName", txtPatientName.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@AppointmentDate", dtpDate.Value.Date);
                cmd.Parameters.AddWithValue("@Fee", numFee.Value);
                cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem?.ToString() ?? "مؤكد");
                cmd.Parameters.AddWithValue("@DoctorID", Convert.ToInt32(cmbDoctor.SelectedValue));

                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("تمت إضافة الموعد بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر إضافة الموعد:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // Reset input fields
        private void ClearFields()
        {
            txtPatientName.Clear();
            txtPhone.Clear();
            dtpDate.Value = DateTime.Today;
            cmbStatus.SelectedIndex = 0;
            if (_doctorsTable.Rows.Count > 0)
            {
                cmbDoctor.SelectedIndex = 0;
                numFee.Value = Convert.ToDecimal(_doctorsTable.Rows[0]["ConsultationFee"]);
            }
        }
    }
}
