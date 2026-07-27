namespace MongoCRUD.PriceRecord;

public interface IPriceRecordRepository
{
    // 1. Insert a new price record
    Task AddRecordAsync(PriceRecord record);

    // 2. Retrieve all price records for a specific ISBN
    Task<IEnumerable<PriceRecord>> GetHistoryByIsbnAsync(string isbn);

    // 3. Retrieve the absolute latest price record for a specific storefront and ISBN
    Task<PriceRecord?> GetLatestPriceAsync(string storefrontId, string isbn);
    
    // 1. Full document replacement for a specific record
    Task UpdateRecordAsync(PriceRecord record);

    // 2. Partial bulk update: updates all records matching a Storefront ID to a new Storefront ID
    Task UpdateStorefrontIdAsync(string oldStorefrontId, string newStorefrontId);

    // 4. Delete all records older than a specific date (useful for data cleanup)
    Task DeleteRecordsOlderThanAsync(DateTime cutoffDate);
}