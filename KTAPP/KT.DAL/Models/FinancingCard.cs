using System;
using System.Collections.Generic;

namespace KT.DAL.Models;

public partial class FinancingCard
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string ImageUrl { get; set; } = null!;
}
