using ChromaWave.Data;
using ChromaWave.Models;
using ChromaWave.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ChromaWave.Controllers
{
    [Route("page")]
    [Authorize]
    public class PageController : BaseController
    {
        public PageController(JwtService jwtService, AppDbContext dbContext, ValidService validService, JsonService jsonService)
            : base(jwtService, dbContext, validService, jsonService)
        {
        }
        // GET: page/home
        [HttpGet("home")]
        public IActionResult Home()
        {
            // 首頁
            return View();
        }

        // GET: page/maps
        [HttpGet("maps")]
        public IActionResult Maps()
        {
            // 關卡瀏覽頁面 (查看、搜尋關卡)
            return View();
        }

        // GET: page/profile
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            // 個人資料頁面 (查看個人資料)
            return View();
        }

        // GET: page/map-edit-list
        [HttpGet("map-edit-list")]
        public IActionResult MapEditList()
        {
            // 地圖編輯列表 (查看、新增自己創作的地圖)
            return View();
        }

        // GET: page/map-create
        [HttpGet("map-create")]
        public IActionResult MapCreate()
        {
            // 地圖創作頁面 (實際編輯關卡的頁面)
            return View();
        }

        // GET: page/map-view/{id}
        [HttpGet("map-view/{id}")]
        public IActionResult MapView(int id)
        {
            // 地圖檢視頁面 (選取關卡後決定要開始遊玩、放棄以及顯示地圖資訊的部分)
            return View();
        }

        // GET: page/map-play/{id}
        [HttpGet("map-play/{id}")]
        public IActionResult MapPlay(int id)
        {
            // 地圖遊玩介面 (遊玩關卡以及提交結果)
            return View();
        }

        // GET: page/rank
        [HttpGet("rank")]
        public IActionResult Rank()
        {
            // 排行榜頁面 (查看完成關卡最多的玩家排行與檢視自身排行)
            return View();
        }
    }
}
