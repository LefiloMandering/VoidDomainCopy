using Discord.Commands;
using Discord.WebSocket;
using System.Threading.Tasks;
using NLua;
using System.Diagnostics;
using System.IO;

namespace VoidDomainBot
{
    public class TagCommandModule : ModuleBase<SocketCommandContext>
    {
        [Command("tag", RunMode = RunMode.Async)]
        public async Task TagCommand(string tag, [Remainder] string input = "")
        {
            Tag result = MainStorage.GetTag(tag);
            if (result != null)
            {
                LuaBindings bindings = new LuaBindings(input, Context);

                Lua lua = new Lua();
                lua.RegisterFunction("print", bindings, bindings.PrintMethod);
                lua.RegisterFunction("get", bindings, bindings.GetInputMethod);
                lua.RegisterFunction("mention", bindings, bindings.GetMentionMethod);
                lua.RegisterFunction("id", bindings, bindings.GetIdMethod);
                lua.RegisterFunction("storage_get", bindings, bindings.StorageGetMethod);
                lua.RegisterFunction("storage_put", bindings, bindings.StoragePutMethod);
                lua.RegisterFunction("storage_delete", bindings, bindings.StorageDeleteMethod);

                Stopwatch sw = new Stopwatch();
                sw.Start();

                lua.DebugHook += (sender, args) =>
                {
                    if (sw.ElapsedMilliseconds > 2000)
                    {
                        lua.Push("Execution aborted : timeout");
                        lua.State.Error();
                        sw.Stop();
                    }
                };
                lua.SetDebugHook(KeraLua.LuaHookMask.Count, 1);
                
                lua.DoString(result.Content);
                sw.Stop();

                string res = bindings.ToString();

                if (res.Length > 2000)
                {
                    res = res.Substring(0, 1997) + "...";
                }

                await ReplyAsync(string.IsNullOrWhiteSpace(res) ? "No output on stdout" : res);
            }
            else
            {
                await ReplyAsync($"Tag {tag} does not exist!");
            }
        }

        [Command("tagraw")]
        public async Task TagRawCommand(string tag)
        {
            Tag result = MainStorage.GetTag(tag);
            if (result != null)
            {
                string path = $"{tag}.lua";
                File.WriteAllText(path, result.Content);
                await Context.Channel.SendFileAsync(path);
                File.Delete(path);
            }
            else
            {
                await ReplyAsync($"Tag {tag} does not exist!");
            }
        }

        [Command("createtag")]
        public async Task CreateTagCommand(string tag, [Remainder] string content)
        {
            if (MainStorage.GetTag(tag) != null)
            {
                await ReplyAsync($"Tag {tag} already exists!");
            }
            else
            {
                MainStorage.PutTag(tag, new Tag(tag, Context.User.Id, content));
                await ReplyAsync($"Tag {tag} successfully created!");
            }
        }

        [Command("edittag")]
        public async Task EditTagCommand(string tag, [Remainder] string content)
        {
            Tag result = MainStorage.GetTag(tag);
            if (result != null)
            {
                if (result.OwnerID == Context.User.Id)
                {
                    result.Content = content;

                    MainStorage.PutTag(tag, result);

                    await ReplyAsync($"Tag {tag} successfully edited!");
                }
                else
                {
                    await ReplyAsync($"You do not have permission to edit tag {tag}!");
                }
            }
            else
            {
                await ReplyAsync($"Tag {tag} does not exist!");
            }
        }

        [Command("deletetag")]
        public async Task DeleteTagCommand(string tag)
        {
            Tag result = MainStorage.GetTag(tag);
            if (result != null)
            {
                if (result.OwnerID == Context.User.Id)
                {
                    MainStorage.DeleteTag(tag);
                    await ReplyAsync($"Tag {tag} successfully deleted!");
                }
                else if (((SocketGuildUser)Context.User).GuildPermissions.Administrator)
                {
                    MainStorage.DeleteTag(tag);
                    await ReplyAsync($"Tag {tag} successfully deleted as moderator!");
                }
                else
                {
                    await ReplyAsync($"You do not have permission to delete tag {tag}!");
                }
            }
            else
            {
                await ReplyAsync($"Tag {tag} does not exist!");
            }
        }
    }
}
