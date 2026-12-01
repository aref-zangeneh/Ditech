using Domain.Entities.Customers;
using Framework.Models.Customer;

namespace Presentation.Factories
{
    public interface IGiftCardModelFactory
    {
        Task<IList<GiftCardModel>> PrepareGiftCardByCustomerListModelAsync(GiftCardSearchModel searchModel);
        Task<IList<GiftCardModel>> PrepareGiftCardByCustomerListModelAsync(Customer customer);
    }
}
