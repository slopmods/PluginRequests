using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using ArkhamLauncher;

namespace ListChecker
{
    internal static partial class Requests
    {
        private const string AddedBy = "addedBy", Plugin = "plugin", Plugins = "plugins", ListVersion = "listVersion", OlderVersions = "olderVersions", Schema = "schema";
        private const long MaxDownload = 1024L * 1024 * 1024;

        private static readonly JsonSerializerOptions Readable = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

        [GeneratedRegex("^(?<Game>asylum|city)/[A-Za-z0-9_-]{1,70}[.]json$")]
        private static partial Regex PluginPath();

        public static int Check(string Before, string After)
        {
            Dictionary<string, string> Old = FilesIn(Before), New = FilesIn(After);
            string[] Changed = [.. Old.Keys.Union(New.Keys).Where(Name => Old.GetValueOrDefault(Name) != New.GetValueOrDefault(Name)).Order(StringComparer.Ordinal)];
            if (Changed.Length != 1 || PluginPath().Match(Changed[0]) is not { Success: true } Path_)
            {
                return Fail($"Change requests can only change one plugin at a time. Changed files: {(Changed.Length == 0 ? "none" : string.Join(", ", Changed))}");
            }
            string Name = Changed[0], Game = Path_.Groups["Game"].Value;
            JsonObject? Was = Old.ContainsKey(Name) ? Read(Path.Combine(Before, Name)) : null, Is = New.ContainsKey(Name) ? Read(Path.Combine(After, Name)) : null;
            if (Is == null)
            {
                Console.WriteLine($"Removes {Was![Plugin]!["name"]} from the list.");
            }
            else if (Was != null && !JsonNode.DeepEquals(Was[AddedBy], Is[AddedBy]))
            {
                return Fail("\"addedBy\" can't be changed.");
            }
            else if (Was == null && Old.Keys.Any(Other => Other.Equals(Name, StringComparison.OrdinalIgnoreCase)))
            {
                return Fail("This plugin already exists.");
            }
            if (Is != null && ((JsonObject)Is[Plugin]!).ContainsKey(OlderVersions))
            {
                return Fail("\"olderVersions\" gets added when publishing and can't be part of a change request.");
            }

            string Folder = Directory.CreateTempSubdirectory("list").FullName;
            try
            {
                Write(Path.Combine(Folder, "curated-plugins.json"), PluginsIn(After, Game), 1);
                // Rules from main
                foreach (string Rules in new[] { "SETTINGS.md", "ENGINE.md" })
                {
                    File.Copy(Path.Combine(Before, "rules", Game, Rules), Path.Combine(Folder, Rules));
                }
                int Result = Program.CheckList(Path.Combine(Folder, "curated-plugins.json"));
                return Result != 0 ? Result : Is == null ? 0 : CheckDownload((JsonObject)Is[Plugin]!);
            }
            finally
            {
                Directory.Delete(Folder, true);
            }
        }

        private static int Fail(string Problem)
        {
            Console.Error.WriteLine("  Problem: " + Problem);
            return 1;
        }

