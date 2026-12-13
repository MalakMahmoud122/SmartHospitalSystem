using SmartHospitalSystem.DataStructures;
using SmartHospitalSystem.Models;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SmartHospitalSystem
{
    public partial class Form1
    {
        private Button[,] _roomBtns = new Button[RoomMatrix.Rows, RoomMatrix.Cols];
        private Panel _pnlBookingBox;
        private TextBox _txtBookId, _txtBookName, _txtBookAge;
        private ComboBox _cmbBookSeverity, _cmbAvailableRooms;

        private void BuildDashboardView()
        {
            _pnlDashboard = new Panel { Dock = DockStyle.Fill };

            Label lblHeader = new Label
            {
                Text = "Hospital Wards & Room Occupancy",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = true,
                Left = 10,
                Top = 5
            };
            _pnlDashboard.Controls.Add(lblHeader);

            string[] rowLabels = { "Regular Wards:", "Emergency Rooms (ER):", "Operating Theaters (OR):" };
            int btnW = 142, btnH = 95, gap = 12;

            for (int r = 0; r < RoomMatrix.Rows; r++)
            {
                Label lblRow = new Label
                {
                    Text = rowLabels[r],
                    Left = 10,
                    Top = 42 + r * (btnH + 35),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(71, 85, 105)
                };
                _pnlDashboard.Controls.Add(lblRow);

                for (int c = 0; c < RoomMatrix.Cols; c++)
                {
                    Room room = _rooms.GetRoom(r, c);
                    Button btn = new Button
                    {
                        Width = btnW,
                        Height = btnH,
                        Left = 10 + c * (btnW + gap),
                        Top = 65 + r * (btnH + 35),
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                        Tag = room
                    };
                    btn.FlatAppearance.BorderSize = 1;
                    btn.Click += OnRoomCardClick;

                    _roomBtns[r, c] = btn;
                    _pnlDashboard.Controls.Add(btn);
                }
            }

            BuildAlwaysVisibleBookingPanel();
            _mainArea.Controls.Add(_pnlDashboard);
        }

        private void BuildAlwaysVisibleBookingPanel()
        {
            _pnlBookingBox = new Panel
            {
                Left = 635,
                Top = 38,
                Width = 290,
                Height = 450,
                BackColor = Color.White,
                Visible = true,
                Padding = new Padding(15)
            };

            Label lblTitle = new Label
            {
                Text = "Admit Patient & Book Room",
                Left = 15,
                Top = 12,
                Width = 260,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235)
            };

            _txtBookId = AddField(_pnlBookingBox, "Patient ID:", 15, 45);
            _txtBookId.Text = "PID-101";

            _txtBookName = AddField(_pnlBookingBox, "Patient Full Name:", 15, 100);
            _txtBookAge = AddField(_pnlBookingBox, "Age:", 15, 155);

            Label lblRoomSelect = new Label
            {
                Text = "Select Available Room:",
                Left = 15,
                Top = 210,
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            _cmbAvailableRooms = new ComboBox
            {
                Left = 15,
                Top = 232,
                Width = 255,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };

            Label lblSev = new Label
            {
                Text = "Emergency Severity Level:",
                Left = 15,
                Top = 270,
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            _cmbBookSeverity = new ComboBox
            {
                Left = 15,
                Top = 292,
                Width = 255,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            _cmbBookSeverity.Items.Add(SeverityLevel.Critical);
            _cmbBookSeverity.Items.Add(SeverityLevel.Urgent);
            _cmbBookSeverity.Items.Add(SeverityLevel.Normal);
            _cmbBookSeverity.SelectedIndex = 2;

            Button btnConfirm = new Button
            {
                Text = "Confirm Admission",
                Left = 15,
                Top = 345,
                Width = 255,
                Height = 42,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += ConfirmAdmission_Click;

            Label lblHint = new Label
            {
                Text = "Tip: Click any CLOSED red room to discharge patient.",
                Left = 15,
                Top = 400,
                Width = 260,
                Height = 35,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray
            };

            _pnlBookingBox.Controls.AddRange(new Control[] { lblTitle, lblRoomSelect, _cmbAvailableRooms, lblSev, _cmbBookSeverity, btnConfirm, lblHint });
            _pnlDashboard.Controls.Add(_pnlBookingBox);
        }

        private void RefreshAvailableRoomsDropdown()
        {
            _cmbAvailableRooms.Items.Clear();
            for (int r = 0; r < RoomMatrix.Rows; r++)
            {
                for (int c = 0; c < RoomMatrix.Cols; c++)
                {
                    Room room = _rooms.GetRoom(r, c);
                    if (!room.IsOccupied)
                    {
                        _cmbAvailableRooms.Items.Add($"{room.RoomCode} — {room.CategoryName}");
                    }
                }
            }
            if (_cmbAvailableRooms.Items.Count > 0)
                _cmbAvailableRooms.SelectedIndex = 0;
        }

        private void OnRoomCardClick(object sender, EventArgs e)
        {
            Room room = (sender as Button)?.Tag as Room;
            if (room == null) return;

            if (!room.IsOccupied)
            {
                string targetText = $"{room.RoomCode} — {room.CategoryName}";
                int idx = _cmbAvailableRooms.Items.IndexOf(targetText);
                if (idx >= 0) _cmbAvailableRooms.SelectedIndex = idx;
                _txtBookName.Focus();
            }
            else
            {
                DialogResult res = MessageBox.Show(
                    $"Room {room.RoomCode} is CLOSED (Occupied by {room.OccupantName}).\n\nDischarge this patient and release the room?",
                    "Discharge Patient",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (res == DialogResult.Yes)
                {
                    Patient pat = _patients.FindById(room.OccupantId);
                    if (pat != null)
                    {
                        pat.IsDischarged = true;
                        _allAuditLog.Push(new MedicalAction($"ACT-{_actionCounter++}", ActionType.Discharged, pat.PatientId, pat.FullName, room.RoomCode, room.CategoryName, 1, $"Discharged from {room.RoomCode}"));
                    }
                    room.Release();
                    RefreshEverything();
                }
            }
        }

        private void ConfirmAdmission_Click(object sender, EventArgs e)
        {
            if (_cmbAvailableRooms.SelectedItem == null)
            {
                MessageBox.Show("No available rooms left.", "Full");
                return;
            }

            if (string.IsNullOrWhiteSpace(_txtBookName.Text) || !int.TryParse(_txtBookAge.Text, out int age) || age <= 0)
            {
                MessageBox.Show("Please enter a valid patient name and age.", "Validation");
                return;
            }

            string selectedStr = _cmbAvailableRooms.SelectedItem.ToString();
            string roomCode = selectedStr.Split(' ')[0];
            Room targetRoom = FindRoomByCode(roomCode);
            if (targetRoom == null || targetRoom.IsOccupied) return;

            string id = _txtBookId.Text.Trim();
            string name = _txtBookName.Text.Trim();
            SeverityLevel sev = (SeverityLevel)_cmbBookSeverity.SelectedItem;
            DateTime now = DateTime.Now;

            Patient newPat = new Patient(id, name, age, sev, targetRoom.RoomCode, targetRoom.Category, now);
            targetRoom.Assign(id, name);
            _patients.AddLast(newPat);
            if (_currentNode == null) _currentNode = _patients.Head;

            _allAuditLog.Push(new MedicalAction($"ACT-{_actionCounter++}", ActionType.Admitted, id, name, targetRoom.RoomCode, targetRoom.CategoryName, 1, $"Admitted to {targetRoom.RoomCode} ({sev})"));

            _txtBookId.Text = $"PID-{101 + _patients.Count}";
            _txtBookName.Clear();
            _txtBookAge.Clear();
            RefreshEverything();
        }

        private Room FindRoomByCode(string code)
        {
            for (int r = 0; r < RoomMatrix.Rows; r++)
                for (int c = 0; c < RoomMatrix.Cols; c++)
                    if (_rooms.GetRoom(r, c).RoomCode == code) return _rooms.GetRoom(r, c);
            return null;
        }

       

        private void RefreshRoomCards()
        {

            for (int r = 0; r < RoomMatrix.Rows; r++)
            {
                for (int c = 0; c < RoomMatrix.Cols; c++)
                {
                    Room room = _rooms.GetRoom(r, c);
                    Button btn = _roomBtns[r, c];
                    if (room.IsOccupied)
                    {
                        btn.BackColor = Color.FromArgb(254, 202, 202);
                        btn.ForeColor = Color.DarkRed;
                        btn.FlatAppearance.BorderColor = Color.IndianRed;
                        btn.Text = $"{room.RoomCode}\nCLOSED\n{room.OccupantName}";
                    }
                    else
                    {
                        btn.BackColor = Color.FromArgb(187, 247, 208);
                        btn.ForeColor = Color.DarkGreen;
                        btn.FlatAppearance.BorderColor = Color.SeaGreen;
                        btn.Text = $"{room.RoomCode}\nAVAILABLE\nClick to Select";
                    }
                }
            }
        }
        private TextBox AddField(Panel parent, string label, int x, int y)
        {
            Label lbl = new Label { Text = label, Left = x, Top = y, AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            TextBox txt = new TextBox { Left = x, Top = y + 20, Width = 255, Font = new Font("Segoe UI", 9.5f) };
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }
    }
}