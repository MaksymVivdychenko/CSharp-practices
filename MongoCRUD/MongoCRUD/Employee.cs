using MongoDB.Bson.Serialization.Attributes;

namespace MongoCRUD;

public class Employee
{
    [BsonId]
    [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
    public string Id { get; set; }
    
    public string Name { get; set; }
    
    public string Email { get; set; }
    
    public decimal Salary { get; set; }

    public ICollection<string> Skills { get; set; } = [];
}