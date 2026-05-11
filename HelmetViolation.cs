using System;

namespace TrafficAI.API.Models
{
    public class HelmetViolation
    {

        public int Id { get; set; }

        public string VehicleNumber { get; set; }

        public string ViolationType { get; set; }

        public string Location { get; set; }

        public DateTime CapturedTime { get; set; }

    }
}