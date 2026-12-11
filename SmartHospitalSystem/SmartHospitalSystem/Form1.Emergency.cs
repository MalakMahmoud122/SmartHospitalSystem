using System;
using System.Drawing;
using System.Windows.Forms;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem
{
    public partial class Form1
    {
        private ListBox lstEmergency;
        private TextBox txtPatName, txtHeartRate, txtOxygen;

        private void BuildEmergencyTab()
        {
            emergencyPanel = new Panel { Dock = DockStyle.Fill };
            emergencyPanel.Controls.Add(MakeHeader("Emergency Triage (Priority Queue)"));

            txtPatName = MakeInput(emergencyPanel, "Patient Name:", 30, 75);
            txtHeartRate = MakeInput(emergencyPanel, "Heart Rate:", 30, 135);
            txtOxygen = MakeInput(emergencyPanel, "Oxygen Level:", 30, 195);

            Button btnAdd = new Button
            {
                Text = "Add Patient (Enqueue)",
                Left = 30,
                Top = 260,
                Width = 200,
                Height = 40,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnAdd.Click += (s, e) =>
            {
                if (int.TryParse(txtHeartRate.Text, out int hr) && int.TryParse(txtOxygen.Text, out int ox) && !string.IsNullOrWhiteSpace(txtPatName.Text))
                {
                    Patient p = new Patient(emergencyQueue.Count + 1, txtPatName.Text, 30, "ER", hr, ox);
                    emergencyQueue.Enqueue(p);
                    txtPatName.Clear(); txtHeartRate.Clear(); txtOxygen.Clear();
                    RefreshEmergency();
                }
                else MessageBox.Show("Enter valid Name, Heart Rate, and Oxygen.");
            };

            Button btnCall = new Button
            {
                Text = "Call Next (Dequeue)",
                Left = 30,
                Top = 310,
                Width = 200,
                Height = 40,
                BackColor = Color.Crimson,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnCall.Click += (s, e) =>
            {
                if (emergencyQueue.Count > 0)
                {
                    Patient next = emergencyQueue.Dequeue();
                    MessageBox.Show($"Calling: {next.Name} (Severity: {next.SeverityScore}/10)");
                    RefreshEmergency();
                }
                else MessageBox.Show("Queue is empty.");
            };

            lstEmergency = new ListBox { Left = 260, Top = 75, Width = 380, Height = 330, Font = new Font("Segoe UI", 10) };

            emergencyPanel.Controls.Add(btnAdd);
            emergencyPanel.Controls.Add(btnCall);
            emergencyPanel.Controls.Add(lstEmergency);
            contentPanel.Controls.Add(emergencyPanel);
        }

        private void RefreshEmergency()
        {
            lstEmergency.Items.Clear();
            foreach (Patient p in emergencyQueue.GetAllPatients())
            {
                lstEmergency.Items.Add(p.ToString());
            }
        }
    }
}
