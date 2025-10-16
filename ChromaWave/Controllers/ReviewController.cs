using ChromaWave.Data;
using ChromaWave.Helpers;
using ChromaWave.Models;
using ChromaWave.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using static ChromaWave.Services.MapService;

namespace ChromaWave.Controllers
{
    [Route("review")]
    [ApiController]
    [Authorize]
    public class ReviewController : BaseController
    {
        protected readonly ReviewService _reviewService;
        protected readonly MapService _mapService;
        public ReviewController(MapService mapService,ReviewService reviewService,JwtService jwtService, AppDbContext dbContext, ValidService validService, JsonService jsonService) 
            : base(jwtService, dbContext, validService, jsonService)
        {
            _reviewService = reviewService;
            _mapService = mapService;
        }

        // 好評(Like)
        // 功能描述：使用者給予關卡好評，新增UserMapLike記錄，更新Map的LikeCount和Author的LikeCount
        [HttpPost("like")]
        public async Task<IActionResult> LikeAsync()
        {
            // 驗證用戶是否存在並已認證
            User? currentUser =await GetUserFromJwt();
            if (currentUser == null)
            {
                return ApiResultHelper.Error("無效或未授權的使用者", 1000, 401);
            }
            JsonDocument solutionInfoJsonDocument = await _jsonService.ReadJsonDocumentAsync(Request);
            JsonElement solutionInfoJsonElement = solutionInfoJsonDocument.RootElement;
            int mapId = solutionInfoJsonElement.GetProperty("mapId").GetInt32();
           
            // 驗證地圖是否存在
            if (!await _mapService.IsMapExistAsync(mapId))
            {
                return ApiResultHelper.Error("未找到地圖", 1001, 404);
            }
            Map? map = await _dbContext.Maps.FirstOrDefaultAsync(m => m.Id == mapId);
            // 判斷是否已完成過地圖
            if (map == null || !await _mapService.IsMapSolvedAsync(currentUser, map))
            {
                return ApiResultHelper.Error("必須先完成地圖才能評價", 1002, 422);
            }

            // add like

            string response_message = await _reviewService.AddLike(currentUser.Id, map.Id);

            return ApiResultHelper.Ok(new { success = true, like_state = response_message });
        }

        // 差評(Dislike)
        // 功能描述：使用者給予關卡差評，新增UserMapDislike記錄，更新Map的DislikeCount和Author的DislikeCount
        [HttpPost("dislike")]
        public async Task<IActionResult> Dislike()
        {
            // 驗證用戶是否存在並已認證
            User? currentUser = await GetUserFromJwt();
            if (currentUser == null)
            {
                return ApiResultHelper.Error("無效或未授權的使用者", 1000, 401);
            }
            JsonDocument solutionInfoJsonDocument = await _jsonService.ReadJsonDocumentAsync(Request);
            JsonElement solutionInfoJsonElement = solutionInfoJsonDocument.RootElement;
            int mapId = solutionInfoJsonElement.GetProperty("mapId").GetInt32();
            // 驗證地圖是否存在
            if (!await _mapService.IsMapExistAsync(mapId))
            {
                return ApiResultHelper.Error("未找到地圖", 1001, 404);
            }
            Map? map = await _dbContext.Maps.FirstOrDefaultAsync(m => m.Id == mapId);
            // 判斷是否已完成過地圖
            if (map == null || !await _mapService.IsMapSolvedAsync(currentUser, map))
            {
                return ApiResultHelper.Error("必須先完成地圖才能評價", 1002, 422);
            }

            // add dislike
            string response_message = await _reviewService.AddDislike(currentUser.Id, map.Id);

            return ApiResultHelper.Ok(new { success = true, like_state = response_message });
        }
        [HttpGet("{mapId}")]
        // PUT: game/activate/{mapId}
        public async Task<IActionResult> Review(int mapId)
        {
            User? user = await GetUserFromJwt() ?? null;
            MapDto? mapDto = await _mapService.GetMapInfoAsync(user, mapId);
            return View(mapDto);
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [Route("error")]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}