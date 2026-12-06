using System;
using System.IO;

namespace NovemberForever.Sim
{
    public static class SaveSystem
    {
        public const int Version = 1;

        public static void Save(string path, SaveData data)
        {
            data.Version = Version;
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, Json.Write(data));
            if (File.Exists(path)) File.Delete(path);
            File.Move(tmp, path);
        }

        /// <summary>Null when there is no save, or it cannot be read. A bad save never stops the game.</summary>
        public static SaveData Load(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                var data = Json.Parse<SaveData>(File.ReadAllText(path));
                if (data == null || data.Version != Version || data.Day < 1 || data.Locals == null) return null;
                return data;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
