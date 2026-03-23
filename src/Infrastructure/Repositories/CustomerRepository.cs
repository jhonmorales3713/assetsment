using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    #region Fields

    private readonly AppDbContext _context;

    #endregion Fields

    #region Public Constructors

    public CustomerRepository(AppDbContext context)
    {
        _context = context;
    }

    #endregion Public Constructors

    #region Public Methods

    public async Task AddAsync(Customer customer)
    {
        await _context.Customers.AddAsync(customer);
        await _context.SaveChangesAsync();
    }

    public Task<Customer?> GetByIdAsync(Guid id)
    {
        return _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<List<Customer>> GetAllAsync()
    {
        return _context.Customers.ToListAsync();
    }

    #endregion Public Methods
}