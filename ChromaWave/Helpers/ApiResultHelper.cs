using Microsoft.AspNetCore.Mvc;

namespace ChromaWave.Helpers
{
    public static class ApiResultHelper
    {
        // 成功回傳
        public static JsonResult Ok(object? data = null)
        {
            return new JsonResult(new
            {
                status = "success",
                data
            })
            { StatusCode = 200 };
        }

        // 失敗回傳
        public static JsonResult Error(string message, int code = 0, int statusCode = 400)
        {
            return new JsonResult(new
            {
                status = "error",
                message,
                code
            })
            { StatusCode = statusCode };
        }

        // 自訂回傳資料 + 狀態
        public static JsonResult Custom(object obj, int statusCode = 200)
        {
            return new JsonResult(obj) { StatusCode = statusCode };
        }
    }
}
