using System;
using System.Collections.Generic;

namespace work_01_CascadingDropdown.Models;

public partial class District
{
    public int Id { get; set; }

    public int DivListId { get; set; }

    public string? Name { get; set; }

    public virtual DivList DivList { get; set; } = null!;

    public virtual ICollection<Upazila> Upazilas { get; set; } = new List<Upazila>();
}
