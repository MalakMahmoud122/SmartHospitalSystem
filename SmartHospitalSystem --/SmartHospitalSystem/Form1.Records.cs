using System;
using System.Drawing;
using System.Windows.Forms;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem
{
    public partial class Form1
    {
        private Label _lblRecSummary;
        private ListBox _lstRecMeds, _lstRecLabs, _lstRecStack;

        private void BuildRecordsView()
        {
            _pnlRecords = new Panel { Dock = DockStyle.Fill };

            Label lblHeader = new Label
            {
                Text = "Patient Complete Medical File & History",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = true,
                Left = 10,
                Top = 5
            };

            Button btnPrev = new Button { Text = "<< Previous Patient", Left = 10, Top = 42, Width = 160, Height = 35, BackColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnPrev.Click += (s, e) =>
            {
                if (_currentNode?.Prev != null) { _currentNode = _currentNode.Prev; RefreshRecordsView(); }
            };

            Button btnNext = new Button { Text = "Next Patient >>", Left = 180, Top = 42, Width = 160, Height = 35, BackColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnNext.Click += (s, e) =>
            {
                if (_currentNode?.Next != null) { _currentNode = _currentNode.Next; RefreshRecordsView(); }
            };

            Panel pnlCard = new Panel { Left = 10, Top = 88, Width = 890, Height = 65, BackColor = Color.White, Padding = new Padding(15) };
            _lblRecSummary = new Label
            {
                Text = "No patients admitted yet.",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlCard.Controls.Add(_lblRecSummary);

            Label lblMedsTitle = new Label { Text = "Patient's Dispensed Medicines (From Pharmacy):", Left = 10, Top = 165, AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(22, 163, 74) };
            _lstRecMeds = new ListBox { Left = 10, Top = 188, Width = 435, Height = 135, Font = new Font("Segoe UI", 9.5f) };

            Label lblLabsTitle = new Label { Text = "Patient's Lab Tests & Radiology Scans:", Left = 465, Top = 165, AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(37, 99, 235) };
            _lstRecLabs = new ListBox { Left = 465, Top = 188, Width = 435, Height = 135, Font = new Font("Segoe UI", 9.5f) };

            Label lblStackTitle = new Label { Text = "Full Hospital Activity Timeline:", Left = 10, Top = 335, AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _lstRecStack = new ListBox { Left = 10, Top = 358, Width = 890, Height = 135, Font = new Font("Segoe UI", 9) };

            _pnlRecords.Controls.AddRange(new Control[]
            {
                lblHeader, btnPrev, btnNext, pnlCard,
                lblMedsTitle, _lstRecMeds,
                lblLabsTitle, _lstRecLabs,
                lblStackTitle, _lstRecStack
            });

            _mainArea.Controls.Add(_pnlRecords);
        }

        private void RefreshRecordsView()
        {
            _lstRecMeds.Items.Clear();
            _lstRecLabs.Items.Clear();
            _lstRecStack.Items.Clear();

            foreach (MedicalAction act in _allAuditLog.GetAllTopToBottom())
                _lstRecStack.Items.Add(act.ToString());

            if (_currentNode == null)
            {
                _lblRecSummary.Text = "No patients admitted yet. Go to Dashboard & Rooms to admit a patient.";
                _lstRecMeds.Items.Add("Select or admit a patient to view dispensed medicines.");
                _lstRecLabs.Items.Add("Select or admit a patient to view lab & radiology orders.");
                return;
            }

            Patient p = _currentNode.Data;
            string status = p.IsDischarged ? "DISCHARGED" : $"ACTIVE ({p.AssignedRoomCode})";
            _lblRecSummary.Text = $"[{p.PatientId}] {p.FullName}  |  Age: {p.Age}  |  Severity: {p.Severity}  |  Status: {status}  |  Admitted: {p.AdmissionTime:yyyy-MM-dd HH:mm}";

            DispensedMedicineNode med = p.MedicinesHead;
            if (med == null)
            {
                _lstRecMeds.Items.Add("No medicines dispensed for this patient yet.");
            }
            else
            {
                while (med != null)
                {
                    _lstRecMeds.Items.Add($"[{med.DispensedAt:HH:mm}] {med.MedicineName} — Qty: {med.Quantity}");
                    med = med.Next;
                }
            }

            LabOrderNode lab = p.LabOrdersHead;
            if (lab == null)
            {
                _lstRecLabs.Items.Add("No lab tests or radiology scans ordered yet.");
            }
            else
            {
                while (lab != null)
                {
                    _lstRecLabs.Items.Add($"[{lab.OrderedAt:HH:mm}] {lab.TestName} ({lab.OrderId})");
                    lab = lab.Next;
                }
            }
        }
    }
}