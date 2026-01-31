using System;
using System.Collections.Generic;

namespace Labb3_CampusDB.Models;

public partial class Class
{
    public int ClassId { get; set; }

    public string ClassName { get; set; } = null!;

    public int MentorStaffId { get; set; }

    public virtual Staff MentorStaff { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
