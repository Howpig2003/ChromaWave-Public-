using System;
using System.Collections.Generic;

namespace ChromaWave.Models;

public partial class UserMapDislike
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int MapId { get; set; }

    public virtual Map Map { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
