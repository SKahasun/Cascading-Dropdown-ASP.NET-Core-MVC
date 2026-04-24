using System;
using System.Collections.Generic;

namespace work_01_CascadingDropdown.Models;

public partial class Upazila
{
    public int Id { get; set; }

    public int DistrictId { get; set; }

    public string? Name { get; set; }

    public virtual District District { get; set; } = null!;
}
