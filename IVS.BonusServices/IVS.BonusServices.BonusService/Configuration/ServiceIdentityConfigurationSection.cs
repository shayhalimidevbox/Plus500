using System.ComponentModel.DataAnnotations;

namespace IVS.BonusServices.BonusService.Configuration;

public class ServiceIdentityConfigurationSection : System.Configuration.ConfigurationSection
{
}

public class ServiceIdentityOptions
{
    public const string SectionName = "ServiceIdentity";

    [Required]
    public string IdentityNamespace { get; set; } = null!;

    [Required]
    public string IdentityName { get; set; } = null!;

    public string ServiceIdentity => $"{IdentityNamespace}.{IdentityName}";

    public string? Version { get; set; }

    public string? CommitID { get; set; }
}