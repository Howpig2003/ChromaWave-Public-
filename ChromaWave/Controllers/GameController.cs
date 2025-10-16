using ChromaWave.Controllers;
using ChromaWave.Data;
using ChromaWave.Helpers;
using ChromaWave.Models;
using ChromaWave.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;
using System.Xml.Linq;
using static ChromaWave.Services.MapService;

namespace ChromaWave.Controllers
{
    [Route("game")]
    [ApiController]
    [Authorize]
    public class GameController : BaseController
    {
        protected readonly GameService _gameService;
        protected readonly MapService _mapService;
        public GameController(MapService mapService,GameService gameService, JwtService jwtService, AppDbContext dbContext, ValidService validService, JsonService jsonService)
            : base(jwtService, dbContext, validService, jsonService)
        {
            _gameService = gameService;
            _mapService = mapService;
        }
        [HttpGet("check-to-play/{mapId}", Name = "CheckToPlay")]
        public async Task<IActionResult> CheckToPlay(int mapId)
        {
            // 將該關卡從 active 狀態移除 (因玩家能同時待解的關卡有上限)
            User? user = await GetUserFromJwt() ?? null;
            if (user == null)
            {
                return Unauthorized(new { success = false, message = "無效或未授權的使用者" });
            }
            MapDto? mapDto = await _mapService.GetMapInfoAsync(user, mapId);
            if(mapDto == null)
            {
                return ApiResultHelper.Error("關卡不存在", 1002, 404);
            }
            return View(mapDto);
        }
        [HttpPut("activate/{mapId}")]
        // PUT: game/activate/{mapId}
        public async Task<IActionResult> Activate(int mapId)
        {
            // 將該關卡從 active 狀態移除 (因玩家能同時待解的關卡有上限)
            User? user = await GetUserFromJwt() ?? null;
            if (user == null)
            {
                return Unauthorized(new { success = false, message = "無效或未授權的使用者" });
            }
            bool AcriveResult = await _gameService.UpdatePlayerMapStatusToActive(user, _dbContext.Maps.FirstOrDefault(m => m.Id == mapId));
            if (!AcriveResult)
            {
                return ApiResultHelper.Error("無法激活關卡，可能已達到同時待解關卡上限", 1006, 409);
            }
            MapDto? mapDto = await _mapService.GetMapInfoAsync(user, mapId);
            return RedirectToAction("Play", "Game", new { mapId });
        }
        [HttpGet("play/{mapId}")]
        // PUT: game/activate/{mapId}
        public async Task<IActionResult> Play(int mapId)
        {
            User? user = await GetUserFromJwt() ?? null;
            MapDto? mapDto = await _mapService.GetMapInfoAsync(user, mapId);
            return View(mapDto);
        }
        // DELETE: game/abandon/{mapId}
        [HttpDelete("abandon/{mapId}")]
        public async Task<IActionResult> Abandon(int mapId)
        {
            // 將該關卡從 active 狀態移除 (因玩家能同時待解的關卡有上限)
            User? user = await GetUserFromJwt() ?? null;
            if (user == null)
            {
                return Unauthorized(new { success = false, message = "無效或未授權的使用者" });
            }
            bool AbadonResult = await _gameService.AbandonMap(user, _dbContext.Maps.FirstOrDefault(m => m.Id == mapId));
            return ApiResultHelper.Ok() ;
        }

        // POST: game/submit/{mapId}
        [HttpPost("submit/{mapId}")]
        public async Task<IActionResult> Submit(int mapId)
        {
            // 在前端完成關卡後將關卡過程發送到後端驗證
            // 若驗證通過 (避免作弊)，則判定玩家成功通關
            User? user = await GetUserFromJwt() ?? null;
            if (user == null)
            {
                return ApiResultHelper.Error("無效或未授權的使用者",1004,401); 
            }
            
            JsonDocument solutionInfoJsonDocument = await _jsonService.ReadJsonDocumentAsync(Request);
            JsonElement solutionInfoJsonElement = solutionInfoJsonDocument.RootElement;
            Map? map = _dbContext.Maps.FirstOrDefault(m => m.Id == mapId);
            if (map == null)
            {
                return ApiResultHelper.Error("關卡不存在", 1002, 404);
            }
            if (!await _mapService.IsMapActiveForPlayerAsync(user, map))
            {
                return ApiResultHelper.Error("關卡未被激活", 1005, 409);
            }
                var (solutionValidationResult , step) = _gameService.ValidateSolution(JsonHelper.StringToElement(map.ContentJson),map.Size,map.TargetColor,solutionInfoJsonElement.GetProperty("solveProcessJson"),map.StandardStep);
            if (!solutionValidationResult)
            {
                return ApiResultHelper.Error("解決方案驗證錯誤", 1003, 422);
            }
            await _gameService.HandleMapCompleted(user, map, step, solutionInfoJsonElement.GetProperty("solveProcessJson"));
            return ApiResultHelper.Ok();
        }
    }
}