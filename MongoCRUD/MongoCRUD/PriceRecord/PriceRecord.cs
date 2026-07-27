using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoCRUD.PriceRecord;

public class PriceRecord
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    public string StorefrontId { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public decimal CurrentPrice { get; set; }
    public DateTime RecordedAt { get; set; }
}