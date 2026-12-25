// Keeps the files shared by 2-clean-services and 3-clean identical.
//
//   dotnet run tools/versions.cs            checks the files, used before a pull request
//   dotnet run tools/versions.cs -- sync    copies the shared files from 2-clean-services to 3-clean
//
// A file that exists in both versions is shared, unless it is listed in tools/different-files.txt.

const string source = "2-clean-services";
const string target = "3-clean";
const string listPath = "tools/different-files.txt";

if (!File.Exists(listPath))
{
    Console.Error.WriteLine("Run this from the root of the repository.");
    return 2;
}

var sync = args is ["sync"];
if (args.Length > 0 && !sync)
{
    Console.Error.WriteLine($"Unknown argument: {string.Join(' ', args)}");
    return 2;
}

var allowedToDiffer = File.ReadAllLines(listPath)
    .Select(line => line.Trim())
    .Where(line => line.Length > 0 && !line.StartsWith('#'))
    .ToHashSet();

var inBoth = GetFiles(source).Intersect(GetFiles(target)).Order().ToList();
var different = inBoth.Where(file => !AreSame(file)).ToHashSet();

var unexpected = inBoth.Where(file => different.Contains(file) && !allowedToDiffer.Contains(file)).ToList();
var outdated = allowedToDiffer.Where(file => !different.Contains(file)).Order().ToList();

foreach (var file in unexpected)
{
    if (sync)
        File.Copy(Path.Combine(source, file), Path.Combine(target, file), overwrite: true);

    Console.WriteLine($"{(sync ? "copied" : "differs")}: {file}");
}

foreach (var file in outdated)
    Console.WriteLine($"remove from {listPath}: {file}");

Console.WriteLine($"{inBoth.Count} files in both versions, {allowedToDiffer.Count} allowed to differ.");

return outdated.Count > 0 || (!sync && unexpected.Count > 0) ? 1 : 0;

static IEnumerable<string> GetFiles(string root)
    => Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
        .Select(path => Path.GetRelativePath(root, path).Replace('\\', '/'))
        .Where(path => !path.Split('/').Any(part => part is "bin" or "obj" or ".vs" or ".idea" or "TestResults"))
        .Where(path => !path.EndsWith(".user") && !path.Contains(".db"));

// Line endings are ignored, because Git may check them out differently.
static bool AreSame(string file)
    => ReadNormalized(Path.Combine(source, file)).SequenceEqual(ReadNormalized(Path.Combine(target, file)));

static IEnumerable<byte> ReadNormalized(string path)
    => File.ReadAllBytes(path).Where(value => value != '\r');
