using ChromaWave.Data;
using ChromaWave.Helpers;
using ChromaWave.Models;
using ChromaWave.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChromaWave.Controllers
{
    [Route("rank")]
    [ApiController]
    [Authorize]
    public class RankController : BaseController
    {
        protected readonly RankService _rankService;
        public RankController(RankService rankService, JwtService jwtService, AppDbContext dbContext, ValidService validService, JsonService jsonService)
            : base(jwtService, dbContext, validService, jsonService)
        {
            _rankService = rankService;
        }
        [HttpGet("")]
        [AllowAnonymous]
        public async Task<IActionResult> Rank(string searchType = "BestSolvedMapsCount", int page = 1, int countPerPage = 10)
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
            object? CurrentUserDto = null;
            switch (searchType)
            {
                case "BestSolvedMapsCount":
                case "SolvedMapCount":
                case "LikeCount":
                    // 根據通關率、遊玩人數等模式篩選
                    (responseData, totalPage, CurrentUserDto) = await _rankService.GetUsersByProperty(user, searchType, page, countPerPage, true);
                    break;
            }
            // 回傳多個關卡資訊，根據正負評、通關率、遊玩人數等模式篩選
            ViewBag.TotalPage = totalPage;
            ViewBag.CurrentPage = page;
            ViewBag.CurrentUserDto = CurrentUserDto;
            return View(responseData);
        }
    }
}
