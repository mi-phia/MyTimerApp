using System.Text.Json;

namespace MyTimerApp.Core
{
    public class TimerPresetStorage
    {
        // JSONファイルの保存先
        private readonly string _filePath;

        // JSONの表示形式(改行を許可する設定)
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true
        };


        // コンストラクター
        public TimerPresetStorage()
        {
            string directoryPath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "MyTimerApp");

            Directory.CreateDirectory(directoryPath);

            _filePath = Path.Combine(
                directoryPath,
                "timer-presets.json");
        }


        // 設定時間を保存する
        public void Save(List<TimerPreset> presets)
        {
            string json = JsonSerializer.Serialize(
                presets,
                _jsonOptions);

            File.WriteAllText(_filePath, json);
        }


        // 設定時間を読み込む
        public List<TimerPreset> Load()
        {
            if (!File.Exists(_filePath))
            {
                return new List<TimerPreset>();
            }

            string json = File.ReadAllText(_filePath);

            return JsonSerializer.Deserialize<List<TimerPreset>>(json)
                ?? new List<TimerPreset>();
        }

    }
}