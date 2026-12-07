using System.ComponentModel.DataAnnotations;

namespace TATOOLS.Web.Models;

public class Workspace
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}