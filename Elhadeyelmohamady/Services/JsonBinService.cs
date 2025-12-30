using System.Net.Http;
using System.Text;
using System.Text.Json;
using BasetWeb.Models;

namespace BasetWeb.Services
{
    public class JsonBinService
    {
        private readonly HttpClient _http = new HttpClient();
        private readonly string _binId;

        // ⚠️ حط الـ MASTER KEY هنا
        private const string ApiKey = "$2a$10$AgoVvb4WmwiLZ4cYOUqtMeXgrKRXMBN3Sa5m1Ee049AteXR77nuuO";

        public JsonBinService(string binId)
        {
            _binId = binId;
            _http.DefaultRequestHeaders.Add("X-Master-Key", ApiKey);
        }

        private string Url => $"https://api.jsonbin.io/v3/b/{_binId}";

        public async Task<JsonBinStore> GetAsync()
        {
            var res = await _http.GetAsync($"{Url}/latest");
            var json = await res.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            return JsonSerializer.Deserialize<JsonBinStore>(
                doc.RootElement.GetProperty("record").GetRawText()
            ) ?? new JsonBinStore();
        }

        public async Task SaveAsync(JsonBinStore store)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(store),
                Encoding.UTF8,
                "application/json"
            );

            await _http.PutAsync(Url, content);
        }
    }
}
