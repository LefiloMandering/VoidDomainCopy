using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace VoidDomainBot
{
    public class Tag
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Name { get; set; }
        public ulong OwnerID { get; set; }
        public string Content { get; set; }

        public Tag(string name, ulong ownerId, string content)
        {
            Name = name;
            OwnerID = ownerId;
            Content = content;
        }
    }
}