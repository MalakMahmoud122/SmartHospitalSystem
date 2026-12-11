using System;
using System.Drawing;
using System.Windows.Forms;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem
{
    public partial class Form1
    {
        private ListBox lstPharmacy;
        private TextBox txtMedCode, txtMedName, txtMedQty, txtSearchCode;

        private void BuildPharmacyTab()
        {
            pharmacyTree.Insert(new Medicine(50, "Panadol", 100));
            pharmacyTree.Insert(new Medicine(20, "Augmentin", 45));
            pharmacyTree.Insert(new Medicine(80, "Insulin", 30));

            pharmacyPanel = new Panel { Dock = DockStyle.Fill };
            pharmacyPanel.Controls.Add(MakeHeader("Pharmacy Inventory (Binary Search Tree)"));

            txtMedCode = MakeInput(pharmacyPanel, "Medicine Code:", 30, 75);
            txtMedName = MakeInput(pharmacyPanel, "Medicine Name:", 30, 135);
            txtMedQty = MakeInput(pharmacyPanel, "Quantity:", 30, 195);

            Button btnInsert = new Button
            {
                Text = "Insert Medicine",
                Left = 30,
                Top = 255,
                Width = 200,
                Height = 40,
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnInsert.Click += (s, e) =>
            {
                if (int.TryParse(txtMedCode.Text, out int code) && int.TryParse(txtMedQty.Text, out int qty) && !string.IsNullOrWhiteSpace(txtMedName.Text))
                {
                    pharmacyTree.Insert(new Medicine(code, txtMedName.Text, qty));
                    txtMedCode.Clear(); txtMedName.Clear(); txtMedQty.Clear();
                    RefreshPharmacy();
                }
                else MessageBox.Show("Enter valid Code, Name, and Quantity.");
            };

            txtSearchCode = MakeInput(pharmacyPanel, "Search by Code:", 30, 315);
            Button btnSearch = new Button
            {
                Text = "Search BST",
                Left = 30,
                Top = 375,
                Width = 200,
                Height = 40,
                BackColor = Color.DarkSlateBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnSearch.Click += (s, e) =>
            {
                if (int.TryParse(txtSearchCode.Text, out int code))
                {
                    Medicine found = pharmacyTree.Search(code);
                    if (found != null) MessageBox.Show($"Found: {found}");
                    else MessageBox.Show("Medicine not found.");
                }
            };

            lstPharmacy = new ListBox { Left = 260, Top = 75, Width = 380, Height = 340, Font = new Font("Segoe UI", 10) };

            pharmacyPanel.Controls.Add(btnInsert);
            pharmacyPanel.Controls.Add(btnSearch);
            pharmacyPanel.Controls.Add(lstPharmacy);
            contentPanel.Controls.Add(pharmacyPanel);

            RefreshPharmacy();
        }

        private void RefreshPharmacy()
        {
            lstPharmacy.Items.Clear();
            foreach (Medicine m in pharmacyTree.GetAllSorted())
            {
                lstPharmacy.Items.Add(m.ToString());
            }
        }
    }
}