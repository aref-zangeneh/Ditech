namespace Presentation.Areas.Admin.Models.Festivals
{
    public partial record AddFestivalItemModel
    {
        #region Ctor

        public AddFestivalItemModel()
        {
            Items = new List<Item>();
        }

        #endregion

        #region Properties
        public int FestivalId { get; set; }
        public ICollection<Item> Items { get; set; }

        #endregion
    }

    public partial record Item
    {
        public int Id { get; set; }
        public bool IsCombination { get; set; }
        public int Price { get; set; }
    }

}
