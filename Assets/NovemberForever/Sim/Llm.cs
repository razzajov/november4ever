using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace NovemberForever.Sim
{
    public class ChatMessage
    {
        public string Role;
        public string Content;
        public ChatMessage(string role, string content) { Role = role; Content = content; }
    }

    public class LlmException : Exception
    {
        public LlmException(string message) : base(message) { }
    }

    /// <summary>
    /// The provider is three settings: base URL, model, key. Anything that speaks
    /// OpenAI-compatible chat completions can be swapped in from the settings file.
    /// </summary>
    public class LlmSettings
    {
        public string BaseUrl;
        public string Model;
        /// <summary>Name of the entry in .env.local (or the environment) that holds the key.</summary>
        public string KeyName = "llm_api_key";
        public int MaxTokens = 1200;
        public int TimeoutSeconds = 20;
        /// <summary>Ask for a JSON object with response_format. Turn off for servers that reject it.</summary>
        public bool JsonMode = true;
        /// <summary>Extra request fields some providers need, merged into the body as they are.</summary>
        public JObject Extra;

        [Newtonsoft.Json.JsonIgnore] public string ApiKey;

        /// <summary>
        /// Settings come from the data file. The environment can override the base URL and model
        /// (NF_LLM_BASE_URL, NF_LLM_MODEL). The key is never in the data file: it comes from the
        /// environment or from .env.local.
        /// </summary>
        public static LlmSettings Load(string settingsJson, IDictionary<string, string> envFile)
        {
            var s = Json.Parse<LlmSettings>(settingsJson) ?? new LlmSettings();
            s.BaseUrl = Environment.GetEnvironmentVariable("NF_LLM_BASE_URL") ?? s.BaseUrl;
            s.Model = Environment.GetEnvironmentVariable("NF_LLM_MODEL") ?? s.Model;
            string key = Environment.GetEnvironmentVariable(s.KeyName);
            if (string.IsNullOrEmpty(key) && envFile != null) envFile.TryGetValue(s.KeyName, out key);
            s.ApiKey = key;
            return s;
        }

        public string Problem()
        {
            if (string.IsNullOrEmpty(BaseUrl)) return "no base URL set";
            if (string.IsNullOrEmpty(Model)) return "no model set";
            if (string.IsNullOrEmpty(ApiKey)) return "no key found for '" + KeyName + "'";
            return null;
        }
    }

    public static class EnvFile
    {
        /// <summary>Reads KEY=value lines. Missing file gives an empty set.</summary>
        public static Dictionary<string, string> Read(string path)
        {
            var result = new Dictionary<string, string>();
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return result;
            foreach (var raw in File.ReadAllLines(path))
            {
                var line = raw.Trim();
                if (line.Length == 0 || line[0] == '#') continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                var value = line.Substring(eq + 1).Trim();
                if (value.Length >= 2 && (value[0] == '"' || value[0] == '\'') && value[value.Length - 1] == value[0])
                    value = value.Substring(1, value.Length - 2);
                result[line.Substring(0, eq).Trim()] = value;
            }
            return result;
        }

        /// <summary>Looks for the file in a folder and then in each folder above it.</summary>
        public static string FindUpwards(string startDir, string fileName, int levels = 5)
        {
            var dir = startDir;
            for (int i = 0; i < levels && !string.IsNullOrEmpty(dir); i++)
            {
                var candidate = Path.Combine(dir, fileName);
                if (File.Exists(candidate)) return candidate;
                var parent = Directory.GetParent(dir);
                dir = parent == null ? null : parent.FullName;
            }
            return null;
        }
    }

    public interface ILlmClient
    {
        /// <summary>Returns the assistant's text. Throws LlmException on any failure.</summary>
        Task<string> Complete(IList<ChatMessage> messages, CancellationToken cancel);
    }

    /// <summary>
    /// Counts what goes to the model and what comes back, around whichever client is in use, so
    /// the cost of a play session can be seen. Tokens are an estimate: about four characters each.
    /// </summary>
    public sealed class LlmMeter : ILlmClient
    {
        readonly ILlmClient inner;
        public int Calls, Failed;
        public long CharsIn, CharsOut;

        public LlmMeter(ILlmClient inner) { this.inner = inner; }

        public long TokensIn { get { return CharsIn / 4; } }
        public long TokensOut { get { return CharsOut / 4; } }

        public async Task<string> Complete(IList<ChatMessage> messages, CancellationToken cancel)
        {
            Calls++;
            foreach (var m in messages) CharsIn += (m.Content ?? "").Length;
            try
            {
                string reply = await inner.Complete(messages, cancel).ConfigureAwait(true);
                CharsOut += (reply ?? "").Length;
                return reply;
            }
            catch (LlmException) { Failed++; throw; }
        }

        public string Summary()
        {
            return Calls + " model calls this session (" + Failed + " failed), about " + TokensIn + " tokens sent and " + TokensOut + " received.";
        }
    }

    public sealed class OpenAiCompatClient : ILlmClient
    {
        static readonly HttpClient Http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        readonly LlmSettings settings;

        public OpenAiCompatClient(LlmSettings settings) { this.settings = settings; }

        public async Task<string> Complete(IList<ChatMessage> messages, CancellationToken cancel)
        {
            string problem = settings.Problem();
            if (problem != null) throw new LlmException("Language model is not set up: " + problem);

            var body = new JObject();
            body["model"] = settings.Model;
            var list = new JArray();
            foreach (var m in messages)
            {
                var o = new JObject();
                o["role"] = m.Role;
                o["content"] = m.Content;
                list.Add(o);
            }
            body["messages"] = list;
            body["max_tokens"] = settings.MaxTokens;
            if (settings.JsonMode)
            {
                var format = new JObject();
                format["type"] = "json_object";
                body["response_format"] = format;
            }
            if (settings.Extra != null)
                foreach (var p in settings.Extra.Properties()) body[p.Name] = p.Value.DeepClone();

            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancel))
            using (var request = new HttpRequestMessage(HttpMethod.Post, settings.BaseUrl.TrimEnd('/') + "/chat/completions"))
            {
                timeout.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, settings.TimeoutSeconds)));
                request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + settings.ApiKey);
                request.Content = new StringContent(body.ToString(Newtonsoft.Json.Formatting.None), Encoding.UTF8, "application/json");

                string text;
                int status;
                try
                {
                    // Task.Run keeps the network wait off the caller's thread and context.
                    var result = await Task.Run(async () =>
                    {
                        using (var response = await Http.SendAsync(request, timeout.Token).ConfigureAwait(false))
                        {
                            string t = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                            return new KeyValuePair<int, string>((int)response.StatusCode, t);
                        }
                    }).ConfigureAwait(true);
                    status = result.Key;
                    text = result.Value;
                }
                catch (OperationCanceledException)
                {
                    if (cancel.IsCancellationRequested) throw;
                    throw new LlmException("The model took longer than " + settings.TimeoutSeconds + " seconds.");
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
                    content = (string)JObject.Parse(text).SelectToken("choices[0].message.content");
                }
                catch (Newtonsoft.Json.JsonException)
                {
                    throw new LlmException("The model service sent something that is not JSON.");
                }
                if (string.IsNullOrWhiteSpace(content)) throw new LlmException("The model sent an empty reply.");
                return content;
            }
        }
    }
}
