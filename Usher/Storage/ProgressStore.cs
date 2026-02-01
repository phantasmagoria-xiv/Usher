using System.Text.Json;
using Usher.Tutorials;

namespace Usher.Storage;

internal sealed class ProgressStore
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly string? path;
    private readonly Action<string> log;

    public ProgressStore(string? path, Action<string> log)
    {
        this.path = path;
        this.log = log;
        Current = Read();
    }

    public Progress Current { get; private set; }

    public void Keep(Progress progress)
    {
        if (progress == Current)
        {
            return;
        }

        Current = progress;
        if (path is null)
        {
            return;
        }

        try
        {
            File.WriteAllText(path, JsonSerializer.Serialize(progress, Options));
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException)
        {
            log($"Could not save tutorial progress to {path}. {failure.Message}");
        }
    }

    // A progress file that can't be read is not worth stopping for: the player only loses their ticks.
    private Progress Read()
    {
        if (path is null || !File.Exists(path))
        {
            return new();
        }

        try
        {
            return JsonSerializer.Deserialize<Progress>(File.ReadAllText(path), Options) ?? new();
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException or JsonException)
        {
            log($"Could not read tutorial progress from {path}. {failure.Message}");
            return new();
        }
    }
}
