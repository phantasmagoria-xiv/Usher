using Usher.Tutorials;

namespace Usher.Storage;

internal sealed class TutorialLibrary(IReadOnlyList<string> folders, Action<string> log)
{
    public Catalogue Catalogue { get; private set; } = Catalogue.Empty;

    public void Reload()
    {
        Catalogue = Catalogue.Of(folders.Where(Directory.Exists).SelectMany(FilesIn).Select(Read));
        foreach (var problem in Catalogue.Problems)
        {
            log($"Tutorial file {problem.FileName}: {problem.Text}");
        }
    }

    private static IEnumerable<string> FilesIn(string folder) => Directory.EnumerateFiles(folder, "*.json").Order(StringComparer.OrdinalIgnoreCase);

    private static TutorialFile Read(string path)
    {
        var name = Path.GetFileName(path);
        try
        {
            return TutorialReader.Read(name, File.ReadAllText(path));
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException)
        {
            return new(name, null, [$"It can't be opened. {failure.Message}"]);
        }
    }
}
