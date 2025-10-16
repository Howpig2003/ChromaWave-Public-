using ChromaWave.Data;
using ChromaWave.Helpers;
using ChromaWave.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite.Query.Internal;
using System.Drawing;
using System.Text.Json;

namespace ChromaWave.Services
{
    public class RankService : BaseService
    {
        public RankService(IConfiguration configuration, AppDbContext dbContext) : base(dbContext)
        {
        }
        public class UserDto
        {
            public int Id { get; set; }

            public string UserName { get; set; } = null!;

            public string DisplayName { get; set; } = null!;

            public int LikeCount { get; set; }

            public int DislikeCount { get; set; }

            public int SolvedMapCount { get; set; }

            public int AbandonedMapCount { get; set; }

            public int BestSolvedMapsCount { get; set; }
            public int Rank { get; set; }

        }
        public async Task<(List<UserDto> Users, int TotalPage, UserDto? CurrentUserDto)> GetUsersByProperty(
             User? currentUser,
             string propertyName = "CreateTime",
             int page = 1,
             int countPerPage = 10,
             bool isDesc = false)
        {
            var query = _dbContext.Users.AsQueryable();

            // 1️ 排序
            query = query.OrderByPropertyName(propertyName, isDesc);

            // 2️ 投影成 UserDto (不包含 Rank)
            var projectedQuery = query.Select(u => new UserDto
            {
                Id = u.Id,
                UserName = u.UserName,
                DisplayName = u.DisplayName,
                LikeCount = u.LikeCount,
                DislikeCount = u.DislikeCount,
                SolvedMapCount = u.SolvedMapCount,
                AbandonedMapCount = u.AbandonedMapCount,
                BestSolvedMapsCount = u.BestSolvedMapsCount
            });

            // 3️ 計算排名
            var listWithRank = await projectedQuery
                .AsNoTracking()
                .ToListAsync();

            for (int i = 0; i < listWithRank.Count; i++)
            {
                listWithRank[i].Rank = i + 1;
            }

            // 4️ 分頁
            var pagedResultList = listWithRank
                .Skip((page - 1) * countPerPage)
                .Take(countPerPage)
                .ToList();

            int totalPage = (int)Math.Ceiling(listWithRank.Count / (double)countPerPage);

            // 5️ 獲取指定 user 的 DTO
            UserDto? currentUserDto = null;
            if (currentUser != null)
            {
                currentUserDto = listWithRank.FirstOrDefault(u => u.Id == currentUser.Id);
            }

            return (pagedResultList, totalPage, currentUserDto);
        }
    }
}
