using Discord.Commands;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace VoidDomainBot
{
    public class LuaBindings
    {
        public readonly MethodBase PrintMethod;
        public readonly MethodBase GetInputMethod;
        public readonly MethodBase GetMentionMethod;
        public readonly MethodBase GetIdMethod;
        public readonly MethodBase StorageGetMethod;
        public readonly MethodBase StoragePutMethod;
        public readonly MethodBase StorageDeleteMethod;

        private StringBuilder stringBuilder = new StringBuilder();

        private string input;
        private SocketCommandContext context;

        public LuaBindings(string input, SocketCommandContext context)
        {
            PrintMethod = typeof(LuaBindings).GetMethod("Print", BindingFlags.NonPublic | BindingFlags.Instance);
            GetInputMethod = typeof(LuaBindings).GetMethod("GetInput", BindingFlags.NonPublic | BindingFlags.Instance);
            GetMentionMethod = typeof(LuaBindings).GetMethod("GetMention", BindingFlags.NonPublic | BindingFlags.Instance);
            GetIdMethod = typeof(LuaBindings).GetMethod("GetId", BindingFlags.NonPublic | BindingFlags.Instance);
            StorageGetMethod = typeof(LuaBindings).GetMethod("StorageGet", BindingFlags.NonPublic | BindingFlags.Instance);
            StoragePutMethod = typeof(LuaBindings).GetMethod("StoragePut", BindingFlags.NonPublic | BindingFlags.Instance);
            StorageDeleteMethod = typeof(LuaBindings).GetMethod("StorageDelete", BindingFlags.NonPublic | BindingFlags.Instance);
            this.input = input;
            this.context = context;
        }

        private void Print(object msg)
        {
            stringBuilder.Append(msg);
        }

        private string GetInput()
        {
            return input;
        }

        private string GetMention()
        {
            return context.User.Mention;
        }

        private ulong GetId()
        {
            return context.User.Id;
        }

        private object StorageGet(string key)
        {
            StorageItem item = MainStorage.GetStorageItem(key);
            if (item != null)
            {
                return item.Data;
            }

            throw new Exception($"The key {key} does not exist!");
        }

        private void StoragePut(string key, object value)
        {
            StorageItem item = new StorageItem();
            item.Key = key;
            item.Data = value;

            MainStorage.PutStorageItem(key, item);
        }

        private void StorageDelete(string key)
        {
            MainStorage.DeleteStorageItem(key);
        }

        public override string ToString()
        {
            return stringBuilder.ToString();
        }
    }
}
