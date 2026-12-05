using ObliSem4Desktop.DTO.Users;

namespace ObliSem4Desktop.Service
{
    public class SesionService
    {
        public string? Token { get; private set; }
        public DateTime? ExpiresAt { get; private set; }
        public UserReadDto? Usuario { get; private set; }

        // Evento para notificar cambios de sesión o tema a la UI
        public event Action? OnChange;

        // Evento para refrescar la lista lateral de proyectos cuando se crean, modifican o eliminan
        public event Action? OnProjectsChanged;

        public void NotifyProjectsChanged() => OnProjectsChanged?.Invoke();

        public bool EstaLogueado =>
            !string.IsNullOrEmpty(Token) && ExpiresAt > DateTime.UtcNow;

        public void Iniciar(AuthResponseDto auth)
        {
            Token = auth.Token;
            ExpiresAt = auth.ExpiresAt;
            Usuario = auth.User;
            OnChange?.Invoke();
        }

        public void UpdateTheme(string? theme)
        {
            if (Usuario != null)
            {
                Usuario.Theme = theme;
                OnChange?.Invoke();
            }
        }

        public void UpdateUser(UserReadDto user)
        {
            Usuario = user;
            OnChange?.Invoke();
        }

        public void Cerrar()
        {
            Token = null;
            ExpiresAt = null;
            Usuario = null;
            OnChange?.Invoke();
        }
    }
}
