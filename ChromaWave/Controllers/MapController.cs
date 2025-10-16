using ChromaWave.Data;
using ChromaWave.Helpers;
using ChromaWave.Models;
using ChromaWave.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Text.Json;
using static ChromaWave.Services.MapService;

namespace ChromaWave.Controllers
{
    [Route("map")]
    [ApiController]
    [Authorize]
    public class MapController : BaseController
    {
        protected readonly MapService _mapService;
        public MapController(MapService mapService, JwtService jwtService, AppDbContext dbContext, ValidService validService, JsonService jsonService)
            : base(jwtService, dbContext, validService, jsonService)
        {
            _mapService = mapService;
        }
        //GET: map/upload
        [HttpGet("upload")]
        public IActionResult Upload()
        {
           return View();
        }
        // POST: map/upload
        [HttpPost("upload")]
        public async Task<IActionResult> UploadPost()
        {
            User? user = await GetUserFromJwt() ?? null;
            if (user == null)
            {
                return ApiResultHelper.Error("無效或未授權的使用者",401,401);
            }
            JsonDocument mapInfoJsonDocument = await _jsonService.ReadJsonDocumentAsync(Request);
            JsonElement mapInfoJsonElement = mapInfoJsonDocument.RootElement;
            //驗證地圖資訊
            bool colorInMapValidationResult = _mapService.IsValidColorInMap(mapInfoJsonElement.GetProperty("contentJson"), mapInfoJsonElement.GetProperty("size").GetInt32());
            bool colorInSolutionValidationResult = _mapService.IsValidColorInSolution(mapInfoJsonElement.GetProperty("solveProcessJson"));
            if(!(colorInMapValidationResult && colorInMapValidationResult))
            {
                return ApiResultHelper.Error("不合法的顏色出現在上傳檔案中", 1000, 422);
            }
            var (isValid, step) = _mapService.ValidateMapAndSolution(
                mapInfoJsonElement.GetProperty("contentJson"),
                mapInfoJsonElement.GetProperty("size").GetInt32(),
                mapInfoJsonElement.GetProperty("targetColor").GetString()!,
                mapInfoJsonElement.GetProperty("solveProcessJson"));
            if(!isValid)
            {
                return ApiResultHelper.Error("關卡驗證失敗", 1001, 422);
            }
            string layoutSignature = _mapService.GenerateLayoutSignature(mapInfoJsonElement.GetProperty("contentJson"), mapInfoJsonElement.GetProperty("size").GetInt32(), mapInfoJsonElement.GetProperty("targetColor").GetString()!);
            if (await _mapService.HasSameMapExsist(layoutSignature))
            {
                return ApiResultHelper.Error($"關卡資料創建失敗:已存在相似的關卡", 500, 500);
            }
            bool created = false;
            string massage = "";
            mapInfoJsonElement.TryGetProperty("id", out JsonElement mapIdElement);
            int mapId = mapIdElement.GetInt32();
            if (mapId == -1)
            {
                (created, massage) = await _mapService.CreateMapAsync(user, mapInfoJsonElement, layoutSignature, step);
            }
            else
            {
                created = await _mapService.UpdateMapAsync(user, mapInfoJsonElement, mapId, layoutSignature, step);
            }
            if (!created)
            {
                return ApiResultHelper.Error($"關卡資料創建失敗: {massage}", 500, 500);
            }
            return ApiResultHelper.Ok();
        }
        //關卡管理頁面
        [HttpGet("manage")]
        public async Task<IActionResult> Manage(string searchType = "CreateTime", int page = 1, int countPerPage = 10, bool Desc = true)
        {
            User? user = await GetUserFromJwt();
            if (user == null) return ApiResultHelper.Error("無效的帳號或權限", 401, 401);
            if (string.IsNullOrEmpty(searchType))
            {
                return ApiResultHelper.Error("無效的搜尋參數", 400, 400);
            }
            if (page < 1) page = 1;
            if (countPerPage < 1) countPerPage = 10;
            if (countPerPage > 100) countPerPage = 100;
            object? responseData = null;
            int totalPage = 0;
            switch (searchType)
            {
                case "CreateTime":
                case "LikeCount":
                case "SolvedCount":
                case "DislikeCount":
                case "AbandonedCount":
                case "Size":
                    // 根據通關率、遊玩人數等模式篩選
                    (responseData, totalPage) = await _mapService.GetMyMapsByProperty(user, searchType, page, countPerPage, Desc);
                    break;
            }
            // 回傳多個關卡資訊，根據正負評、通關率、遊玩人數等模式篩選
            ViewBag.TotalPage = totalPage;
            ViewBag.CurrentPage = page;
            return View(responseData);
        }
        [HttpGet("manage-actived")]
        public async Task<IActionResult> ManageActived(string searchType = "CreateTime", int page = 1, int countPerPage = 10, bool Desc = true)
        {
            User? user = await GetUserFromJwt();
            if (user == null) return ApiResultHelper.Error("無效的帳號或權限", 401, 401);
            if (string.IsNullOrEmpty(searchType))
            {
                return ApiResultHelper.Error("無效的搜尋參數", 400, 400);
            }
            if (page < 1) page = 1;
            if (countPerPage < 1) countPerPage = 10;
            if (countPerPage > 100) countPerPage = 100;
            object? responseData = null;
            int totalPage = 0;
            switch (searchType)
            {
                case "CreateTime":
                case "LikeCount":
                case "SolvedCount":
                case "DislikeCount":
                case "AbandonedCount":
                case "Size":
                    // 根據通關率、遊玩人數等模式篩選
                    (responseData, totalPage) = await _mapService.GetMyActivedMapsByProperty(user, searchType, page, countPerPage, Desc);
                    break;
            }
            // 回傳多個關卡資訊，根據正負評、通關率、遊玩人數等模式篩選
            ViewBag.TotalPage = totalPage;
            ViewBag.CurrentPage = page;
            return View(responseData);
        }
        [HttpGet("edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            User? user = await GetUserFromJwt();
            if (user == null) return ApiResultHelper.Error("Data Not Found", 404, 404);
            MapDto? mapDto = await _mapService.GetMapInfoAsync(user, id);
            if (mapDto == null)
            {
                return ApiResultHelper.Error("關卡不存在", 1002, 404);
            }
            return View("Upload", mapDto);
        }
        // PUT: map/update/{id}
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id)
        {
            User? user = await GetUserFromJwt() ?? null;
            Map? map = await _dbContext.Maps.Include(m => m.Author).FirstOrDefaultAsync(m => m.Id == id);
            if (user == null || map == null)
            {
                return ApiResultHelper.Error("資料不存在", 404, 404);
            }
            if(map.Author.Id != user.Id)
            {
                return ApiResultHelper.Error("無權限修改此關卡", 403, 403);
            }
            JsonDocument mapInfoJsonDocument = await _jsonService.ReadJsonDocumentAsync(Request);
            JsonElement mapInfoJsonElement = mapInfoJsonDocument.RootElement;
            //驗證地圖資訊
            bool colorInMapValidationResult = _mapService.IsValidColorInMap(mapInfoJsonElement.GetProperty("contentJson"), mapInfoJsonElement.GetProperty("size").GetInt32());
            bool colorInSolutionValidationResult = _mapService.IsValidColorInSolution(mapInfoJsonElement.GetProperty("solveProcessJson"));
            if (!(colorInMapValidationResult && colorInMapValidationResult))
            {
                return ApiResultHelper.Error("不合法的顏色出現在上傳檔案中", 1000, 422);
            }
            var (isValid, step) = _mapService.ValidateMapAndSolution(
                mapInfoJsonElement.GetProperty("contentJson"),
                mapInfoJsonElement.GetProperty("size").GetInt32(),
                mapInfoJsonElement.GetProperty("targetColor").GetString()!,
                mapInfoJsonElement.GetProperty("solveProcessJson"));
            if (!isValid)
            {
                return ApiResultHelper.Error("關卡驗證失敗", 1001, 422);
            }
            string layoutSignature = _mapService.GenerateLayoutSignature(mapInfoJsonElement.GetProperty("contentJson"), mapInfoJsonElement.GetProperty("size").GetInt32(), mapInfoJsonElement.GetProperty("targetColor").GetString()!);
            if (await _mapService.HasSameMapExsist(layoutSignature))
            {
                return ApiResultHelper.Error($"關卡更新失敗:已存在相似的關卡", 500, 500);
            }
            bool created = await _mapService.UpdateMapAsync(user, mapInfoJsonElement, map.Id, layoutSignature, step);
            if (!created)
            {
                return ApiResultHelper.Error("關卡更新失敗", 500, 500);
            }
            return ApiResultHelper.Ok(new { mapId = map.Id });
        }

