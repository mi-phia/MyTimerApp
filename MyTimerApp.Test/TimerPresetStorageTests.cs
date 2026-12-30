using MyTimerApp.Core;

namespace MyTimerApp.Test;

public class TimerPresetStorageTests : IDisposable
{
    // テスト専用の保存先
    private readonly string _directoryPath =
        Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

    private readonly TimerPresetStorage _storage;


    public TimerPresetStorageTests()
    {
        _storage = new TimerPresetStorage(_directoryPath);
    }


    // テスト終了後に一時フォルダーを削除する。
    public void Dispose()
    {
        if (Directory.Exists(_directoryPath))
        {
            Directory.Delete(_directoryPath, recursive: true);
        }
    }


    // 複数の設定を保存・読み込みすると、元の情報が維持されることを確認する。
    [Fact]
    public void SaveAndLoad_PreservesPresetData()
    {
        var preset1 = new TimerPreset
        {
            Name = "作業時間",
            Duration = new TimeSpan(0, 25, 30)
        };

        var preset2 = new TimerPreset
        {
            Name = "休憩時間",
            Duration = new TimeSpan(0, 5, 0)
        };

        var presets = new List<TimerPreset>
        {
            preset1,
            preset2
        };

        _storage.Save(presets);

        List<TimerPreset> loadedPresets = _storage.Load();

        Assert.Collection(
            loadedPresets,
            loaded =>
            {
                Assert.Equal(preset1.Id, loaded.Id);
                Assert.Equal(preset1.Name, loaded.Name);
                Assert.Equal(preset1.Duration, loaded.Duration);
            },
            loaded =>
            {
                Assert.Equal(preset2.Id, loaded.Id);
                Assert.Equal(preset2.Name, loaded.Name);
                Assert.Equal(preset2.Duration, loaded.Duration);
            });
    }


    // 保存ファイルが存在しない場合、空の一覧が返されることを確認する。
    [Fact]
    public void Load_ReturnsEmptyListWhenFileDoesNotExist()
    {
        List<TimerPreset> presets = _storage.Load();

        Assert.Empty(presets);
    }


    // 空の一覧を保存した場合、空の一覧として読み込めることを確認する。
    [Fact]
    public void Save_EmptyList_LoadsAsEmpty()
    {
        _storage.Save(new List<TimerPreset>());

        List<TimerPreset> loadedPresets = _storage.Load();

        Assert.Empty(loadedPresets);
    }


    // 保存済みの設定を再保存すると、古い内容が上書きされることを確認する。
    [Fact]
    public void Save_OverwritesPreviousData()
    {
        var originalPreset = new TimerPreset
        {
            Name = "作業時間",
            Duration = new TimeSpan(0, 25, 0)
        };

        _storage.Save(new List<TimerPreset> { originalPreset });

        var updatedPreset = new TimerPreset
        {
            Id = originalPreset.Id,
            Name = "集中作業",
            Duration = new TimeSpan(0, 50, 0)
        };

        _storage.Save(new List<TimerPreset> { updatedPreset });

        List<TimerPreset> loadedPresets = _storage.Load();

        var loadedPreset = Assert.Single(loadedPresets);

        Assert.Equal(originalPreset.Id, loadedPreset.Id);
        Assert.Equal("集中作業", loadedPreset.Name);
        Assert.Equal(new TimeSpan(0, 50, 0), loadedPreset.Duration);
    }


    // JSONの内容がnullの場合、空の一覧が返されることを確認する。
    [Fact]
    public void Load_ReturnsEmptyListWhenJsonIsNull()
    {
        string filePath = Path.Combine(
            _directoryPath,
            "timer-presets.json");

        File.WriteAllText(filePath, "null");

        List<TimerPreset> loadedPresets = _storage.Load();

        Assert.Empty(loadedPresets);
    }


    // JSONが壊れている場合、バックアップを作成して例外を発生させることを確認する。
    [Fact]
    public void Load_CreatesBackupWhenJsonIsInvalid()
    {
        string filePath = Path.Combine(
            _directoryPath,
            "timer-presets.json");

        const string invalidJson = "!";

        File.WriteAllText(filePath, invalidJson);

        Assert.Throws<InvalidDataException>(
            () => _storage.Load());

        // バックアップファイルが作成されたことを確認する。
        string[] backupFiles = Directory.GetFiles(
            _directoryPath,
            "timer-presets.json.*.bak");

        Assert.Single(backupFiles);

        // バックアップに元の内容が残っていることを確認する。
        Assert.Equal(
            invalidJson,
            File.ReadAllText(backupFiles[0]));

        // 元のファイルが退避されていることを確認する。
        Assert.False(File.Exists(filePath));
    }
}