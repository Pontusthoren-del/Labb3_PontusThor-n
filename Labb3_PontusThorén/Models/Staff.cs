using System;
using System.Collections.Generic;

namespace Labb3_PontusThorén.Models;

public partial class Staff
{
    public int StaffId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string PersonNr { get; set; } = null!;

    public int PositionId { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual Position Position { get; set; } = null!;
}
