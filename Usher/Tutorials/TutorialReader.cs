using System.Text.Json;
using System.Text.Json.Serialization;

namespace Usher.Tutorials;

// A file that was read: the tutorial when it is usable, and what is wrong with it when it is not.
internal sealed record TutorialFile(string FileName, Tutorial? Tutorial, IReadOnlyList<string> Problems);

internal static class TutorialReader
{
    // Files are written by hand, so comments and a stray comma are let through, and a misspelt name is not.
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) },
    };

    public static TutorialFile Read(string fileName, string json)
    {
        Tutorial? tutorial;
        try
        {
            tutorial = JsonSerializer.Deserialize<Tutorial>(json, Options);
        }
        catch (JsonException unreadable)
        {
            return new(fileName, null, [$"It can't be read. {unreadable.Message}"]);
        }

        if (tutorial is null)
        {
            return new(fileName, null, ["It is empty."]);
        }

        var problems = TutorialRules.BrokenBy(tutorial);
        return new(fileName, problems.Count == 0 ? tutorial : null, problems);
    }
}
