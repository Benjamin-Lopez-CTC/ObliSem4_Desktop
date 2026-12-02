using ObliSem4Desktop.DTO.Projects;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ObliSem4Desktop.Service
{
    public class ProjectApiService
    {
        private readonly HttpClient _http;
        private readonly SesionService _sesion;

        public ProjectApiService(HttpClient http, SesionService sesion)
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

        // GET: api/projects
        public async Task<List<ProjectReadDTO>> GetAllAsync(bool isDeleted = false)
        {
            AttachToken();

            var response = await _http.GetAsync($"api/projects?isDeleted={isDeleted.ToString().ToLowerInvariant()}");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudieron cargar los proyectos.");

            var projects = await response.Content.ReadFromJsonAsync<List<ProjectReadDTO>>();
            return projects ?? new List<ProjectReadDTO>();
        }
    }
}
