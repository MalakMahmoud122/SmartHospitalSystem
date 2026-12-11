using System;
using SmartHospitalSystem.Models;

namespace SmartHospitalSystem.DataStructures
{
    public class Node
    {
        public Patient Data { get; set; }
        public Node Next { get; set; }

        public Node(Patient data)
        {
            Data = data;
            Next = null;
        }
    }
}
