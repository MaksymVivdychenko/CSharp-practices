using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace MongoCRUD.PriceRecord;

public class PriceRecordRepository(IMongoDatabase database) : IPriceRecordRepository
{
    private readonly IMongoCollection<PriceRecord> _priceRecords = database.GetCollection<PriceRecord>("price_records");

    public async Task AddRecordAsync(PriceRecord record)
    {
        await _priceRecords.InsertOneAsync(record);
    }

    public async Task<IEnumerable<PriceRecord>> GetHistoryByIsbnAsync(string isbn)
    {
        return await _priceRecords.AsQueryable().Where(r => r.Isbn == isbn).ToListAsync();
    }

    public async Task<PriceRecord?> GetLatestPriceAsync(string storefrontId, string isbn)
    {
        return await _priceRecords.AsQueryable().Where(r => r.StorefrontId == storefrontId && r.Isbn == isbn)
            .OrderByDescending(r => r.RecordedAt).FirstOrDefaultAsync();
    }

    public async Task UpdateRecordAsync(PriceRecord record)
    {
        await _priceRecords.ReplaceOneAsync(r => r.Id == record.Id, record);
    }

    public async Task UpdateStorefrontIdAsync(string oldStorefrontId, string newStorefrontId)
    {
        var updateDefinition = Builders<PriceRecord>.Update.Set(r => r.StorefrontId, newStorefrontId);
        await _priceRecords.UpdateManyAsync(r => r.StorefrontId == oldStorefrontId, updateDefinition);
    }

    public async Task DeleteRecordsOlderThanAsync(DateTime cutoffDate)
    {
        await _priceRecords.DeleteManyAsync(r => r.RecordedAt < cutoffDate);
    }
}