using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace loony.windows
{
    public class AutoStartConfig
    {
        private const string TaskName = "LoonyAutoStart";

        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "loony"
        );

        private static readonly string FilePath = Path.Combine(FolderPath, "autoStart.json");

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        public bool Enabled { get; private set; }

        public AutoStartConfig() : this(Load()) { }

        public AutoStartConfig(bool enabled)
        {
            Enabled = enabled;
        }

        public void Start()
        {
            Save(Enabled);
            UpdateScheduledTask(Enabled);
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
                var model = JsonSerializer.Deserialize<AutoStartModel>(json);
                return model?.AutoStart ?? false;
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

            var model = new AutoStartModel { AutoStart = value };
            string json = JsonSerializer.Serialize(model, JsonOptions);
            File.WriteAllText(FilePath, json);
        }

        private static void UpdateScheduledTask(bool enable)
        {
            string exePath = Application.ExecutablePath;

            string arguments = enable
                ? $"/create /tn \"{TaskName}\" /tr \"\\\"{exePath}\\\" --minimized\" /sc onlogon /rl highest /f"
                : $"/delete /tn \"{TaskName}\" /f";

            var startInfo = new ProcessStartInfo
            {
                FileName = "schtasks.exe",
                Arguments = arguments,
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Hidden,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
        }

        private sealed class AutoStartModel
        {
            public bool AutoStart { get; set; }
        }

        public void SetAutoStart(bool starting)
        {
            Enabled = starting;
            Start();
        }

        public bool getStart()
        {
            return Enabled;
        }
    }
}