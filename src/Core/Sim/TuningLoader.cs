using System.Text.Json;

namespace Core.Sim;

public static class TuningLoader
{
    public static Tuning Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Tuning file not found.", path);
        }

        string fileName = Path.GetFileName(path);
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(File.ReadAllText(path));
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException($"{fileName}: invalid JSON. {exception.Message}", exception);
        }

        using (document)
        {
            if (!document.RootElement.TryGetProperty("tickRateHz", out JsonElement tickRateElement))
            {
                throw new InvalidDataException($"{fileName}: missing required field 'tickRateHz'.");
            }

            if (tickRateElement.ValueKind != JsonValueKind.Number
                || !tickRateElement.TryGetUInt32(out uint tickRateHz)
                || tickRateHz == 0)
            {
                throw new InvalidDataException($"{fileName}: 'tickRateHz' must be a positive integer.");
            }

            return new Tuning(tickRateHz);
        }
    }
}