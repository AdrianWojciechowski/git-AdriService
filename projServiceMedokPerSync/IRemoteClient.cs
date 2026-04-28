using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace projServiceAdri
{
    public interface IRemoteClient
    {
    }

    public sealed class RemoteClient : IRemoteClient
    {
        private readonly HttpClient _http;
        private readonly DbSettings _settings;

        // Central JSON settings (safe defaults)
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
        {
            PropertyNameCaseInsensitive = true
        };

        public RemoteClient(HttpClient http, DbSettings settings)
        {
            _http = http;
            _settings = settings;
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "asdasd");
            _http.BaseAddress = new Uri("");
        }

        public async Task GetPersonelAsync(CancellationToken ct)
        {
            // relative URL because BaseAddress is configured in DI
            //var response = await _http.GetAsync("", ct);
        }
    }
}
