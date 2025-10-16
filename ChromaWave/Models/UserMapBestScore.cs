using System;
using System.Collections.Generic;

namespace ChromaWave.Models;

public partial class UserMapBestScore
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int MapId { get; set; }

    public int Step { get; set; }

    public virtual Map Map { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
