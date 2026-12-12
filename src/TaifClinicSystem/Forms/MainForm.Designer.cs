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

        private TableLayoutPanel tlpStats = null!;
        private Label lblTotalAppointmentsVal = null!;
        private Label lblTotalRevenueVal = null!;
        private Label lblAverageFeeVal = null!;
        private Label lblStatusSummaryVal = null!;

        private GroupBox grpForm = null!;
        private TextBox txtPatientName = null!;
        private TextBox txtPhone = null!;
        private ComboBox cmbDoctor = null!;
        private DateTimePicker dtpDate = null!;
        private NumericUpDown numFee = null!;
        private ComboBox cmbStatus = null!;

        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

        private FlowLayoutPanel pnlSearch = null!;
        private TextBox txtSearch = null!;
        private Button btnSearch = null!;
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

        // Build complete main form layout with stats, CRUD inputs, search, and grid
        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "نظام إدارة العيادة الطبية - Taif Clinic System";
            this.Size = new Size(1120, 740);
            this.MinimumSize = new Size(1020, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 247, 250);
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = false;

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
                Text = "إدارة المواعيد والأطباء والإحصائيات المالية — C#.NET & SQL Server (ADO.NET)",
                ForeColor = Color.FromArgb(205, 232, 238),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);

            // Statistics cards row
            tlpStats = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 104,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(16, 12, 16, 6),
                BackColor = Color.Transparent
            };
            for (int i = 0; i < 4; i++)
                tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblTotalAppointmentsVal = CreateStatCard(tlpStats, 0, "إجمالي المواعيد", "0", Color.FromArgb(15, 118, 110));
            lblTotalRevenueVal = CreateStatCard(tlpStats, 1, "إجمالي الإيرادات", "0.00 ر.س", Color.FromArgb(22, 163, 74));
            lblAverageFeeVal = CreateStatCard(tlpStats, 2, "متوسط رسوم الكشف", "0.00 ر.س", Color.FromArgb(37, 99, 235));
            lblStatusSummaryVal = CreateStatCard(tlpStats, 3, "مؤكد / مكتمل", "0 / 0", Color.FromArgb(217, 119, 6));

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

            // CRUD action buttons
            var flpButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 6, 0, 0)
            };

            btnAdd = CreateActionButton("إضافة موعد", Color.FromArgb(22, 163, 74));
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = CreateActionButton("تعديل الموعد", Color.FromArgb(37, 99, 235));
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = CreateActionButton("حذف الموعد", Color.FromArgb(220, 38, 38));
            btnDelete.Click += BtnDelete_Click;

            btnClear = CreateActionButton("تفريغ الحقول", Color.FromArgb(100, 116, 139));
            btnClear.Click += BtnClear_Click;

            flpButtons.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
            tlpInputs.Controls.Add(flpButtons, 0, 2);
            tlpInputs.SetColumnSpan(flpButtons, 6);

            grpForm.Controls.Add(tlpInputs);

            var pnlFormWrap = new Panel
            {
                Dock = DockStyle.Top,
                Height = 198,
                Padding = new Padding(16, 6, 16, 4)
            };
            pnlFormWrap.Controls.Add(grpForm);

            // Search bar
            pnlSearch = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                Padding = new Padding(16, 10, 16, 6),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            var lblSearch = new Label
            {
                Text = "بحث (باسم المريض / الجوال / الطبيب):",
                AutoSize = true,
                Margin = new Padding(4, 6, 8, 0),
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            txtSearch = new TextBox
            {
                Width = 300,
                Margin = new Padding(4, 3, 8, 0),
                Font = new Font("Segoe UI", 10F)
            };
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadAppointments(txtSearch.Text);
                }
            };

            btnSearch = new Button
            {
                Text = "بحث",
                Size = new Size(90, 31),
                Margin = new Padding(4, 1, 6, 0),
                BackColor = Color.FromArgb(15, 76, 92),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => LoadAppointments(txtSearch.Text);

            btnRefresh = new Button
            {
                Text = "تحديث الكل",
                Size = new Size(105, 31),
                Margin = new Padding(4, 1, 4, 0),
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) =>
            {
                txtSearch.Clear();
                LoadAppointments();
            };

            pnlSearch.Controls.AddRange(new Control[] { lblSearch, txtSearch, btnSearch, btnRefresh });

            // Appointments data grid
            var pnlGrid = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 0, 16, 16)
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
            dgvAppointments.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvAppointments.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvAppointments.CellClick += DgvAppointments_CellClick;

            pnlGrid.Controls.Add(dgvAppointments);

            this.Controls.Add(pnlGrid);
            this.Controls.Add(pnlSearch);
            this.Controls.Add(pnlFormWrap);
            this.Controls.Add(tlpStats);
            this.Controls.Add(pnlHeader);

            this.Load += MainForm_Load;
            this.ResumeLayout(false);
        }

        private Label CreateStatCard(TableLayoutPanel parent, int colIndex, string title, string initialValue, Color accentColor)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(6, 0, 6, 0),
                Padding = new Padding(12, 10, 12, 10)
            };

            var accent = new Panel
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = accentColor
            };

            var lblCardTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 26,
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblCardVal = new Label
            {
                Text = initialValue,
                Dock = DockStyle.Fill,
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(lblCardVal);
            card.Controls.Add(lblCardTitle);
            card.Controls.Add(accent);
            parent.Controls.Add(card, colIndex, 0);
            return lblCardVal;
        }

        private Label CreateFieldLabel(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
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
