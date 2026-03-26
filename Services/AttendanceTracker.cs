using EventEase.Models;

namespace EventEase.Services
{
    public class AttendanceRecord
    {
        public int EventId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public DateTime RegisteredAt { get; set; }
        public DateTime? AttendedAt { get; set; }
        public bool IsAttended => AttendedAt.HasValue;
    }

    public class AttendanceTracker
    {
        private List<AttendanceRecord> _attendanceRecords = new();

        public event Action? OnAttendanceUpdated;

        public void RegisterAttendance(int eventId, string userEmail)
        {
            var existingRecord = _attendanceRecords.FirstOrDefault(r => r.EventId == eventId && r.UserEmail == userEmail);
            
            if (existingRecord == null)
            {
                _attendanceRecords.Add(new AttendanceRecord
                {
                    EventId = eventId,
                    UserEmail = userEmail,
                    RegisteredAt = DateTime.Now
                });
            }

            NotifyAttendanceUpdated();
        }

        public void MarkAsAttended(int eventId, string userEmail)
        {
            var record = _attendanceRecords.FirstOrDefault(r => r.EventId == eventId && r.UserEmail == userEmail);
            
            if (record != null && !record.IsAttended)
            {
                record.AttendedAt = DateTime.Now;
                NotifyAttendanceUpdated();
            }
        }

        public IReadOnlyList<AttendanceRecord> GetEventAttendees(int eventId)
        {
            return _attendanceRecords.Where(r => r.EventId == eventId).ToList().AsReadOnly();
        }

        public IReadOnlyList<AttendanceRecord> GetUserAttendance(string userEmail)
        {
            return _attendanceRecords.Where(r => r.UserEmail == userEmail).ToList().AsReadOnly();
        }

        public int GetAttendanceCount(int eventId)
        {
            return _attendanceRecords.Count(r => r.EventId == eventId && r.IsAttended);
        }

        public int GetRegistrationCount(int eventId)
        {
            return _attendanceRecords.Count(r => r.EventId == eventId);
        }

        private void NotifyAttendanceUpdated()
        {
            OnAttendanceUpdated?.Invoke();
        }
    }
}
