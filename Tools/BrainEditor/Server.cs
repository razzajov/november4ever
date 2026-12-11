using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NovemberForever.Sim;

namespace NovemberForever.BrainEditor
{
    /// <summary>
    /// A small local web server for editing the locals' brains: the files under
    /// Assets/StreamingAssets/Data. Those files stay the only copy of the truth. Previews and
    /// test lines run the game's own simulation code against a throwaway copy of the data
    /// folder, so unsaved edits can be tried before they are written.
    /// The API key is read by the game code from .env.local and is never sent to the page.
    /// </summary>
    static class Program
    {
        static string Root, DataDir, EnvPath, ToolDir;
        static int Port = 8717;
        static readonly Regex IdRx = new Regex("^[a-z][a-z0-9_]{0,31}$");
        static readonly Regex PromptNameRx = new Regex("^[A-Za-z0-9_\\-]{1,40}\\.(txt|json)$");
        static readonly Regex KeyishRx = new Regex("^(api[_-]?key|key|authorization|secret|bearer|password|access[_-]?token)$", RegexOptions.IgnoreCase);
        static readonly SemaphoreSlim Gate = new SemaphoreSlim(1, 1);
        static TestSession Test;

        sealed class UserError : Exception
        {
            public readonly List<string> Errors;
            public UserError(string one) : base(one) { Errors = new List<string> { one }; }
            public UserError(List<string> many) : base(many.Count == 1 ? many[0] : many.Count + " problems") { Errors = many; }
        }

        static async Task<int> Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool open = true;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--no-open") open = false;
                if (args[i] == "--port" && i + 1 < args.Length) Port = int.Parse(args[++i]);
            }

            string marker = EnvFile.FindUpwards(AppContext.BaseDirectory, "CLAUDE.md", 8) ?? EnvFile.FindUpwards(Directory.GetCurrentDirectory(), "CLAUDE.md", 8);
            if (marker == null) { Console.WriteLine("Could not find the game folder (looked for CLAUDE.md above this tool)."); return 1; }
            Root = Path.GetDirectoryName(marker);
            DataDir = Path.Combine(Root, "Assets", "StreamingAssets", "Data");
            EnvPath = Path.Combine(Root, ".env.local");
            ToolDir = Path.Combine(Root, "Tools", "BrainEditor");
            CleanOldTemp();

            var listener = new HttpListener();
            listener.Prefixes.Add("http://127.0.0.1:" + Port + "/");
            listener.Prefixes.Add("http://localhost:" + Port + "/");
            try { listener.Start(); }
            catch (HttpListenerException e)
            {
                Console.WriteLine("Could not start on port " + Port + " (" + e.Message + "). If the editor is already running, open http://localhost:" + Port + "/ or pass --port.");
                return 1;
            }
            string url = "http://localhost:" + Port + "/";
            Console.WriteLine("Brain Editor is running at " + url);
            Console.WriteLine("Editing " + DataDir);
            Console.WriteLine("Close this window or press Ctrl+C to stop.");
            if (open) try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch (Exception) { }

