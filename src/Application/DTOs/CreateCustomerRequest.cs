namespace Application.DTOs;

public class CreateCustomerRequest
{
    #region Properties

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Email { get; set; }

    public string PhoneNumber { get; set; }

    public string Signature { get; set; }

    #endregion Properties
}