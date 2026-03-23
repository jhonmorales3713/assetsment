using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Moq;

public class CustomerServiceTests
{
    #region Public Methods

    [Fact]
    public async Task CreateAsync_ShouldReturnCustomer_WhenValidRequest()
    {
        var mockRepo = new Mock<ICustomerRepository>();
        mockRepo.Setup(r => r.AddAsync(It.IsAny<Customer>())).Returns(Task.CompletedTask);

        var service = new CustomerService(mockRepo.Object);

        var request = new CreateCustomerRequest
        {
            FirstName = "Alice",
            LastName = "Smith",
            Email = "alice@example.com",
            PhoneNumber = "1234567890",
            Signature = "data:image/png;base64,abc123"
        };

        var result = await service.CreateAsync(request);

        Assert.NotNull(result);
        Assert.Equal("Alice", result.FirstName);
        Assert.Equal("Smith", result.LastName);
        Assert.Equal("alice@example.com", result.Email);
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Customer>()), Times.Once);
    }

    #endregion Public Methods
}