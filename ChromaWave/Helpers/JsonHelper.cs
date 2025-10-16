using System.Text.Json;
namespace ChromaWave.Helpers
{
    

    public static class JsonHelper
    {
        /// <summary>
        /// 將 JSON 字串轉成 JsonElement
        /// </summary>
        public static JsonElement StringToElement(string jsonString)
        {
            return JsonDocument.Parse(jsonString).RootElement.Clone();
        }

        /// <summary>
        /// 將 JsonElement 轉成 JSON 字串
        /// </summary>
        public static string ElementToString(JsonElement element)
        {
            return element.GetRawText();
        }

        /// <summary>
        /// 將 JsonElement 轉成指定型別物件
        /// </summary>
        public static T ElementToObject<T>(JsonElement element, T defaultValue = default!)
        {
            if (element.ValueKind == JsonValueKind.Null || element.ValueKind == JsonValueKind.Undefined)
                return defaultValue;

            try
            {
                var result = JsonSerializer.Deserialize<T>(element.GetRawText());
                return result == null ? defaultValue : result;
            }
            catch (JsonException)
            {
                // 解析失敗，回傳預設值
                return defaultValue;
            }
        }

        /// <summary>
        /// 將物件轉成 JsonElement
        /// </summary>
        public static JsonElement ObjectToElement<T>(T obj)
        {
            string json = JsonSerializer.Serialize(obj);
            return JsonDocument.Parse(json).RootElement.Clone();
        }

        /// <summary>
        /// 將 JSON 字串轉成指定型別物件
        /// </summary>
        public static T StringToObject<T>(string jsonString, T defaultValue = default!)
        {
            if (string.IsNullOrWhiteSpace(jsonString) || jsonString.Trim().Equals("null", StringComparison.OrdinalIgnoreCase))
                return defaultValue;

            try
            {
                var result = JsonSerializer.Deserialize<T>(jsonString);
                return result == null ? defaultValue : result;
            }
            catch (JsonException)
            {
                // JSON 格式錯誤，回傳預設值
                return defaultValue;
            }
        }

        /// <summary>
        /// 將物件轉成 JSON 字串
        /// </summary>
        public static string ObjectToString<T>(T obj)
        {
            return JsonSerializer.Serialize(obj);
        }
    }

}
