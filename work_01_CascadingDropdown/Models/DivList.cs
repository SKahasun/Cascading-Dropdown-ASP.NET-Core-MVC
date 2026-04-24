using System;
using System.Collections.Generic;

namespace work_01_CascadingDropdown.Models;

public partial class DivList
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<District> Districts { get; set; } = new List<District>();
}
