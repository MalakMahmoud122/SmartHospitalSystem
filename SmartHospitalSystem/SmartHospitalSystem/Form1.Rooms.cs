using System;
using System.Drawing;
using System.Windows.Forms;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem
{
    public partial class Form1
    {
        private Button[,] roomButtons = new Button[3, 4];

        private void BuildRoomsTab()
        {
            roomsPanel = new Panel { Dock = DockStyle.Fill };
            roomsPanel.Controls.Add(MakeHeader("ICU Rooms Matrix (2D Array)"));

            int w = 140, h = 90, gap = 15;

            for (int f = 0; f < 3; f++)
            {
                for (int r = 0; r < 4; r++)
                {
                    Button btn = new Button
                    {
                        Width = w,
                        Height = h,
                        Left = 30 + r * (w + gap),
                        Top = 75 + f * (h + gap),
                        Font = new Font("Segoe UI", 9, FontStyle.Bold)
                    };

                    int curF = f + 1, curR = r + 1;
                    btn.Click += (s, e) =>
                    {
                        Room room = hospitalRooms.GetRoom(curF, curR);
                        if (!room.IsOccupied)
                            hospitalRooms.BookRoom(curF, curR, new Patient(101, "Patient " + curF + curR, 35, "ICU", 110, 92));
                        else
                            hospitalRooms.ReleaseRoom(curF, curR);
                        RefreshRooms();
                    };

                    roomButtons[f, r] = btn;
                    roomsPanel.Controls.Add(btn);
                }
            }

            contentPanel.Controls.Add(roomsPanel);
            RefreshRooms();
        }

        private void RefreshRooms()
        {
            for (int f = 0; f < 3; f++)
            {
                for (int r = 0; r < 4; r++)
                {
                    Room room = hospitalRooms.GetRoom(f + 1, r + 1);
                    Button btn = roomButtons[f, r];

                    if (room.IsOccupied)
                    {
                        btn.BackColor = Color.Salmon;
                        btn.Text = $"Floor {room.Floor} - R{room.RoomNumber}\nOCCUPIED\n{room.AssignedPatient.Name}";
                    }
                    else
                    {
                        btn.BackColor = Color.LightGreen;
                        btn.Text = $"Floor {room.Floor} - R{room.RoomNumber}\nAVAILABLE";
                    }
                }
            }
        }
    }
}