using System.IO.Compression;
using System.Security.Cryptography;
using ArkhamLauncher;

namespace ListChecker
{
    internal static class Program
    {
        private static int Main(string[] Args)
        {
            try
            {
                return Args.FirstOrDefault()?.ToLowerInvariant() switch
                {
                    "check" when Args.Length >= 2 => Args.Skip(1).Select(CheckList).Max(),
                    "hash" when Args.Length >= 2 => Hash(Args.Skip(1)),
                    "uninstall" when Args.Length == 3 => ShowUninstall(Args[1], Args[2]),
                    "request" when Args.Length == 3 => Requests.Check(Args[1], Args[2]),
                    "build" when Args.Length == 5 => Requests.Build(Args[1], Args[2], Args[3], Args[4]),
                    "again" when Args.Length == 4 => Requests.Again(Args[1], Args[2], Args[3]),
                    _ => Usage()
                };
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException)
            {
                Console.Error.WriteLine("Error: " + e.Message);
                return 1;
            }
        }

        private static int Usage()
        {
            Console.WriteLine("""
                ListChecker: Checks the curated plugin lists of the launchers.

                  ListChecker check <list.json>...     Reads each list the same way the launchers do and shows all problems.
                                                       Needs SETTINGS.md and ENGINE.md in the same folder to check "settings",
                                                       "keys", "keybinds", "textureGroups" and "engine".
                  ListChecker hash  <file or zip>...   Shows the SHA256 checksums of files, including all files inside of a zip.
                  ListChecker uninstall <list.json> <game folder>
                                                       Shows which files UNINSTALL would delete with "removeOnUninstall".
                                                       Use the main game folder (contains Binaries and BmGame). Nothing
                                                       gets deleted.

                For the PluginRequests repo (used by GitHub):

                  ListChecker request <main> <request>  Checks a change request. Only one plugin can be added, updated or
                                                       removed at a time.
                  ListChecker build <repo> <asylum or city> <list.json> <new list.json>
                                                       Creates a new list with all plugins from the repo and increases
                                                       listVersion. Does nothing if there are no changes.
                  ListChecker again <old list.json> <list.json> <new list.json>
                                                       Restores an old list by giving it a new listVersion.
                """);
            return 2;
        }

        private static readonly Version FoldersInAsylum = new(2, 6, 18, 18), FoldersInCity = new(1, 6, 17, 18);

        internal static int CheckList(string ListPath)
        {
            Console.WriteLine(ListPath + ":");
            List<string> Problems = [];
            CuratedListFile List;
            try
            {
                List = CuratedListFormat.Parse(File.ReadAllBytes(ListPath), Problems);
            }
            catch (InvalidDataException e)
            {
                Console.Error.WriteLine("  " + e.Message);
                return 1;
            }
            Console.WriteLine($"  Format {List.Schema}, list version {List.ListVersion}, {List.Plugins.Count} plugin(s):");
            foreach (CuratedPlugin Plugin in List.Plugins)
            {
                string From = Plugin.Source.Type switch
                {
                    PluginSource.Nexus => $"Nexusmods {Plugin.Source.GameDomain} mod {Plugin.Source.ModId}",
                    PluginSource.Site => $"website {Plugin.Source.Url}",
                    _ => $"download from {Plugin.Source.Url}"
                };
                Console.WriteLine($"    {Plugin.Name} {Plugin.Version} (id {Plugin.Id}; {From}; {Plugin.Files.Count} file(s), {Plugin.Requires.Count} requirement(s), {Plugin.Settings?.Count ?? 0} setting(s), {Plugin.Keys?.Count ?? 0} key(s) and {Plugin.TextureGroups?.Count ?? 0} texture group(s), {Plugin.Engine?.Count ?? 0} value(s) in BmEngine.ini, {Plugin.Keybinds?.Count ?? 0} keybind(s))");
                if (Plugin.Incompatible is { Count: > 0 } Stores)
                {
                    Console.WriteLine($"      incompatible with the {string.Join(" and ", Stores)} version of the game");
                }
                if (Plugin.OlderVersions is { Count: > 0 } Older)
                {
                    Console.WriteLine($"      older versions: {string.Join(", ", Older.Values.Distinct())}");
                }
                foreach (PluginFolder Folder in Plugin.Folders ?? [])
                {
                    Console.WriteLine($"      folder {Folder.From} -> {Folder.To}");
                }
                if (Plugin.HasFolders && (Plugin.MinLauncher == null || Plugin.MinLauncher < (Plugin.MinLauncher.Major >= 2 ? FoldersInAsylum : FoldersInCity)))
                {
                    Problems.Add($"'{Plugin.Name}' uses \"folders\", which older launchers don't support. \"minLauncher\" has to be at least {FoldersInAsylum} for Arkham Asylum or {FoldersInCity} for Arkham City.");
                }
            }
            if (List.Plugins.Any(Plugin => Plugin.HasRules))
            {
                string Folder = Path.GetDirectoryName(Path.GetFullPath(ListPath))!, Catalogue = Path.Combine(Folder, "SETTINGS.md"), Engine = Path.Combine(Folder, "ENGINE.md");
                if (File.Exists(Catalogue))
                {
                    RuleCheck Rules = new(File.ReadAllText(Catalogue), File.Exists(Engine) ? File.ReadAllText(Engine) : null);
                    Problems.AddRange(List.Plugins.SelectMany(Rules.Problems).Select(Problem => Problem + "."));
                }
                else
                {
                    Problems.Add("Could not find SETTINGS.md. \"settings\", \"keys\", \"keybinds\", \"textureGroups\" and \"engine\" were not checked.");
                }
            }
            foreach (string Problem in Problems)
            {
                Console.Error.WriteLine("  Problem: " + Problem);
            }
            Console.WriteLine(Problems.Count == 0 ? "  OK: Ready to publish." : "  Fix these problems before publishing.");
            return Problems.Count == 0 ? 0 : 1;
        }

