using System;
using System.Drawing;
using System.Windows.Forms;
using SmartHospitalSystem.DataStructures;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem
{
    public partial class Form1
    {
        private ComboBox _cmbPharmPatient, _cmbPharmMed;
        private TextBox _txtPharmQty, _txtNewMedId, _txtNewMedName, _txtNewMedQty;
        private ListBox _lstPharmStock;

        private ComboBox _cmbLabPatient, _cmbLabTest;
        private ListBox _lstLabLog;

        private void BuildPharmacyView()
        {
            _pnlPharmacy = new Panel { Dock = DockStyle.Fill };

            Label lblHeader = new Label
            {
                Text = "Pharmacy Inventory & Prescription Dispensing",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = true,
                Left = 10,
                Top = 5
            };
            _pnlPharmacy.Controls.Add(lblHeader);

            Panel pnlDispense = new Panel { Left = 10, Top = 45, Width = 330, Height = 265, BackColor = Color.White, Padding = new Padding(15) };
            Label lblDispTitle = new Label { Text = "Dispense Medicine to Patient", Left = 15, Top = 10, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(22, 163, 74) };

            Label lblPat = new Label { Text = "Select Active Patient:", Left = 15, Top = 38, AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            _cmbPharmPatient = new ComboBox { Left = 15, Top = 58, Width = 295, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };

            Label lblMed = new Label { Text = "Select Medicine:", Left = 15, Top = 90, AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            _cmbPharmMed = new ComboBox { Left = 15, Top = 110, Width = 295, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };

            Label lblQty = new Label { Text = "Quantity:", Left = 15, Top = 145, AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            _txtPharmQty = new TextBox { Left = 85, Top = 142, Width = 70, Text = "1", Font = new Font("Segoe UI", 9.5f) };

            Button btnDispense = new Button
            {
                Text = "Dispense Medicine",
                Left = 15,
                Top = 178,
                Width = 295,
                Height = 36,
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnDispense.FlatAppearance.BorderSize = 0;
            btnDispense.Click += DispenseMedicine_Click;

            Button btnUndoPharm = new Button
            {
                Text = "Undo Last Dispense",
                Left = 15,
                Top = 220,
                Width = 295,
                Height = 34,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnUndoPharm.FlatAppearance.BorderSize = 0;
            btnUndoPharm.Click += UndoPharmacy_Click;

            pnlDispense.Controls.AddRange(new Control[] { lblDispTitle, lblPat, _cmbPharmPatient, lblMed, _cmbPharmMed, lblQty, _txtPharmQty, btnDispense, btnUndoPharm });

            Panel pnlAddStock = new Panel { Left = 10, Top = 320, Width = 330, Height = 175, BackColor = Color.White, Padding = new Padding(15) };
            Label lblStockTitle = new Label { Text = "Add / Restock Medicine", Left = 15, Top = 10, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(37, 99, 235) };

            _txtNewMedId = new TextBox { Left = 15, Top = 40, Width = 90, Text = "MED-05" };
            _txtNewMedName = new TextBox { Left = 115, Top = 40, Width = 195, Text = "Cataflam 50mg" };
            _txtNewMedQty = new TextBox { Left = 15, Top = 75, Width = 90, Text = "25" };

            Button btnInsertMed = new Button
            {
                Text = "Save to Stock",
                Left = 15,
                Top = 115,
                Width = 295,
                Height = 36,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnInsertMed.FlatAppearance.BorderSize = 0;
            btnInsertMed.Click += InsertMedicine_Click;

            pnlAddStock.Controls.AddRange(new Control[] { lblStockTitle, _txtNewMedId, _txtNewMedName, _txtNewMedQty, btnInsertMed });

            _lstPharmStock = new ListBox { Left = 360, Top = 45, Width = 540, Height = 450, Font = new Font("Segoe UI", 10.5f) };

            _pnlPharmacy.Controls.AddRange(new Control[] { pnlDispense, pnlAddStock, _lstPharmStock });
            _mainArea.Controls.Add(_pnlPharmacy);
        }
        private void BuildLabView()
        {
            _pnlLab = new Panel { Dock = DockStyle.Fill };

            Label lblHeader = new Label
            {
                Text = "Lab Tests & Radiology Diagnostics",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = true,
                Left = 10,
                Top = 5
            };
            _pnlLab.Controls.Add(lblHeader);

            Panel pnlOrder = new Panel { Left = 10, Top = 45, Width = 340, Height = 290, BackColor = Color.White, Padding = new Padding(15) };
            Label lblPat = new Label { Text = "Select Active Patient:", Left = 15, Top = 15, AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _cmbLabPatient = new ComboBox { Left = 15, Top = 40, Width = 305, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };

            Label lblTest = new Label { Text = "Select Lab Test / Radiology Scan:", Left = 15, Top = 85, AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _cmbLabTest = new ComboBox { Left = 15, Top = 110, Width = 305, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            _cmbLabTest.Items.AddRange(new object[]
            {
                "Complete Blood Count (CBC)",
                "Chest X-Ray",
                "Brain MRI Scan",
                "Abdominal Ultrasound",
                "CT Scan - Thorax",
                "Blood Glucose & Electrolytes"
            });
            _cmbLabTest.SelectedIndex = 0;

            Button btnOrder = new Button
            {
                Text = "Order Diagnostic Test",
                Left = 15,
                Top = 165,
                Width = 305,
                Height = 40,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnOrder.FlatAppearance.BorderSize = 0;
            btnOrder.Click += OrderLabTest_Click;

            Button btnUndoLab = new Button
            {
                Text = "Undo Last Diagnostic Order",
                Left = 15,
                Top = 215,
                Width = 305,
                Height = 36,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnUndoLab.FlatAppearance.BorderSize = 0;
            btnUndoLab.Click += UndoLabOrder_Click;

            pnlOrder.Controls.AddRange(new Control[] { lblPat, _cmbLabPatient, lblTest, _cmbLabTest, btnOrder, btnUndoLab });

            _lstLabLog = new ListBox { Left = 370, Top = 45, Width = 530, Height = 450, Font = new Font("Segoe UI", 10) };

            _pnlLab.Controls.AddRange(new Control[] { pnlOrder, _lstLabLog });
            _mainArea.Controls.Add(_pnlLab);
        }

        private void RefreshDropdownPatients()
        {
            _cmbPharmPatient.Items.Clear();
            _cmbLabPatient.Items.Clear();

            PatientNode curr = _patients.Head;
            while (curr != null)
            {
                if (!curr.Data.IsDischarged)
                {
                    _cmbPharmPatient.Items.Add(curr.Data);
                    _cmbLabPatient.Items.Add(curr.Data);
                }
                curr = curr.Next;
            }

            if (_cmbPharmPatient.Items.Count > 0) _cmbPharmPatient.SelectedIndex = 0;
            if (_cmbLabPatient.Items.Count > 0) _cmbLabPatient.SelectedIndex = 0;
        }

        private void RefreshPharmacyView()
        {
            _cmbPharmMed.Items.Clear();
            _lstPharmStock.Items.Clear();

            foreach (Medicine m in _pharmacy.GetSortedArray())
            {
                _cmbPharmMed.Items.Add(m);
                _lstPharmStock.Items.Add(m.ToString());
            }

            if (_cmbPharmMed.Items.Count > 0) _cmbPharmMed.SelectedIndex = 0;
        }
        private void DispenseMedicine_Click(object sender, EventArgs e)
        {
            Patient pat = _cmbPharmPatient.SelectedItem as Patient;
            Medicine med = _cmbPharmMed.SelectedItem as Medicine;

            if (pat == null || med == null || !int.TryParse(_txtPharmQty.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Select an active patient, medicine, and valid quantity.");
                return;
            }

            if (med.StockQuantity < qty)
            {
                MessageBox.Show($"Insufficient stock! Only {med.StockQuantity} available.");
                return;
            }

            med.StockQuantity -= qty;
            pat.AddMedicine(med.MedicineId, med.MedicineName, qty, DateTime.Now);

            var act = new MedicalAction($"ACT-{_actionCounter++}", ActionType.MedicineDispensed, pat.PatientId, pat.FullName, med.MedicineId, med.MedicineName, qty, $"Dispensed {qty}x {med.MedicineName}");
            _pharmacyUndoStack.Push(act);
            _allAuditLog.Push(act);

            if (med.IsLowStock)
                MessageBox.Show($"LOW STOCK ALERT: {med.MedicineName} has only {med.StockQuantity} left!", "Low Stock Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            RefreshEverything();
        }

        private void UndoPharmacy_Click(object sender, EventArgs e)
        {
            MedicalAction last = _pharmacyUndoStack.Pop();
            if (last == null)
            {
                MessageBox.Show("No pharmacy dispense actions to undo.");
                return;
            }

            Medicine med = _pharmacy.FindByName(last.TargetName);
            if (med != null) med.StockQuantity += last.Quantity;

            Patient pat = _patients.FindById(last.PatientId);
            pat?.RemoveMedicine(last.TargetCode, last.Quantity);

            _allAuditLog.Push(new MedicalAction($"ACT-{_actionCounter++}", ActionType.MedicineDispensed, last.PatientId, last.PatientName, last.TargetCode, last.TargetName, last.Quantity, $"[CANCELLED] Returned {last.Quantity}x {last.TargetName}"));
            MessageBox.Show($"Cancelled dispense: Returned {last.Quantity}x {last.TargetName} to stock.", "Undo Successful");
            RefreshEverything();
        }

        private void InsertMedicine_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtNewMedName.Text) || !int.TryParse(_txtNewMedQty.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Enter valid Medicine Name and Quantity.");
                return;
            }

            _pharmacy.Insert(new Medicine(_txtNewMedId.Text.Trim(), _txtNewMedName.Text.Trim(), qty));
            RefreshEverything();
        }

        private void OrderLabTest_Click(object sender, EventArgs e)
        {
            Patient pat = _cmbLabPatient.SelectedItem as Patient;
            if (pat == null || _cmbLabTest.SelectedItem == null)
            {
                MessageBox.Show("Select an active patient first.");
                return;
            }

            string test = _cmbLabTest.SelectedItem.ToString();
            string orderId = $"LAB-{_labCounter++}";
            DateTime now = DateTime.Now;

            pat.AddLabOrder(orderId, test, now);

            var act = new MedicalAction($"ACT-{_actionCounter++}", ActionType.LabOrdered, pat.PatientId, pat.FullName, orderId, test, 1, $"Ordered {test}");
            _labUndoStack.Push(act);
            _allAuditLog.Push(act);

            _lstLabLog.Items.Insert(0, $"[{now:HH:mm:ss}] {pat.FullName} ({pat.AssignedRoomCode}) — {test}");
            RefreshEverything();
        }

        private void UndoLabOrder_Click(object sender, EventArgs e)
        {
            MedicalAction last = _labUndoStack.Pop();
            if (last == null)
            {
                MessageBox.Show("No lab/radiology orders to undo.");
                return;
            }

            Patient pat = _patients.FindById(last.PatientId);
            pat?.RemoveLabOrder(last.TargetCode);

            if (_lstLabLog.Items.Count > 0)
                _lstLabLog.Items.RemoveAt(0);

            _allAuditLog.Push(new MedicalAction($"ACT-{_actionCounter++}", ActionType.LabOrdered, last.PatientId, last.PatientName, last.TargetCode, last.TargetName, 1, $"[CANCELLED] {last.TargetName}"));
            MessageBox.Show($"Cancelled diagnostic order: {last.TargetName} for {last.PatientName}.", "Undo Successful");
            RefreshEverything();
        }
    }
}
