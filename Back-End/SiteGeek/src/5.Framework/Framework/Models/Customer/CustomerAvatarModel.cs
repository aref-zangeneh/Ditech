namespace Framework.Models.Customer
{
    public partial record CustomerAvatarModel : BaseSiteGeekModel
    {
        public string AvatarUrl { get; set; }
    }
}