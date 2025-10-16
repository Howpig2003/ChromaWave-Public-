using ChromaWave.Data;
using ChromaWave.Helpers;
using ChromaWave.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite.Query.Internal;
using System.Drawing;
using System.Text.Json;
namespace ChromaWave.Services;
public class MapService : BaseService
{
    protected readonly IConfiguration _configuration;
    public MapService(IConfiguration configuration, AppDbContext dbContext) : base(dbContext)
    {
        _configuration = configuration;
    }
    public async Task<bool> IsMapActiveForPlayerAsync(User? user, Map? map)
    {
        if (user == null || map == null)
        {
            return false;
        }
        return await _dbContext.UserMapActives.AnyAsync(uma => uma.UserId == user.Id && uma.MapId == map.Id);
    }
    public async Task<bool> IsMapExistAsync(int mapId)
    {
        return await _dbContext.Maps.FirstOrDefaultAsync(m => m.Id == mapId) != null;
    }
    public async Task<bool> IsMapSolvedAsync(User? user, Map? map)
    {
        if (user == null || map == null)
        {
            return false;
        }
        return await _dbContext.UserMapSolveds.AnyAsync(ums => ums.UserId == user.Id && ums.MapId == map.Id);
    }
    private bool IsValidColor(string color)
    {
        var colors = _configuration.GetSection("GameConfiguration:AllowColor").Get<string[]>();
        return colors!.Contains(color);
    }
    private bool IsValidBlock(string color)
    {
        return _configuration["GameConfiguration:AllowBlock"] == color;
    }
    //private string[,] ConvertMapContentToArray(JsonElement mapContentElement, int size)
    //{
    //    string[,] map = new string[size, size];
    //    var root = mapContentElement;

