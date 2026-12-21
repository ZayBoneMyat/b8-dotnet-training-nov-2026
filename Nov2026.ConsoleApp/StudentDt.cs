using System;
using System.Collections.Generic;
using System.Text;

namespace Nov2026.ConsoleApp;

    internal class StudentDt
    {
    public int StudentId { get; set; }

    public string StudentName { get; set; } = null!;

    public string Address { get; set; } = null!;

    public DateTime DirthOfBirth { get; set; }

    public string Gender { get; set; } = null!;

    public string MobileNo { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string FartherName { get; set; } = null!;

    public DateTime CreatedDateTime { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime? ModifiedDateTime { get; set; } //nullable

    public string? ModifiedBy { get; set; }

    public bool DeleteFlag { get; set; }
}

