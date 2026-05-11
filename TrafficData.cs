using System;

namespace TrafficAI.API.Models
{
    public class TrafficData
    {
        public int Id { get; set; }

        public int LaneNumber { get; set; }

        public int VehicleCount { get; set; }

        public int SignalTime { get; set; }

        public DateTime RecordedTime { get; set; }
    }
}