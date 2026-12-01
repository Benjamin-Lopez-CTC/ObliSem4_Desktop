using ObliSem4Desktop.DTO.Filters;
using ObliSem4Desktop.DTO.Tasks;
using System.Net.Http.Headers;
using System.Net;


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
                    bool hasLocation,
                    bool hasAttachment,
                    bool hasSubtasks,
                    int page,
                    int pageSize)
        {
            PonerToken();

            var parametros = new List<string>();

            // UserId no se manda: la API lo saca de la sesión con el metodo GetCurrentUserId();

            if (projectId.HasValue)
            {
                parametros.Add($"ProjectId={projectId.Value}");
            }

            if (!string.IsNullOrWhiteSpace(title))
            {
                parametros.Add($"Title={Uri.EscapeDataString(title)}");
            }

            if (!string.IsNullOrWhiteSpace(description))
            {
                parametros.Add($"Description={Uri.EscapeDataString(description)}");
            }

            if (!string.IsNullOrWhiteSpace(priority))
            {
                parametros.Add($"Priority={Uri.EscapeDataString(priority)}");
            }

            if (dueDate.HasValue)
            {
                parametros.Add($"DueDate={dueDate.Value:yyyy-MM-dd}");
            }

            if (completedAt.HasValue)
            {
                parametros.Add($"CompletedAt={completedAt.Value:yyyy-MM-dd}");
            }

            if (!string.IsNullOrWhiteSpace(accentColor))
            {
                parametros.Add($"AccentColor={Uri.EscapeDataString(accentColor)}");
            }

            if (createdAt.HasValue)
            {
                parametros.Add($"CreatedAt={createdAt.Value:yyyy-MM-dd}");
            }

            parametros.Add($"IsDeleted={isDeleted.ToString().ToLower()}");
            parametros.Add($"HasLocation={hasLocation.ToString().ToLower()}");
            parametros.Add($"HasAttachment={hasAttachment.ToString().ToLower()}");
            parametros.Add($"HasSubtasks={hasSubtasks.ToString().ToLower()}");

            parametros.Add($"Page={page}");
            parametros.Add($"PageSize={pageSize}");

            string queryString = string.Join("&", parametros);

            var response = await _http.GetAsync($"api/tasks?{queryString}");

            var resultado = await _http.GetFromJsonAsync<PagedResult<TaskReadDto>>($"api/tasks?{queryString}");

            return resultado ?? new PagedResult<TaskReadDto>();
        }
    }
}
