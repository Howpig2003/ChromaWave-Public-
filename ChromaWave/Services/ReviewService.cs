using ChromaWave.Models;
using ChromaWave.Data;
using Microsoft.EntityFrameworkCore;
namespace ChromaWave.Services
{
    public class ReviewService : BaseService
    {
        public ReviewService(AppDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<string> AddLike(int userId, int mapId)
        {
            string response_message = string.Empty;
            var map = await _dbContext.Maps.FirstOrDefaultAsync(m => m.Id == mapId);
            var author = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == map!.AuthorId);
            var existingLike = await _dbContext.UserMapLikes.FirstOrDefaultAsync(l => l.UserId == userId && l.MapId == mapId);
            var existingDislike = await _dbContext.UserMapDislikes.FirstOrDefaultAsync(d => d.UserId == userId && d.MapId == mapId);
            if (existingLike != null)
            {
                // 已讚，取消讚
                _dbContext.UserMapLikes.Remove(existingLike);
                map!.LikeCount--;
                author!.LikeCount--;
                response_message = "None";
            }
            else
            {
                if (existingDislike != null)
                {
                    // 已踩，先取消踩
                    _dbContext.UserMapDislikes.Remove(existingDislike);
                    map!.DislikeCount--;
                    author!.DislikeCount--;
                }

                // 新增讚
                var newLike = new UserMapLike
                {
                    Id = await _dbContext.UserMapLikes.AnyAsync() ? _dbContext.UserMapLikes.Max(l => l.Id) + 1 : 1,
                    UserId = userId,
                    MapId = mapId
                };
                _dbContext.UserMapLikes.Add(newLike);
                map!.LikeCount++;
                author!.LikeCount++;
                response_message = "Like";
            }
            await _dbContext.SaveChangesAsync();
            return response_message;
        }
        public async Task<string> AddDislike(int userId, int mapId)
        {
            string response_message = string.Empty;
            var map = await _dbContext.Maps.FirstOrDefaultAsync(m => m.Id == mapId);
            var author = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == map!.AuthorId);
            var existingLike = await _dbContext.UserMapLikes.FirstOrDefaultAsync(l => l.UserId == userId && l.MapId == mapId);
            var existingDislike = await _dbContext.UserMapDislikes.FirstOrDefaultAsync(d => d.UserId == userId && d.MapId == mapId);
            if (existingDislike != null)
            {
                // 已踩，取消踩
                _dbContext.UserMapDislikes.Remove(existingDislike);
                map!.DislikeCount--;
                author!.DislikeCount--;
                response_message = "None";
            }
            else
            {
                if (existingLike != null)
                {
                    // 已讚，先取消讚
                    _dbContext.UserMapLikes.Remove(existingLike);
                    map!.LikeCount--;
                    author!.LikeCount--;
                }

                // 新增踩
                var newDislike = new UserMapDislike
                {
                    Id = await _dbContext.UserMapDislikes.AnyAsync() ? _dbContext.UserMapDislikes.Max(d => d.Id) + 1 : 1,
                    UserId = userId,
                    MapId = mapId
                };
                _dbContext.UserMapDislikes.Add(newDislike);
                map!.DislikeCount++;
                author!.DislikeCount++;
                response_message = "Dislike";
            }

            await _dbContext.SaveChangesAsync();
            return response_message;
        }
    }
}
