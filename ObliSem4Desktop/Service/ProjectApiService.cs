using ObliSem4Desktop.DTO.Filters;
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
            return await GetFilteredAsync(new ProjectFilterDto { IsDeleted = isDeleted });
        }

        // GET: api/projects con filtros y ordenamiento
        public async Task<List<ProjectReadDTO>> GetFilteredAsync(ProjectFilterDto filter)
        {
            AttachToken();

            var query = new List<string>
            {
                $"isDeleted={filter.IsDeleted.ToString().ToLowerInvariant()}",
                $"sortDesc={filter.SortDesc.ToString().ToLowerInvariant()}"
            };

            if (!string.IsNullOrWhiteSpace(filter.Name))
                query.Add($"name={Uri.EscapeDataString(filter.Name)}");
            if (!string.IsNullOrWhiteSpace(filter.Description))
                query.Add($"description={Uri.EscapeDataString(filter.Description)}");
            if (!string.IsNullOrWhiteSpace(filter.Status))
                query.Add($"status={Uri.EscapeDataString(filter.Status)}");
            if (filter.StartDate.HasValue)
                query.Add($"startDate={filter.StartDate.Value:yyyy-MM-dd}");
            if (filter.EndDate.HasValue)
                query.Add($"endDate={filter.EndDate.Value:yyyy-MM-dd}");
            if (!string.IsNullOrWhiteSpace(filter.AccentColor))
                query.Add($"accentColor={Uri.EscapeDataString(filter.AccentColor)}");
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
                query.Add($"sortBy={Uri.EscapeDataString(filter.SortBy)}");

            var response = await _http.GetAsync($"api/projects?{string.Join("&", query)}");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudieron cargar los proyectos.");

            var projects = await response.Content.ReadFromJsonAsync<List<ProjectReadDTO>>();
            return projects ?? new List<ProjectReadDTO>();
        }

        // GET: api/projects/{id}
        public async Task<ProjectReadDTO> GetByIdAsync(int id)
        {
            AttachToken();

            var response = await _http.GetAsync($"api/projects/{id}");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo cargar el proyecto.");

            return await response.Content.ReadFromJsonAsync<ProjectReadDTO>()
                ?? throw new Exception("No se pudo leer el proyecto.");
        }

        // POST: api/projects
        public async Task<ProjectReadDTO> CreateAsync(ProjectCreateDTO dto)
        {
            AttachToken();

            var response = await _http.PostAsJsonAsync("api/projects", dto);
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo crear el proyecto.");

            var created = await response.Content.ReadFromJsonAsync<ProjectReadDTO>()
                ?? throw new Exception("No se pudo leer el proyecto creado.");

            _sesion.NotifyProjectsChanged();
            return created;
        }

        // PATCH: api/projects/{id}/status
        public async Task UpdateStatusAsync(int id, string status)
        {
            AttachToken();

            var dto = new ProjectStatusDTO { Status = status };
            var response = await _http.PatchAsJsonAsync($"api/projects/{id}/status", dto);
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo actualizar el estado del proyecto.");
            _sesion.NotifyProjectsChanged();
        }

        // PATCH: api/projects/{id}/color (?color=blue o sin parámetro para null)
        public async Task UpdateColorAsync(int id, string? color)
        {
            AttachToken();

            var url = string.IsNullOrWhiteSpace(color)
                ? $"api/projects/{id}/color"
                : $"api/projects/{id}/color?color={Uri.EscapeDataString(color)}";

            var response = await _http.PatchAsync(url, null);
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo actualizar el color del proyecto.");
            _sesion.NotifyProjectsChanged();
        }

        // DELETE: api/projects/{id} (papelera)
        public async Task SoftDeleteAsync(int id)
        {
            AttachToken();

            var response = await _http.DeleteAsync($"api/projects/{id}");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo mover el proyecto a la papelera.");
            _sesion.NotifyProjectsChanged();
        }

        // PATCH: api/projects/{id}/restore
        public async Task RestoreAsync(int id)
        {
            AttachToken();

            var response = await _http.PatchAsync($"api/projects/{id}/restore", null);
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo restaurar el proyecto.");
            _sesion.NotifyProjectsChanged();
        }

        // GET: api/projects/admin (solo Admin)
        public async Task<List<ProjectReadDTO>> GetAllAdminAsync()
        {
            AttachToken();

            var response = await _http.GetAsync("api/projects/admin");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudieron cargar los proyectos de administración.");

            var projects = await response.Content.ReadFromJsonAsync<List<ProjectReadDTO>>();
            return projects ?? new List<ProjectReadDTO>();
        }

        // DELETE: api/projects/{id}/hard (solo Admin)
        public async Task HardDeleteAsync(int id)
        {
            AttachToken();

            var response = await _http.DeleteAsync($"api/projects/{id}/hard");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo eliminar el proyecto permanentemente.");
            _sesion.NotifyProjectsChanged();
        }
    }
}
