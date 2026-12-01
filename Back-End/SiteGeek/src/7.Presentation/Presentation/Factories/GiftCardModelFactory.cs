using Application.Catalog.Interfaces;
using Application.Helpers;
using Application.Orders.Interfaces;
using Domain.Entities.Customers;
using Framework.Models.Customer;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using SharedKernel.Extensions.Data;

namespace Presentation.Factories;

public class GiftCardModelFactory : IGiftCardModelFactory
{
    #region fields

    private readonly IGiftCardService _giftCardService;
    private readonly IDateTimeHelper _dateTimeHelper;
    private readonly IPriceFormatter _priceFormatter;

    #endregion

    #region Ctor

    public GiftCardModelFactory(IGiftCardService giftCardService, IDateTimeHelper dateTimeHelper, IPriceFormatter priceFormatter)
    {
        _giftCardService = giftCardService;
        _dateTimeHelper = dateTimeHelper;
        _priceFormatter = priceFormatter;
    }

    #endregion



    public virtual async Task<IList<GiftCardModel>> PrepareGiftCardByCustomerListModelAsync(GiftCardSearchModel searchModel)
    {
        if (searchModel == null)
            throw new ArgumentNullException(nameof(searchModel));

        //get parameters to filter gift cards
        var isActivatedOnly = searchModel.ActivatedId == 0 ? null : searchModel.ActivatedId == 1 ? true : (bool?)false;

        //get gift cards
        var giftCards = await _giftCardService.GetGiftCardByCustomerIdAsync(
            customerId: searchModel.CustomerId,
            activatedId: searchModel.ActivatedId,
            couponCode: searchModel.CouponCode,
            recipientName: searchModel.RecipientName,
            pageIndex: searchModel.Page - 1, pageSize: searchModel.PageSize);

        //prepare list model
        //giftCart list model
        var model = giftCards.SelectAwait(async giftCard =>
        {
            //fill in model values from the entity
            var giftCardModel = giftCard.ToModel<GiftCardModel>();

            //convert dates to the user time
            giftCardModel.CreatedOn = await _dateTimeHelper.ConvertToUserTimeAsync(giftCard.CreatedOnUtc, DateTimeKind.Utc);

            //fill in additional values (not existing in the entity)
            var giftAmount = await _giftCardService.GetGiftCardRemainingAmountAsync(giftCard);
            return giftCardModel;
        });

        return await model.ToListAsync();
    }

    public virtual async Task<IList<GiftCardModel>> PrepareGiftCardByCustomerListModelAsync(Customer customer)
    {
        //get gift cards
        var giftCards = await _giftCardService.GetGiftCardByCustomerIdAsync(customer.Id);
        var model = new List<GiftCardModel>();

        foreach (var item in giftCards)
        {
            var giftAmount = await _giftCardService.GetGiftCardRemainingAmountAsync(item);
            model.Add(new GiftCardModel()
            {
                Amount = await _priceFormatter.FormatPriceAsync(item.Amount, true, false),
                CreatedOn = await _dateTimeHelper.ConvertToUserTimeAsync(item.CreatedOnUtc, DateTimeKind.Utc),
                GiftCardCouponCode = item.GiftCardCouponCode,
                IsGiftCardActivated = item.IsGiftCardActivated,
                RemainingAmount = await _priceFormatter.FormatPriceAsync(giftAmount, true, false)
            });
        }
        ;
        //giftCart list model
        return await model.ToListAsync();
    }
}
