using Microsoft.EntityFrameworkCore;

public class CrudOperationContext(DbContextOptions<CrudOperationContext> options) : DbContext(options)
{
    public DbSet<CrudOperation.Models.Product> Product { get; set; } = default!;
}
