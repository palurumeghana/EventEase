using System;

namespace EventEase.Models
{
    public class AttendanceModel
    {
        public int EventId { get; set; }       // Link to Event
        public string UserName { get; set; } = string.Empty; // Who attended
        public DateTime CheckInTime { get; set; } = DateTime.Now;
    }
}
