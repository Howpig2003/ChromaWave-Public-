using System;
using System.Collections.Generic;

namespace ChromaWave.Models;

public partial class Map
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int AuthorId { get; set; }

    public int Size { get; set; }

    public string ContentJson { get; set; } = null!;

    public string LayoutSignature { get; set; } = null!;

    public string TargetColor { get; set; } = null!;

    public int StandardStep { get; set; }

    public int BestSolveStep { get; set; }

    public string SolveProcessJson { get; set; } = null!;

    public string BestSolveProcessJson { get; set; } = null!;

    public int LikeCount { get; set; }

    public int DislikeCount { get; set; }

    public int SolvedCount { get; set; }

    public int AbandonedCount { get; set; }

    public DateTime? CreateTime { get; set; }

    public virtual User Author { get; set; } = null!;

    public virtual ICollection<UserMapActive> UserMapActives { get; set; } = new List<UserMapActive>();

    public virtual ICollection<UserMapBestScore> UserMapBestScores { get; set; } = new List<UserMapBestScore>();

    public virtual ICollection<UserMapDislike> UserMapDislikes { get; set; } = new List<UserMapDislike>();

    public virtual ICollection<UserMapLike> UserMapLikes { get; set; } = new List<UserMapLike>();

    public virtual ICollection<UserMapSolved> UserMapSolveds { get; set; } = new List<UserMapSolved>();
}
