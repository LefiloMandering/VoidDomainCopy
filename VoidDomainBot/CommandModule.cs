using Discord;
using Discord.Rest;
using Discord.WebSocket;
using Discord.Commands;
using System;
using System.Net;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text.RegularExpressions;

namespace VoidDomainBot
{
    public class CommandModule : ModuleBase<SocketCommandContext>
    {
        private static Dictionary<ulong, DateTime> shipCooldownMembers = new Dictionary<ulong, DateTime>();

        [Command("help")]
        [Alias("?")]
        [Summary("Displays this help message.")]
        public async Task HelpCommand(int page = 1)
        {
            const int pageSize = 10;
            
            List<CommandInfo> commands = BotMain.Instance.CommandService.Commands
                .Where(x => x.Summary != "DONTSHOWINHELP")
                .ToList();
            
            EmbedBuilder embedBuilder = new EmbedBuilder();
            
            int pageCount = (int)Math.Ceiling(commands.Count / (double)pageSize);
            int currentPage = Math.Clamp(page - 1, 0, pageCount - 1);
            int commandStartIndex = currentPage * pageSize;
            int commandEndIndex = Math.Min(commandStartIndex + pageSize, commands.Count);
            for (int i = commandStartIndex; i < commandEndIndex; i++)
            {
                CommandInfo command = commands[i];

                string embedFieldText = string.Empty;
                if (command.Aliases.Count > 0)
                {
                    embedFieldText += $"Aliases: {string.Join(", ", command.Aliases)}\n";
                }
                embedFieldText += !string.IsNullOrEmpty(command.Summary)
                    ? $"Description: {command.Summary}"
                    : "No description available.";

                embedBuilder.AddField(command.Name, embedFieldText);
            }

            embedBuilder.WithFooter($"Page {currentPage + 1}/{pageCount}");
            
            await ReplyAsync(embed: embedBuilder.Build());
        }

        [Command("ping")]
        [Summary("Pong!")]
        public async Task PingCommand()
        {
            await ReplyAsync($"Pong!\nGateway latency: {Context.Client.Latency}ms");
        }

        [Command("fuckhal")]
        [Summary("Fuck you Hal!")]
        public async Task FuckHalCommand()
        {
            RestDMChannel channel = (RestDMChannel) await Context.User.CreateDMChannelAsync();
            if (channel != null)
            {
                await channel.SendMessageAsync("i agree bro hal sucks");
            }
        }

        [Command("8ball")]
        [Summary("Ask the magic 8 ball a question.")]
        public async Task EightBallCommand([Remainder] string question)
        {
            string[] phrases = new string[]
            {
                "as I see it, yes.",
                "ask again later.",
                "better not tell you now.",
                "cannot predict now.",
                "concentrate and ask again.",
                "don't count on it.",
                "it is certain.",
                "it is decidedly so.",
                "most likely.",
                "my reply is no.",
                "my sources say no.",
                "outlook not so good.",
                "outlook good.",
                "reply hazy, try again.",
                "signs point to yes.",
                "very doubtful.",
                "without a doubt.",
                "yes.",
                "yes - definitely.",
                "you may rely on it.",
                "Affirmative.",
                "Negative."
            };

            int index = Math.Abs(question.GetDeterministicHashCode() + (int)Context.User.Id) % phrases.Length;
            await ReplyAsync(Context.User.Mention + ", " + phrases[index]);
        }

        [Command("allay")]
        public async Task AllayCommand()
        {
            if (Context.User.Id == 424553473867120640UL) // enchart's user id
            {
                await ReplyAsync("eww copper golem voter get out");
            }
            else
            {
                await ReplyAsync("best mob");
            }
        }

        [Command("coppergolem")]
        public async Task CopperGolemCommand()
        {
            await ReplyAsync("it's ok i guess, still prefer the allay");
        }

        [Command("glare")]
        public async Task GlareCommand()
        {
            await ReplyAsync("useless moss");
        }

        [Command("artox")]
        [Summary("wox")]
        public async Task ArtoxCommand()
        {
            await ReplyAsync("abuse");
        }

        [Command("ol")]
        [Summary("six")]
        public async Task OlCommand()
        {
            await ReplyAsync("The Six is here :tro:");
        }

        [Command("squeee")]
        [Summary("I don't even know what to write here")]
        public async Task SqueeeCommand()
        {
            await ReplyAsync("https://cdn.discordapp.com/emojis/915505436885680178.png");
        }

        [Command("lefilo")]
        public async Task LefiloCommand()
        {
            await ReplyAsync("mf learned programming to add squeee command to void bot");
        }
        
        [Command("diggydog")]
        public async Task DiggyDogCommand()
        {
            await ReplyAsync("10/10 ship :tada:");
        }
        
