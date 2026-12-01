using Domain.Entities.Payments;

namespace Application.Payments.Interfaces;

/// <summary>
/// Service interface for handling payment transactions
/// </summary>
public partial interface IPaymentTransactionService
{
    /// <summary>
    /// Inserts a new payment transaction record.
    /// </summary>
    /// <param name="festival">The payment transaction to insert.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertAsync(PaymentTransaction festival);

    /// <summary>
    /// Updates an existing payment transaction record.
    /// </summary>
    /// <param name="festival">The payment transaction to update.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateAsync(PaymentTransaction festival);

    /// <summary>
    /// Retrieves a payment transaction by its unique identifier.
    /// </summary>
    /// <param name="transactionId">The identifier of the payment transaction.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the payment transaction if found.
    /// </returns>
    Task<PaymentTransaction> GetTransactionByIdAsync(int transactionId);

    /// <summary>
    /// Retrieves a list of payment transactions associated with a specific order.
    /// </summary>
    /// <param name="orderId">The identifier of the order.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains a list of related payment transactions.
    /// </returns>
    Task<IList<PaymentTransaction>> GetTransactionByOrderIdAsync(int orderId);
}