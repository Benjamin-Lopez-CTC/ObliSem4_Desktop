using ObliSem4Desktop.DTO;
using ObliSem4Desktop.DTO.Filters;
using ObliSem4Desktop.DTO.Tasks;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ObliSem4Desktop.Service
{
    public class TaskApiService
    {
        private readonly HttpClient _http;
        private readonly SesionService _sesion;

        public TaskApiService(HttpClient http, SesionService sesion)
        {
            _http = http;
            _sesion = sesion;
        }

        private void PonerToken()
        {
            _http.DefaultRequestHeaders.Authorization =
                string.IsNullOrEmpty(_sesion.Token)
                    ? null
                    : new AuthenticationHeaderValue("Bearer", _sesion.Token);
        }

        // GET: api/tasks
        // Obtiene todas las tareas filtradas por los parámetros opcionales
        public async Task<PagedResult<TaskReadDto>> GetAllAsync(
                    int? projectId,
                    string? title,
                    string? description,
                    string? priority,
                    DateTime? dueDate,
                    DateTime? completedAt,
                    bool isDeleted,
                    string? accentColor,
                    DateTime? createdAt,
                    string? search,
                    bool hasLocation,
                    bool hasAttachment,
                    bool hasSubtasks,
                    int page,
                    int pageSize)
        {
            PonerToken();

            var queryString = BuildTaskFilterQuery(
                userId: null, projectId, title, description, priority, dueDate,
                completedAt, isDeleted, accentColor, createdAt, search,
                hasLocation, hasAttachment, hasSubtasks, page, pageSize);

            var response = await _http.GetAsync($"api/tasks?{queryString}");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudieron cargar las tareas.");

            var resultado = await response.Content.ReadFromJsonAsync<PagedResult<TaskReadDto>>();
            return resultado ?? new PagedResult<TaskReadDto>();
        }

        // GET: api/tasks/{id}
        public async Task<TaskReadDto> GetByIdAsync(int taskId)
        {
            PonerToken();

            var response = await _http.GetAsync($"api/tasks/{taskId}");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo cargar el detalle de la tarea.");

            return await response.Content.ReadFromJsonAsync<TaskReadDto>()
                ?? throw new Exception("No se pudo leer la tarea.");
        }

        // POST: api/tasks
        public async Task<TaskReadDto> CreateAsync(TaskCreateDto dto)
        {
            PonerToken();

            var response = await _http.PostAsJsonAsync("api/tasks", dto);
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo crear la tarea.");

            return await response.Content.ReadFromJsonAsync<TaskReadDto>()
                ?? throw new Exception("No se pudo leer la tarea creada.");
        }

        // POST: api/tasks/{id}/attachment (multipart/form-data, campo "file", máx. 10 MB)
        public async Task<TaskReadDto> UploadAttachmentAsync(int taskId, Stream fileStream, string fileName, string contentType)
        {
            PonerToken();

            using var content = new MultipartFormDataContent();
            using var streamContent = new StreamContent(fileStream);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(
                string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);

            content.Add(streamContent, "file", fileName);

            var response = await _http.PostAsync($"api/tasks/{taskId}/attachment", content);
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo subir el archivo adjunto.");

            return await response.Content.ReadFromJsonAsync<TaskReadDto>()
                ?? throw new Exception("No se pudo leer la tarea actualizada.");
        }

        // GET: api/dashboard
        public async Task<DashboardDto> GetDashboardAsync()
        {
            PonerToken();

            var response = await _http.GetAsync("api/dashboard");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo cargar el panel.");

            var dashboard = await response.Content.ReadFromJsonAsync<DashboardDto>();
            return dashboard ?? new DashboardDto();
        }

        // PATCH: api/tasks/{id}/complete
        public async Task CompleteTaskAsync(int taskId)
        {
            PonerToken();

            var response = await _http.PatchAsync($"api/tasks/{taskId}/complete", null);
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo completar la tarea.");
        }

        // DELETE: api/tasks/{id} (papelera)
        public async Task SoftDeleteAsync(int taskId)
        {
            PonerToken();

            var response = await _http.DeleteAsync($"api/tasks/{taskId}");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo mover la tarea a la papelera.");
        }

        // PATCH: api/tasks/{id}/restore
        public async Task RestoreAsync(int taskId)
        {
            PonerToken();

            var response = await _http.PatchAsync($"api/tasks/{taskId}/restore", null);
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo restaurar la tarea.");
        }

        // GET: api/tasks/admin (solo Admin)
        public async Task<PagedResult<TaskAdminReadDto>> GetAllAdminAsync(
            int? userId,
            int? projectId,
            string? title,
            string? priority,
            bool isDeleted,
            string? accentColor,
            string? search,
            bool hasLocation,
            bool hasAttachment,
            bool hasSubtasks,
            int page,
            int pageSize,
            string? sortBy = null,
            bool sortDesc = false)
        {
            PonerToken();

            var queryString = BuildTaskFilterQuery(
                userId, projectId, title, null, priority, null,
                null, isDeleted, accentColor, null, search,
                hasLocation, hasAttachment, hasSubtasks, page, pageSize);

            // Ordenamiento soportado por TaskFilterDto de la API (sortBy / sortDesc)
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                queryString += $"&sortBy={Uri.EscapeDataString(sortBy)}";
            }
            queryString += $"&sortDesc={sortDesc.ToString().ToLowerInvariant()}";

            var response = await _http.GetAsync($"api/tasks/admin?{queryString}");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudieron cargar las tareas de administración.");

            var result = await response.Content.ReadFromJsonAsync<PagedResult<TaskAdminReadDto>>();
            return result ?? new PagedResult<TaskAdminReadDto>();
        }

        // GET: api/tasks/admin recorriendo todas las páginas (pageSize máximo de la API: 100)
        public async Task<List<TaskAdminReadDto>> GetAllAdminPagesAsync(bool isDeleted)
        {
            const int maxPageSize = 100;

            var first = await GetAllAdminAsync(
                userId: null, projectId: null, title: null, priority: null,
                isDeleted: isDeleted, accentColor: null, search: null,
                hasLocation: false, hasAttachment: false, hasSubtasks: false,
                page: 1, pageSize: maxPageSize, sortBy: "createdAt", sortDesc: true);

            var all = new List<TaskAdminReadDto>(first.Items);
            if (first.TotalPagina <= 1)
            {
                return all;
            }

            var pending = new List<Task<PagedResult<TaskAdminReadDto>>>();
            for (var p = 2; p <= first.TotalPagina; p++)
            {
                pending.Add(GetAllAdminAsync(
                    userId: null, projectId: null, title: null, priority: null,
                    isDeleted: isDeleted, accentColor: null, search: null,
                    hasLocation: false, hasAttachment: false, hasSubtasks: false,
                    page: p, pageSize: maxPageSize, sortBy: "createdAt", sortDesc: true));
            }

            var rest = await Task.WhenAll(pending);
            foreach (var pageResult in rest)
            {
                all.AddRange(pageResult.Items);
            }

            return all;
        }

        // DELETE: api/tasks/{id}/hard (solo Admin)
        public async Task HardDeleteAsync(int taskId)
        {
            PonerToken();

            var response = await _http.DeleteAsync($"api/tasks/{taskId}/hard");
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo eliminar la tarea permanentemente.");
        }

        private static string BuildTaskFilterQuery(
            int? userId,
            int? projectId,
            string? title,
            string? description,
            string? priority,
            DateTime? dueDate,
            DateTime? completedAt,
            bool isDeleted,
            string? accentColor,
            DateTime? createdAt,
            string? search,
            bool hasLocation,
            bool hasAttachment,
            bool hasSubtasks,
            int page,
            int pageSize)
        {
            var parametros = new List<string>();

            if (userId.HasValue) parametros.Add($"userId={userId.Value}");
            if (projectId.HasValue) parametros.Add($"projectId={projectId.Value}");
            if (!string.IsNullOrWhiteSpace(title)) parametros.Add($"title={Uri.EscapeDataString(title)}");
            if (!string.IsNullOrWhiteSpace(description)) parametros.Add($"description={Uri.EscapeDataString(description)}");
            if (!string.IsNullOrWhiteSpace(search)) parametros.Add($"search={Uri.EscapeDataString(search)}");
            if (!string.IsNullOrWhiteSpace(priority)) parametros.Add($"priority={Uri.EscapeDataString(priority)}");
            if (dueDate.HasValue) parametros.Add($"dueDate={dueDate.Value:yyyy-MM-dd}");
            if (completedAt.HasValue) parametros.Add($"completedAt={completedAt.Value:yyyy-MM-dd}");
            if (!string.IsNullOrWhiteSpace(accentColor)) parametros.Add($"accentColor={Uri.EscapeDataString(accentColor)}");
            if (createdAt.HasValue) parametros.Add($"createdAt={createdAt.Value:yyyy-MM-dd}");

            parametros.Add($"isDeleted={isDeleted.ToString().ToLowerInvariant()}");
            parametros.Add($"hasLocation={hasLocation.ToString().ToLowerInvariant()}");
            parametros.Add($"hasAttachment={hasAttachment.ToString().ToLowerInvariant()}");
            parametros.Add($"hasSubtasks={hasSubtasks.ToString().ToLowerInvariant()}");
            parametros.Add($"page={page}");
            parametros.Add($"pageSize={pageSize}");

            return string.Join("&", parametros);
        }
    }
}
