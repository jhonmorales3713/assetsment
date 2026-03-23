using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces;

public interface ICustomerService
{
    #region Public Methods

    Task<Customer> CreateAsync(CreateCustomerRequest request);

    Task<Customer?> GetByIdAsync(Guid id);

    Task<List<Customer>> GetAllAsync();

    #endregion Public Methods
}