#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace TaifClinicSystem.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;

        private GroupBox grpForm = null!;
        private TextBox txtPatientName = null!;
        private TextBox txtPhone = null!;
        private ComboBox cmbDoctor = null!;
        private DateTimePicker dtpDate = null!;
        private NumericUpDown numFee = null!;
        private ComboBox cmbStatus = null!;

        private Button btnAdd = null!;
        private Button btnClear = null!;
        private Button btnRefresh = null!;

        private DataGridView dgvAppointments = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Build main form layout and controls
        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "نظام إدارة العيادة الطبية - Taif Clinic System";
            this.Size = new Size(1080, 680);
            this.MinimumSize = new Size(980, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 247, 250);
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            // Header bar
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Color.FromArgb(15, 76, 92),
                Padding = new Padding(20, 10, 20, 10)
            };

            lblTitle = new Label
            {
                Text = "نظام إدارة العيادة الطبية",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblSubtitle = new Label
            {
                Text = "إدخال وعرض مواعيد العيادة — C#.NET & SQL Server (ADO.NET)",
                ForeColor = Color.FromArgb(205, 232, 238),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);

            // Appointment input group
            grpForm = new GroupBox
            {
                Text = "  بيانات الموعد  ",
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 12, 16, 10),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 76, 92)
            };

            var tlpInputs = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 3,
                Padding = new Padding(6, 4, 6, 4)
            };
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
            tlpInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            tlpInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            txtPatientName = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), Margin = new Padding(4, 7, 12, 7) };
            txtPhone = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), Margin = new Padding(4, 7, 12, 7) };
            cmbDoctor = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F), Margin = new Padding(4, 7, 4, 7) };
            cmbDoctor.SelectedIndexChanged += CmbDoctor_SelectedIndexChanged;

            dtpDate = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10F), Margin = new Padding(4, 7, 12, 7) };
            numFee = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Minimum = 0,
                Maximum = 100000,
                DecimalPlaces = 2,
                Increment = 10,
                Font = new Font("Segoe UI", 10F),
                Margin = new Padding(4, 7, 12, 7)
            };
            cmbStatus = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F), Margin = new Padding(4, 7, 4, 7) };
            cmbStatus.Items.AddRange(new object[] { "مؤكد", "مكتمل", "ملغي" });
            cmbStatus.SelectedIndex = 0;

            tlpInputs.Controls.Add(CreateFieldLabel("اسم المريض:"), 0, 0);
            tlpInputs.Controls.Add(txtPatientName, 1, 0);
            tlpInputs.Controls.Add(CreateFieldLabel("رقم الجوال:"), 2, 0);
            tlpInputs.Controls.Add(txtPhone, 3, 0);
            tlpInputs.Controls.Add(CreateFieldLabel("الطبيب:"), 4, 0);
            tlpInputs.Controls.Add(cmbDoctor, 5, 0);

            tlpInputs.Controls.Add(CreateFieldLabel("تاريخ الموعد:"), 0, 1);
            tlpInputs.Controls.Add(dtpDate, 1, 1);
            tlpInputs.Controls.Add(CreateFieldLabel("رسوم الكشف:"), 2, 1);
            tlpInputs.Controls.Add(numFee, 3, 1);
            tlpInputs.Controls.Add(CreateFieldLabel("حالة الموعد:"), 4, 1);
            tlpInputs.Controls.Add(cmbStatus, 5, 1);

            // Action buttons
            var flpButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 6, 0, 0)
            };

            btnAdd = CreateActionButton("إضافة موعد", Color.FromArgb(22, 163, 74));
            btnAdd.Click += BtnAdd_Click;

            btnClear = CreateActionButton("تفريغ الحقول", Color.FromArgb(100, 116, 139));
            btnClear.Click += BtnClear_Click;

            btnRefresh = CreateActionButton("تحديث العرض", Color.FromArgb(15, 76, 92));
            btnRefresh.Click += (s, e) => LoadAppointments();

            flpButtons.Controls.AddRange(new Control[] { btnAdd, btnClear, btnRefresh });
            tlpInputs.Controls.Add(flpButtons, 0, 2);
            tlpInputs.SetColumnSpan(flpButtons, 6);

            grpForm.Controls.Add(tlpInputs);

            var pnlFormWrap = new Panel
            {
                Dock = DockStyle.Top,
                Height = 200,
                Padding = new Padding(16, 12, 16, 8)
            };
            pnlFormWrap.Controls.Add(grpForm);

            // Appointments data grid
            var pnlGrid = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 4, 16, 16)
            };

            dgvAppointments = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                RowTemplate = { Height = 34 }
            };
            dgvAppointments.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(15, 76, 92),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };
            dgvAppointments.ColumnHeadersHeight = 38;
            dgvAppointments.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            pnlGrid.Controls.Add(dgvAppointments);

            this.Controls.Add(pnlGrid);
            this.Controls.Add(pnlFormWrap);
            this.Controls.Add(pnlHeader);

            this.Load += MainForm_Load;
            this.ResumeLayout(false);
        }

        private Label CreateFieldLabel(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
        }

        private Button CreateActionButton(string text, Color backColor)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(135, 36),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(6, 0, 6, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
