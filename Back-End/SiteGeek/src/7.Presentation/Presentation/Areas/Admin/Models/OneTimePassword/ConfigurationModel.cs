namespace Presentation.Areas.Admin.Models.OneTimePassword
{
    public class ConfigurationModel
    {
        public string APIKey { get; set; }
        public string TemplateName { get; set; }
        public int CodeValidationTimeout { get; set; }
        public int CodeLength { get; set; }
        public bool TestMode { get; set; }
        public string TestCode { get; set; }
        public string CustomerRegistrationEmailDomain { get; set; }
    }
}