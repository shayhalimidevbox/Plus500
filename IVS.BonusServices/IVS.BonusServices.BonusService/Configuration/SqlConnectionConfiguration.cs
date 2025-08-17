using System.ComponentModel.DataAnnotations;

namespace IVS.BonusServices.BonusService.Configuration;

public class SqlConnectionConfiguration
{
    [Required]
    public string Server { get; set; } = null!;
    [Required]
    public string Database { get; set; } = null!;
    [Required]
    public string ApplicationName { get; set; } = null!;
    public string SqlServerConnectionString => $@"Server={Server};Database={Database};Integrated Security=True;TrustServerCertificate=True;Application Name={ApplicationName}";
}