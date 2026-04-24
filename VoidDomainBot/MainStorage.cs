using MongoDB.Driver;

namespace VoidDomainBot
{
    public static class MainStorage
    {
        private static readonly string connectionString = "mongodb+srv://TheVoidDomain:7ghWAPTezSQ1v7VE@tags.foltx.mongodb.net/tags?retryWrites=true&w=majority";

        private static MongoClient client;
        private static IMongoCollection<Tag> tags;
        private static IMongoCollection<StorageItem> storage;

        public static void Init()
        {
            MongoClientSettings settings = MongoClientSettings.FromConnectionString(connectionString);
            client = new MongoClient(settings);
            IMongoDatabase database = client.GetDatabase("tags");
            tags = database.GetCollection<Tag>("collection");
            storage = database.GetCollection<StorageItem>("storage");
        }

        public static Tag GetTag(string name)
        {
            return tags.Find(tag => tag.Name == name).FirstOrDefault();
        }

        public static void PutTag(string name, Tag tag)
        {
            Tag existing = GetTag(name);
            if (existing == null)
            {
                tags.InsertOne(tag);
            }
            else
            {
                tags.ReplaceOne(tag => tag.Name == name, tag);
            }
        }

        public static void DeleteTag(string name)
        {
            tags.DeleteOne(tag => tag.Name == name);
        }

        public static StorageItem GetStorageItem(string key)
        {
            return storage.Find(item => item.Key == key).FirstOrDefault();
        }

        public static void PutStorageItem(string key, StorageItem item)
        {
            StorageItem existing = GetStorageItem(key);
            if (existing == null)
            {
                storage.InsertOne(item);
            }
            else
            {
                storage.ReplaceOne(item => item.Key == key, item);
            }
        }

        public static void DeleteStorageItem(string key)
        {
            storage.DeleteOne(item => item.Key == key);
        }
    }
}