            while (true)
            {
                var ctx = await listener.GetContextAsync();
                var ignored = Task.Run(() => Handle(ctx));
            }
        }

        // ---- HTTP ----

        static async Task Handle(HttpListenerContext ctx)
        {
            try
            {
                var req = ctx.Request;
                string path = req.Url.AbsolutePath;
                // Only this machine's own browser tab may talk to the editor.
                string host = req.Headers["Host"] ?? "";
                if (host != "127.0.0.1:" + Port && host != "localhost:" + Port) { Send(ctx, 403, "text/plain", "Forbidden"); return; }

                if (req.HttpMethod == "GET" && (path == "/" || path == "/index.html"))
                {
                    Send(ctx, 200, "text/html; charset=utf-8", File.ReadAllText(Path.Combine(ToolDir, "index.html")));
                    return;
                }
                if (!path.StartsWith("/api/")) { Send(ctx, 404, "text/plain", "Not found"); return; }
                // A custom header cannot be sent by another site's page without permission we never give.
                if (req.Headers["X-NF-Editor"] != "1") { Send(ctx, 403, "text/plain", "Forbidden"); return; }

                JObject body = null;
                if (req.HttpMethod == "POST")
                {
                    string text;
                    using (var reader = new StreamReader(req.InputStream, Encoding.UTF8)) text = await reader.ReadToEndAsync();
                    body = text.Length == 0 ? new JObject() : ParseJson(text) as JObject;
                    if (body == null) throw new UserError("The request was not a JSON object.");
                }

                JToken result;
                await Gate.WaitAsync();
                try { result = await Route(req.HttpMethod + " " + path, body); }
                finally { Gate.Release(); }
                if (result == null) Send(ctx, 404, "text/plain", "Not found");
                else Send(ctx, 200, "application/json; charset=utf-8", result.ToString(Formatting.None));
            }
            catch (UserError e)
            {
                var o = new JObject();
                o["error"] = e.Message;
                o["errors"] = new JArray(e.Errors.ToArray());
                TrySend(ctx, 400, o);
            }
            catch (Exception e)
            {
                var o = new JObject();
                o["error"] = e.GetType().Name + ": " + e.Message;
                o["errors"] = new JArray(e.GetType().Name + ": " + e.Message);
                TrySend(ctx, 500, o);
            }
        }

        static void TrySend(HttpListenerContext ctx, int status, JObject o)
        {
            try { Send(ctx, status, "application/json; charset=utf-8", o.ToString(Formatting.None)); } catch (Exception) { }
        }

        static void Send(HttpListenerContext ctx, int status, string type, string text)
        {
            // Belt and braces: nothing from .env.local ever leaves, even inside an error message.
            foreach (var secret in EnvFile.Read(EnvPath).Values)
                if (secret != null && secret.Length >= 6) text = text.Replace(secret, "[hidden]");
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            ctx.Response.StatusCode = status;
            ctx.Response.ContentType = type;
            ctx.Response.Headers["Cache-Control"] = "no-store";
            ctx.Response.ContentLength64 = bytes.Length;
            ctx.Response.OutputStream.Write(bytes, 0, bytes.Length);
            ctx.Response.Close();
        }

        static async Task<JToken> Route(string route, JObject body)
        {
            switch (route)
            {
                case "GET /api/state": return State();
                case "POST /api/check": { var warnings = new List<string>(); Check(Drafts(body), warnings); var o = new JObject(); o["warnings"] = new JArray(warnings.ToArray()); return o; }
                case "POST /api/save": return Save(body);
                case "POST /api/new-local": return NewLocal(body);
                case "POST /api/create-prompts": return CreatePrompts();
                case "POST /api/preview": return Preview(body);
                case "POST /api/test": return await RunTest(body);
                case "POST /api/test/end": return await EndTest();
            }
            return null;
        }

        // ---- Files ----

        static JToken ParseJson(string text)
        {
            using (var reader = new JsonTextReader(new StringReader(text)) { DateParseHandling = DateParseHandling.None })
            {
                var token = JToken.ReadFrom(reader);
                while (reader.Read())
                    if (reader.TokenType != JsonToken.Comment) throw new JsonReaderException("There is extra text after the end of the JSON.");
                return token;
            }
        }

        static string Hash(byte[] bytes)
        {
            using (var sha = SHA1.Create()) return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
        }

        static string HashOfFile(string path) { return File.Exists(path) ? Hash(File.ReadAllBytes(path)) : ""; }

        /// <summary>"world", "player", "llm", "local:tyler" or "prompt:conversation.txt" to a file path. Nothing else is reachable.</summary>
        static string PathFor(string key)
        {
            if (key == "world" || key == "player" || key == "llm") return Path.Combine(DataDir, key + ".json");
            if (key.StartsWith("local:") && IdRx.IsMatch(key.Substring(6))) return Path.Combine(DataDir, "locals", key.Substring(6) + ".json");
            if (key.StartsWith("prompt:") && PromptNameRx.IsMatch(key.Substring(7))) return Path.Combine(DataDir, "prompts", key.Substring(7));
            throw new UserError("'" + key + "' is not a file this editor handles.");
        }

        static bool IsText(string key) { return key.StartsWith("prompt:") && key.EndsWith(".txt"); }

        static string RelFor(string key) { return PathFor(key).Substring(DataDir.Length + 1).Replace('\\', '/'); }

        static JObject ReadDoc(string key)
        {
            string path = PathFor(key);
            var o = new JObject();
            byte[] bytes = File.ReadAllBytes(path);
            o["hash"] = Hash(bytes);
            string text = new UTF8Encoding(false).GetString(bytes).TrimStart('﻿');
            if (IsText(key)) o["data"] = text.Replace("\r\n", "\n");
            else
            {
                try { o["data"] = ParseJson(text); }
                catch (JsonException e) { o["error"] = "This file is not valid JSON, so it cannot be edited here until it is fixed by hand: " + e.Message; }
            }
            return o;
        }

        static string TextFor(string key, JToken data)
        {
            if (IsText(key) && (data == null || data.Type != JTokenType.String)) throw new UserError(RelFor(key) + ": must be text.");
            if (IsText(key)) return ((string)data).Replace("\r\n", "\n");
            return data.ToString(Formatting.Indented).Replace("\r\n", "\n") + "\n";
        }

        static void WriteDoc(string key, JToken data)
        {
            string path = PathFor(key);
            string text = TextFor(key, data);
            // Keep whatever line endings the file already had.
            if (File.Exists(path) && File.ReadAllText(path).Contains("\r\n")) text = text.Replace("\n", "\r\n");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, text, new UTF8Encoding(false));
            File.Move(tmp, path, true);
        }

        static List<string> LocalIdsOnDisk()
        {
            var ids = new List<string>();
            string dir = Path.Combine(DataDir, "locals");
            if (Directory.Exists(dir))
                foreach (var f in Directory.GetFiles(dir, "*.json"))
                {
                    string id = Path.GetFileNameWithoutExtension(f);
                    if (IdRx.IsMatch(id)) ids.Add(id);
                }
            ids.Sort(StringComparer.Ordinal);
            return ids;
        }

        static JObject State()
        {
            var o = new JObject();
            var docs = new JObject();
            foreach (var key in new[] { "world", "player", "llm" }) docs[key] = ReadDoc(key);
            foreach (var id in LocalIdsOnDisk()) docs["local:" + id] = ReadDoc("local:" + id);
            string prompts = Path.Combine(DataDir, "prompts");
            if (Directory.Exists(prompts))
                foreach (var f in Directory.GetFiles(prompts).OrderBy(x => x, StringComparer.Ordinal))
                    if (PromptNameRx.IsMatch(Path.GetFileName(f))) docs["prompt:" + Path.GetFileName(f)] = ReadDoc("prompt:" + Path.GetFileName(f));
            o["docs"] = docs;

            var tags = new JObject();
            tags["moods"] = new JArray(Tags.Moods);
            tags["postures"] = new JArray(Tags.Postures);
            tags["moves"] = new JArray(Tags.Moves);
            o["tags"] = tags;

            // Only whether a key exists, never the key.
            var key2 = new JObject();
            try
            {
                var settings = LlmSettings.Load(File.ReadAllText(Path.Combine(DataDir, "llm.json")), EnvFile.Read(EnvPath));
                key2["name"] = settings.KeyName;
                key2["found"] = !string.IsNullOrEmpty(settings.ApiKey);
            }
            catch (Exception) { key2["name"] = ""; key2["found"] = false; }
            o["key"] = key2;
            var d = PromptTemplates.Defaults();
            var defaults = new JObject();
            defaults["prompt:" + PromptTemplates.ConversationFile] = d.Conversation + "\n";
            defaults["prompt:" + PromptTemplates.SummaryFile] = d.Summary + "\n";
            defaults["prompt:" + PromptTemplates.WordingFile] = ParseJson(Json.Write(d.Wording));
            o["prompt_defaults"] = defaults;
            var required = new JObject();
            required["prompt:" + PromptTemplates.ConversationFile] = new JArray(PromptTemplates.ConversationRequired);
            required["prompt:" + PromptTemplates.SummaryFile] = new JArray(PromptTemplates.SummaryRequired);
            o["prompt_required"] = required;
            o["data_dir"] = DataDir;
            o["env_base_url"] = Environment.GetEnvironmentVariable("NF_LLM_BASE_URL");
            o["env_model"] = Environment.GetEnvironmentVariable("NF_LLM_MODEL");

            // Lives the player can wake up in. Only what the page needs to offer "playing as".
            var lives = new JArray();
            string livesDir = Path.Combine(DataDir, "lives");
            if (Directory.Exists(livesDir))
                foreach (var f in Directory.GetFiles(livesDir, "*.json").OrderBy(x => x, StringComparer.Ordinal))
                {
                    string lifeId = Path.GetFileNameWithoutExtension(f);
                    if (!IdRx.IsMatch(lifeId)) continue;
                    try
                    {
                        var life = ParseJson(File.ReadAllText(f)) as JObject;
                        var entry = new JObject();
                        entry["id"] = lifeId; entry["name"] = S(life, "name") ?? lifeId; entry["local"] = S(life, "local") ?? "";
                        lives.Add(entry);
                    }
                    catch (Exception) { }
                }
            o["lives"] = lives;
            return o;
        }

        // ---- Validation ----

        static Dictionary<string, JToken> Drafts(JObject body)
        {
            var drafts = new Dictionary<string, JToken>();
            var o = body["drafts"] as JObject;
            if (o != null)
                foreach (var p in o.Properties()) { PathFor(p.Name); drafts[p.Name] = p.Value; }
            return drafts;
        }

        static JToken Effective(Dictionary<string, JToken> drafts, string key)
        {
            JToken t;
            if (drafts.TryGetValue(key, out t)) return t;
            if (!File.Exists(PathFor(key))) return null;
            return ReadDoc(key)["data"];
        }

        static string S(JToken o, string key)
        {
            var t = o[key];
            return t != null && t.Type == JTokenType.String ? (string)t : null;
        }

        static bool IsInt(JToken t) { return t != null && (t.Type == JTokenType.Integer || (t.Type == JTokenType.Float && Math.Floor((double)t) == (double)t)); }
        static bool IsNum(JToken t) { return t != null && (t.Type == JTokenType.Integer || t.Type == JTokenType.Float); }

        static void Text(JToken o, string key, bool required, string what, List<string> errs)
        {
            var t = o[key];
            if (t == null || t.Type == JTokenType.Null) { if (required) errs.Add(what + " is missing."); return; }
            if (t.Type != JTokenType.String) { errs.Add(what + " must be text."); return; }
            if (required && ((string)t).Trim().Length == 0) errs.Add(what + " is empty.");
        }

        static void Range(JToken o, string key, int min, int max, string what, List<string> errs)
        {
            var t = o[key];
            if (t == null) return;
            if (!IsInt(t) || (double)t < min || (double)t > max) errs.Add(what + " must be a whole number from " + min + " to " + max + ".");
        }

        static void StringList(JToken o, string key, string what, List<string> errs)
        {
            var t = o[key];
            if (t == null) return;
            var a = t as JArray;
            if (a == null) { errs.Add(what + " must be a list."); return; }
            for (int i = 0; i < a.Count; i++)
                if (a[i].Type != JTokenType.String || ((string)a[i]).Trim().Length == 0) errs.Add(what + ", line " + (i + 1) + " is empty.");
        }

        /// <summary>An out-loud line is text, or {"line": text, "needs": what the player must know first}.</summary>
        static bool BarkOk(JToken t)
        {
            if (t.Type == JTokenType.String) return ((string)t).Trim().Length > 0;
            if (!(t is JObject)) return false;
            string line = S(t, "line");
            return line != null && line.Trim().Length > 0 && (t["needs"] == null || t["needs"].Type == JTokenType.String);
        }

        static HashSet<string> PlaceIds(JToken world)
        {
            var set = new HashSet<string>();
            var places = world == null ? null : world["places"] as JArray;
            if (places != null) foreach (var p in places) { string id = p is JObject ? S(p, "id") : null; if (id != null) set.Add(id); }
            return set;
        }

        static void ValidateLocal(string id, JToken t, JToken world, HashSet<string> localIds, List<string> errs, List<string> warns)
        {
            string f = "locals/" + id + ".json: ";
            var e = new List<string>();
            var o = t as JObject;
            if (o == null) { errs.Add(f + "must be a JSON object."); return; }
            var places = PlaceIds(world);

            if (S(o, "id") != id) e.Add("id must be '" + id + "', the same as the file name.");
            Text(o, "name", true, "Name", e);
            Text(o, "full_name", false, "Full name", e);
            Range(o, "age", 0, 120, "Age", e);
            foreach (var key in new[] { "job", "backstory", "voice", "knows_player" }) Text(o, key, false, key, e);
            foreach (var key in new[] { "troubles", "wants", "fears", "warms_to", "cools_to", "sample_lines", "fallback_lines" }) StringList(o, key, key, e);

            if (o["people"] != null)
            {
                var a = o["people"] as JArray;
                if (a == null) e.Add("people must be a list.");
                else for (int i = 0; i < a.Count; i++)
                {
                    if (!(a[i] is JObject)) { e.Add("People, row " + (i + 1) + " is not an entry."); continue; }
                    Text(a[i], "name", true, "People, row " + (i + 1) + ": name", e);
                    Text(a[i], "note", false, "People, row " + (i + 1) + ": note", e);
                    Text(a[i], "id", false, "People, row " + (i + 1) + ": id", e);
                    string pid = S(a[i], "id");
                    if (!string.IsNullOrEmpty(pid) && !localIds.Contains(pid)) warns.Add(f + "people row " + (i + 1) + " points at '" + pid + "', which is not a local. Gossip will not reach them.");
                    if (pid == id) e.Add("People, row " + (i + 1) + " points at this same local.");
                }
            }

            if (o["private"] != null)
            {
                var a = o["private"] as JArray;
                if (a == null) e.Add("Secrets (private) must be a list.");
                else for (int i = 0; i < a.Count; i++)
                {
                    if (!(a[i] is JObject)) { e.Add("Secret " + (i + 1) + " is not an entry."); continue; }
                    Text(a[i], "text", true, "Secret " + (i + 1) + ": text", e);
                    if (a[i]["trust"] == null) e.Add("Secret " + (i + 1) + ": trust level is missing.");
                    Range(a[i], "trust", 0, 100, "Secret " + (i + 1) + ": trust level", e);
                }
            }

            Range(o, "start_warmth", 0, 100, "Starting warmth", e);
            Range(o, "start_trust", 0, 100, "Starting trust", e);
            if (o["start_mood"] != null && !Tags.Has(Tags.Moods, S(o, "start_mood"))) e.Add("Starting mood must be one of: " + string.Join(", ", Tags.Moods) + ".");
            if (o["start_mood"] == null) e.Add("Starting mood is missing.");
            string home = S(o, "home");
            if (string.IsNullOrEmpty(home)) e.Add("Home is missing.");
            else if (!places.Contains(home)) e.Add("Home '" + home + "' is not a place in world.json.");

            if (o["schedule"] != null)
            {
                var a = o["schedule"] as JArray;
                if (a == null) e.Add("Schedule must be a list.");
                else
                {
                    var spans = new List<int[]>();
                    for (int i = 0; i < a.Count; i++)
                    {
                        string row = "Schedule row " + (i + 1);
                        if (!(a[i] is JObject)) { e.Add(row + " is not an entry."); continue; }
                        int from = TimeUtil.ParseHm(S(a[i], "from")), to = TimeUtil.ParseHm(S(a[i], "to"));
                        if (from < 0) e.Add(row + ": 'from' must be a time like 06:00.");
                        if (to < 0) e.Add(row + ": 'to' must be a time like 14:00 (24:00 for midnight).");
                        if (from >= 0 && to >= 0 && to <= from) e.Add(row + ": it ends (" + S(a[i], "to") + ") at or before it starts (" + S(a[i], "from") + "). A block cannot run past midnight; split it in two.");
                        if (from >= 0 && to > from) spans.Add(new[] { from, to, i + 1 });
                        string place = S(a[i], "place");
                        if (string.IsNullOrEmpty(place)) e.Add(row + ": place is missing.");
                        else if (!places.Contains(place)) e.Add(row + ": place '" + place + "' is not in world.json.");
                        Text(a[i], "activity", true, row + ": activity", e);
                        if (a[i]["fixed"] != null && a[i]["fixed"].Type != JTokenType.Boolean) e.Add(row + ": fixed must be true or false.");
                        StringList(a[i], "happening", row + ": happening", e);
                    }
                    spans.Sort((x, y) => x[0].CompareTo(y[0]));
                    for (int i = 1; i < spans.Count; i++)
                        if (spans[i][0] < spans[i - 1][1]) warns.Add(f + "schedule rows " + spans[i - 1][2] + " and " + spans[i][2] + " overlap. The earlier row in the list wins.");
                }
            }

            if (o["barks"] != null && o["barks"].Type != JTokenType.Null)
            {
                if (!(o["barks"] is JObject)) e.Add("Out-loud lines (barks) must be an object.");
                else foreach (var leaf in ((JObject)o["barks"]).Descendants().OfType<JArray>())
                    for (int i = 0; i < leaf.Count; i++)
                        if (!BarkOk(leaf[i])) e.Add("Out-loud lines, " + leaf.Path.Substring(leaf.Path.LastIndexOf("barks") + 5).TrimStart('.').Replace(".", ", ") + ": line " + (i + 1) + " is empty or not a line.");
            }
            if (o["adult"] != null && o["adult"].Type != JTokenType.Boolean) e.Add("Adult must be true or false.");
            Text(o, "romance", false, "Romance", e);
            StringList(o, "bonds_through", "bonds_through", e);
            if (o["story"] != null)
            {
                var a = o["story"] as JArray;
                if (a == null) e.Add("Story must be a list.");
                else
                {
                    var seen = new HashSet<string>();
                    for (int i = 0; i < a.Count; i++)
                    {
                        string row = "Story beat " + (i + 1);
                        if (!(a[i] is JObject)) { e.Add(row + " is not an entry."); continue; }
                        Text(a[i], "id", true, row + ": id", e);
                        if (!string.IsNullOrEmpty(S(a[i], "id")) && !seen.Add(S(a[i], "id"))) e.Add(row + ": id '" + S(a[i], "id") + "' is used twice.");
                        if (!IsInt(a[i]["day"]) || (double)a[i]["day"] < 1) e.Add(row + ": day must be a whole number, 1 or more.");
                        int at = TimeUtil.ParseHm(S(a[i], "time"));
                        if (at < 0 || at >= 1440) e.Add(row + ": time must be like 17:00.");
                        Text(a[i], "title", true, row + ": title", e);
                        Text(a[i], "default", false, row + ": default", e);
                        Text(a[i], "if_player", false, row + ": if_player", e);
                    }
                }
            }

            if (o["color"] != null)
            {
                var a = o["color"] as JArray;
                if (a == null || a.Count != 3 || a.Any(x => !IsNum(x) || (double)x < 0 || (double)x > 1)) e.Add("Colour must be three numbers from 0 to 1.");
            }
            foreach (var m in e) errs.Add(f + m);
        }

        static void ValidateWorld(JToken t, HashSet<string> localIds, List<string> errs)
        {
            string f = "world.json: ";
            var e = new List<string>();
            var o = t as JObject;
            if (o == null) { errs.Add(f + "must be a JSON object."); return; }
            Text(o, "town_name", true, "Town name", e);
            Text(o, "weather", false, "Weather", e);
            var clock = o["clock"] as JObject;
            if (clock == null) e.Add("Clock settings are missing.");
            else
            {
                foreach (var key in new[] { "start_time", "wake_time", "gossip_time" })
                {
                    int m = TimeUtil.ParseHm(S(clock, key));
                    if (m < 0 || m >= 1440) e.Add("Clock: " + key + " must be a time like 07:30.");
                }
                if (!IsNum(clock["typing_time_scale"]) || (double)clock["typing_time_scale"] <= 0) e.Add("Clock: typing_time_scale must be a number above 0.");
                // game_minutes_per_real_minute is the setting; real_minutes_per_day is the old one, still read when the new one is missing.
                foreach (var key in new[] { "game_minutes_per_real_minute", "real_minutes_per_day" })
                    if (clock[key] != null && clock[key].Type != JTokenType.Null && (!IsNum(clock[key]) || (double)clock[key] <= 0)) e.Add("Clock: " + key + " must be a number above 0.");
                if (!IsInt(clock["start_day"]) || (double)clock["start_day"] < 1) e.Add("Clock: start_day must be a whole number, 1 or more.");
            }
            var places = o["places"] as JArray;
            if (places == null || places.Count == 0) e.Add("There must be at least one place.");
            else
            {
                var seen = new HashSet<string>();
                for (int i = 0; i < places.Count; i++)
                {
                    string row = "Place " + (i + 1);
                    if (!(places[i] is JObject)) { e.Add(row + " is not an entry."); continue; }
                    string id = S(places[i], "id");
                    if (id == null || !Regex.IsMatch(id, "^[a-z][a-z0-9_]*$")) e.Add(row + ": id must be lower-case letters, digits and underscores.");
                    else if (!seen.Add(id)) e.Add(row + ": id '" + id + "' is used twice.");
                    Text(places[i], "name", true, row + ": name", e);
                    foreach (var key in new[] { "public", "visible", "wait" })
                        if (places[i][key] != null && places[i][key].Type != JTokenType.Boolean) e.Add(row + ": " + key + " must be true or false.");
                }
            }
            var locals = o["locals"] as JArray;
            if (locals == null) e.Add("The list of locals is missing.");
            else
            {
                var seen = new HashSet<string>();
                foreach (var l in locals)
                {
                    string id = l.Type == JTokenType.String ? (string)l : null;
                    if (id == null || !localIds.Contains(id)) e.Add("Local '" + l + "' is listed but has no file in locals/.");
                    else if (!seen.Add(id)) e.Add("Local '" + id + "' is listed twice.");
                }
            }
            foreach (var m in e) errs.Add(f + m);
        }

        static void ValidatePlayer(JToken t, JToken world, List<string> errs)
        {
            string f = "player.json: ";
            var o = t as JObject;
            if (o == null) { errs.Add(f + "must be a JSON object."); return; }
            var e = new List<string>();
            Text(o, "name", true, "Name", e);
            Range(o, "age", 0, 120, "Age", e);
            Text(o, "about", false, "About", e);
            Text(o, "pronouns", false, "Pronouns", e);
            string home = S(o, "home");
            if (!string.IsNullOrEmpty(home) && !PlaceIds(world).Contains(home)) e.Add("Home '" + home + "' is not a place in world.json.");
            foreach (var m in e) errs.Add(f + m);
        }

        static void ValidateLlm(JToken t, List<string> errs)
        {
            string f = "llm.json: ";
            var o = t as JObject;
            if (o == null) { errs.Add(f + "must be a JSON object."); return; }
            var e = new List<string>();
            string url = S(o, "base_url");
            Uri parsed;
            if (string.IsNullOrEmpty(url) || !Uri.TryCreate(url, UriKind.Absolute, out parsed) || (parsed.Scheme != "http" && parsed.Scheme != "https")) e.Add("Base URL must start with http:// or https://.");
            else if (!string.IsNullOrEmpty(parsed.UserInfo) || !string.IsNullOrEmpty(parsed.Query)) e.Add("Base URL must not carry a user name, password or query string.");
            Text(o, "model", true, "Model", e);
            string keyName = S(o, "key_name");
            if (string.IsNullOrEmpty(keyName) || !Regex.IsMatch(keyName, "^[A-Za-z_][A-Za-z0-9_]*$")) e.Add("Key name must be the name of the entry in .env.local (letters, digits, underscores), not the key itself.");
            Range(o, "max_tokens", 1, 100000, "Max tokens", e);
            Range(o, "timeout_seconds", 1, 600, "Timeout", e);
            if (o["json_mode"] != null && o["json_mode"].Type != JTokenType.Boolean) e.Add("JSON mode must be true or false.");
            if (o["extra"] != null && o["extra"].Type != JTokenType.Null && !(o["extra"] is JObject)) e.Add("Extra must be a JSON object, like {\"reasoning_effort\": \"minimal\"}.");

            // The key lives in .env.local and nowhere else.
            var secrets = EnvFile.Read(EnvPath).Values.Where(v => v != null && v.Length >= 6).ToList();
            foreach (var token in o.DescendantsAndSelf())
            {
                var prop = token as JProperty;
                if (prop != null && KeyishRx.IsMatch(prop.Name)) e.Add("'" + prop.Name + "' looks like a place for the key. The key stays in .env.local; this file only holds its name.");
                if (token.Type == JTokenType.String && secrets.Any(s => ((string)token).Contains(s))) e.Add("One of the values is a secret from .env.local. It must not be written to this file.");
            }
            foreach (var m in e) errs.Add(f + m);
        }

        static void ValidatePrompt(string name, JToken t, List<string> errs)
        {
            string f = "prompts/" + name + ": ";
            if (!File.Exists(PathFor("prompt:" + name))) { errs.Add(f + "this template file does not exist. The game decides which templates there are."); return; }
            if (name.EndsWith(".txt"))
            {
                if (t == null || t.Type != JTokenType.String) errs.Add(f + "must be text.");
                else if (((string)t).Trim().Length == 0) errs.Add(f + "is empty. Use 'Put back the built-in text' instead.");
                return;
            }
            var o = t as JObject;
            if (o == null) { errs.Add(f + "must be a JSON object."); return; }
            foreach (var p in o.Properties())
            {
                if (p.Name != "warmth" && p.Name != "trust")
                {
                    if (p.Value.Type != JTokenType.String || ((string)p.Value).Trim().Length == 0) errs.Add(f + p.Name + " is empty.");
                    continue;
                }
                var a = p.Value as JArray;
                if (a == null || a.Count == 0) { errs.Add(f + p.Name + " needs at least one step."); continue; }
                double last = -1;
                for (int i = 0; i < a.Count; i++)
                {
                    string row = f + p.Name + " step " + (i + 1);
                    if (!(a[i] is JObject) || !IsInt(a[i]["below"]) || S(a[i], "text") == null || S(a[i], "text").Trim().Length == 0) { errs.Add(row + " needs a 'below' number and some text."); continue; }
                    double below = (double)a[i]["below"];
                    if (below <= last) errs.Add(row + ": 'below' must be higher than the step before it.");
                    last = below;
                }
                if (last >= 0 && last < 101) errs.Add(f + p.Name + ": the last step must be 'below 101' so that 100 is covered.");
            }
        }

        /// <summary>Checks the given drafts together, against the files on disk for everything else. Throws when anything is wrong.</summary>
        static void Check(Dictionary<string, JToken> drafts, List<string> warns)
        {
            var errs = new List<string>();
            var localIds = new HashSet<string>(LocalIdsOnDisk());
            var world = Effective(drafts, "world");
            foreach (var kv in drafts)
            {
                if (kv.Key == "world") ValidateWorld(kv.Value, localIds, errs);
                else if (kv.Key == "player") ValidatePlayer(kv.Value, world, errs);
                else if (kv.Key == "llm") ValidateLlm(kv.Value, errs);
                else if (kv.Key.StartsWith("local:"))
                {
                    if (!File.Exists(PathFor(kv.Key))) errs.Add(RelFor(kv.Key) + ": this local has no file yet. Use New local.");
                    else ValidateLocal(kv.Key.Substring(6), kv.Value, world, localIds, errs, warns);
                }
                else if (kv.Key.StartsWith("prompt:")) ValidatePrompt(kv.Key.Substring(7), kv.Value, errs);
            }
            // When the world changes, every local must still fit it.
            if (drafts.ContainsKey("world") && errs.Count == 0)
                foreach (var id in localIds)
                    if (!drafts.ContainsKey("local:" + id))
                    {
                        var data = ReadDoc("local:" + id)["data"];
                        if (data != null) ValidateLocal(id, data, world, localIds, errs, new List<string>());
                    }
            if (errs.Count > 0) throw new UserError(errs);

            // Last word goes to the game's own loader and prompt builder.
            string dir = Overlay(drafts, drafts.Keys.Where(k => k.StartsWith("local:")).Select(k => k.Substring(6)));
            try
            {
                // Once as the game will run it, and once with no life, so the local who is being played is checked too.
                foreach (var life in new[] { null, GameSession.NoLife })
                {
                    var g = GameSession.Load(dir, EnvPath, null, new NoModel(), life);
                    foreach (var id in g.Residents.Defs.Keys.ToList()) g.Conversation.BuildSystemPrompt(id);
                }
                // The game quietly falls back to its built-in text when a template is unusable. Here that is said out loud.
                var problems = PromptTemplates.Load(dir).Problems;
                if (problems.Count > 0 && drafts.Keys.Any(k => k.StartsWith("prompt:"))) throw new UserError(problems.ToList());
                warns.AddRange(problems);
            }
            catch (UserError) { throw; }
            catch (Exception e) { throw new UserError("The game could not load this: " + e.Message); }
            finally { DeleteDir(dir); }
        }

        // ---- Throwaway copy of the data folder with drafts laid over it ----

        static string Overlay(Dictionary<string, JToken> drafts, IEnumerable<string> ensureLocals)
        {
            string dir = Path.Combine(Path.GetTempPath(), "nf-brain-" + Guid.NewGuid().ToString("N"));
            CopyDir(DataDir, dir);
            foreach (var kv in drafts)
            {
                string target = Path.Combine(dir, PathFor(kv.Key).Substring(DataDir.Length + 1));
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                File.WriteAllText(target, TextFor(kv.Key, kv.Value), new UTF8Encoding(false));
            }
            // A local that is not switched on in world.json can still be previewed and tested.
            string worldPath = Path.Combine(dir, "world.json");
            var world = ParseJson(File.ReadAllText(worldPath)) as JObject;
            var list = world["locals"] as JArray;
            if (list == null) { list = new JArray(); world["locals"] = list; }
            bool changed = false;
            foreach (var id in ensureLocals)
                if (!list.Any(x => (string)x == id)) { list.Add(id); changed = true; }
            if (changed) File.WriteAllText(worldPath, world.ToString(Formatting.Indented));
            return dir;
        }

        static void CopyDir(string from, string to)
        {
            Directory.CreateDirectory(to);
            foreach (var f in Directory.GetFiles(from))
                if (!f.EndsWith(".meta") && !f.EndsWith(".tmp")) File.Copy(f, Path.Combine(to, Path.GetFileName(f)));
            foreach (var d in Directory.GetDirectories(from)) CopyDir(d, Path.Combine(to, Path.GetFileName(d)));
        }

        static void DeleteDir(string dir)
        {
            try { if (dir != null && Path.GetFileName(dir).StartsWith("nf-brain-") && Directory.Exists(dir)) Directory.Delete(dir, true); } catch (Exception) { }
        }

        static void CleanOldTemp()
        {
            try { foreach (var d in Directory.GetDirectories(Path.GetTempPath(), "nf-brain-*")) DeleteDir(d); } catch (Exception) { }
        }

        // ---- Save ----

        static JObject Save(JObject body)
        {
            var drafts = Drafts(body);
            if (drafts.Count == 0) throw new UserError("Nothing to save.");
            var hashes = body["hashes"] as JObject ?? new JObject();
            bool force = (bool?)body["force"] ?? false;
            if (!force)
            {
                var moved = new List<string>();
                foreach (var key in drafts.Keys)
                    if ((string)hashes[key] != HashOfFile(PathFor(key))) moved.Add(RelFor(key));
                if (moved.Count > 0)
                {
                    var o = new JObject();
                    o["conflict"] = new JArray(moved.ToArray());
                    return o;
                }
            }
            var warns = new List<string>();
            Check(drafts, warns);
            var saved = new JObject();
            foreach (var kv in drafts)
            {
                WriteDoc(kv.Key, kv.Value);
                saved[kv.Key] = ReadDoc(kv.Key);
                Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "  saved " + RelFor(kv.Key));
            }
            var result = new JObject();
            result["saved"] = saved;
            result["warnings"] = new JArray(warns.ToArray());
            return result;
        }

        static JObject NewLocal(JObject body)
        {
            string id = ((string)body["id"] ?? "").Trim();
            string name = ((string)body["name"] ?? "").Trim();
            if (!IdRx.IsMatch(id)) throw new UserError("The id must start with a letter and use only lower-case letters, digits and underscores, like 'marcus'.");
            if (name.Length == 0) throw new UserError("Give the new local a name.");
            string key = "local:" + id;
            if (File.Exists(PathFor(key))) throw new UserError("There is already a local with the id '" + id + "'.");
            var world = ReadDoc("world")["data"];
            string home = PlaceIds(world).FirstOrDefault() ?? "";
            var o = new JObject();
            o["id"] = id; o["name"] = name; o["full_name"] = name; o["age"] = 30; o["job"] = "";
            o["backstory"] = ""; o["voice"] = "";
            o["troubles"] = new JArray(); o["people"] = new JArray(); o["private"] = new JArray();
            o["knows_player"] = "";
            o["start_warmth"] = 45; o["start_trust"] = 35; o["start_mood"] = "neutral";
            o["home"] = home; o["schedule"] = new JArray();
            o["fallback_lines"] = new JArray("Sorry. Lost my thread for a second.");
            o["color"] = new JArray(0.6, 0.6, 0.6);
            o["wants"] = new JArray(); o["fears"] = new JArray(); o["warms_to"] = new JArray(); o["cools_to"] = new JArray(); o["sample_lines"] = new JArray();
            WriteDoc(key, o);
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "  created " + RelFor(key));
            var result = new JObject();
            result["key"] = key;
            result["doc"] = ReadDoc(key);
            return result;
        }

        /// <summary>Writes the game's built-in templates as files, only when there are none yet.</summary>
        static JObject CreatePrompts()
        {
            string dir = Path.Combine(DataDir, PromptTemplates.Folder);
            if (Directory.Exists(dir) && Directory.GetFiles(dir).Any(f => !f.EndsWith(".meta"))) throw new UserError("The template files already exist.");
            PromptTemplates.WriteDefaults(DataDir);
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "  created the default prompt templates");
            return State();
        }

        // ---- Preview and test line: the game's own code ----

        sealed class NoModel : ILlmClient
        {
            public Task<string> Complete(IList<ChatMessage> messages, CancellationToken cancel) { throw new LlmException("No model is used for a preview."); }
        }

        /// <summary>Passes calls to the real client and keeps what came back, so the page can show the raw reply.</summary>
        sealed class Recorder : ILlmClient
        {
            readonly ILlmClient inner;
            public readonly List<string> Raw = new List<string>();
            public long Ms;
            public Recorder(ILlmClient inner) { this.inner = inner; }
            public async Task<string> Complete(IList<ChatMessage> messages, CancellationToken cancel)
            {
                var watch = Stopwatch.StartNew();
                try
                {
                    string text = await inner.Complete(messages, cancel);
                    Raw.Add(text);
                    return text;
                }
                finally { Ms += watch.ElapsedMilliseconds; }
            }
        }

        sealed class TestSession
        {
            public string Key, Dir, LocalId;
            public GameSession Game;
            public Recorder Model;
            public List<string> Problems = new List<string>();
        }

        static GameSession Stage(string dir, string id, JObject body, ILlmClient llm)
        {
            // "Playing as": empty means the life world.json names, "none" the stand-in player with no life.
            string life = ((string)body["life"] ?? "").Trim();
            if (life.Length > 0 && life != GameSession.NoLife && (!IdRx.IsMatch(life) || !File.Exists(Path.Combine(dir, "lives", life + ".json"))))
                throw new UserError("There is no life called '" + life + "'.");
            var g = GameSession.Load(dir, EnvPath, null, llm, life.Length == 0 ? null : life);
            if (g.Self != null && g.Self.Id == id) throw new UserError("In this life you are " + g.Self.Name + ", so nobody talks to " + g.Self.Name + ". Change \"Playing as\" to see them as someone you meet.");
            if (!g.Residents.States.ContainsKey(id)) throw new UserError("There is no local called '" + id + "'.");
            var state = g.Residents.States[id];
            if (IsInt(body["trust"])) state.Trust = Math.Max(0, Math.Min(100, (int)(double)body["trust"]));
            if (IsInt(body["warmth"])) state.Warmth = Math.Max(0, Math.Min(100, (int)(double)body["warmth"]));
            int day = IsInt(body["day"]) ? Math.Max(1, (int)(double)body["day"]) : g.Clock.Day;
            int minute = TimeUtil.ParseHm((string)body["time"]);
            if (minute < 0 || minute >= 1440) minute = (int)g.Clock.MinuteOfDay;
            g.Clock.Set(day, minute);
            return g;
        }

        static JObject Situation(GameSession g, string id)
        {
            var where = g.Residents.WhereIs(id);
            var s = g.Residents.States[id];
            var o = new JObject();
            o["clock"] = g.Clock.Label;
            o["place"] = g.Residents.PlaceName(where.Place);
            o["activity"] = where.Activity;
            o["fixed"] = where.Fixed;
            o["warmth"] = s.Warmth;
            o["trust"] = s.Trust;
            o["mood"] = s.Mood;
            o["player"] = g.Player.Name;
            return o;
        }

        static string LocalIdOf(JObject body)
        {
            string id = (string)body["id"] ?? "";
            if (!IdRx.IsMatch(id)) throw new UserError("Pick a local first.");
            return id;
        }

        static JObject Preview(JObject body)
        {
            string id = LocalIdOf(body);
            var drafts = Drafts(body);
            Check(drafts, new List<string>());
            string dir = Overlay(drafts, new[] { id });
            try
            {
                var g = Stage(dir, id, body, new NoModel());
                var o = Situation(g, id);
                o["prompt"] = g.Conversation.BuildSystemPrompt(id);
                return o;
            }
            catch (UserError) { throw; }
            catch (Exception e) { throw new UserError("The game could not build the prompt: " + e.Message); }
            finally { DeleteDir(dir); }
        }

        static void DropTest()
        {
            if (Test != null) DeleteDir(Test.Dir);
            Test = null;
        }

        static JObject TurnJson(TestSession t, string playerLine, Reply r)
        {
            var o = new JObject();
            o["player"] = playerLine;
            o["speaker"] = r.Speaker; o["say"] = r.Say; o["mood"] = r.Mood; o["posture"] = r.Posture; o["move"] = r.Move; o["feel"] = r.Feel; o["after"] = r.After;
            if (r.Plan != null)
            {
                var p = new JObject();
                p["place"] = t.Game.Residents.PlaceName(r.Plan.Place); p["day"] = r.Plan.Day; p["time"] = TimeUtil.FormatHm(r.Plan.Minute); p["note"] = r.Plan.Note;
                o["plan"] = p;
            }
            o["plan_rejected"] = r.PlanRejected;
            o["replies"] = new JArray(r.Replies.ToArray());
            o["failed"] = r.Failed; o["fail_reason"] = r.FailReason;
            o["think"] = r.Think;
            o["notes"] = new JArray(r.Notes.ToArray());
            o["raw"] = new JArray(t.Model.Raw.ToArray());
            o["ms"] = t.Model.Ms;
            o["problems"] = new JArray(t.Problems.ToArray());
            o["situation"] = Situation(t.Game, t.LocalId);
            t.Model.Raw.Clear(); t.Model.Ms = 0; t.Problems.Clear();
            return o;
        }

        static async Task<JToken> RunTest(JObject body)
        {
            string id = LocalIdOf(body);
            var drafts = Drafts(body);
            string line = ((string)body["line"] ?? "").Trim();
            bool restart = (bool?)body["restart"] ?? false;
            string key = Hash(Encoding.UTF8.GetBytes(id + "|" + (body["drafts"] ?? "").ToString(Formatting.None) + "|" + body["trust"] + "|" + body["warmth"] + "|" + body["day"] + "|" + body["time"] + "|" + body["life"]));

            var result = new JObject();
            var turns = new JArray();
            if (Test == null || Test.Key != key || restart)
            {
                DropTest();
                Check(drafts, new List<string>());
                var t = new TestSession { Key = key, LocalId = id, Dir = Overlay(drafts, new[] { id }) };
                try
                {
                    var settings = LlmSettings.Load(File.ReadAllText(Path.Combine(t.Dir, "llm.json")), EnvFile.Read(EnvPath));
                    if (settings.Problem() != null) throw new UserError("The model is not set up: " + settings.Problem() + ". The key belongs in .env.local in the game folder.");
                    t.Model = new Recorder(new OpenAiCompatClient(settings));
                    t.Game = Stage(t.Dir, id, body, t.Model);
                    t.Game.Conversation.Problem += p => t.Problems.Add(p);
                    result["model"] = settings.Model;
                }
                catch (Exception) { DeleteDir(t.Dir); throw; }
                Test = t;
                result["restarted"] = true;
                // They speak first, exactly as in the game.
                var greeting = await t.Game.Conversation.Begin(id);
                turns.Add(TurnJson(t, null, greeting));
            }
            if (line.Length > 0)
            {
                var g = Test.Game;
                g.Clock.AdvanceMinutes(2);
                g.Residents.Tick();
                var reply = await g.Conversation.Say(line);
                turns.Add(TurnJson(Test, ConversationEngine.CleanPlayerLine(line), reply));
            }
            result["turns"] = turns;
            result["prompt"] = Test.Game.Conversation.BuildSystemPrompt(id);
            return result;
        }

        static async Task<JToken> EndTest()
        {
            if (Test == null) throw new UserError("There is no test conversation running.");
            var t = Test;
            try
            {
                await t.Game.Conversation.End("goodbye");
                var s = t.Game.Residents.States[t.LocalId];
                var o = Situation(t.Game, t.LocalId);
                o["summary"] = s.Summary;
                o["facts"] = new JArray(s.Facts.Select(f => f.Text).ToArray());
                o["plans"] = new JArray(s.Plans.Select(p => (p.Day == t.Game.Clock.Day ? "today" : "day " + p.Day) + " at " + TimeUtil.FormatHm(p.Minute) + ", " + t.Game.Residents.PlaceName(p.Place) + (string.IsNullOrEmpty(p.Note) ? "" : " (" + p.Note + ")")).ToArray());
                o["problems"] = new JArray(t.Problems.ToArray());
                return o;
            }
            finally { DropTest(); }
        }
    }
}
