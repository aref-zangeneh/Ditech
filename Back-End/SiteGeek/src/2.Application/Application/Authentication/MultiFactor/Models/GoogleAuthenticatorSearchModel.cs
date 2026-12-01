namespace Application.Authentication.MultiFactor.Models
{
    public class GoogleAuthenticatorSearchModel
    {
        public string Email { get; set; }
        public int Page { get; set; } = 1; // Added for paging support
        public int PageSize { get; set; } = 10; // Added for paging support
    }
}