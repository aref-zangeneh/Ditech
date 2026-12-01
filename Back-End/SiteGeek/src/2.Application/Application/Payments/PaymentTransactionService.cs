using Application.Payments.Interfaces;
using Domain.Defaults;
using Domain.Entities.Payments;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using SharedKernel.Extensions.Data;

namespace Application.Payments;

public class PaymentTransactionService : IPaymentTransactionService
{
    private readonly IRepository<PaymentTransaction> _paymentTransactionrepository;
    private readonly IStaticCacheManager _staticCacheManager;

    public PaymentTransactionService(IRepository<PaymentTransaction> paymentTransactionrepository,
        IStaticCacheManager staticCacheManager)
    {
        _paymentTransactionrepository = paymentTransactionrepository;
        _staticCacheManager = staticCacheManager;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="paymentTransaction"></param>
    /// <returns></returns>
    public virtual async Task InsertAsync(PaymentTransaction paymentTransaction)
    {
        if (paymentTransaction == null)
            throw new ArgumentNullException(nameof(paymentTransaction));

        await _paymentTransactionrepository.InsertAsync(paymentTransaction);
        await ClearCacheAsync();
    }

    public virtual async Task<PaymentTransaction> GetTransactionByIdAsync(int transactionId)
    {
        return await _paymentTransactionrepository.GetByIdAsync(transactionId,
            cache => cache.PrepareKeyForShortTermCache(SiteGeekEntityCacheDefaults<PaymentTransaction>.ByIdCacheKey, transactionId));
    }

    public virtual async Task<IList<PaymentTransaction>> GetTransactionByOrderIdAsync(int orderId)
    {
        if (orderId == 0)
            return null;

        return await _paymentTransactionrepository.Table.Where(x => x.OrderId == orderId).ToListAsync();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public virtual async Task ClearCacheAsync()
    {
        await _staticCacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<PaymentTransaction>.Prefix);
    }

    public async Task UpdateAsync(PaymentTransaction paymentTransaction)
    {
        await _paymentTransactionrepository.UpdateAsync(paymentTransaction);
    }
}