        [Command("karasutori")]
        public async Task KarasuToriCommand()
        {
            await ReplyAsync("MMMMMMMMMMMMMMMMMMM BEEEEP BEEEEP BEEEEP BEEEEP");
        }

        [Command("enchart")]
        [Summary("enchy wenchy <:squeee:915505436885680178>")]
        public async Task EnchartCommand()
        {
            await ReplyAsync("stinky copper golem voter");
        }

        [Command("idunno")]
        [Summary("lucy dunny <:squeee:915505436885680178>")]
        public async Task IdunnoCommand()
        {
            await ReplyAsync("glare voter bad");
        }

        [Command("crimock")]
        [Summary("mock")]
        public async Task CrimockCommand()
        {
            await ReplyAsync("find largest number");
        }

        [Command("zavala")]
        [Summary("Whether we wanted it or not, we've stepped into a war with the Cabal on Mars. So let's get to taking out their command, one by one. Valus Ta'aurc. From what I can gather he commands the Siege Dancers from an Imperial Land Tank outside of Rubicon. He's well protected, but with the right team, we can punch through those defenses, take this beast out, and break their grip on Freehold.")]
        public async Task ZavalaCommand()
        {
            await ReplyAsync("Whether we wanted it or not, we've stepped into a war with the Cabal on Mars. So let's get to taking out their command, one by one. Valus Ta'aurc. From what I can gather he commands the Siege Dancers from an Imperial Land Tank outside of Rubicon. He's well protected, but with the right team, we can punch through those defenses, take this beast out, and break their grip on Freehold.");
        }

        [Command("pgev", RunMode = RunMode.Async)]
        [Summary("datam leader cult")]
        public async Task PgevCommand()
        {
            await ReplyAsync("WELCOME.");
            await Task.Delay(500);
            await ReplyAsync("WELCOME TO PGEV.EXE");
        }

        [Command("ship", RunMode = RunMode.Async)]
        [Summary("Ships 2 users")]
        public async Task ShipCommand(string a, string b)
        {
            IGuildUser user = Context.User as IGuildUser;

            if (user != null) // User is in a guild
            {
                if (!user.GuildPermissions.Administrator && shipCooldownMembers.TryGetValue(Context.User.Id, out DateTime time))
                {
                    TimeSpan timeSinceLastShip = DateTime.Now - time;
                    if (timeSinceLastShip < TimeSpan.FromSeconds(20.0))
                    {
                        await Context.Message.DeleteAsync();
                        IUserMessage msg = await ReplyAsync($"Please wait {20.0 - timeSinceLastShip.TotalSeconds:0.#} seconds before your next ship, You troll.");
                        await Task.Delay(5000);
                        await msg.DeleteAsync();
                        return;
                    }
                }

                shipCooldownMembers[Context.User.Id] = DateTime.Now;
            }

            int score = Math.Abs(Extensions.CombineHashCodes(a.GetDeterministicHashCode(), b.GetDeterministicHashCode())) % 11;

            string react;
            if (score >= 10)
            {
                react = "Congratulations! :tada:";
            }
            else if (score >= 9)
            {
                react = "wow!! :heart_eyes:";
            }
            else if (score >= 7)
            {
                react = "awesome! :flushed:";
            }
            else if (score >= 5)
            {
                react = "nice :wink:";
            }
            else if (score >= 3)
            {
                react = "ok. :neutral_face:";
            }
            else
            {
                react = "not that good :confounded:";
            }

            await ReplyAsync(a + " x " + b + $" {score}/10 {react}");
        }
        
        [Command("shipname", RunMode = RunMode.Async)]
        [Summary("Ships 2 users' names (ping won't work and idk how to fix it)")]
        public async Task ShipNameCommand(string a, string b)
        {
            IGuildUser user = Context.User as IGuildUser;

            if (user != null) // User is in a guild
            {
                if (!user.GuildPermissions.Administrator && shipCooldownMembers.TryGetValue(Context.User.Id, out DateTime time))
                {
                    TimeSpan timeSinceLastShip = DateTime.Now - time;
                    if (timeSinceLastShip < TimeSpan.FromSeconds(20.0))
                    {
                        await Context.Message.DeleteAsync();
                        IUserMessage msg = await ReplyAsync($"Please wait {20.0 - timeSinceLastShip.TotalSeconds:0.#} seconds before your next ship, You troll.");
                        await Task.Delay(5000);
                        await msg.DeleteAsync();
                        return;
                    }
                }

                shipCooldownMembers[Context.User.Id] = DateTime.Now;
            }
            
            // Combine first half of string a with second half of string b
            string shipName = a.Substring(0, a.Length / 2) + b.Substring(b.Length / 2);
            
            // Remove excess spaces
            shipName = Regex.Replace(shipName, @"\s+", " ");

            await ReplyAsync($"Congratulations! {a} x {b} -> {shipName}");
        }
        
