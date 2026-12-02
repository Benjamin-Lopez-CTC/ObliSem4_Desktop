using System.Net;
using System.Text.Json;

namespace ObliSem4Desktop.Service
{
    // Excepción personalizada para propagar códigos HTTP y mensajes en español desde la API
    public class ApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public ApiException(HttpStatusCode statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }

    // Helper para leer los dos formatos de error de la API:
    // 1) ValidationProblemDetails JSON (400)
    // 2) Texto plano en español (400, 401, 403, 404, 409, 500)
    public static class ApiErrorHelper
    {
        public static async Task EnsureSuccessOrThrowAsync(HttpResponseMessage response, string fallbackMessage)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            var raw = await response.Content.ReadAsStringAsync();
            var message = ParseErrorMessage(raw, fallbackMessage);

            throw new ApiException(response.StatusCode, message);
        }

        private static string ParseErrorMessage(string raw, string fallbackMessage)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return fallbackMessage;
            }

            var trimmed = raw.Trim();

            if (trimmed.StartsWith('{'))
            {
                try
                {
                    using var doc = JsonDocument.Parse(trimmed);
                    var root = doc.RootElement;

                    if (root.TryGetProperty("errors", out var errorsElement) &&
                        errorsElement.ValueKind == JsonValueKind.Object)
                    {
                        var messages = new List<string>();
                        foreach (var prop in errorsElement.EnumerateObject())
                        {
                            if (prop.Value.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var item in prop.Value.EnumerateArray())
                                {
                                    var text = item.GetString();
                                    if (!string.IsNullOrWhiteSpace(text))
                                    {
                                        messages.Add(text);
                                    }
                                }
                            }
                        }

                        if (messages.Count > 0)
                        {
                            return string.Join(" ", messages);
                        }
                    }

                    if (root.TryGetProperty("title", out var titleElement))
                    {
                        var title = titleElement.GetString();
                        if (!string.IsNullOrWhiteSpace(title))
                        {
                            return title;
                        }
                    }
                }
                catch
                {
                    // Si no es JSON válido, devolver texto plano
                }
            }

            return trimmed.Trim('"');
        }
    }
}
