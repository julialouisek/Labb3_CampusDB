using System;
using System.Collections.Generic;

namespace Labb3_CampusDB.Models;

public partial class Subject
{
    public int SubjectId { get; set; }

    public string SubjectName { get; set; } = null!;

    public bool Isactive { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
