using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.Concurrent;
using EventEase.Models;
namespace EventEase.Services
{
    public class AttendanceService
    {
        private List<EventoApp> eventos = new List<EventoApp>
        {
            new EventoApp { Id = 1, Nombre = "Tech conference 2025", Fecha = new DateTime(2025, 10, 5), Descripcion = "A conference about the latest in tech.", Localizacion = "Toronto, ON" },
            new EventoApp { Id = 2, Nombre = "Business Awards Gala", Fecha = new DateTime(2025, 11, 12), Descripcion = "An awards gala for the business community.", Localizacion = "Montreal, QC" },
            new EventoApp { Id = 3, Nombre = "New Year's Eve Party", Fecha = new DateTime(2025, 12, 20), Descripcion = "A party to celebrate the new year.", Localizacion = "Vancouver, BC" }
        };

        private readonly ConcurrentDictionary<int, HashSet<string>> _attendance = new();

        public EventoApp? GetEventoById(int id)
        {
            return eventos.FirstOrDefault(e => e.Id == id);
        }

        public bool IsUserRegistered(int eventoId, string userId)
        {
            return _attendance.TryGetValue(eventoId, out var attendees) && attendees.Contains(userId);
        }

        public void RegisterUser(int eventoId, string userId)
        {
            _attendance.AddOrUpdate(eventoId,
                new HashSet<string> { userId },
                (key, existing) => { existing.Add(userId); return existing; });
        }

        public int GetTotalAttendees(int eventoId)
        {
            return _attendance.TryGetValue(eventoId, out var attendees) ? attendees.Count : 0;
        }

        public IEnumerable<string> GetAttendees(int eventoId)
        {
            return _attendance.TryGetValue(eventoId, out var attendees) ? attendees : Enumerable.Empty<string>();
        }
    }
}