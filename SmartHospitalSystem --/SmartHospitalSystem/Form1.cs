using System;
using System.Drawing;
using System.Windows.Forms;
using SmartHospitalSystem.DataStructures;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem
{
    public partial class Form1 : Form
    {
        private RoomMatrix _rooms = new RoomMatrix();
        private PatientList _patients = new PatientList();
        private PharmacyBST _pharmacy = new PharmacyBST();

        // مكدسات مستقلة لكل قسم ليعمل التراجع في كل شاشة على حدة
        private ActionStack _pharmacyUndoStack = new ActionStack();
        private ActionStack _labUndoStack = new ActionStack();
        private ActionStack _allAuditLog = new ActionStack();

        private PatientNode _currentNode;
        private int _actionCounter = 1;
        private int _labCounter = 1;

        private FlowLayoutPanel _sidebar;
        private Panel _mainArea, _topKpiBar;
        private Panel _pnlDashboard, _pnlPharmacy, _pnlLab, _pnlRecords;
        private Label _lblKpiTotal, _lblKpiOccupied, _lblKpiAvailable, _lblKpiCritical;

        public Form1()
        {
            InitializeComponent();
            SeedInitialData();
            BuildShellLayout();
            BuildDashboardView();
            BuildPharmacyView();
            BuildLabView();
            BuildRecordsView();

            SwitchView(_pnlDashboard);
            RefreshEverything();
        }

        private void SeedInitialData()
        {
            _pharmacy.Insert(new Medicine("MED-01", "Augmentin 1g", 45));
            _pharmacy.Insert(new Medicine("MED-02", "Panadol Extra", 100));
            _pharmacy.Insert(new Medicine("MED-03", "Insulin", 12));
            _pharmacy.Insert(new Medicine("MED-04", "Epinephrine", 8));
        }

        private void BuildShellLayout()
        {
            this.Text = "Smart Hospital Management System";
            this.Size = new Size(1180, 690);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(241, 245, 249);

            _sidebar = new FlowLayoutPanel
            {
                Width = 220,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(15, 23, 42),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(12, 20, 12, 10)
            };

            Label lblBrand = new Label
            {
                Text = "SMART HOSPITAL",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Width = 195,
                Height = 55,
                TextAlign = ContentAlignment.MiddleCenter
            };
            _sidebar.Controls.Add(lblBrand);

            AddNavBtn("Dashboard & Rooms", () => SwitchView(_pnlDashboard));
            AddNavBtn("Pharmacy & Stock", () => SwitchView(_pnlPharmacy));
            AddNavBtn("Lab & Radiology", () => SwitchView(_pnlLab));
            AddNavBtn("Patient Records", () => SwitchView(_pnlRecords));

            _topKpiBar = new Panel { Height = 95, Dock = DockStyle.Top, Padding = new Padding(15, 10, 15, 5) };
            _lblKpiTotal = CreateKpiCard(_topKpiBar, "Today's Patients", "0", Color.FromArgb(37, 99, 235), 15);
            _lblKpiOccupied = CreateKpiCard(_topKpiBar, "Occupied Rooms", "0", Color.FromArgb(220, 38, 38), 245);
            _lblKpiAvailable = CreateKpiCard(_topKpiBar, "Available Rooms", "12", Color.FromArgb(22, 163, 74), 475);
            _lblKpiCritical = CreateKpiCard(_topKpiBar, "Critical Cases", "0", Color.FromArgb(217, 119, 6), 705);

            _mainArea = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15) };

            this.Controls.Add(_mainArea);
            this.Controls.Add(_topKpiBar);
            this.Controls.Add(_sidebar);
        }

        private void AddNavBtn(string text, Action onClick)
        {
            Button btn = new Button
            {
                Text = "  " + text,
                Width = 195,
                Height = 46,
                Margin = new Padding(0, 6, 0, 6),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => { onClick(); RefreshEverything(); };
            _sidebar.Controls.Add(btn);
        }

        private Label CreateKpiCard(Panel parent, string title, string initialVal, Color accent, int left)
        {
            Panel card = new Panel { Left = left, Top = 10, Width = 215, Height = 75, BackColor = Color.White };
            Panel stripe = new Panel { Width = 6, Dock = DockStyle.Left, BackColor = accent };
            Label lblTitle = new Label { Text = title, Left = 16, Top = 10, AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.Gray };
            Label lblVal = new Label { Text = initialVal, Left = 16, Top = 32, AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42) };
            card.Controls.Add(lblVal);
            card.Controls.Add(lblTitle);
            card.Controls.Add(stripe);
            parent.Controls.Add(card);
            return lblVal;
        }

        private void SwitchView(Panel target)
        {
            _pnlDashboard.Visible = false;
            _pnlPharmacy.Visible = false;
            _pnlLab.Visible = false;
            _pnlRecords.Visible = false;
            target.Visible = true;
        }

        private void RefreshEverything()
        {
            _lblKpiTotal.Text = _patients.Count.ToString();
            _lblKpiOccupied.Text = _rooms.CountOccupied().ToString();
            _lblKpiAvailable.Text = _rooms.CountAvailable().ToString();
            _lblKpiCritical.Text = _patients.CountActiveCritical().ToString();

            RefreshRoomCards();
            RefreshAvailableRoomsDropdown();
            RefreshDropdownPatients();
            RefreshPharmacyView();
            RefreshRecordsView();
        }
    }
}