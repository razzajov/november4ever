using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace NovemberForever.Sim
{
    /// <summary>One JSON convention for data files and saves: snake_case keys.</summary>
    public static class Json
    {
        static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver { NamingStrategy = new SnakeCaseNamingStrategy() },
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore,
            Formatting = Formatting.Indented,
        };

        public static T Parse<T>(string text) { return JsonConvert.DeserializeObject<T>(text, Settings); }
        public static string Write(object value) { return JsonConvert.SerializeObject(value, Settings); }
    }

    public static class TimeUtil
    {
        /// <summary>"14:30" to minutes after midnight. Returns -1 when it is not a time.</summary>
        public static int ParseHm(string hm)
        {
            if (string.IsNullOrWhiteSpace(hm)) return -1;
            var parts = hm.Trim().Split(':');
            int h, m;
            if (parts.Length != 2 || !int.TryParse(parts[0], out h) || !int.TryParse(parts[1], out m)) return -1;
            if (h < 0 || h > 24 || m < 0 || m > 59 || (h == 24 && m != 0)) return -1;
            return h * 60 + m;
        }

        public static string FormatHm(double minuteOfDay)
        {
            int m = (int)Math.Floor(minuteOfDay) % 1440;
            if (m < 0) m += 1440;
            return (m / 60).ToString("00") + ":" + (m % 60).ToString("00");
        }
    }
}
