using System;
using System.Collections.Generic;

namespace KT.DAL.Models;

public partial class PhoneCode
{
    public int Id { get; set; }

    public string Country { get; set; } = null!;

    public string Code { get; set; } = null!;
}
