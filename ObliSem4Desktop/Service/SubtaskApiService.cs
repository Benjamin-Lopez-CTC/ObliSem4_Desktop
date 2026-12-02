using System.Net.Http.Headers;

namespace ObliSem4Desktop.Service
{
    public class SubtaskApiService
    {
        private readonly HttpClient _http;
        private readonly SesionService _sesion;

        public SubtaskApiService(HttpClient http, SesionService sesion)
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

        // PATCH: api/tasks/{taskId}/subtasks/{subtaskId}/toggle
        public async Task ToggleAsync(int taskId, int subtaskId)
        {
            AttachToken();

            var response = await _http.PatchAsync($"api/tasks/{taskId}/subtasks/{subtaskId}/toggle", null);
            await ApiErrorHelper.EnsureSuccessOrThrowAsync(response, "No se pudo actualizar la subtarea.");
        }
    }
}
