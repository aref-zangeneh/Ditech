using Application.Messages.Interfaces;
using Domain.Entities.Messages;
using Domain.Interfaces.Persistence;
using SharedKernel;
using SharedKernel.Extensions.Data;

namespace Application.Messages
{
    /// <summary>
    /// Queued sms service
    /// </summary>
    public partial class QueuedSMSService : IQueuedSMSService
    {
        #region Fields

        private readonly IRepository<QueuedSMS> _queuedSMSRepository;

        #endregion

        #region Ctor

        public QueuedSMSService(IRepository<QueuedSMS> queuedSMSRepository)
        {
            _queuedSMSRepository = queuedSMSRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Inserts a queued sms
        /// </summary>
        /// <param name="queuedSMS">Queued sms</param>        
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task InsertQueuedSMSAsync(QueuedSMS queuedSMS)
        {
            await _queuedSMSRepository.InsertAsync(queuedSMS);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queuedSMSs"></param>
        /// <returns></returns>
        public virtual async Task InsertQueuedSMSAsync(IList<QueuedSMS> queuedSMSs)
        {
            await _queuedSMSRepository.InsertAsync(queuedSMSs);
        }

        /// <summary>
        /// Updates a queued sms
        /// </summary>
        /// <param name="queuedSMS">Queued sms</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task UpdateQueuedSMSAsync(QueuedSMS queuedSMS)
        {
            await _queuedSMSRepository.UpdateAsync(queuedSMS);
        }

        /// <summary>
        /// Deleted a queued sms
        /// </summary>
        /// <param name="queuedSMS">Queued sms</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteQueuedSMSAsync(QueuedSMS queuedSMS)
        {
            await _queuedSMSRepository.DeleteAsync(queuedSMS);
        }

        /// <summary>
        /// Deleted a queued smss
        /// </summary>
        /// <param name="queuedSMSs">Queued smss</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteQueuedSMSsAsync(IList<QueuedSMS> queuedSMSs)
        {
            await _queuedSMSRepository.DeleteAsync(queuedSMSs);
        }

        /// <summary>
        /// Gets a queued sms by identifier
        /// </summary>
        /// <param name="queuedSMSId">Queued sms identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the queued sms
        /// </returns>
        public virtual async Task<QueuedSMS> GetQueuedSMSByIdAsync(int queuedSMSId)
        {
            return await _queuedSMSRepository.GetByIdAsync(queuedSMSId, cache => default);
        }

        /// <summary>
        /// Get queued smss by identifiers
        /// </summary>
        /// <param name="queuedSMSIds">queued sms identifiers</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the queued smss
        /// </returns>
        public virtual async Task<IList<QueuedSMS>> GetQueuedSMSsByIdsAsync(int[] queuedSMSIds)
        {
            return await _queuedSMSRepository.GetByIdsAsync(queuedSMSIds);
        }

        /// <summary>
        /// Gets all queued smss
        /// </summary>
        /// <param name="fromSMS">From SMS</param>
        /// <param name="toSMS">To SMS</param>
        /// <param name="createdFromUtc">Created date from (UTC); null to load all records</param>
        /// <param name="createdToUtc">Created date to (UTC); null to load all records</param>
        /// <param name="loadNotSentItemsOnly">A value indicating whether to load only not sent smss</param>
        /// <param name="loadOnlyItemsToBeSent">A value indicating whether to load only smss for ready to be sent</param>
        /// <param name="maxSendTries">Maximum send tries</param>
        /// <param name="loadNewest">A value indicating whether we should sort queued sms descending; otherwise, ascending.</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms item list
        /// </returns>
        public virtual async Task<IPagedList<QueuedSMS>> SearchSMSsAsync(string fromSMS,
            string toSMS, DateTime? createdFromUtc, DateTime? createdToUtc,
            string fromUser, int pageIndex = 0, int pageSize = int.MaxValue, bool forMarketing = false)
        {
            fromSMS = (fromSMS ?? string.Empty).Trim();
            toSMS = (toSMS ?? string.Empty).Trim();

            var query = _queuedSMSRepository.Table;
            if (!string.IsNullOrEmpty(fromSMS))
                query = query.Where(qe => qe.From.Contains(fromSMS));
            if (forMarketing)
                query = query.Where(qe => qe.From != "system");
            if (!string.IsNullOrEmpty(toSMS))
                query = query.Where(qe => qe.To.Contains(toSMS));
            if (createdFromUtc.HasValue)
                query = query.Where(qe => qe.CreatedOnUtc >= createdFromUtc);
            if (createdToUtc.HasValue)
                query = query.Where(qe => qe.CreatedOnUtc <= createdToUtc);
            if (!string.IsNullOrEmpty(fromUser))
                query = query.Where(qe => qe.From == fromUser);

            query = query.OrderByDescending(qe => qe.CreatedOnUtc);

            var queuedSMSs = await query.ToPagedListAsync(pageIndex, pageSize);

            return queuedSMSs;
        }

        /// <summary>
        /// Deletes already sent smss
        /// </summary>
        /// <param name="createdFromUtc">Created date from (UTC); null to load all records</param>
        /// <param name="createdToUtc">Created date to (UTC); null to load all records</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the number of deleted smss
        /// </returns>
        public virtual async Task<int> DeleteAlreadySentSMSsAsync(DateTime? createdFromUtc, DateTime? createdToUtc)
        {
            var query = _queuedSMSRepository.Table;

            // only sent smss
            query = query.Where(qe => qe.SentOnUtc.HasValue);

            if (createdFromUtc.HasValue)
                query = query.Where(qe => qe.CreatedOnUtc >= createdFromUtc);
            if (createdToUtc.HasValue)
                query = query.Where(qe => qe.CreatedOnUtc <= createdToUtc);

            var smss = query.ToArray();

            await DeleteQueuedSMSsAsync(smss);

            return smss.Length;
        }

        /// <summary>
        /// Delete all queued smss
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteAllSMSsAsync()
        {
            await _queuedSMSRepository.TruncateAsync();
        }

        #endregion
    }
}