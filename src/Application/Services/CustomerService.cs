using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class CustomerService : ICustomerService
{
    #region Fields

    private readonly ICustomerRepository _repository;

    #endregion Fields

    #region Public Constructors

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    #endregion Public Constructors

    #region Public Methods

    public async Task<Customer> CreateAsync(CreateCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ArgumentException("Email is required");

        var customer = new Customer(
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber,
            request.Signature
        );

        await _repository.AddAsync(customer);

        return customer;
    }

    public Task<Customer?> GetByIdAsync(Guid id)
    {
        return _repository.GetByIdAsync(id);
    }

    public Task<List<Customer>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    #endregion Public Methods
}