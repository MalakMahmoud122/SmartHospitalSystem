using System;
using SmartHospitalSystem.Models;


namespace SmartHospitalSystem.DataStructures
{
    public class RoomMatrix
    {
        private Room[,] rooms;
        public int FloorsCount { get; private set; }
        public int RoomsPerFloor { get; private set; }
        public RoomMatrix(int floors, int roomsPerFloor)
        {
            FloorsCount = floors;
            RoomsPerFloor = roomsPerFloor;
            rooms = new Room[floors, roomsPerFloor];

            InitializeRooms();
        }

        private void InitializeRooms()
        {
            for (int f = 0; f < FloorsCount; f++)
            {
                for (int r = 0; r < RoomsPerFloor; r++)
                {
                    rooms[f, r] = new Room(f + 1, r + 1);
                }
            }
        }

        public bool BookRoom(int floor, int roomNumber, Patient patient)
        {
            int fIndex = floor - 1;
            int rIndex = roomNumber - 1;

            if (fIndex < 0 || fIndex >= FloorsCount || rIndex < 0 || rIndex >= RoomsPerFloor)
                return false;

            if (rooms[fIndex, rIndex].IsOccupied)
                return false;

            rooms[fIndex, rIndex].IsOccupied = true;
            rooms[fIndex, rIndex].AssignedPatient = patient;
            return true;
        }

        public bool ReleaseRoom(int floor, int roomNumber)
        {
            int fIndex = floor - 1;
            int rIndex = roomNumber - 1;

            if (fIndex < 0 || fIndex >= FloorsCount || rIndex < 0 || rIndex >= RoomsPerFloor)
                return false;

            rooms[fIndex, rIndex].IsOccupied = false;
            rooms[fIndex, rIndex].AssignedPatient = null;
            return true;
        }

        public Room GetRoom(int floor, int roomNumber)
        {
            return rooms[floor - 1, roomNumber - 1];
        }
    }
}
