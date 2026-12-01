using ObliSem4Desktop.DTO.Users;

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

        //Register: api/users/register
        public async Task<AuthResponseDto> RegisterAsync(UserRegisterDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/users/register", dto);

            response.EnsureSuccessStatusCode();

            var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>()
                ?? throw new Exception("No se pudo obtener la respuesta del registro.");

            _sesion.Iniciar(auth);
            return auth;
        }

        //Login: api/users/login
        public async Task<AuthResponseDto> LoginAsync(UserLoginDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/users/login", dto);

            response.EnsureSuccessStatusCode();

            var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>()
                ?? throw new Exception("No se pudo obtener la respuesta del login.");

            _sesion.Iniciar(auth);
            return auth;
        }

        //Logout
        public void Logout() => _sesion.Cerrar();
    }
}
