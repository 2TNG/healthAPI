using System.ComponentModel.DataAnnotations;

namespace HealthDataAPI2.Models
{
    public class HealthData
    {
        [Key]
        public float Temperature { get; set; }
        public int HeartRate { get; set; }
        public int SpO2 { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class HealthDataDto
    {
        public float temp { get; set; }
        public int hr { get; set; }
        public int spo2 { get; set; }
        public string time { get; set; } = string.Empty;
    }
}