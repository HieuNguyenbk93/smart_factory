namespace SmartFactory.Core.Entities;

public class Site
{
  public int Id { get; set; }
  public required string Code { get; set; }
  public required string Name { get; set; }
  public bool IsDelete { get; set; } = false;
  public required int CreatedBy { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public int? UpdatedBy { get; set; }
  public DateTime? UpdatedAt { get; set; }
}
