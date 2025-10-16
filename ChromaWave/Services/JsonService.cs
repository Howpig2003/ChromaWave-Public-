using System.Text.Json;

namespace ChromaWave.Services
{
    public class JsonService
    {
        /// <summary>
        /// 從 HTTP Request.Body 讀取並反序列化成指定類型 T。
        /// </summary>
        public async Task<T?> ReadJsonAsync<T>(HttpRequest request)
        {
            // 確保回到開頭
            request.Body.Position = 0;

            // 反序列化
            return await JsonSerializer.DeserializeAsync<T>(
                request.Body,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true // 忽略大小寫
                }
            );
        }

        /// <summary>
        /// 從 HTTP Request.Body 讀取並回傳為 JsonDocument（動態存取 JSON）。
        /// </summary>
        public async Task<JsonDocument> ReadJsonDocumentAsync(HttpRequest request)
        {
            request.EnableBuffering();
            request.Body.Position = 0;
            return await JsonDocument.ParseAsync(request.Body);
        }
        public JsonDocument ReadJsonDocument(string jsonTypeString)
        {
            return JsonDocument.Parse(jsonTypeString);
        }
    }
}