using System;
using System.Collections.Generic;

namespace ChromaWave.Models;

public partial class User
{
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string PasswordSalt { get; set; } = null!;

    public int LikeCount { get; set; }

    public int DislikeCount { get; set; }

    public int ActiveMapCount { get; set; }

    public int SolvedMapCount { get; set; }

    public int AbandonedMapCount { get; set; }

    public int BestSolvedMapsCount { get; set; }

    public DateTime CreateTime { get; set; }

    public DateTime LastLoginTime { get; set; }

    public string? RefreshToken { get; set; }

    public DateTime? RefreshTokenExpiresAt { get; set; }

    public virtual ICollection<Map> Maps { get; set; } = new List<Map>();

    public virtual ICollection<UserMapActive> UserMapActives { get; set; } = new List<UserMapActive>();

    public virtual ICollection<UserMapBestScore> UserMapBestScores { get; set; } = new List<UserMapBestScore>();

    public virtual ICollection<UserMapDislike> UserMapDislikes { get; set; } = new List<UserMapDislike>();

    public virtual ICollection<UserMapLike> UserMapLikes { get; set; } = new List<UserMapLike>();

    public virtual ICollection<UserMapSolved> UserMapSolveds { get; set; } = new List<UserMapSolved>();
}
