using Discord;
using Discord.Commands;
using Discord.WebSocket;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Discord.Rest;

namespace VoidDomainBot
{
    public class BotMain
    {
        public static BotMain Instance;

        public CommandService CommandService;
        
        private DiscordSocketClient client;
        private Random random;

        private string token;

        private Dictionary<ulong, int> dontPingsRemaining = new Dictionary<ulong, int>();

        private Dictionary<int, string> dontPingMessages = new Dictionary<int, string>()
        {
            { 2, "I'd rather stop pinging if I were you. (First Warning)" },
            { 1, "Ayo, shut up! Deadass!! (Final Warning)" },
            { 0, "Brother... Now I'm gonna make you shut up. Get timed out!!" }
        };

        public BotMain(string token)
        {
            if (Instance != null)
                throw new Exception("BotMain is a singleton class and can only be instantiated once.");
            
            Instance = this;
            
            this.token = token;
        }

        public void Run()
        {
            random = new Random();
            MainStorage.Init();
            MainAsync().GetAwaiter().GetResult();
        }

        public double RandomDouble()
        {
            lock (random)
            {
                return random.NextDouble();
            }
        }

        private async Task MainAsync()
        {
            using (ServiceProvider services = ConfigureServices())
            {
                client = services.GetRequiredService<DiscordSocketClient>();

                client.Log += LogAsync;
                client.Ready += Ready;
                client.MessageReceived += Client_MessageReceived;
                client.MessageDeleted += Client_MessageDeleted;
                CommandService = services.GetRequiredService<CommandService>();
                CommandService.Log += LogAsync;

                await client.LoginAsync(TokenType.Bot, token);
                await client.StartAsync();

                await services.GetRequiredService<CommandHandlingService>().InitializeAsync();

                await Task.Delay(Timeout.Infinite);
            }
        }

        private async Task Client_MessageReceived(SocketMessage arg)
        {
            if (arg.Author.IsBot)
                return;

            if (arg.Author is SocketGuildUser user)
            {
                IEnumerable<SocketGuildUser> mentionedUsers = arg.MentionedUsers
                        .OfType<SocketGuildUser>()
                        .Where(x => x.Id != arg.Author.Id); // Remove author from mentioned users list, if any

                // Ping warning
                // Ping role ids list
                HashSet<ulong> noPingRoleIds = new HashSet<ulong>()
                {
                    0UL, 0UL // add more here, separate with ","
                };

                foreach (SocketGuildUser mentionedUser in mentionedUsers)
                {
                    if (mentionedUser.Roles.Any(r => noPingRoleIds.Contains(r.Id)))
                    {
                        _ = PingWarningAsync(arg.Channel, user, mentionedUser);
                        return;
                    }
                }
            }
        }

        private async Task PingWarningAsync(ISocketMessageChannel channel, SocketGuildUser user,
            SocketUser mentionedUser)
        {
            // If user doesn't already have, add
            if (!dontPingsRemaining.ContainsKey(user.Id))
            {
                dontPingsRemaining.Add(user.Id, 3);
            }

            int remaining = dontPingsRemaining[user.Id];
            remaining--;

            dontPingsRemaining[user.Id] = remaining > 0 ? remaining : 3;
            
            if (remaining == 0)
            {
                await user.SetTimeOutAsync(TimeSpan.FromMinutes(1.0));
            }

            EmbedBuilder builder = new EmbedBuilder()
                .WithTitle("If you can't disable reply pings, here's how to do it")
                .WithImageUrl("https://c.tenor.com/ddg6ge2H_T0AAAAS/discord-reply.gif");

            RestUserMessage msg = await channel.SendMessageAsync(
                $"{user.Mention}, you cannot ping {mentionedUser.Username}#{mentionedUser.Discriminator} because they have a role that specifically mentions to users to not ping them. {dontPingMessages[remaining]}",
                embed: builder.Build());
            
            await Task.Delay(10000);
            await msg.DeleteAsync();
        }

        private async Task Client_MessageDeleted(Cacheable<IMessage, ulong> arg1, Cacheable<IMessageChannel, ulong> arg2)
        {
            if (arg1.HasValue)
            {
                IMessage message = arg1.Value;
                List<ulong> mentioned = message.MentionedUserIds.ToList();
                if (!message.Author.IsBot && message.Channel is IGuildChannel && mentioned.Count > 0)
                {
                    TimeSpan dist = DateTime.Now - message.Timestamp;
                    if ((mentioned.Count != 1 || mentioned[0] != message.Author.Id) &&
                         dist < TimeSpan.FromSeconds(4.0) && dist > TimeSpan.FromSeconds(1.5)) 
                         // Since bots are fast, messages that are deleted after below 1.5 seconds are ignored.
                    {
                        string pinged = string.Empty;
                        foreach (ulong id in mentioned)
                        {
                            SocketUser user = client.GetUser(id);
                            pinged += user.Mention + " ";
                        }

                        EmbedBuilder embedBuilder = new EmbedBuilder()
                            .WithAuthor(message.Author)
                            .WithTitle("Snitched a Ghost Ping")
                            .WithDescription(message.Content)
                            .WithColor(255, 72, 59)
                            .AddField("Members they ghost pinged", pinged);

                        await message.Channel.SendMessageAsync(embed: embedBuilder.Build());
                    }
                }
            }
        }

        private async Task Ready()
        {
            Task.Run(CycleThroughActivities);
        }

        private async Task CycleThroughActivities()
        {
            Game[] games = new[]
            {
                new Game("the chat fall apart", ActivityType.Watching),
                new Game("Discord 2.0", ActivityType.Playing),
                new Game("Destiny 2 with 4k Ultra HD Graphics", ActivityType.Playing),
                new Game("the world suffer", ActivityType.Watching),
                new Game("the entire Bee Movie", ActivityType.Watching),
                new Game("anarchy taking place in #general", ActivityType.Watching),
                new Game("my armor getting removed by DIM", ActivityType.Watching),
                new Game("HOG RIDERRRRR!!!", ActivityType.Watching),
                new Game("the world go boom boom", ActivityType.Watching),
                new Game("Prefix = ~", ActivityType.Playing)
            };
            
            for (; ; )
            {
                foreach (Game game in games)
                {
                    await client.SetActivityAsync(game);
                    
                    // Delay for next activity (milliseconds)
                    await Task.Delay(10000);
                }
            }
        }

        private Task LogAsync(LogMessage arg)
        {
            Console.WriteLine(arg.ToString());
            return Task.CompletedTask;
        }

        private ServiceProvider ConfigureServices()
        {
            return new ServiceCollection()
                .AddSingleton<DiscordSocketClient>(x =>
                {
                    DiscordSocketConfig config = new DiscordSocketConfig();
                    config.GatewayIntents = GatewayIntents.All;
                    config.MessageCacheSize = 256;
                    return new DiscordSocketClient(config);
                })
                .AddSingleton<CommandService>()
                .AddSingleton<CommandHandlingService>()
                .AddSingleton<HttpClient>()
                .BuildServiceProvider();
        }
    }
}
