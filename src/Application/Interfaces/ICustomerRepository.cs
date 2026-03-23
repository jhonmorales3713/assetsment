using Domain.Entities;

namespace Application.Interfaces;

public interface ICustomerRepository
{
    #region Public Methods

    Task AddAsync(Customer customer);

    Task<Customer?> GetByIdAsync(Guid id);

    Task<List<Customer>> GetAllAsync();

    #endregion Public Methods
}