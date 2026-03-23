namespace Domain.Entities;

public class Customer
{
    #region Public Constructors

    public Customer(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string signature)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        Signature = signature;
        DateCreated = DateTime.UtcNow;
    }

    #endregion Public Constructors

    #region Properties

    public Guid Id { get; private set; }

    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public string Email { get; private set; }

    public string PhoneNumber { get; private set; }

    public DateTime DateCreated { get; private set; }

    public string Signature { get; private set; }

    #endregion Properties
}