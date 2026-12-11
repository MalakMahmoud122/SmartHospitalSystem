using System;
using System.Collections.Concurrent;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem.DataStructures
{
    public class MedicineNode
    {
        public Medicine Data { get; set; }
        public MedicineNode Left { get; set; }
        public MedicineNode Right { get; set; }

        public MedicineNode(Medicine data)
        {
            Data = data;
            Left = null;
            Right = null;

        }
    }

    public class PharmacyBST
    {
        private MedicineNode root;
        public int Count { get; private set; }

        public PharmacyBST()
        {
            root = null;
            Count = 0;
        }

        public void Insert(Medicine medicine)
        {
            root = InsertRecursive(root, medicine);
            Count++;
        }

        private MedicineNode InsertRecursive(MedicineNode current, Medicine medicine)
        {
            if (current == null)
                return new MedicineNode(medicine);

            if (medicine.Code < current.Data.Code)
                current.Left = InsertRecursive(current.Left, medicine);
            else if (medicine.Code > current.Data.Code)
                current.Right = InsertRecursive(current.Right, medicine);

            return current;
        }

        public Medicine Search(int code)
        {
            return SearchRecursive(root, code);
        }

        private Medicine SearchRecursive(MedicineNode current, int code)
        {
            if (current == null)
                return null;

            if (code == current.Data.Code)
                return current.Data;

            if (code < current.Data.Code)
                return SearchRecursive(current.Left, code);
            else
                return SearchRecursive(current.Right, code);

        }

        public Medicine[] GetAllSorted()
        {
            Medicine[] result = new Medicine[Count];
            int index = 0;
            InOrderTraversal(root, result, ref index);
            return result;
        }

        private void InOrderTraversal(MedicineNode current, Medicine[] result, ref int index)
        {
            if (current == null)
                return;

            InOrderTraversal(current.Left, result, ref index);
            result[index++] = current.Data;
            InOrderTraversal(current.Right, result, ref index);
        }
    }
}