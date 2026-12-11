using System;
namespace SmartHospitalSystem.Models
{
    public class Room
    {
        public int Floor { get; set; }
        public int RoomNumber { get; set; }
        public bool IsOccupied { get; set; }
        public Patient AssignedPatient { get; set; }

        public Room(int floor, int roomNumber)
        {
            Floor = floor;
            RoomNumber = roomNumber;
            IsOccupied = false;
            AssignedPatient = null;
        }

        public override string ToString()
        {
            string status = IsOccupied ? $"Occupied ({AssignedPatient.Name})" : "Available";
            return $"Floor {Floor} - Room {RoomNumber}: {status}";
        }
    }
}