    //    for (int i = 0; i < size; i++)
    //    {
    //        var row = root[i];
    //        for (int j = 0; j < size; j++)
    //        {
    //            map[i, j] = row[j].GetString() ?? "NoneExpectColor";
    //        }
    //    }
    //    return map;
    //}
    public bool IsValidColorInMap(JsonElement mapContentElement, int size)
    {
        bool hasColor = false;
        string[][] map = JsonHelper.ElementToObject<string[][]>(mapContentElement);
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                string color = map[i][j];
                if(hasColor == false && IsValidColor(color))
                {
                    hasColor = true;
                }
                if (!IsValidColor(color) && !IsValidBlock(color))
                {
                    return false;
                }
            }
        }
        if (!hasColor) return false;
        return true;
    }
    public bool IsValidColorInSolution(JsonElement solveProcessJson)
    {
        var steps = solveProcessJson;
        foreach (var step in steps.EnumerateArray())
        {
            string color = step[2].GetString() ?? "NonePrintColor";
            if(!IsValidColor(color))
            {
                return false;
            }
        }
        return true;
    }
    public async Task<bool> HasSameMapExsist(string layoutSignature)
    {
        return await _dbContext.Maps.AnyAsync(m => m.LayoutSignature == layoutSignature);
    }
    public string GenerateLayoutSignature(JsonElement mapContentElement, int size, string targetColor)
    {
        string blockColor = _configuration["GameConfiguration:AllowBlock"] ?? "NoneBlock";
        string[][] map = JsonHelper.ElementToObject<string[][]>(mapContentElement);
        int[][] layoutSignature = new int[size][];
        for (int i = 0; i < size; i++){ layoutSignature[i] = new int[size]; }
        var colorMapSet = new Dictionary<string, int>();
        int colorNum = 0;
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                string color = map[i][j];
                if (color == targetColor)
                {
                    layoutSignature[i][j] = -1;
                    continue;
                }
                else if (color == blockColor)
                {
                    layoutSignature[i][j] = -2;
                    continue;
                }
                if (!colorMapSet.ContainsKey(color))
                {
                    colorMapSet[color] = colorNum++;
                }
                layoutSignature[i][j] = colorMapSet[color];
            }
        }
        return JsonHelper.ObjectToString<int[][]>(layoutSignature);
    }
    /// <summary>
    /// 驗證關卡 BFS 步驟是否可以完成
    /// </summary>
    /// <param name="mapJsonDocument">size*size 的二維字串陣列 JSON</param>
    /// <param name="size">關卡大小</param>
    /// <param name="targetColor">目標顏色</param>
    /// <param name="solveProcessJson">BFS 步驟，每行[x,y,color]</param>
    /// <returns>bool 表示是否能完成關卡</returns>
    public (bool isValid, int step) ValidateMapAndSolution(JsonElement mapContentElement, int size, string targetColor, JsonElement solveProcessJson)
    {
        if (size < 5 || size > 20) return (false, -1);
        string[][] map = JsonHelper.ElementToObject<string[][]>(mapContentElement);
        string blockColor = _configuration["GameConfiguration:AllowBlock"] ?? "NoneBlock";
        int targetCount = 0;
        int blockCount = 0;
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                if (map[i][j] == targetColor) targetCount += 1;
                if (map[i][j] == blockColor) blockCount += 1;
            }
        }
        if(targetCount == size*size-blockCount) return (false, -1);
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
    
    public async Task<(bool, string message)> CreateMapAsync(User author, JsonElement mapInfoJsonElement, string layoutSignature, int bestStep)
    {
        try
        {
            // 將 JSON 轉成字串存到資料庫
            string name = mapInfoJsonElement.GetProperty("name").GetString() ?? "Untitled";
            string contentJson = mapInfoJsonElement.GetProperty("contentJson").GetRawText();
            string targetColor = mapInfoJsonElement.GetProperty("targetColor").GetString()!;
            string solveProcessJson = mapInfoJsonElement.GetProperty("solveProcessJson").GetRawText();
            int standStep = mapInfoJsonElement.GetProperty("standardStep").GetInt32()!;
            int size = mapInfoJsonElement.GetProperty("size").GetInt32()!;
            standStep = int.Min(standStep, 400);
            var map = new Map
            {
                Name = name,
                Author = author,
                Size = size,
                ContentJson = contentJson,
                LayoutSignature = layoutSignature,
                StandardStep = standStep,
                BestSolveStep = bestStep,
                TargetColor = targetColor, // 可在外部設定或先留空
                SolveProcessJson = solveProcessJson,
                BestSolveProcessJson = solveProcessJson,
                LikeCount = 0,
                DislikeCount = 0,
                SolvedCount = 0,
                AbandonedCount = 0,
                CreateTime = DateTime.UtcNow
            };
            //best score
            
            // 加入 DbContext
            _dbContext.Maps.Add(map);
            await _dbContext.SaveChangesAsync();
            author.BestSolvedMapsCount++;
            _dbContext.UserMapBestScores.Add(new UserMapBestScore
            {
                UserId = author.Id,
                MapId = map.Id,
                Step = bestStep
            });
            if (map.Name == "Untitled" || map.Name == "")
            {
                // 如果沒有提供名稱，則自動生成一個名稱
                map.Name = $"Map {map.Id}";
            }
            await _dbContext.SaveChangesAsync();
            return (true, "");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }

    }
    public async Task<bool> DeleteMapAsync(User user, int mapId)
    {
        Map? map = await _dbContext.Maps.Include(m => m.Author).FirstOrDefaultAsync(map => map.Id == mapId);
        if (map == null || map.Author.Id != user.Id) return false;
        _dbContext.Remove(map);
        await _dbContext.SaveChangesAsync();
        return true;
    }
    public async Task<bool> UpdateMapAsync(User user, JsonElement mapInfoJsonElement, int mapId, string layoutSignature,int bestStep)
    {
        Map? map = await _dbContext.Maps.FirstOrDefaultAsync(map => map.Id == mapId);
        if (map == null) return false;
        string name = mapInfoJsonElement.GetProperty("name").GetString() ?? "Untitled";
        string contentJson = mapInfoJsonElement.GetProperty("contentJson").GetRawText();
        string targetColor = mapInfoJsonElement.GetProperty("targetColor").GetString()!;
        string solveProcessJson = mapInfoJsonElement.GetProperty("solveProcessJson").GetRawText();
        int standStep = mapInfoJsonElement.GetProperty("standardStep").GetInt32()!;
        int size = mapInfoJsonElement.GetProperty("size").GetInt32()!;
        map.Name = mapInfoJsonElement.GetProperty("name").GetString() ?? "Untitled";
        map.ContentJson = mapInfoJsonElement.GetProperty("contentJson").GetRawText();
        map.TargetColor = mapInfoJsonElement.GetProperty("targetColor").GetString()!;
        map.SolveProcessJson = mapInfoJsonElement.GetProperty("solveProcessJson").GetRawText();
        map.StandardStep = mapInfoJsonElement.GetProperty("standardStep").GetInt32()!;
        map.Size = mapInfoJsonElement.GetProperty("size").GetInt32()!;
        map.LayoutSignature = layoutSignature;
        map.BestSolveStep = bestStep;
        map.BestSolveProcessJson = map.SolveProcessJson;

        // 如果這些要重設
        map.LikeCount = 0;
        map.DislikeCount = 0;
        map.SolvedCount = 0;
        map.AbandonedCount = 0;
        map.CreateTime = DateTime.UtcNow;
        var deletedUserMapBestScores = _dbContext.UserMapBestScores.Where(umb => umb.MapId == mapId);
        _dbContext.UserMapBestScores.RemoveRange(deletedUserMapBestScores);
        var deletedUserMapSolved = _dbContext.UserMapSolveds.Where(ums => ums.MapId == mapId);
        _dbContext.UserMapSolveds.RemoveRange(deletedUserMapSolved);
        var deletedUserMapActives = _dbContext.UserMapActives.Where(uma => uma.MapId == mapId);
        _dbContext.UserMapActives.RemoveRange(deletedUserMapActives);

        await _dbContext.SaveChangesAsync();
        if (map.Name == "Untitled" || map.Name == "")
        {
            // 如果沒有提供名稱，則自動生成一個名稱
            map.Name = $"Map {map.Id}";
            await _dbContext.SaveChangesAsync();
        }
        return true;
    }
    public async Task<MapDto?> GetMapInfoAsync(User? user,int mapId)
    {
        Map? map = await _dbContext.Maps.Include(m => m.Author).FirstOrDefaultAsync(m => m.Id == mapId);
        if (map == null) return null;
        var mapInfo = new MapDto
        {
            Id = map.Id,
            Name = map.Name,
            AuthorId = map.Author.Id,
            AuthorDisplayName = map.Author.DisplayName,
            Size = map.Size,
            ContentJson = map.ContentJson,
            TargetColor = map.TargetColor,
            StandardStep = map.StandardStep,
            BestSolveStep = map.BestSolveStep,
            LikeCount = map.LikeCount,
            DislikeCount = map.DislikeCount,
            SolvedCount = map.SolvedCount,
            AbandonedCount = map.AbandonedCount,
            CreateTime = map.CreateTime
        };
        if(user != null)
        {
            if (await _dbContext.UserMapLikes.AnyAsync(uml => uml.UserId == user!.Id && uml.MapId == map.Id))
                mapInfo.LikeStatus = "Like";
            else if (await _dbContext.UserMapDislikes.AnyAsync(uml => uml.UserId == user!.Id && uml.MapId == map.Id))
                mapInfo.LikeStatus = "Dislike";
        }
        return mapInfo;
    }
    public class MapDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "Map";
        public int AuthorId { get; set; }
        public string AuthorDisplayName { get; set; } = "";
        public int Size { get; set; }
        public string ContentJson { get; set; } = "";
        public string TargetColor { get; set; } = "";
        public int StandardStep { get; set; }
        public int BestSolveStep { get; set; }
        public int LikeCount { get; set; }
        public int DislikeCount { get; set; }
        public int SolvedCount { get; set; }
        public int AbandonedCount { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsSolved { get; set; } = false;
        public bool IsSelfCreated { get; set; } = false;

        public string LikeStatus { get; set; } = "None";
        public DateTime? CreateTime { get; set; }
    }
    public async Task<(List<MapDto>, int)> GetMapsByProperty(User? user, string propertyName = "CreateTime", int page = 1, int countPerPage = 10, bool isDesc = false)
    {
        var query = _dbContext.Maps.Include(m => m.Author).AsQueryable();

        // 1️ 先排序（Map 實體）
        query = query.OrderByPropertyName(propertyName, isDesc);

        // 2️ 再投影成匿名型別
        var projected = query.Select(map => new MapDto
        {
            Id = map.Id,
            Name = map.Name,
            AuthorId = map.Author.Id,
            AuthorDisplayName = map.Author.DisplayName,
            Size = map.Size,
            ContentJson = map.ContentJson,
            TargetColor = map.TargetColor,
            StandardStep = map.StandardStep,
            BestSolveStep = map.BestSolveStep,
            LikeCount = map.LikeCount,
            DislikeCount = map.DislikeCount,
            SolvedCount = map.SolvedCount,
            AbandonedCount = map.AbandonedCount,
            CreateTime = map.CreateTime

        });

        var (pagedResult, totalPage) = projected.Paginate(page, countPerPage);
        var pagedResultList = await pagedResult.ToListAsync();
        foreach (var item in pagedResultList)
        {
            var map = await _dbContext.Maps.FindAsync(item.Id); // 或者用 mapEntities 本身的 Map 實體
            if (user == null || map == null)
            {
                continue;
            }
            item.IsActive = await IsMapActiveForPlayerAsync(user, map);
            item.IsSolved = await IsMapSolvedAsync(user, map);
            item.IsSelfCreated = user?.Id == item.AuthorId;
            if (await _dbContext.UserMapLikes.AnyAsync(uml => uml.UserId == user!.Id && uml.MapId == map.Id))
                item.LikeStatus = "Like";
            else if (await _dbContext.UserMapDislikes.AnyAsync(uml => uml.UserId == user!.Id && uml.MapId == map.Id))
                item.LikeStatus = "Dislike";
        }
        return (pagedResultList, totalPage);

    }
    public async Task<(List<MapDto>, int)> GetMyMapsByProperty(User user, string propertyName = "CreateTime", int page = 1, int countPerPage = 10, bool isDesc = false)
    {
        var query = _dbContext.Maps.Include(m => m.Author).Where(m => m.AuthorId == user.Id).AsQueryable();

        // 1️ 先排序（Map 實體）
        query = query.OrderByPropertyName(propertyName, isDesc);

        // 2️ 再投影成匿名型別
        var projected = query.Select(map => new MapDto
        {
            Id = map.Id,
            Name = map.Name,
            AuthorId = map.Author.Id,
            AuthorDisplayName = map.Author.DisplayName,
            Size = map.Size,
            ContentJson = map.ContentJson,
            TargetColor = map.TargetColor,
            StandardStep = map.StandardStep,
            BestSolveStep = map.BestSolveStep,
            LikeCount = map.LikeCount,
            DislikeCount = map.DislikeCount,
            SolvedCount = map.SolvedCount,
            AbandonedCount = map.AbandonedCount,
            CreateTime = map.CreateTime

        });

        var (pagedResult, totalPage) = projected.Paginate(page, countPerPage);
        var pagedResultList = await pagedResult.ToListAsync();
        foreach (var item in pagedResultList)
        {
            var map = await _dbContext.Maps.FindAsync(item.Id); // 或者用 mapEntities 本身的 Map 實體
            if (user == null || map == null)
            {
                continue;
            }
            item.IsActive = await IsMapActiveForPlayerAsync(user, map);
            item.IsSolved = await IsMapSolvedAsync(user, map);
            item.IsSelfCreated = user?.Id == item.AuthorId;
            if (await _dbContext.UserMapLikes.AnyAsync(uml => uml.UserId == user!.Id && uml.MapId == map.Id))
                item.LikeStatus = "Like";
            else if (await _dbContext.UserMapDislikes.AnyAsync(uml => uml.UserId == user!.Id && uml.MapId == map.Id))
                item.LikeStatus = "Dislike";
        }
        return (pagedResultList, totalPage);

    }
    public async Task<(List<MapDto>, int)> GetMyActivedMapsByProperty(User user, string propertyName = "CreateTime", int page = 1, int countPerPage = 10, bool isDesc = false)
    {
        var query = _dbContext.Maps
            .Include(m => m.Author)
            .Where(m => m.UserMapActives.Any(uma => uma.UserId == user.Id));

        // 1️ 先排序（Map 實體）
        query = query.OrderByPropertyName(propertyName, isDesc);

        // 2️ 再投影成匿名型別
        var projected = query.Select(map => new MapDto
        {
            Id = map.Id,
            Name = map.Name,
            AuthorId = map.Author.Id,
            AuthorDisplayName = map.Author.DisplayName,
            Size = map.Size,
            ContentJson = map.ContentJson,
            TargetColor = map.TargetColor,
            StandardStep = map.StandardStep,
            BestSolveStep = map.BestSolveStep,
            LikeCount = map.LikeCount,
            DislikeCount = map.DislikeCount,
            SolvedCount = map.SolvedCount,
            AbandonedCount = map.AbandonedCount,
            CreateTime = map.CreateTime

        });

        var (pagedResult, totalPage) = projected.Paginate(page, countPerPage);
        var pagedResultList = await pagedResult.ToListAsync();
        foreach (var item in pagedResultList)
        {
            var map = await _dbContext.Maps.FindAsync(item.Id); // 或者用 mapEntities 本身的 Map 實體
            if (user == null || map == null)
            {
                continue;
            }
            item.IsActive = await IsMapActiveForPlayerAsync(user, map);
            item.IsSolved = await IsMapSolvedAsync(user, map);
            item.IsSelfCreated = user?.Id == item.AuthorId;
            if (await _dbContext.UserMapLikes.AnyAsync(uml => uml.UserId == user!.Id && uml.MapId == map.Id))
                item.LikeStatus = "Like";
            else if (await _dbContext.UserMapDislikes.AnyAsync(uml => uml.UserId == user!.Id && uml.MapId == map.Id))
                item.LikeStatus = "Dislike";
        }
        return (pagedResultList, totalPage);

    }
}
