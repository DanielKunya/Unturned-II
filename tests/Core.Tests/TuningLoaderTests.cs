using Core.Sim;

namespace Core.Tests;

public class TuningLoaderTests
{
    [Fact]
    public void Loads_valid_tuning()
    {
        string path = WriteTempTuning(BuildTuningJson(ValidFields()));
        try
        {
            Tuning tuning = TuningLoader.Load(path);
            Assert.Equal(30u, tuning.TickRateHz);
            Assert.Equal(2.0f, tuning.CrouchSpeed);
            Assert.Equal(3.5f, tuning.WalkSpeed);
            Assert.Equal(6.0f, tuning.RunSpeed);
            Assert.Equal(0.35f, tuning.CapsuleRadius);
            Assert.Equal(1.8f, tuning.StandHeight);
            Assert.Equal(1.2f, tuning.CrouchHeight);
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

    [Theory]
    [InlineData("crouchSpeed", "\"2\"")]
    [InlineData("walkSpeed", "0")]
    [InlineData("runSpeed", "-1.5")]
    [InlineData("capsuleRadius", "\"x\"")]
    [InlineData("standHeight", "0")]
    [InlineData("crouchHeight", "-0.2")]
    public void Invalid_movement_field_reports_file_and_field(string field, string value)
    {
        Dictionary<string, string> fields = ValidFields();
        fields[field] = value;
        string path = WriteTempTuning(BuildTuningJson(fields));
        try
        {
            InvalidDataException error = Assert.Throws<InvalidDataException>(() => TuningLoader.Load(path));
            Assert.Contains(Path.GetFileName(path), error.Message);
            Assert.Contains(field, error.Message);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [InlineData("crouchSpeed")]
    [InlineData("walkSpeed")]
    [InlineData("runSpeed")]
    [InlineData("capsuleRadius")]
    [InlineData("standHeight")]
    [InlineData("crouchHeight")]
    public void Missing_movement_field_reports_file_and_field(string field)
    {
        Dictionary<string, string> fields = ValidFields();
        fields.Remove(field);
        string path = WriteTempTuning(BuildTuningJson(fields));
        try
        {
            InvalidDataException error = Assert.Throws<InvalidDataException>(() => TuningLoader.Load(path));
            Assert.Contains(Path.GetFileName(path), error.Message);
            Assert.Contains(field, error.Message);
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
        Assert.Equal(3.5f, tuning.WalkSpeed);
    }

    private static Dictionary<string, string> ValidFields() => new()
    {
        ["tickRateHz"] = "30",
        ["crouchSpeed"] = "2.0",
        ["walkSpeed"] = "3.5",
        ["runSpeed"] = "6.0",
        ["capsuleRadius"] = "0.35",
        ["standHeight"] = "1.8",
        ["crouchHeight"] = "1.2",
    };

    private static string BuildTuningJson(Dictionary<string, string> fields)
    {
        return "{ " + string.Join(", ", fields.Select(pair => $"\"{pair.Key}\": {pair.Value}")) + " }";
    }

    private static string WriteTempTuning(string json)
    {
        string path = Path.Combine(Path.GetTempPath(), $"tuning-{Guid.NewGuid():N}.json");
        File.WriteAllText(path, json);
        return path;
    }
}