        // DELETE: map/delete/{id}
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            User? user = await GetUserFromJwt();
            Map? map = await _dbContext.Maps.Include(m => m.Author).FirstOrDefaultAsync(m => m.Id == id);
            if (user == null || map == null)
            {
                return ApiResultHelper.Error("刪除失敗", 500, 500);
            }

            if (map.Author.Id != user.Id)
            {
                return ApiResultHelper.Error("無權限修改此關卡", 403, 403);
            }
            bool deleteSuccess = await _mapService.DeleteMapAsync(user, id);
            // 刪除關卡
            if (!deleteSuccess)
            {
                return ApiResultHelper.Error("刪除失敗", 500, 500);
            }
            return ApiResultHelper.Ok();
        }

        // GET: map/info/{id}
        //[HttpGet("info/{id}")]
        //public async Task<IActionResult> Info(int id)
        //{
        //    // 回傳關卡資訊(關卡內容、評價、作者、通關率等等)
        //    JsonElement? mapElement = await _mapService.GetMapInfoAsync(id);
        //    if(mapElement == null)
        //    {
        //        return ApiResultHelper.Error("關卡不存在", 404, 404);
        //    }
        //    return ApiResultHelper.Ok(mapElement);
        //}

        // GET: map/search
        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<IActionResult> Search(string searchType = "CreateTime", int page = 1, int countPerPage = 10, bool Desc = true)
        {
            User? user = await GetUserFromJwt();
            if (string.IsNullOrEmpty(searchType))
            {
                return ApiResultHelper.Error("無效的搜尋參數", 400, 400);
            }
            if (page < 1) page = 1;
            if (countPerPage < 1) countPerPage = 10;
            if (countPerPage > 100) countPerPage = 100;
            object? responseData = null;
            int totalPage = 0;
            switch (searchType)
            {
                case "CreateTime":
                case "LikeCount":
                case "SolvedCount":
                case "DislikeCount":
                case "AbandonedCount":
                case "Size":
                    // 根據通關率、遊玩人數等模式篩選
                    (responseData, totalPage) = await _mapService.GetMapsByProperty(user, searchType, page, countPerPage, Desc);
                    break;
            }
            // 回傳多個關卡資訊，根據正負評、通關率、遊玩人數等模式篩選
            ViewBag.TotalPage = totalPage;
            ViewBag.CurrentPage = page;
            return View(responseData);
        }
    }
}
