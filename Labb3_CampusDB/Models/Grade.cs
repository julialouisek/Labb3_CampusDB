using System;
using System.Collections.Generic;

namespace Labb3_CampusDB.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public int StudentId { get; set; }

    public int SubjectId { get; set; }

    public int SetByStaffId { get; set; }

    public string GradeValue { get; set; } = null!;

    public DateOnly GradeDate { get; set; }

    public virtual Staff SetByStaff { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;

    public virtual Subject Subject { get; set; } = null!;
}
