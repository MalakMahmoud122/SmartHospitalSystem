using System;
namespace SmartHospitalSystem.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Condition { get; set; }
        public int HeartRate { get; set; }
        public int OxygenLevel { get; set; }
        public int SeverityScore { get; private set; }
        public Patient(int id, string name, int age, string condition, int heartRate, int oxygenLevel)
        {
            Id = id;
            Name = name;
            Age = age;
            Condition = condition;
            HeartRate = heartRate;
            OxygenLevel = oxygenLevel;

            CalculateSeverity();
        }

        public void CalculateSeverity()
        {
            int score = 1;
            if (OxygenLevel < 90)
                score += 5;
            else if (OxygenLevel < 95)
                score += 2;

            if (HeartRate > 120 || HeartRate < 50)
                score += 4;
            else if (HeartRate > 100)
                score += 2;

            SeverityScore = score > 10 ? 10 : score;
  
        }

        public override string ToString()
        {
            return $"[{Id}] {Name} - Severity: {SeverityScore}/ 10";
        }
    }
}
