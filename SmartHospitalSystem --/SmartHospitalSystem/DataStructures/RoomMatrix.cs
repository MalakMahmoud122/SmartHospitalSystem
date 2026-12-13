using SmartHospitalSystem.Models;

namespace SmartHospitalSystem.DataStructures
{
    public class RoomMatrix
    {
        public const int Rows = 3;
        public const int Cols = 4;
        private readonly Room[,] _grid;

        public RoomMatrix()
        {
            _grid = new Room[Rows, Cols];
            for (int c = 0; c < Cols; c++)
            {
                _grid[0, c] = new Room($"R10{c + 1}", RoomCategory.RegularWard);
                _grid[1, c] = new Room($"ER20{c + 1}", RoomCategory.EmergencyRoom);
                _grid[2, c] = new Room($"OR30{c + 1}", RoomCategory.OperatingTheater);
            }
        }

        public Room GetRoom(int row, int col)
        {
            if (row < 0 || row >= Rows || col < 0 || col >= Cols) return null;
            return _grid[row, col];
        }

        public int CountAvailable()
        {
            int count = 0;
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    if (!_grid[r, c].IsOccupied) count++;
            return count;
        }

        public int CountOccupied() => (Rows * Cols) - CountAvailable();
    }
}