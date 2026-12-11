
using System;
using System.Drawing;
using System.Windows.Forms;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem
{
    public partial class Form1
    {
        private ListBox lstActions;
        private TextBox txtActPatId, txtActPatName, txtActType, txtActDetails;

        private void BuildActionsTab()
        {
            medicalActions.Push(new MedicalAction(1, 101, "Omar Hassan", "Prescription", "Panadol 500mg"));
            medicalActions.Push(new MedicalAction(2, 102, "Sara Mahmoud", "Lab Test", "X-Ray Arm"));

            actionsPanel = new Panel { Dock = DockStyle.Fill };
            actionsPanel.Controls.Add(MakeHeader("Clinical Actions & Undo System (Stack - LIFO)"));

            txtActPatId = MakeInput(actionsPanel, "Patient ID:", 30, 70);
            txtActPatName = MakeInput(actionsPanel, "Patient Name:", 30, 125);
            txtActType = MakeInput(actionsPanel, "Action Type (e.g. Drug):", 30, 180);
            txtActDetails = MakeInput(actionsPanel, "Details:", 30, 235);

            Button btnPush = new Button
            {
                Text = "Add Action (Push)",
                Left = 30,
                Top = 295,
                Width = 200,
                Height = 38,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnPush.Click += (s, e) =>
            {
                if (int.TryParse(txtActPatId.Text, out int patId) && !string.IsNullOrWhiteSpace(txtActPatName.Text))
                {
                    MedicalAction act = new MedicalAction(medicalActions.Count + 1, patId, txtActPatName.Text, txtActType.Text, txtActDetails.Text);
                    medicalActions.Push(act);
                    txtActPatId.Clear(); txtActPatName.Clear(); txtActType.Clear(); txtActDetails.Clear();
                    RefreshActions();
                }
                else MessageBox.Show("Enter valid Patient ID and Name.");
            };

            Button btnPop = new Button
            {
                Text = "Undo Last Action (Pop)",
                Left = 30,
                Top = 345,
                Width = 200,
                Height = 40,
                BackColor = Color.Crimson,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnPop.Click += (s, e) =>
            {
                MedicalAction undone = medicalActions.Pop();
                if (undone != null)
                {
                    MessageBox.Show($"Undone Action:\n{undone.ActionType} - {undone.Details}", "Undo Successful");
                    RefreshActions();
                }
                else MessageBox.Show("Action stack is empty.");
            };

            lstActions = new ListBox { Left = 260, Top = 70, Width = 380, Height = 340, Font = new Font("Segoe UI", 10) };

            actionsPanel.Controls.Add(btnPush);
            actionsPanel.Controls.Add(btnPop);
            actionsPanel.Controls.Add(lstActions);
            contentPanel.Controls.Add(actionsPanel);

            RefreshActions();
        }

        private void RefreshActions()
        {
            lstActions.Items.Clear();
            foreach (MedicalAction act in medicalActions.GetHistory())
            {
                lstActions.Items.Add(act.ToString());
            }
        }
    }
}