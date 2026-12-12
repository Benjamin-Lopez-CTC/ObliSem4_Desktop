using ObliSem4Desktop.DTO.Users;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ObliSem4Desktop.Service
{
    public class UserApiService
    {
        private readonly HttpClient _http;
        private readonly SesionService _sesion;

        public UserApiService(HttpClient http, SesionService sesion)
        {
            _http = http;
            _sesion = sesion;
        }

        private void AttachToken()
        {
            _http.DefaultRequestHeaders.Authorization =
                string.IsNullOrEmpty(_sesion.Token)
                    ? null
                    : new AuthenticationHeaderValue("Bearer", _sesion.Token);
        }

        // POST: api/users/register
        public async Task<AuthResponseDto> RegisterAsync(UserRegisterDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/users/register", dto);

            response.EnsureSuccessStatusCode();

            var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>()
                ?? throw new Exception("No se pudo obtener la respuesta del registro.");

            _sesion.Iniciar(auth);
            return auth;
        }

        // POST: api/users/login
        public async Task<AuthResponseDto> LoginAsync(UserLoginDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/users/login", dto);

            response.EnsureSuccessStatusCode();

            var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>()
                ?? throw new Exception("No se pudo obtener la respuesta del login.");

            _sesion.Iniciar(auth);
            return auth;
        }

        // GET: api/users/me
        public async Task<UserReadDto> GetMeAsync()
        {
            AttachToken();

            var response = await _http.GetAsync("api/users/me");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo obtener el perfil del usuario.");

            var user = await response.Content.ReadFromJsonAsync<UserReadDto>()
                ?? throw new Exception("No se pudo leer el perfil del usuario.");

            _sesion.UpdateUser(user);
            return user;
        }

        // PATCH: api/users/theme
        public async Task UpdateThemeAsync(string? theme)
        {
            AttachToken();

            var dto = new UserThemeDto { Theme = theme };
            var response = await _http.PatchAsJsonAsync("api/users/theme", dto);
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo actualizar el tema.");

            _sesion.UpdateTheme(theme);
        }

        // GET: api/users (solo Admin)
        public async Task<List<UserReadDto>> GetAllAdminAsync()
        {
            AttachToken();

            var response = await _http.GetAsync("api/users");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudieron cargar los usuarios.");

            var users = await response.Content.ReadFromJsonAsync<List<UserReadDto>>();
            return users ?? new List<UserReadDto>();
        }

        // PATCH: api/users/{id}/block (solo Admin). La API impide que un admin se bloquee a sí mismo.
        public async Task UpdateBlockedAsync(int userId, bool isBlocked)
        {
            AttachToken();

            var dto = new UserBlockDto { IsBlocked = isBlocked };
            var response = await _http.PatchAsJsonAsync($"api/users/{userId}/block", dto);
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo actualizar el bloqueo del usuario.");
        }

        // Cerrar sesión local
        public void Logout() => _sesion.Cerrar();
    }
}
