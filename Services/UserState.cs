using System;
namespace EventEase.Services
{
    public class UserState
    {
        public string? UserId { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }

        public bool IsLoggedIn { get; private set; } = false;
        public event Action? OnStateChange;

        public void LogIn(string userId, string nombre, string apellido)
        {
            UserId = userId;
            Nombre = nombre;
            Apellido = apellido;
            IsLoggedIn = true;
            NotifyStateChanged();
        }

        public void LogOut()
        {
            UserId = string.Empty;
            Nombre = string.Empty;
            Apellido = string.Empty;
            IsLoggedIn = false;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnStateChange?.Invoke();
    }
}
