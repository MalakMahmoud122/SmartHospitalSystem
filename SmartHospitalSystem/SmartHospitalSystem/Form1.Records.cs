using System;
using System.Drawing;
using System.Windows.Forms;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem
{
    public partial class Form1
    {
        private ListBox lstRecords;
        private Label lblCurrentPatient;
        private TextBox txtRecId, txtRecName, txtRecAge, txtRecCond;

        private void BuildRecordsTab()
        {
            patientRecords.AddLast(new Patient(101, "Omar Hassan", 42, "Hypertension", 85, 97));
            patientRecords.AddLast(new Patient(102, "Sara Mahmoud", 28, "Fracture", 90, 99));

            recordsPanel = new Panel { Dock = DockStyle.Fill };
            recordsPanel.Controls.Add(MakeHeader("Patient Records (Doubly Linked List)"));

            txtRecId = MakeInput(recordsPanel, "Patient ID:", 30, 70);
            txtRecName = MakeInput(recordsPanel, "Full Name:", 30, 125);
            txtRecAge = MakeInput(recordsPanel, "Age:", 30, 180);
            txtRecCond = MakeInput(recordsPanel, "Condition:", 30, 235);

            Button btnAdd = new Button
            {
                Text = "Add Record",
                Left = 30,
                Top = 295,
                Width = 95,
                Height = 38,
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnAdd.Click += (s, e) =>
            {
                if (int.TryParse(txtRecId.Text, out int id) && int.TryParse(txtRecAge.Text, out int age) && !string.IsNullOrWhiteSpace(txtRecName.Text))
                {
                    patientRecords.AddLast(new Patient(id, txtRecName.Text, age, txtRecCond.Text, 80, 98));
                    txtRecId.Clear(); txtRecName.Clear(); txtRecAge.Clear(); txtRecCond.Clear();
                    RefreshRecords();
                }
                else MessageBox.Show("Enter valid ID, Name, and Age.");
            };

            Button btnDel = new Button
            {
                Text = "Delete ID",
                Left = 135,
                Top = 295,
                Width = 95,
                Height = 38,
                BackColor = Color.Crimson,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnDel.Click += (s, e) =>
            {
                if (int.TryParse(txtRecId.Text, out int id))
                {
                    if (patientRecords.DeleteById(id)) { txtRecId.Clear(); RefreshRecords(); }
                    else MessageBox.Show("Patient ID not found.");
                }
            };

            lblCurrentPatient = new Label
            {
                Left = 260,
                Top = 70,
                Width = 380,
                Height = 35,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            Button btnPrev = new Button { Text = "<< Previous", Left = 260, Top = 110, Width = 185, Height = 35 };
            btnPrev.Click += (s, e) => { patientRecords.MovePrevious(); UpdateCurrentLabel(); };

            Button btnNext = new Button { Text = "Next >>", Left = 455, Top = 110, Width = 185, Height = 35 };
            btnNext.Click += (s, e) => { patientRecords.MoveNext(); UpdateCurrentLabel(); };

            lstRecords = new ListBox { Left = 260, Top = 160, Width = 380, Height = 260, Font = new Font("Segoe UI", 10) };

            recordsPanel.Controls.Add(btnAdd);
            recordsPanel.Controls.Add(btnDel);
            recordsPanel.Controls.Add(lblCurrentPatient);
            recordsPanel.Controls.Add(btnPrev);
            recordsPanel.Controls.Add(btnNext);
            recordsPanel.Controls.Add(lstRecords);
            contentPanel.Controls.Add(recordsPanel);

            RefreshRecords();
        }

        private void RefreshRecords()
        {
            lstRecords.Items.Clear();
            foreach (Patient p in patientRecords.GetAll())
            {
                lstRecords.Items.Add($"ID: {p.Id} | {p.Name} ({p.Age}y) - {p.Condition}");
            }
            UpdateCurrentLabel();
        }

        private void UpdateCurrentLabel()
        {
            Patient cur = patientRecords.GetCurrent();
            lblCurrentPatient.Text = cur != null ? $"Selected: [{cur.Id}] {cur.Name} - {cur.Condition}" : "Selected: None";
        }
    }
}