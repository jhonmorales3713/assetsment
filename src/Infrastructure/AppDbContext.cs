using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class AppDbContext : DbContext
{
    #region Public Constructors

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    #endregion Public Constructors

    #region Properties

    public DbSet<Customer> Customers => Set<Customer>();

    #endregion Properties
}