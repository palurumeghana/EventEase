using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Blazored.LocalStorage;
using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        private readonly ILocalStorageService _localStorage;
        private const string EventsKey = "Events";
        private const string RegistrationsKey = "Registrations";
        private const string AttendanceKey = "Attendance";  // NEW

        public EventService(ILocalStorageService localStorage)
        {
            _localStorage = localStorage;
        }

        // -------------------- EVENTS --------------------
        public async Task<List<EventModel>> GetEventsAsync()
        {
            var events = await _localStorage.GetItemAsync<List<EventModel>>(EventsKey);
            if (events == null)
            {
                events = new List<EventModel>
                {
                    new EventModel { Id = 1, Name = "Tech Summit 2025", Date = new DateTime(2025, 11, 15), Location = "Austin, TX" },
                    new EventModel { Id = 2, Name = "Holiday Gala", Date = new DateTime(2025, 12, 20), Location = "Dallas, TX" }
                };
                await _localStorage.SetItemAsync(EventsKey, events);
            }
            return events;
        }

        public async Task<EventModel?> GetEventAsync(int id)
        {
            var events = await GetEventsAsync();
            return events.FirstOrDefault(e => e.Id == id);
        }

        public async Task UpdateEventAsync(EventModel updatedEvent)
        {
            var events = await GetEventsAsync();
            var index = events.FindIndex(e => e.Id == updatedEvent.Id);
            if (index != -1)
            {
                events[index] = updatedEvent;
                await _localStorage.SetItemAsync(EventsKey, events);
            }
        }

        // -------------------- REGISTRATIONS --------------------
        public async Task RegisterAsync(RegistrationModel registration)
        {
            var registrations = await _localStorage.GetItemAsync<List<RegistrationModel>>(RegistrationsKey)
                                ?? new List<RegistrationModel>();
            registrations.Add(registration);
            await _localStorage.SetItemAsync(RegistrationsKey, registrations);
        }

        public async Task<List<RegistrationModel>> GetAllRegistrationsAsync()
        {
            return await _localStorage.GetItemAsync<List<RegistrationModel>>(RegistrationsKey)
                   ?? new List<RegistrationModel>();
        }

        public async Task<List<RegistrationModel>> GetRegistrationsForEventAsync(int eventId)
        {
            var regs = await GetAllRegistrationsAsync();
            return regs.Where(r => r.EventId == eventId).ToList();
        }

        // -------------------- ATTENDANCE --------------------
        public async Task MarkAttendanceAsync(int eventId, string userName)
        {
            var attendance = await _localStorage.GetItemAsync<List<AttendanceModel>>(AttendanceKey)
                             ?? new List<AttendanceModel>();

            // prevent duplicate check-in
            if (!attendance.Any(a => a.EventId == eventId && a.UserName == userName))
            {
                attendance.Add(new AttendanceModel
                {
                    EventId = eventId,
                    UserName = userName,
                    CheckInTime = DateTime.Now
                });
                await _localStorage.SetItemAsync(AttendanceKey, attendance);
            }
        }

        // ✅ Get all attendance records
        public async Task<List<AttendanceModel>> GetAllAttendanceAsync()
        {
            return await _localStorage.GetItemAsync<List<AttendanceModel>>(AttendanceKey)
                   ?? new List<AttendanceModel>();
        }

        // ✅ Get attendance for a specific event
        public async Task<List<AttendanceModel>> GetAttendanceForEventAsync(int eventId)
        {
            var attendance = await GetAllAttendanceAsync();

            if (eventId == 0)
                return attendance; // special case → return all

            return attendance.Where(a => a.EventId == eventId).ToList();
        }
    }
}
