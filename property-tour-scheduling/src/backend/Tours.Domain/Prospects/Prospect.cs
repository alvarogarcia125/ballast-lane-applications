using Tours.Domain.Helpers;

namespace Tours.Domain.Prospects;

/// <summary>A person touring a property. Belongs to one agent; email is unique per agent.</summary>
public class Prospect
{
    public const int FullNameMaxLength = 150;
    public const int PhoneMaxLength = 30;

    private Prospect()
    {
    }

    public int Id { get; private set; }

    public int AgentId { get; private set; }

    public string FullName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string? Phone { get; private set; }

    public DateTime CreatedAt { get; private set; }

    /// <summary>Creates a prospect for an agent. Name and email are required; the email is normalized.</summary>
    public Prospect(int agentId, string? fullName, string? email, string? phone, DateTime nowUtc)
    {
        AgentId = agentId;
        FullName = TextValidations.Required(fullName, FullNameMaxLength, ProspectErrors.Invalid, "Prospect name");
        Email = EmailAddress.Normalize(email, ProspectErrors.Invalid);
        Phone = NormalizePhone(phone);
        CreatedAt = nowUtc;
    }

    /// <summary>Keeps the prospect's details current when the agent schedules them again.</summary>
    public void UpdateContact(string? fullName, string? phone)
    {
        FullName = TextValidations.Required(fullName, FullNameMaxLength, ProspectErrors.Invalid, "Prospect name");
        Phone = NormalizePhone(phone) ?? Phone;
    }

    private static string? NormalizePhone(string? phone) =>
        TextValidations.Optional(phone, PhoneMaxLength, ProspectErrors.Invalid, "Phone");
}
