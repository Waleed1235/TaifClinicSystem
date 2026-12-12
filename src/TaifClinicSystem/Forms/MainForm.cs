using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TaifClinicSystem.Data;
using TaifClinicSystem.Models;

namespace TaifClinicSystem.Forms
{
    // Main form wired with DatabaseHelper, OOP models, CRUD, search, and statistics
    public partial class MainForm : Form
    {
        private readonly DatabaseHelper _dbHelper;
        private List<Doctor> _doctors = new();
        private List<Appointment> _appointments = new();
        private int _selectedAppointmentId = 0;

        public MainForm()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            try
            {
                LoadDoctors();
                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تحميل بيانات العيادة:\n{ex.Message}", "خطأ في الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load doctors list into ComboBox
        private void LoadDoctors()
        {
            _doctors = _dbHelper.GetAllDoctors();
            cmbDoctor.DataSource = null;
            cmbDoctor.DataSource = _doctors;
            cmbDoctor.DisplayMember = nameof(Doctor.DisplayLabel);
            cmbDoctor.ValueMember = nameof(Doctor.DoctorID);

            if (_doctors.Count > 0)
            {
                cmbDoctor.SelectedIndex = 0;
                numFee.Value = _doctors[0].ConsultationFee;
            }
        }

        // Load appointments and refresh statistics
        private void LoadAppointments(string searchKeyword = "")
        {
            try
            {
                _appointments = _dbHelper.GetAllAppointments(searchKeyword);
                dgvAppointments.DataSource = null;
                dgvAppointments.DataSource = _appointments;

                ConfigureGridColumns();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ في عرض البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Set Arabic column headers and formatting
        private void ConfigureGridColumns()
        {
            if (dgvAppointments.Columns.Count == 0) return;

            void SetupCol(string name, string header, float weight, string? format = null)
            {
                if (dgvAppointments.Columns[name] is DataGridViewColumn col)
                {
                    col.HeaderText = header;
                    col.FillWeight = weight;
                    if (format != null)
                        col.DefaultCellStyle.Format = format;
                }
            }

            SetupCol(nameof(Appointment.AppointmentID), "الرقم", 55);
            SetupCol(nameof(Appointment.PatientName), "اسم المريض", 140);
            SetupCol(nameof(Appointment.Phone), "رقم الجوال", 95);
            SetupCol(nameof(Appointment.DoctorName), "الطبيب", 115);
            SetupCol(nameof(Appointment.Specialty), "التخصص", 85);
            SetupCol(nameof(Appointment.AppointmentDate), "تاريخ الموعد", 90, "yyyy-MM-dd");
            SetupCol(nameof(Appointment.Fee), "الرسوم (ر.س)", 80, "N2");
            SetupCol(nameof(Appointment.Status), "الحالة", 70);

            if (dgvAppointments.Columns[nameof(Appointment.DoctorID)] is DataGridViewColumn docIdCol)
                docIdCol.Visible = false;
        }

        // Calculate and display live clinic statistics
        private void UpdateStatistics()
        {
            var stats = ClinicStatistics.Calculate(_appointments);
            lblTotalAppointmentsVal.Text = stats.TotalAppointments.ToString();
            lblTotalRevenueVal.Text = $"{stats.TotalRevenue:N2} ر.س";
            lblAverageFeeVal.Text = $"{stats.AverageFee:N2} ر.س";
            lblStatusSummaryVal.Text = $"{stats.ConfirmedCount} / {stats.CompletedCount}";
        }

        private void CmbDoctor_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_selectedAppointmentId == 0 && cmbDoctor.SelectedItem is Doctor selectedDoc)
            {
                numFee.Value = selectedDoc.ConsultationFee;
            }
        }

        // Add new appointment (INSERT)
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbDoctor.SelectedValue is not int doctorId)
                    throw new ArgumentException("يرجى اختيار الطبيب.");

                var appointment = new Appointment(
                    0,
                    txtPatientName.Text,
                    txtPhone.Text,
                    dtpDate.Value,
                    numFee.Value,
                    cmbStatus.SelectedItem?.ToString() ?? "مؤكد",
                    doctorId
                );

                if (_dbHelper.AddAppointment(appointment))
                {
                    MessageBox.Show("تمت إضافة الموعد بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadAppointments(txtSearch.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Update selected appointment (UPDATE)
        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_selectedAppointmentId <= 0)
                    throw new InvalidOperationException("يرجى اختيار موعد من الجدول أولاً للتعديل.");

                if (cmbDoctor.SelectedValue is not int doctorId)
                    throw new ArgumentException("يرجى اختيار الطبيب.");

                var updated = new Appointment(
                    _selectedAppointmentId,
                    txtPatientName.Text,
                    txtPhone.Text,
                    dtpDate.Value,
                    numFee.Value,
                    cmbStatus.SelectedItem?.ToString() ?? "مؤكد",
                    doctorId
                );

                if (_dbHelper.UpdateAppointment(updated))
                {
                    MessageBox.Show("تم تعديل بيانات الموعد بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadAppointments(txtSearch.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Delete selected appointment (DELETE)
        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_selectedAppointmentId <= 0)
                    throw new InvalidOperationException("يرجى اختيار موعد من الجدول أولاً للحذف.");

                var confirm = MessageBox.Show(
                    "هل أنت متأكد من حذف هذا الموعد؟",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes && _dbHelper.DeleteAppointment(_selectedAppointmentId))
                {
                    MessageBox.Show("تم حذف الموعد بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadAppointments(txtSearch.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // Populate form fields when selecting a grid row
        private void DgvAppointments_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _appointments.Count) return;

            try
            {
                var appt = _appointments[e.RowIndex];
                _selectedAppointmentId = appt.AppointmentID;
                txtPatientName.Text = appt.PatientName;
                txtPhone.Text = appt.Phone;
                dtpDate.Value = appt.AppointmentDate;
                cmbDoctor.SelectedValue = appt.DoctorID;
                numFee.Value = appt.Fee;
                cmbStatus.SelectedItem = appt.Status;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Reset input fields and selection
        private void ClearFields()
        {
            _selectedAppointmentId = 0;
            txtPatientName.Clear();
            txtPhone.Clear();
            dtpDate.Value = DateTime.Today;
            cmbStatus.SelectedIndex = 0;
            if (_doctors.Count > 0)
            {
                cmbDoctor.SelectedIndex = 0;
                numFee.Value = _doctors[0].ConsultationFee;
            }
            dgvAppointments.ClearSelection();
        }
    }
}
