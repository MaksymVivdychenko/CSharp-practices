using MongoCRUD.PriceRecord;
using MongoDB.Driver;

MongoClient client = new MongoClient("mongodb://localhost:27017");
var db = client.GetDatabase("Company");

IPriceRecordRepository priceRecordRepo = new PriceRecordRepository(db);

Console.WriteLine("Adding a new price record...");
var newRecord = new PriceRecord
{
    StorefrontId = "Store-A",
    Isbn = "123-4567890123",
    CurrentPrice = 29.99m,
    RecordedAt = DateTime.UtcNow
};
await priceRecordRepo.AddRecordAsync(newRecord);
Console.WriteLine("Record added successfully.");

Console.WriteLine("\nRetrieving history for ISBN '123-4567890123'...");
var history = await priceRecordRepo.GetHistoryByIsbnAsync("123-4567890123");
foreach (var record in history)
{
    Console.WriteLine($"Store: {record.StorefrontId}, Price: {record.CurrentPrice}, Date: {record.RecordedAt}");
}

Console.WriteLine("\nRetrieving latest price for Store-A and ISBN '123-4567890123'...");
var latest = await priceRecordRepo.GetLatestPriceAsync("Store-A", "123-4567890123");
if (latest != null)
{
    Console.WriteLine($"Latest Price: {latest.CurrentPrice}");
    
    Console.WriteLine("\nUpdating the price to 24.99...");
    latest.CurrentPrice = 24.99m;
    await priceRecordRepo.UpdateRecordAsync(latest);
    Console.WriteLine("Record updated.");
}

Console.WriteLine("\nUpdating storefront ID from 'Store-A' to 'Store-B'...");
await priceRecordRepo.UpdateStorefrontIdAsync("Store-A", "Store-B");
Console.WriteLine("Storefront updated.");

Console.WriteLine("\nDeleting old records...");
await priceRecordRepo.DeleteRecordsOlderThanAsync(DateTime.UtcNow.AddDays(-30));
Console.WriteLine("Cleanup complete.");