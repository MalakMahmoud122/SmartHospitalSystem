using System;
namespace SmartHospitalSystem.Models
{
    public class Medicine
    {
        public int Code { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }

        public Medicine(int code, string name, int quantity)
        {
            Code = code;
            Name = name;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"[{Code}] {Name} (Qty: {Quantity})";
        }
    }
}