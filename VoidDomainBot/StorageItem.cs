using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace VoidDomainBot
{
    public class StorageItem
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Key { get; set; }
        public object Data { get; set; }
    }
}
