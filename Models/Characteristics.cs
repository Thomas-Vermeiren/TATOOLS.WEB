namespace TATOOLS.Web.Models;

public class Characteristic
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string DataType { get; set; } = "String";

    public string? Unit { get; set; }

    public bool IsRequired { get; set; }
}