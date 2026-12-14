namespace ClinSim.Models;

/// <summary>The signed-in person (get_me in supabase/migrations).</summary>
public sealed class AccountProfile
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public string StudentNumber { get; set; } = "";
    /// <summary>student | instructor | admin. Only the server decides; hiding a button is not security.</summary>
    public string Role { get; set; } = "student";
    public bool InstructorRequested { get; set; }
    public string? LicenceNo { get; set; }
    public string? ConsentVersion { get; set; }
}

public sealed class SignUpForm
{
    public string FullName { get; set; } = "";
    public string StudentNumber { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public bool WantsInstructor { get; set; }
    public bool Consent { get; set; }

    /// <summary>What is missing, or null.</summary>
    public string? Problem() =>
        string.IsNullOrWhiteSpace(FullName) ? "Enter your name."
        : !Email.Contains('@') ? "Enter your school email."
        : Password.Length < 8 ? "Use a password of at least 8 characters."
        : !Consent ? "Read and accept the privacy notice to create an account."
        : null;
}

public sealed class ClassInfo
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Section { get; set; } = "";
    public string Term { get; set; } = "";
    /// <summary>True when the signed-in person teaches it; false when they joined it.</summary>
    public bool Teaching { get; set; }
    public string Instructor { get; set; } = "";
    public bool Archived { get; set; }
    public string? JoinCode { get; set; }
    public int? Students { get; set; }

    public string Subtitle => string.Join(" · ", new[] { Section, Term }.Where(s => s.Length > 0));
}

public sealed class ClassMember
{
    public string Id { get; set; } = "";
    public string FullName { get; set; } = "";
    public string StudentNumber { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime JoinedAt { get; set; }
}

public sealed class UserRow
{
    public string Id { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "student";
    public bool InstructorRequested { get; set; }
    public string? LicenceNo { get; set; }
}