        [Command("furry")]
        [Summary("Rates your furryness")]
        public async Task FurryCommand([Remainder] string a)
        {
            int score = Math.Abs(a.GetDeterministicHashCode()) % 101;
            await ReplyAsync($"{a} is {score}% furry");
        }

        [Command("xenon")]
        [Summary("Funding")]
        public async Task XenonCommand()
        {
            await ReplyAsync("Funding for this program was made possible by by by by");
        }

        [Command("nichie")]
        [Summary("The Man Himself")]
        public async Task NichieCommand()
        {
            await ReplyAsync("That's very niche/nichie");
        }

        [Command("guno")]
        [Summary("русский смешной")]
        public async Task GunoCommand()
        {
            RestUser guno = await Context.Client.Rest.GetUserAsync(186087112435695617UL); // guno's id
            await ReplyAsync(guno.GetAvatarUrl());
        }

        [Command("lucy")]
        [Summary("<:squeee:915505436885680178>")]
        public async Task LucyCommand()
        {
            RestUser lucy = await Context.Client.Rest.GetUserAsync(417458277958549506UL); // lucy's id
            await ReplyAsync(lucy.GetAvatarUrl());
        }

        [Command("whatismyip", RunMode = RunMode.Async)]
        [Summary("DONTSHOWINHELP")]
        public async Task IpCommand() 
        {
            if (Context.User.Id != 349852642123448321UL) 
            {
                await ReplyAsync("Not authorized!");
                return;
            }

            string externalIpString = new WebClient().DownloadString("https://ipecho.net/plain").Replace("\\r\\n", "").Replace("\\n", "").Trim();
            var externalIp = IPAddress.Parse(externalIpString);
            await ReplyAsync(externalIp.ToString());
        }

        // MC Commands

        // Changelog
        [Command("changelog", RunMode = RunMode.Async)]
        [Alias("cl")]
        [Summary("DONTSHOWINHELP")]
        public async Task ChangelogCommand([Remainder] string content) 
        {
            ulong[] authorized_ids = { 847196982048718868ul, 927919943427719220ul, 349852642123448321ul }; // lefilo's id, reimnop's NEW id, reimnop's OLD id
            if (authorized_ids.Contains(Context.User.Id))
            {
                // The channels for the bot to send changelog message and bcast
                const ulong changelog_channel = 1018621958662926403ul;
                const ulong console_channel = 1018621959124291666ul;

                // Create changelog embed
                EmbedBuilder embed = new EmbedBuilder();
                embed.WithTitle("Changelog");
                embed.WithColor(new Color(0xFF00FF));
                embed.WithFooter($"Last updated: {DateTime.Now.ToString("MM/dd/yyyy")}");
                embed.WithDescription(content);

                // Send changelog embed to changelog channel
                await ((SocketTextChannel)Context.Client.GetChannel(changelog_channel)).SendMessageAsync(embed: embed.Build());

                // Create bcast command in console channel
                await ((SocketTextChannel)Context.Client.GetChannel(console_channel)).SendMessageAsync($"announce &r&c{content}");

                await Context.Message.DeleteAsync();
                IUserMessage msg = await ReplyAsync(":white_check_mark: Changelog sent!");

                // Delete after 5 seconds
                await Task.Delay(5000);
                await msg.DeleteAsync();
            }
        }

        // Warning
        [Command("warning", RunMode = RunMode.Async)]
        [Alias("wn")]
        [Summary("DONTSHOWINHELP")]
        public async Task WarningCommand([Remainder] string content) 
        {
            ulong[] authorized_ids = { 847196982048718868ul, 927919943427719220ul, 349852642123448321ul }; // lefilo's id, reimnop's NEW id, reimnop's OLD id
            if (authorized_ids.Contains(Context.User.Id))
            {
                // The channels for the bot to send warning message and bcast
                const ulong warning_channel = 1018621958662926404ul;
                const ulong console_channel = 1018621959124291666ul;

                // Create changelog embed
                EmbedBuilder embed = new EmbedBuilder();
                embed.WithTitle("Warning");
                embed.WithColor(new Color(0xFF0000));
                embed.WithFooter($"Last updated: {DateTime.Now.ToString("MM/dd/yyyy")}");
                embed.WithDescription(content);

                // Send warning embed to warning channel
                await ((SocketTextChannel)Context.Client.GetChannel(warning_channel)).SendMessageAsync(embed: embed.Build());

                // Create bcast command in console channel
                await ((SocketTextChannel)Context.Client.GetChannel(console_channel)).SendMessageAsync($"warning &r&c{content}");

                await Context.Message.DeleteAsync();
                IUserMessage msg = await ReplyAsync(":white_check_mark: Warning sent!");

                // Delete after 5 seconds
                await Task.Delay(5000);
                await msg.DeleteAsync();
                
            }
        }
    }
}
