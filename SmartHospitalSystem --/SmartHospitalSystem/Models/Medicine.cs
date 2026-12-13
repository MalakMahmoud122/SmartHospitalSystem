namespace SmartHospitalSystem.Models
{
    public class Medicine
    {
        public string MedicineId { get; set; }
        public string MedicineName { get; set; }
        public int StockQuantity { get; set; }
        public int LowStockThreshold { get; set; }

        public Medicine(string id, string name, int quantity, int threshold = 10)
        {
            MedicineId = id;
            MedicineName = name;
            StockQuantity = quantity;
            LowStockThreshold = threshold;
        }

        public bool IsLowStock => StockQuantity < LowStockThreshold;

        public override string ToString()
        {
            string alert = IsLowStock ? " [LOW STOCK]" : "";
            return $"{MedicineId} | {MedicineName} (Stock: {StockQuantity}){alert}";
        }
    }
}