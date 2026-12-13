using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    /// <summary>One model to try. The same three settings the game uses, plus what a provider may need.</summary>
    public class BakeoffCandidate
    {
        /// <summary>What the results call it. Two entries may share a name (two routes to one model): the first with a key runs.</summary>
        public string Name;
        public string BaseUrl;
        public string Model;
        public string KeyName;
        public bool JsonMode = true;
        public JObject Extra;
        public int MaxTokens = 1200;
        /// <summary>Some providers want max_completion_tokens.</summary>
        public string MaxTokensField = "max_tokens";
        public int TimeoutSeconds = 20;
    }

    public class BakeoffConfig
    {
        public List<BakeoffCandidate> Candidates = new List<BakeoffCandidate>();
    }

    public class BakeoffCall
    {
        /// <summary>"line" for something a local says, "other" for memory summaries and the rest.</summary>
        public string Kind;
        public long Ms;
        public int PromptTokens, CompletionTokens, ReasoningTokens;
        public int CharsIn, CharsOut;
        public string Error;
    }

    public class BakeoffRun
    {
        public int Run;
        public int Replies, FailedReplies, Notes, PlansRejected;
        public List<BakeoffCall> Calls = new List<BakeoffCall>();
    }

    public class BakeoffResult
    {
        public string Letter, Name, BaseUrl, Model;
        public List<BakeoffRun> Runs = new List<BakeoffRun>();
    }

    /// <summary>
    /// The game's own request, with a stopwatch and the provider's token counts kept. It fails the
    /// same way the game's client does, so a slow or broken reply costs the candidate what it would
    /// cost a player.
    /// </summary>
    sealed class BakeoffClient : ILlmClient
    {
        static readonly HttpClient Http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        readonly BakeoffCandidate c;
        readonly string key;
        public readonly List<BakeoffCall> Calls = new List<BakeoffCall>();

        public BakeoffClient(BakeoffCandidate candidate, string key) { c = candidate; this.key = key; }

        public async Task<string> Complete(IList<ChatMessage> messages, CancellationToken cancel)
        {
            var call = new BakeoffCall();
            Calls.Add(call);
            var body = new JObject();
            body["model"] = c.Model;
            var list = new JArray();
            foreach (var m in messages)
            {
                var o = new JObject();
                o["role"] = m.Role;
                o["content"] = m.Content;
                list.Add(o);
                call.CharsIn += (m.Content ?? "").Length;
            }
            call.Kind = messages.Count > 0 && (messages[0].Content ?? "").Contains("\"say\"") ? "line" : "other";
            body["messages"] = list;
            body[string.IsNullOrEmpty(c.MaxTokensField) ? "max_tokens" : c.MaxTokensField] = c.MaxTokens;
            if (c.JsonMode)
            {
                var format = new JObject();
                format["type"] = "json_object";
                body["response_format"] = format;
            }
            if (c.Extra != null)
                foreach (var p in c.Extra.Properties()) body[p.Name] = p.Value.DeepClone();

            var watch = Stopwatch.StartNew();
            try
            {
                using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancel))
                using (var request = new HttpRequestMessage(HttpMethod.Post, c.BaseUrl.TrimEnd('/') + "/chat/completions"))
                {
                    timeout.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, c.TimeoutSeconds)));
                    request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + key);
                    request.Content = new StringContent(body.ToString(Newtonsoft.Json.Formatting.None), Encoding.UTF8, "application/json");
                    string text;
                    int status;
                    try
                    {
                        using (var response = await Http.SendAsync(request, timeout.Token).ConfigureAwait(false))
                        {
                            text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                            status = (int)response.StatusCode;
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        if (cancel.IsCancellationRequested) throw;
                        throw new LlmException("The model took longer than " + c.TimeoutSeconds + " seconds.");
                    }
                    catch (HttpRequestException e)
                    {
                        throw new LlmException("Could not reach the model: " + e.Message);
                    }
                    if (status < 200 || status >= 300)
                        throw new LlmException("The model service answered " + status + ": " + ResidentSim.Clip(text, 200));

                    string content;
                    try
                    {
                        var root = JObject.Parse(text);
                        content = (string)root.SelectToken("choices[0].message.content");
                        call.PromptTokens = (int?)root.SelectToken("usage.prompt_tokens") ?? 0;
                        call.CompletionTokens = (int?)root.SelectToken("usage.completion_tokens") ?? 0;
                        call.ReasoningTokens = (int?)root.SelectToken("usage.completion_tokens_details.reasoning_tokens") ?? 0;
                    }
                    catch (Newtonsoft.Json.JsonException)
                    {
                        throw new LlmException("The model service sent something that is not JSON.");
                    }
                    if (string.IsNullOrWhiteSpace(content)) throw new LlmException("The model sent an empty reply.");
                    call.CharsOut = content.Length;
                    return content;
                }
            }
            catch (LlmException e)
            {
                call.Error = e.Message;
                throw;
            }
            finally
            {
                call.Ms = watch.ElapsedMilliseconds;
            }
        }
    }

    /// <summary>
    /// dotnet run -- bakeoff [runs] [out folder]
    /// Plays the scripted two days with Tyler and Elena through the real game code once per run for
    /// every model in bakeoff.json that has a key. Transcripts are written under blind/ by letter
    /// only, so they can be read and scored without knowing which model wrote which. The letters,
    /// timings and token counts are kept apart under sealed/.
    /// </summary>
    static class Bakeoff
    {
        public static async Task<int> Run(string root, int runs, string outDir)
        {
            string configPath = Path.Combine(root, "Tools", "SimCli", "bakeoff.json");
            var config = Json.Parse<BakeoffConfig>(File.ReadAllText(configPath));
            var env = EnvFile.Read(Path.Combine(root, ".env.local"));

            var chosen = new List<KeyValuePair<BakeoffCandidate, string>>();
            foreach (var c in config.Candidates)
            {
                if (chosen.Any(p => p.Key.Name == c.Name)) continue;
                string key = Environment.GetEnvironmentVariable(c.KeyName ?? "");
                if (string.IsNullOrEmpty(key)) env.TryGetValue(c.KeyName ?? "", out key);
                if (string.IsNullOrEmpty(key)) continue;
                chosen.Add(new KeyValuePair<BakeoffCandidate, string>(c, key));
            }
            foreach (var name in config.Candidates.Select(c => c.Name).Distinct())
                if (!chosen.Any(p => p.Key.Name == name))
                    Console.WriteLine("Skipping " + name + ": no key found (" + string.Join(" or ", config.Candidates.Where(c => c.Name == name).Select(c => c.KeyName)) + ")");
            if (chosen.Count == 0) { Console.WriteLine("No candidate has a key."); return 1; }

            // Letters are dealt at random so the order in the file says nothing.
            var rng = new Random();
            var letters = Enumerable.Range(0, chosen.Count).Select(i => ((char)('A' + i)).ToString()).OrderBy(_ => rng.Next()).ToList();

            string blind = Path.Combine(outDir, "blind"), sealedDir = Path.Combine(outDir, "sealed");
            Directory.CreateDirectory(blind);
            Directory.CreateDirectory(sealedDir);
            var results = new List<BakeoffResult>();
            var console = Console.Out;

            for (int i = 0; i < chosen.Count; i++)
            {
                var c = chosen[i].Key;
                var result = new BakeoffResult { Letter = letters[i], Name = c.Name, BaseUrl = c.BaseUrl, Model = c.Model };
                results.Add(result);
                for (int run = 1; run <= runs; run++)
                {
                    console.WriteLine(c.Name + ", run " + run + " of " + runs + "...");
                    var client = new BakeoffClient(c, chosen[i].Value);
                    var captured = new StringWriter();
                    Console.SetOut(captured);
                    try { await Program.TwoDay(null, client); }
                    catch (Exception e) { captured.WriteLine("RUN STOPPED: " + e.GetType().Name + ": " + e.Message); }
                    finally { Console.SetOut(console); }

                    string text = Scrub(captured.ToString(), c);
                    File.WriteAllText(Path.Combine(blind, result.Letter + "-run" + run + ".txt"), text);
                    var r = new BakeoffRun { Run = run, Calls = client.Calls };
                    foreach (var line in text.Split('\n'))
                    {
                        if (line.Contains("| mood ")) r.Replies++;
                        if (line.Contains("| FAILED: ")) r.FailedReplies++;
                        if (line.Contains("| plan rejected: ")) r.PlansRejected++;
                        if (line.StartsWith("  ! ")) r.Notes++;
                    }
                    result.Runs.Add(r);
                    var lines = client.Calls.Where(k => k.Kind == "line" && k.Error == null).Select(k => k.Ms).OrderBy(ms => ms).ToList();
                    console.WriteLine("  " + r.Replies + " replies, " + r.FailedReplies + " failed, " + client.Calls.Count + " calls, "
                        + client.Calls.Count(k => k.Error != null) + " call errors, median line " + (lines.Count == 0 ? 0 : lines[lines.Count / 2]) + " ms");
                }
                // Written after every candidate, so a stopped run still leaves what it had.
                File.WriteAllText(Path.Combine(sealedDir, "results.json"), Json.Write(results) + "\n");
            }
            console.WriteLine("Blind transcripts: " + blind);
            console.WriteLine("Letters, timings and tokens: " + Path.Combine(sealedDir, "results.json"));
            return 0;
        }

        /// <summary>Error text can name the model or its host. Take those out of what is read blind.</summary>
        static string Scrub(string text, BakeoffCandidate c)
        {
            var words = new List<string> { c.Model, c.Name };
            try { words.Add(new Uri(c.BaseUrl).Host); } catch (UriFormatException) { }
            foreach (var w in words.Where(w => !string.IsNullOrEmpty(w)).OrderByDescending(w => w.Length))
            {
                int at;
                while ((at = text.IndexOf(w, StringComparison.OrdinalIgnoreCase)) >= 0)
                    text = text.Substring(0, at) + "[model]" + text.Substring(at + w.Length);
            }
            return text;
        }
    }
}