        private static int ShowUninstall(string ListPath, string GameRoot)
        {
            if (!Directory.Exists(GameRoot))
            {
                Console.Error.WriteLine($"Error: Could not find '{GameRoot}'.");
                return 1;
            }
            List<string> Problems = [];
            CuratedListFile List = CuratedListFormat.Parse(File.ReadAllBytes(ListPath), Problems);
            string Root = Path.GetFullPath(GameRoot);
            int Total = 0;
            foreach (CuratedPlugin Plugin in List.Plugins)
            {
                foreach (PluginRequirement Requirement in Plugin.Requires.Where(Requirement => Requirement.RemoveOnUninstall.Count > 0))
                {
                    Console.WriteLine($"{Plugin.Name}: {Requirement.Name}");
                    foreach (string Entry in Requirement.RemoveOnUninstall)
                    {
                        List<string> Found = [.. CuratedListFormat.FilesMatching(Root, Entry).Select(FilePath => Path.GetRelativePath(Root, FilePath)).Order(StringComparer.OrdinalIgnoreCase)];
                        Total += Found.Count;
                        Console.WriteLine($"  {Entry}: {(Found.Count == 0 ? "nothing" : Found.Count + " file(s)")}");
                        foreach (string FilePath in Found)
                        {
                            Console.WriteLine("    " + FilePath);
                        }
                    }
                }
            }
            Console.WriteLine($"UNINSTALL would delete {Total} file(s) in '{Root}'.");
            foreach (string Problem in Problems)
            {
                Console.Error.WriteLine("Problem: " + Problem);
            }
            return 0;
        }

        private static int Hash(IEnumerable<string> Paths)
        {
            foreach (string FilePath in Paths)
            {
                if (FilePath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"{FilePath}: \"sha256\": \"{Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(FilePath)))}\" (whole file, used for \"download\")");
                    using ZipArchive Zip = ZipFile.OpenRead(FilePath);
                    foreach (ZipArchiveEntry Entry in Zip.Entries.Where(Entry => Entry.Name.Length > 0))
                    {
                        using Stream Data = Entry.Open();
                        Console.WriteLine($"  \"from\": \"{Entry.FullName}\", \"sha256\": \"{Convert.ToHexString(SHA256.HashData(Data))}\"");
                    }
                }
                else
                {
                    Console.WriteLine($"\"{Path.GetFileName(FilePath)}\": \"sha256\": \"{Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(FilePath)))}\"");
                }
            }
            return 0;
        }
    }
}
