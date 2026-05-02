using System;
using System.Collections.Generic;

namespace MultiModelDemo.Models;

public partial class Student
{
    public int StuId { get; set; }

    public string StuName { get; set; } = null!;

    public string StuGender { get; set; } = null!;

    public DateOnly StuDob { get; set; }

    public string StuPhone { get; set; } = null!;

    public int? StuCourseId { get; set; }

    public virtual Course? StuCourse { get; set; }
}
