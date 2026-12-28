using System.ComponentModel.DataAnnotations;

namespace UserManagement.Infrastructure.Email;

public enum EmailProvider
{
    Smtp,
    Brevo
}

public sealed class EmailOptions
{
    public const string SectionName = "Email";

    public EmailProvider Provider { get; init; }

    [Required, EmailAddress]
    public string FromAddress { get; init; } = "";

    [Required]
    public string FromName { get; init; } = "";

    [Required, Url]
    public string AppUrl { get; init; } = "";

    public string SmtpHost { get; init; } = "";

    public int SmtpPort { get; init; }

    public string BrevoApiKey { get; init; } = "";
}