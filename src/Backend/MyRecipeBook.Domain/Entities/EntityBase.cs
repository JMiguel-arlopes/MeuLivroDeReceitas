namespace MyRecipeBook.Domain.Entities;

public class EntityBase 
{
    public long Id { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public bool Activate { get; set; } = true;
}
