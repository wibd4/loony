using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace loony.windows
{
    public class AutoStartConfig
    {
        private bool enabled = true;

        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "loony"
        );

        private static readonly string FilePath = Path.Combine(FolderPath, "autoStart.json");

        public AutoStartConfig(bool e)
        {
            enabled = e;
        }

        public AutoStartConfig()
        {
            enabled = Load();
        }

        public void Start()
        {
            Save(enabled);

            string taskName = "LoonyAutoStart";
            string exePath = Application.ExecutablePath;

            // Передаем аргумент --minimized при автозапуске
            string args = enabled
                ? $"/create /tn \"{taskName}\" /tr \"\\\"{exePath}\\\" --minimized\" /sc onlogon /rl highest /f"
                : $"/delete /tn \"{taskName}\" /f";

            Process.Start(new ProcessStartInfo
            {
                FileName = "schtasks.exe",
                Arguments = args,
                WindowStyle = ProcessWindowStyle.Hidden,
                CreateNoWindow = true
            });
        }

        public static bool Load()
        {
            if (!File.Exists(FilePath))
            {
                Save(true);
                return true;
            }

            try
            {
                string json = File.ReadAllText(FilePath);
                var data = JsonSerializer.Deserialize<AutoStartModel>(json);
                return data?.AutoStart ?? false;
            }
            catch
            {
                Save(false);
                return false;
            }
        }

        private static void Save(bool value)
        {
            Directory.CreateDirectory(FolderPath);

            var data = new AutoStartModel { AutoStart = value };
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(FilePath, json);
        }

        private class AutoStartModel
        {
            public bool AutoStart { get; set; }
        }
    }
}