        private static Dictionary<string, string> FilesIn(string Root)
        {
            Dictionary<string, string> Found = new(StringComparer.Ordinal);
            Stack<DirectoryInfo> Folders = new([new DirectoryInfo(Root)]);
            while (Folders.TryPop(out DirectoryInfo? Folder))
            {
                foreach (FileSystemInfo One in Folder.EnumerateFileSystemInfos("*", new EnumerationOptions { AttributesToSkip = 0 }))
                {
                    string Name = Path.GetRelativePath(Root, One.FullName).Replace('\\', '/');
                    if (Name == ".git")
                    {
                        continue;
                    }
                    // Never follow symlinks
                    if (One.LinkTarget != null)
                    {
                        Found[Name] = "link to " + One.LinkTarget;
                    }
                    else if (One is DirectoryInfo Below)
                    {
                        Folders.Push(Below);
                    }
                    else
                    {
                        Found[Name] = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(One.FullName)));
                    }
                }
            }
            return Found;
        }

        private static JsonObject Read(string FilePath)
        {
            string Name = Path.GetFileName(FilePath);
            try
            {
                if (JsonNode.Parse(File.ReadAllText(FilePath), null, new JsonDocumentOptions { AllowDuplicateProperties = false }) is JsonObject { Count: 2 } Whole && Whole[Plugin] is JsonObject && Whole[AddedBy] is JsonObject { Count: 2 } Who
                    && Who["id"]?.GetValueKind() == JsonValueKind.Number && Who["name"]?.GetValueKind() == JsonValueKind.String)
                {
                    return Whole;
                }
            }
            catch (JsonException e)
            {
                throw new InvalidDataException($"Could not read {Name}: {e.Message}");
            }
            throw new InvalidDataException($"{Name} needs \"{AddedBy}\" with \"id\" and \"name\", and \"{Plugin}\". Nothing else is allowed.");
        }

        private static int CheckDownload(JsonObject Entry)
        {
            if (Entry["download"]?.GetValue<string>() is not string Link)
            {
                Console.WriteLine("  This download has to be checked manually.");
                return 0;
            }
            string Saved = Path.GetTempFileName();
            try
            {
                using (HttpClient Client = new() { Timeout = TimeSpan.FromMinutes(5) })
                using (HttpResponseMessage Answer = Client.Send(new HttpRequestMessage(HttpMethod.Get, Link) { Headers = { { "User-Agent", "ListChecker" } } }, HttpCompletionOption.ResponseHeadersRead))
                {
                    if (!Answer.IsSuccessStatusCode)
                    {
                        return Fail($"Download link is not working ({(int)Answer.StatusCode}).");
                    }
                    using Stream From = Answer.Content.ReadAsStream();
                    using FileStream To = File.Create(Saved);
                    byte[] Part = new byte[81920];
                    for (int Length = From.Read(Part); Length > 0; Length = From.Read(Part))
                    {
                        To.Write(Part, 0, Length);
                        if (To.Length > MaxDownload)
                        {
                            return Fail("The download is larger than 1GB.");
                        }
                    }
                }
                string Whole = HashOf(Saved);
                if (Entry["sha256"]?.GetValue<string>() is string Wanted && Wanted != Whole)
                {
                    return Fail($"The checksum doesn't match the list. The download has {Whole}");
                }
                HashSet<string> Inside = [Whole];
                try
                {
                    using ZipArchive Zip = ZipFile.OpenRead(Saved);
                    foreach (ZipArchiveEntry One in Zip.Entries.Where(One => One.Name.Length > 0 && One.Length < 64 * 1024 * 1024))
                    {
                        using Stream Data = One.Open();
                        Inside.Add(Convert.ToHexString(SHA256.HashData(Data)));
                    }
                }
                catch (InvalidDataException)
                {
                    Console.WriteLine("  The download is not a .zip file. Its contents were not checked.");
                    return 0;
                }
                string?[] Missing = [.. Entry["files"]!.AsArray().Where(One => !Inside.Contains(One!["sha256"]!.GetValue<string>())).Select(One => One!["to"]!.GetValue<string>())];
                if (Missing.Length > 0)
                {
                    return Fail($"These files are missing or have a different checksum: {string.Join(", ", Missing)}");
                }
                Console.WriteLine("  All checksums of the download are correct.");
                return 0;
            }
            catch (Exception e) when (e is HttpRequestException or TaskCanceledException or UriFormatException)
            {
                return Fail("Download link is not working: " + e.Message);
            }
            finally
            {
                File.Delete(Saved);
            }
        }

        private static string HashOf(string FilePath)
        {
            using FileStream Source = File.OpenRead(FilePath);
            return Convert.ToHexString(SHA256.HashData(Source));
        }

        public static int Build(string Repo, string Game, string Current, string Into)
        {
            if (Game is not ("asylum" or "city"))
            {
                return Fail($"Unknown game '{Game}'.");
            }
            JsonArray Found = PluginsIn(Repo, Game);
            (JsonArray Now, int Version) = ReadList(Current);
            if (WithoutOlder(Now).SequenceEqual(WithoutOlder(Found)))
            {
                Console.WriteLine($"No changes since list version {Version}.");
                return 0;
            }
            KeepOlder(Found, Now);
            Write(Into, Found, Version + 1);
            Console.WriteLine($"List version {Version + 1}: {Found.Count} plugin(s).");
            foreach (string Gone in NamesOf(Now).Except(NamesOf(Found)))
            {
                Console.WriteLine($"  Removed: {Gone}");
            }
            foreach (string Added in NamesOf(Found).Except(NamesOf(Now)))
            {
                Console.WriteLine($"  Added or updated: {Added}");
            }
            return 0;
        }

        public static int Again(string Old, string Current, string Into)
        {
            (JsonArray Found, int Was) = ReadList(Old);
            (JsonArray Now, int Version) = ReadList(Current);
            Version++;
            KeepOlder(Found, Now);
            Write(Into, Found, Version);
            Console.WriteLine($"Restored list version {Was} as {Version}: {Found.Count} plugin(s).");
            return 0;
        }

        private static string[] WithoutOlder(JsonArray List) => [.. List.Select(One =>
        {
            JsonObject Entry = One!.DeepClone().AsObject();
            Entry.Remove(OlderVersions);
            return Entry.ToJsonString();
        }).Order(StringComparer.Ordinal)];

        private static void KeepOlder(JsonArray Found, JsonArray Now)
        {
            foreach (JsonObject Entry in Found.OfType<JsonObject>())
            {
                if (MainOf(Entry) is not (string Name, string Sum) || Now.OfType<JsonObject>().FirstOrDefault(One => MainOf(One)?.Name.Equals(Name, StringComparison.OrdinalIgnoreCase) == true) is not JsonObject Was)
                {
                    continue;
                }
                HashSet<string> Known = new(StringComparer.OrdinalIgnoreCase) { Sum };
                JsonObject Older = [];
                foreach (IGrouping<string, string> Version in OlderOf(Was).Append((Version: Was["version"]!.ToString().Trim(), MainOf(Was)!.Value.Sum)).Concat(OlderOf(Entry))
                    .Where(One => One.Version.Length <= 30 && Known.Add(One.Sum)).GroupBy(One => One.Version, One => One.Sum))
                {
                    string[] Sums = [.. Version];
                    Older[Version.Key] = Sums.Length == 1 ? Sums[0] : new JsonArray([.. Sums.Select(One => JsonValue.Create(One))]);
                }
                Entry.Remove(OlderVersions);
                if (Older.Count > 0)
                {
                    Entry[OlderVersions] = Older;
                }
            }
        }

        private static (string Name, string Sum)? MainOf(JsonObject Entry) => Entry["files"] is JsonArray Files
            && Files.FirstOrDefault(One => One?["to"]?.ToString().EndsWith(".asi", StringComparison.OrdinalIgnoreCase) == true) is JsonObject Main && Main["sha256"]?.ToString() is string Sum
            ? (Main["to"]!.ToString().Replace('\\', '/').Split('/')[^1], Sum) : null;

        private static IEnumerable<(string Version, string Sum)> OlderOf(JsonObject Entry) => Entry[OlderVersions] is not JsonObject Older ? []
            : Older.SelectMany(One => (One.Value is JsonArray Several ? Several : new JsonArray(One.Value?.DeepClone())).Select(Sum => (One.Key.Trim(), Sum?.ToString() ?? "")));

        private static IEnumerable<string> NamesOf(JsonArray List) => List.Select(One => $"{One!["name"]} {One["version"]}");

        private static (JsonArray Plugins, int Version) ReadList(string FilePath) => JsonNode.Parse(File.ReadAllText(FilePath)) is JsonObject List && List[Plugins] is JsonArray Found && List[ListVersion]?.GetValue<int>() is int Version
            ? (Found, Version) : throw new InvalidDataException($"{FilePath} isn't a plugin list.");

        private static JsonArray PluginsIn(string Repo, string Game)
        {
            string Folder = Path.Combine(Repo, Game);
            return [.. (Directory.Exists(Folder) ? Directory.GetFiles(Folder, "*.json") : []).Select(FilePath => Read(FilePath)[Plugin]!.DeepClone()).OrderBy(One => One["name"]?.ToString(), StringComparer.OrdinalIgnoreCase)];
        }

        private static void Write(string FilePath, JsonArray Found, int Version)
        {
            JsonObject List = new() { [Schema] = 2, [ListVersion] = Version, [Plugins] = Found.DeepClone() };
            File.WriteAllText(FilePath, List.ToJsonString(Readable).Replace("\r\n", "\n", StringComparison.Ordinal) + "\n");
        }
    }
}
