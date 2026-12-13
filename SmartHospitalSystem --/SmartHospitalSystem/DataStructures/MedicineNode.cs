using System;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem.DataStructures
{
    public class MedicineNode
    {
        public Medicine Data { get; set; }
        public MedicineNode Left { get; set; }
        public MedicineNode Right { get; set; }

        public MedicineNode(Medicine data) => Data = data;
    }

    public class PharmacyBST
    {
        public MedicineNode Root { get; private set; }
        public int Count { get; private set; }

        public void Insert(Medicine med) => Root = InsertRec(Root, med);

        private MedicineNode InsertRec(MedicineNode node, Medicine med)
        {
            if (node == null)
            {
                Count++;
                return new MedicineNode(med);
            }

            int cmp = string.Compare(med.MedicineName, node.Data.MedicineName, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0) node.Left = InsertRec(node.Left, med);
            else if (cmp > 0) node.Right = InsertRec(node.Right, med);
            else node.Data.StockQuantity += med.StockQuantity;

            return node;
        }

        public Medicine FindByName(string name)
        {
            MedicineNode curr = Root;
            while (curr != null)
            {
                int cmp = string.Compare(name, curr.Data.MedicineName, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0) return curr.Data;
                curr = cmp < 0 ? curr.Left : curr.Right;
            }
            return null;
        }

        public Medicine[] GetSortedArray()
        {
            var arr = new Medicine[Count];
            int idx = 0;
            InOrder(Root, arr, ref idx);
            return arr;
        }

        private void InOrder(MedicineNode node, Medicine[] arr, ref int idx)
        {
            if (node == null) return;
            InOrder(node.Left, arr, ref idx);
            arr[idx++] = node.Data;
            InOrder(node.Right, arr, ref idx);
        }
    }
}