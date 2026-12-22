using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RandomMenuProject.Models;

public class FoodItem
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = null!;

    // Stored as string to keep compatibility with existing documents (including legacy values)
    [BsonElement("category")]
    public string CategoryName { get; set; } = FoodCategory.Diversos.ToString();

    [BsonIgnore]
    public FoodCategory Category
    {
        get
        {
            // Legacy values from earlier versions
            if (string.Equals(CategoryName, "Carne", StringComparison.OrdinalIgnoreCase))
            {
                return FoodCategory.CarneVermelha;
            }

            if (string.Equals(CategoryName, "Acompanhamento", StringComparison.OrdinalIgnoreCase))
            {
                return FoodCategory.Diversos;
            }

            return Enum.TryParse<FoodCategory>(CategoryName, true, out var category)
                ? category
                : FoodCategory.Diversos;
        }
        set => CategoryName = value.ToString();
    }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int SelectionCount { get; set; } = 0;
}
