using Core.Sim;

namespace Core.Tests;

public class TuningLoaderTests
{
    [Fact]
    public void Loads_valid_tuning()
    {
        string path = WriteTempTuning("""{ "tickRateHz": 30 }""");
        try
        {
            Tuning tuning = TuningLoader.Load(path);
            Assert.Equal(30u, tuning.TickRateHz);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{ "tickRateHz": 0 }""")]
    [InlineData("""{ "tickRateHz": -5 }""")]
    [InlineData("""{ "tickRateHz": 30.5 }""")]
    [InlineData("""{ "tickRateHz": "30" }""")]
    public void Invalid_tick_rate_reports_file_and_field(string json)
    {
        string path = WriteTempTuning(json);
        try
        {
            InvalidDataException error = Assert.Throws<InvalidDataException>(() => TuningLoader.Load(path));
            Assert.Contains(Path.GetFileName(path), error.Message);
            Assert.Contains("tickRateHz", error.Message);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Invalid_json_reports_file()
    {
        string path = WriteTempTuning("not json");
        try
        {
            InvalidDataException error = Assert.Throws<InvalidDataException>(() => TuningLoader.Load(path));
            Assert.Contains(Path.GetFileName(path), error.Message);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Shipped_tuning_file_is_valid()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "tuning.json");
        Tuning tuning = TuningLoader.Load(path);
        Assert.Equal(30u, tuning.TickRateHz);
    }

    private static string WriteTempTuning(string json)
    {
        string path = Path.Combine(Path.GetTempPath(), $"tuning-{Guid.NewGuid():N}.json");
        File.WriteAllText(path, json);
        return path;
    }
}