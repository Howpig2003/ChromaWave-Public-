using ChromaWave.Data;
using ChromaWave.Models;
using ChromaWave.Helpers;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace ChromaWave.Services
{
    public class GameService :BaseService
    {
        protected readonly IConfiguration _configuration;
        protected readonly ValidService _validService;
        protected readonly MapService _mapService;
        public GameService(MapService mapService,ValidService validService,IConfiguration configuration, AppDbContext dbContext) : base(dbContext)
        {
            _validService = validService;
            _configuration = configuration;
            _mapService = mapService;
        }
        // 這裡可以添加與遊戲相關的邏輯方法
        // 例如：開始遊戲、結束遊戲、獲取遊戲狀態等
        public async Task<bool> UpdatePlayerMapStatusToActive(User user, Map? map)
        {
            if (map == null) return false;
            //user.ActiveMapCount = _dbContext.UserMapActives.Count();
            //user.ActiveMapCount >= 10  
            if (await _dbContext.UserMapActives.AnyAsync(uma => uma.UserId == user.Id && uma.MapId == map.Id)) return false;
            _dbContext.UserMapActives.Add(new UserMapActive
            {
                UserId = user.Id,
                MapId = map.Id
            });
            user.ActiveMapCount++;
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<bool> AbandonMap(User user, Map? map)
        {
            if (map == null || !await _mapService.IsMapActiveForPlayerAsync(user, map)) return false;
            _dbContext.Attach(user);
            _dbContext.Attach(map);
            map.AbandonedCount++;
            user.AbandonedMapCount++;
            _dbContext.UserMapActives.RemoveRange(_dbContext.UserMapActives.Where(uma => uma.UserId == user.Id && uma.MapId == map.Id));
            SiteStatistic siteStatistic = _dbContext.SiteStatistics.FirstOrDefault()!;
            if (siteStatistic != null)
            {
                siteStatistic.MapsAbandonedCount++;
                _dbContext.SiteStatistics.Update(siteStatistic);
            }
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task HandleMapCompleted(User user,Map map,int step,JsonElement SolvePorcess)
        {
            if (step < map.BestSolveStep)
            {
                map.BestSolveStep = step;
                map.BestSolveProcessJson = JsonHelper.ElementToString(SolvePorcess);
                user.BestSolvedMapsCount++;
                _dbContext.UserMapBestScores.Add(new UserMapBestScore
                {
                    UserId = user.Id,
                    MapId = map.Id,
                    Step = step
                });
                var bestScoresToRemove = await _dbContext.UserMapBestScores
                    .Where(umb => umb.MapId == map.Id && umb.Step > map.BestSolveStep)
                    .Include(umb => umb.User)
                    .ToListAsync();

                foreach (var score in bestScoresToRemove)
                {
                    score.User.BestSolvedMapsCount--;
                }

                _dbContext.UserMapBestScores.RemoveRange(bestScoresToRemove);

            }
            else if(step == map.BestSolveStep && (!await _dbContext.UserMapBestScores.AnyAsync(umbs => umbs.UserId == user.Id && umbs.MapId == map.Id)))
            {
                user.BestSolvedMapsCount++;
                _dbContext.UserMapBestScores.Add(new UserMapBestScore
                {
                    UserId = user.Id,
                    MapId = map.Id,
                    Step = step
                });
            }
            if (!await _mapService.IsMapSolvedAsync(user, map))
            {
                _dbContext.UserMapSolveds.Add(new UserMapSolved
                {
                    UserId = user.Id,
                    MapId = map.Id
                });
                map.SolvedCount++;
                user.SolvedMapCount++;
            }
            SiteStatistic siteStatistic = _dbContext.SiteStatistics.FirstOrDefault()!;
            if (siteStatistic != null)
            {
                siteStatistic.MapsSolvedCount++;
            }
            var activeMaps = _dbContext.UserMapActives.Where(uma => uma.UserId == user.Id && uma.MapId == map.Id);
            _dbContext.UserMapActives.RemoveRange(activeMaps);

            await _dbContext.SaveChangesAsync();
        }
        public (bool isValid, int step) ValidateSolution(JsonElement mapContentElement, int size, string targetColor, JsonElement solveProcessJson, int standStep)
        {
            if (solveProcessJson.GetArrayLength() > standStep)
                return (false, -1);
            string[][] map = JsonHelper.ElementToObject<string[][]>(mapContentElement);
            string blockColor = _configuration["GameConfiguration:AllowBlock"] ?? "NoneBlock";
            // 2️ 處理 BFS 步驟
            var steps = solveProcessJson;
            foreach (var step in steps.EnumerateArray())
            {
                int x = step[0].GetInt32();
                int y = step[1].GetInt32();
                string newColor = step[2].GetString() ?? "NonePrintColor";

                // 驗證座標合法性
                if (x < 0 || x >= size || y < 0 || y >= size)
                    return (false, -1);

                // 執行 BFS 將相同顏色區塊塗成 newColor
                string originalColor = map[x][y];
                if (originalColor == newColor || originalColor == blockColor)
                    continue;

                Queue<(int, int)> queue = new Queue<(int, int)>();
                queue.Enqueue((x, y));

                while (queue.Count > 0)
                {
                    var (cx, cy) = queue.Dequeue();
                    if (map[cx][cy] != originalColor)
                        continue;

                    map[cx][cy] = newColor;

                    // 四個方向 BFS
                    foreach (var (dx, dy) in new (int, int)[] { (0, 1), (1, 0), (0, -1), (-1, 0) })
                    {
                        int nx = cx + dx;
                        int ny = cy + dy;
                        if (nx >= 0 && nx < size && ny >= 0 && ny < size && map[nx][ny] == originalColor)
                            queue.Enqueue((nx, ny));
                    }
                }
            }

            // 3️ 檢查是否全部變成 targetColor
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (map[i][j] != targetColor && map[i][j] != blockColor)
                        return (false, -1);
                }
            }

            return (true, steps.GetArrayLength());
        }
    }
}
