using System;
using System.Drawing;
using System.Windows.Forms;
using SmartHospitalSystem.Models;
using SmartHospitalSystem.DataStructures;

namespace SmartHospitalSystem
{
    public partial class Form1 : Form
    {
        private RoomMatrix hospitalRooms = new RoomMatrix(3, 4);
        private TriageQueue emergencyQueue = new TriageQueue();
        private PharmacyBST pharmacyTree = new PharmacyBST();
        private PatientList patientRecords = new PatientList();
        private ActionStack medicalActions = new ActionStack();

        private FlowLayoutPanel sidebar;
        private Panel contentPanel;
        private Panel roomsPanel, emergencyPanel, pharmacyPanel, recordsPanel, actionsPanel;

        public Form1()
        {
            InitializeComponent();
            SetupLayout();
            BuildRoomsTab();
            BuildEmergencyTab();
            BuildPharmacyTab();
            BuildRecordsTab();
            BuildActionsTab();

            ShowTab(roomsPanel);
        }

        private void SetupLayout()
        {
            this.Text = "Smart Hospital System";
            this.Size = new Size(920, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            sidebar = new FlowLayoutPanel
            {
                Width = 220,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(30, 41, 59),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(10, 20, 10, 10)
            };

            Label lblLogo = new Label
            {
                Text = "SMART HOSPITAL",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Width = 195,
                Height = 50,
                TextAlign = ContentAlignment.MiddleCenter
            };
            sidebar.Controls.Add(lblLogo);

            AddMenuBtn("1. ICU Rooms (Array)", () => ShowTab(roomsPanel));
            AddMenuBtn("2. Emergency (Queue)", () => ShowTab(emergencyPanel));
            AddMenuBtn("3. Pharmacy (BST)", () => ShowTab(pharmacyPanel));
            AddMenuBtn("4. Records (List)", () => ShowTab(recordsPanel));
            AddMenuBtn("5. Actions (Stack)", () => ShowTab(actionsPanel));

            contentPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };
            this.Controls.Add(contentPanel);
            this.Controls.Add(sidebar);
        }

        private void AddMenuBtn(string text, Action onClick)
        {
            Button btn = new Button
            {
                Text = text,
                Width = 195,
                Height = 45,
                Margin = new Padding(0, 5, 0, 5),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => onClick();
            sidebar.Controls.Add(btn);
        }

        private void ShowTab(Panel target)
        {
            roomsPanel.Visible = false;
            emergencyPanel.Visible = false;
            pharmacyPanel.Visible = false;
            recordsPanel.Visible = false;
            actionsPanel.Visible = false;
            target.Visible = true;
        }

       

        private Label MakeHeader(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                AutoSize = true,
                Left = 30,
                Top = 20
            };
        }

        private TextBox MakeInput(Panel parent, string label, int x, int y)
        {
            Label lbl = new Label { Text = label, Left = x, Top = y, AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            TextBox txt = new TextBox { Left = x, Top = y + 22, Width = 200, Font = new Font("Segoe UI", 10) };
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }
    }
}