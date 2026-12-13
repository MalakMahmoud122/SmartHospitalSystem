namespace SmartHospitalSystem.Models
{
    public enum RoomCategory
    {
        RegularWard = 0,
        EmergencyRoom = 1,
        OperatingTheater = 2
    }

    public class Room
    {
        public string RoomCode { get; set; }
        public RoomCategory Category { get; set; }
        public bool IsOccupied { get; set; }
        public string OccupantId { get; set; }
        public string OccupantName { get; set; }

        public Room(string code, RoomCategory category)
        {
            RoomCode = code;
            Category = category;
            IsOccupied = false;
        }

        public string CategoryName => Category == RoomCategory.RegularWard ? "Regular Ward"
                                    : Category == RoomCategory.EmergencyRoom ? "Emergency (ER)"
                                    : "Operating Theater";

        public void Assign(string patientId, string patientName)
        {
            IsOccupied = true;
            OccupantId = patientId;
            OccupantName = patientName;
        }

        public void Release()
        {
            IsOccupied = false;
            OccupantId = null;
            OccupantName = null;
        }
    }
}