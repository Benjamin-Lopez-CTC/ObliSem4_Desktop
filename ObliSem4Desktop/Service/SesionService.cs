using ObliSem4Desktop.DTO.Users;

namespace ObliSem4Desktop.Service
{
    public class SesionService
    {
        public string? Token { get; private set; }
        public DateTime? ExpiresAt { get; private set; }
        public UserReadDto? Usuario { get; private set; }

        public bool EstaLogueado =>
            !string.IsNullOrEmpty(Token) && ExpiresAt > DateTime.UtcNow;

        public void Iniciar(AuthResponseDto auth)
        {
            Token = auth.Token;
            ExpiresAt = auth.ExpiresAt;
            Usuario = auth.User;
        }

        public void Cerrar()
        {
            Token = null;
            ExpiresAt = null;
            Usuario = null;
        }
    }
}