using System;
using System.Collections.Generic;

namespace ChromaWave.Models;

public partial class SiteStatistic
{
    public int Id { get; set; }

    public int TotalVisits { get; set; }

    public int TotalRegistrations { get; set; }

    public int MapsUploadedCount { get; set; }

    public int MapsSolvedCount { get; set; }

    public int MapsAbandonedCount { get; set; }
}
