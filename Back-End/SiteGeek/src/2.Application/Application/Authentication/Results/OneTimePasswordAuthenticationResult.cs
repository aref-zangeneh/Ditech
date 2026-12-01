using Domain.Entities.Customers;

namespace Application.Authentication.Results;

public class OneTimePasswordAuthenticationResult
{
    public bool Succeeded { get; set; }
    public bool IsNewCustomer { get; set; }
    public string Message { get; set; }
    public string[] ErrorMessages { get; set; }
    public string RedirectUrl { get; set; }
    public Customer Customer { get; set; }
}

