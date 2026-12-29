using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ArkhamLauncher
{
    internal sealed record CuratedPlugin(string Id, string Name, string Author, string Description, string Version,
        Version? MinLauncher, Uri? Page, IReadOnlyList<PluginFile> Files, PluginSource Source, IReadOnlyList<PluginRequirement> Requires,
        IReadOnlyList<SettingRule>? Settings = null, IReadOnlyList<string>? Keys = null, IReadOnlyList<TextureRule>? TextureGroups = null,
        IReadOnlyList<PluginFolder>? Folders = null, string? DownloadSha256 = null, IReadOnlyList<EngineRule>? Engine = null, IReadOnlyList<string>? Keybinds = null,
        IReadOnlyList<string>? Incompatible = null, IReadOnlyDictionary<string, string>? OlderVersions = null)
    {
        public string? StoreAgainst(string GameVersion) => Incompatible?.FirstOrDefault(Store => GameVersion.StartsWith(Store, StringComparison.OrdinalIgnoreCase));

        public bool HasRules => Settings?.Count > 0 || Keys?.Count > 0 || TextureGroups?.Count > 0 || Engine?.Count > 0 || Keybinds?.Count > 0;

        public PluginFile MainFile => Files.First(File => File.To.EndsWith(".asi", StringComparison.OrdinalIgnoreCase));

        public bool HasFolders => Folders is { Count: > 0 };

        public string FolderNames => string.Join(" and ", (Folders ?? []).Select(Folder => "'" + Folder.To + "'"));
    }

    internal sealed record PluginFolder(string From, string To);

    internal sealed record SettingRule(string Setting, string? Force, bool IsLocked, string? Text, IReadOnlyList<string> Blocked, IReadOnlyList<AddedEntry> Added, string? Selected = null);

    internal sealed record EngineRule(string Section, string Name, string Value);

    internal sealed record TextureRule(string Group, int Size, bool IsLocked);

    internal sealed record AddedEntry(string Name, IReadOnlyDictionary<string, string> Values);

    internal sealed record PluginRequirement(string Name, string Short, Uri? Page, string Instructions, IReadOnlyList<string> Files,
        string? SearchFolder, IReadOnlyList<TextCheck> Contains, string? ExtractFolder, IReadOnlyList<string> RemoveOnUninstall,
        IReadOnlyList<string> RestoreOnUninstall);

    internal sealed record TextCheck(string File, IReadOnlyList<string> Text);

    internal sealed record PluginFile(string From, string To, string Sha256, bool Keep);

    internal sealed record PluginSource(string Type, Uri? Url, string? GameDomain, int ModId)
    {
        public const string Download = "download";
        public const string Nexus = "nexus";
        public const string Site = "site";

        public string SiteName => Type == Nexus ? "Nexusmods" : Url!.Host.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? Url.Host["www.".Length..] : Url.Host;

        public Uri? NexusFilesPage => Type == Nexus ? new Uri($"https://www.nexusmods.com/{GameDomain}/mods/{ModId}?tab=files") : null;
    }

    internal sealed record CuratedListFile(int Schema, int ListVersion, IReadOnlyList<CuratedPlugin> Plugins);

    // Shared with ListChecker
    internal static partial class CuratedListFormat
    {
        public const int SupportedSchema = 2;

        public static readonly IReadOnlyList<string> AllowedFolders = ["", "scripts", "plugins", "update"];

        public static readonly IReadOnlyList<string> AllowedExtensions = [".asi", ".dll", ".ini", ".cfg", ".toml", ".json", ".xml", ".txt"];

        public static readonly IReadOnlyList<string> Stores = ["Steam", "GOG", "Epic"];

        private static readonly string[] GameFolders = ["BmGame", "Engine", Programs];
        private const string Programs = "Binaries";

        [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true, GenerationMode = JsonSourceGenerationMode.Metadata)]
        [JsonSerializable(typeof(ListDocument))]
        private sealed partial class Reader : JsonSerializerContext;

        public static CuratedListFile Parse(byte[] Json, List<string> Problems)
        {
            ListDocument? Document;
            try
            {
                Document = JsonSerializer.Deserialize(Json, Reader.Default.ListDocument);
            }
            catch (JsonException e)
            {
                throw new InvalidDataException($"The curated list contains invalid JSON: {e.Message}", e);
            }
            if (Document == null)
            {
                throw new InvalidDataException("The curated list is empty.");
            }
            if (Document.Schema is not int Schema || Schema < 1)
            {
                throw new InvalidDataException("The curated list is missing a valid \"schema\" number.");
            }
            if (Schema > SupportedSchema)
            {
                throw new InvalidDataException($"The curated list uses format {Schema}. Only format {SupportedSchema} and older are supported.");
            }
            if (Document.ListVersion is not int ListVersion || ListVersion < 0)
            {
                throw new InvalidDataException("The curated list is missing a valid \"listVersion\" number.");
            }

            List<CuratedPlugin> Plugins = [];
            HashSet<string> Ids = new(StringComparer.OrdinalIgnoreCase);
            foreach (PluginDocument? Entry in Document.Plugins ?? [])
            {
                string Label = Entry?.Id ?? Entry?.Name ?? $"entry {Plugins.Count + Problems.Count + 1}";
                List<string> Mistakes = [], Notes = [];
                CuratedPlugin? Plugin = Entry == null ? null : Check(Entry, Mistakes, Notes);
                Problems.AddRange(Notes.Select(Note => $"'{Label}': {Note}."));
                if (Plugin != null && !Ids.Add(Plugin.Id))
                {
                    Mistakes.Add(Entry!.Id != null ? $"the id '{Plugin.Id}' is used twice" : $"another plugin already uses '{Plugin.MainFile.To}' as its main file");
                    Plugin = null;
                }
                if (Plugin == null)
                {
                    Problems.Add($"Skipped '{Label}': {(Mistakes.Count == 0 ? "empty entry" : string.Join("; ", Mistakes))}.");
                    continue;
                }
                Plugins.Add(Plugin);
            }
            return new CuratedListFile(Schema, ListVersion, Plugins);
        }

        public static string? SafeTarget(string? Path_)
        {
            if (string.IsNullOrWhiteSpace(Path_))
            {
                return null;
            }
            string Normalized = Path_.Trim().Replace('/', '\\');
            string[] Parts = Normalized.Split('\\');
            if (Path.IsPathRooted(Normalized) || Normalized.Contains(':', StringComparison.Ordinal) || Parts.Length > 2
                || !Parts.All(IsPlainName))
            {
                return null;
            }
            string Folder = Parts.Length == 2 ? Parts[0] : "";
            bool FolderAllowed = AllowedFolders.Contains(Folder, StringComparer.OrdinalIgnoreCase);
            bool ExtensionAllowed = AllowedExtensions.Contains(Path.GetExtension(Normalized), StringComparer.OrdinalIgnoreCase);
            return FolderAllowed && ExtensionAllowed ? Normalized : null;
        }

        public static string? SafeFolder(string? Path_)
        {
            if (SafeGamePath(Path_) is not string Normalized)
            {
                return null;
            }
            string[] Parts = Normalized.Split('\\');
            if (!Parts[0].Equals(Programs, StringComparison.OrdinalIgnoreCase))
            {
                return GameFolders.Contains(Parts[0], StringComparer.OrdinalIgnoreCase) ? Normalized : null;
            }
            // City uses Binaries\Win32
            string[] Below = Parts[(Parts.Length > 1 && Parts[1].Equals("Win32", StringComparison.OrdinalIgnoreCase) ? 2 : 1)..];
            return Below.Length > 1 || (Below.Length == 1 && !AllowedFolders.Contains(Below[0], StringComparer.OrdinalIgnoreCase)) ? Normalized : null;
        }

        private static List<PluginFolder> CheckFolders(JsonElement? Written, List<string> Mistakes)
        {
            List<PluginFolder> Folders = [];
            if (Written is not { ValueKind: not JsonValueKind.Null } All)
            {
                return Folders;
            }
            if (All.ValueKind != JsonValueKind.Array)
            {
                Mistakes.Add("\"folders\" has to be a list, e.g. [ \"BmGame\" ]");
                return Folders;
            }
            foreach (JsonElement One in All.EnumerateArray())
            {
                string? From = One.ValueKind == JsonValueKind.String ? One.GetString() : null, To = null;
                if (One.ValueKind == JsonValueKind.Object)
                {
                    foreach (JsonProperty Part in One.EnumerateObject())
                    {
                        string? Value = Part.Value.ValueKind == JsonValueKind.String ? Part.Value.GetString() : null;
                        switch (Part.Name.ToLowerInvariant())
                        {
                            case "from":
                                From = Value;
                                break;
                            case "to":
                                To = Value;
                                break;
                            default:
                                Mistakes.Add($"\"{Part.Name}\" in \"folders\" is not supported, use \"from\" and \"to\"");
                                break;
                        }
                    }
                }
                if (SafeGamePath(From) is not string Inside)
                {
                    Mistakes.Add($"\"{From}\" in \"folders\" has to be a folder inside of the archive, e.g. BmGame");
                    continue;
                }
                string[] Parts = Inside.Split('\\');
                int Own = Array.FindIndex(Parts, Part => GameFolders.Contains(Part, StringComparer.OrdinalIgnoreCase));
                if (To == null && Own < 0)
                {
                    Mistakes.Add($"the folder \"{From}\" needs a \"to\" with its location in the main game folder, e.g. BmGame/{From}");
                    continue;
                }
                To ??= string.Join('\\', Parts[Own..]);
                if (SafeFolder(To) is not string Target)
                {
                    Mistakes.Add($"the folder \"{To}\" can only go into {GameFolders[0]}, {GameFolders[1]} or its own folder in {Programs}");
                }
                else if (Folders.Any(Other => Other.To.Equals(Target, StringComparison.OrdinalIgnoreCase)))
                {
                    Mistakes.Add($"the folder \"{Target}\" is listed twice");
                }
                else
                {
                    Folders.Add(new PluginFolder(Inside, Target));
                }
            }
            return Folders;
        }

        private static CuratedPlugin? Check(PluginDocument Entry, List<string> Mistakes, List<string> Notes)
        {
            if (Entry.Id != null && !IdPattern().IsMatch(Entry.Id))
            {
                Mistakes.Add("\"id\" can only contain lower-case letters, digits and dashes");
            }
            if (string.IsNullOrWhiteSpace(Entry.Name))
            {
                Mistakes.Add("\"name\" is missing");
            }
            if (string.IsNullOrWhiteSpace(Entry.Version))
            {
                Mistakes.Add("\"version\" is missing");
            }
            Version? MinLauncher = null;
            if (Entry.MinLauncher != null && !System.Version.TryParse(Entry.MinLauncher, out MinLauncher))
            {
                Mistakes.Add("\"minLauncher\" is not a valid version number");
            }
            Uri? Page = null;
            if (Entry.Page != null && !TryHttps(Entry.Page, out Page))
            {
                Mistakes.Add("\"page\" has to be an https:// link");
            }

            List<PluginFile> Files = [];
            foreach (FileDocument? File in Entry.Files ?? [])
            {
                string? To = SafeTarget(File?.To);
                if (File == null || To == null)
                {
                    Mistakes.Add($"the file \"{File?.To}\" is not allowed. It has to be in the game folder, scripts, plugins or update and end in {string.Join(", ", AllowedExtensions)}");
                    continue;
                }
                if (File.Sha256 == null || !Sha256Pattern().IsMatch(File.Sha256))
                {
                    Mistakes.Add($"the file \"{To}\" is missing a valid \"sha256\" checksum");
                    continue;
                }
                if (Files.Any(Other => Other.To.Equals(To, StringComparison.OrdinalIgnoreCase)))
                {
                    Mistakes.Add($"the file \"{To}\" is listed twice");
                    continue;
                }
                string From = string.IsNullOrWhiteSpace(File.From) ? Path.GetFileName(To) : File.From.Trim().Replace('\\', '/');
                Files.Add(new PluginFile(From, To, File.Sha256.ToUpperInvariant(), File.Keep ?? To.EndsWith(".ini", StringComparison.OrdinalIgnoreCase)));
            }
            if (!Files.Any(File => File.To.EndsWith(".asi", StringComparison.OrdinalIgnoreCase)))
            {
                Mistakes.Add("\"files\" needs at least one .asi file");
            }

            PluginSource? Source = null;
            if (Entry.Download != null)
            {
                if (Entry.Source != null)
                {
                    Mistakes.Add("\"download\" and \"source\" can't be used together");
                }
                else if (TryHttps(Entry.Download, out Uri? Url))
                {
                    Source = new PluginSource(PluginSource.Download, Url, null, 0);
                }
                else
                {
                    Mistakes.Add("\"download\" has to be an https:// link");
                }
            }
            else if (Entry.Source != null)
            {
                // Format 1
                switch (Entry.Source.Type)
                {
                    case PluginSource.Download when TryHttps(Entry.Source.Url, out Uri? Url):
                        Source = new PluginSource(PluginSource.Download, Url, null, 0);
                        break;
                    case PluginSource.Download:
                        Mistakes.Add("\"download\" sources need an https:// \"url\"");
                        break;
                    case PluginSource.Nexus when Entry.Source.GameDomain != null && DomainPattern().IsMatch(Entry.Source.GameDomain) && Entry.Source.ModId is > 0:
                        Source = new PluginSource(PluginSource.Nexus, null, Entry.Source.GameDomain, Entry.Source.ModId.Value);
                        break;
                    case PluginSource.Nexus:
                        Mistakes.Add("\"nexus\" sources need a \"gameDomain\" (e.g. batmanarkhamasylum) and a \"modId\"");
                        break;
                    default:
                        Mistakes.Add("\"source\" needs the \"type\" \"download\" or \"nexus\"");
                        break;
                }
            }
            else if (Page == null)
            {
                Mistakes.Add("\"page\" or \"download\" is missing");
            }
            else if (!Page.Host.Equals("nexusmods.com", StringComparison.OrdinalIgnoreCase) && !Page.Host.EndsWith(".nexusmods.com", StringComparison.OrdinalIgnoreCase))
            {
                Source = new PluginSource(PluginSource.Site, Page, null, 0);
            }
            else if (NexusPagePattern().Match(Page.AbsoluteUri) is { Success: true } Nexus
                && int.TryParse(Nexus.Groups["mod"].Value, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int ModId) && ModId > 0)
            {
                Source = new PluginSource(PluginSource.Nexus, null, Nexus.Groups["game"].Value, ModId);
            }
            else
            {
                Mistakes.Add("\"page\" is not a valid Nexusmods link (https://www.nexusmods.com/<game>/mods/<number>)");
            }

            List<PluginFolder> Folders = CheckFolders(Entry.Folders, Mistakes);
            string? DownloadSha256 = null;
            if (Entry.Sha256 == null)
            {
                if (Folders.Count > 0 && Source?.Type is PluginSource.Download or PluginSource.Site)
                {
                    Mistakes.Add("\"folders\" needs the \"sha256\" checksum of the whole download, except for Nexusmods");
                }
            }
            else if (!Sha256Pattern().IsMatch(Entry.Sha256))
            {
                Mistakes.Add("the \"sha256\" of the download is not a valid checksum");
            }
            else if (Source?.Type == PluginSource.Nexus)
            {
                Notes.Add("the \"sha256\" of the download is not used for Nexusmods");
            }
            else
            {
                DownloadSha256 = Entry.Sha256.ToUpperInvariant();
            }

            string? Id = Entry.Id ?? Files.FirstOrDefault(File => File.To.EndsWith(".asi", StringComparison.OrdinalIgnoreCase))?.To;

            List<PluginRequirement> Requires = [];
            foreach (RequirementDocument? Requirement in Entry.Requires ?? [])
            {
                if (Requirement != null && CheckRequirement(Requirement, Mistakes) is PluginRequirement Checked)
                {
                    Requires.Add(Checked);
                }
            }

            return Mistakes.Count > 0 || Source == null || string.IsNullOrEmpty(Id) ? null : new CuratedPlugin(Id, Entry.Name!.Trim(), Entry.Author?.Trim() ?? "",
                Entry.Description?.Trim() ?? "", Entry.Version!.Trim(), MinLauncher, Page, Files, Source, Requires, CheckSettings(Entry.Settings, Notes), CheckKeys(Entry.Keys, Notes), CheckTextures(Entry.TextureGroups, Notes), Folders, DownloadSha256,
                CheckEngine(Entry.Engine, Notes), CheckKeybinds(Entry.Keybinds, Notes), CheckIncompatible(Entry.Incompatible, Notes),
                CheckOlder(Entry.OlderVersions, Files.First(File => File.To.EndsWith(".asi", StringComparison.OrdinalIgnoreCase)).Sha256, Notes));
        }

        public static string Plain(string Name) =>
            string.Concat(Name.Replace("(Default)", "", StringComparison.OrdinalIgnoreCase).Where(char.IsLetterOrDigit)).ToUpperInvariant();

        private const string Force = "force", Block = "block", Add = "add", Text = "text", Select = "select";

        private static List<SettingRule> CheckSettings(JsonElement? Written, List<string> Notes)
        {
            List<SettingRule> Rules = [];
            if (Written is not { ValueKind: not JsonValueKind.Null } Settings)
            {
                return Rules;
            }
            if (Settings.ValueKind != JsonValueKind.Object)
            {
                Notes.Add("\"settings\" needs the names of settings with a rule for each, e.g. { \"ShadowQuality\": { \"force\": \"High\" } }");
                return Rules;
            }
            HashSet<string> Seen = [];
            foreach (JsonProperty One in Settings.EnumerateObject())
            {
                string Where = $"\"{One.Name}\" in \"settings\"";
                if (Plain(One.Name).Length == 0 || !IsLine(One.Name, 60))
                {
                    Notes.Add($"{Where} is not a valid name for a setting");
                }
                else if (!Seen.Add(Plain(One.Name)))
                {
                    Notes.Add($"{Where} is listed twice");
                }
                else if (One.Value.ValueKind != JsonValueKind.Object)
                {
                    Notes.Add($"{Where} needs a rule, e.g. {{ \"force\": \"High\" }}");
                }
                else if (CheckRule(One.Name.Trim(), Where, One.Value, Notes) is SettingRule Rule)
                {
                    Rules.Add(Rule);
                }
            }
            return Rules;
        }

        private static SettingRule? CheckRule(string Setting, string Where, JsonElement Written, List<string> Notes)
        {
            int Before = Notes.Count;
            string? Forced = null, Shown = null, Selected = null;
            bool IsLocked = false;
            List<string> Blocked = [];
            List<AddedEntry> Added = [];
            foreach (JsonProperty Part in Written.EnumerateObject())
            {
                switch (Part.Name.ToLowerInvariant())
                {
                    case Force when Word(Part.Value, "On", "Off", 60) is string Value:
                        Forced = Value;
                        IsLocked = true;
                        break;
                    case Force:
                        Notes.Add($"\"{Force}\" of {Where} has to be a value of the setting");
                        break;
                    case Select when Word(Part.Value, "On", "Off", 60) is string Value:
                        Selected = Value;
                        break;
                    case Select:
                        Notes.Add($"\"{Select}\" of {Where} has to be a value of the setting");
                        break;
                    case Block when Part.Value.ValueKind is JsonValueKind.True or JsonValueKind.False:
                        IsLocked |= Part.Value.GetBoolean();
                        break;
                    case Block:
                        List<string?> Values = Part.Value.ValueKind == JsonValueKind.Array ? [.. Part.Value.EnumerateArray().Select(One => Word(One, "On", "Off", 60))] : [Word(Part.Value, "On", "Off", 60)];
                        if (Values.Count == 0 || Values.Contains(null))
                        {
                            Notes.Add($"\"{Block}\" of {Where} has to be true or a list of values");
                        }
                        Blocked.AddRange(Values.OfType<string>());
                        break;
                    case Add when Part.Value.ValueKind == JsonValueKind.Object:
                        Added.AddRange(Part.Value.EnumerateObject().Select(One => CheckEntry(One, Where, Notes)).OfType<AddedEntry>());
                        break;
                    case Add:
                        Notes.Add($"\"{Add}\" of {Where} needs the names and values of the new entries, e.g. {{ \"Ultra\": \"8192\" }}");
                        break;
                    case Text when Part.Value.ValueKind == JsonValueKind.String && Part.Value.GetString() is string Words && IsLine(Words, 40):
                        Shown = Words.Trim();
                        break;
                    case Text:
                        Notes.Add($"\"{Text}\" of {Where} has to be a text with up to 40 characters");
                        break;
                    default:
                        Notes.Add($"\"{Part.Name}\" of {Where} is not supported, use \"{Force}\", \"{Select}\", \"{Block}\", \"{Add}\" or \"{Text}\"");
                        break;
                }
            }
            if (Added.GroupBy(One => Plain(One.Name)).Any(Same => Same.Count() > 1))
            {
                Notes.Add($"\"{Add}\" of {Where} uses the same name twice");
            }
            if (Notes.Count == Before && !IsLocked && Selected == null && Blocked.Count == 0 && Added.Count == 0)
            {
                Notes.Add($"{Where} doesn't do anything, it needs \"{Force}\", \"{Select}\", \"{Block}\" or \"{Add}\"");
            }
            if (Selected != null && IsLocked)
            {
                Notes.Add($"{Where} can't use \"{Select}\" together with \"{Force}\" or \"{Block}\": true");
            }
            if (Shown != null && !IsLocked)
            {
                Notes.Add($"\"{Text}\" of {Where} only works with \"{Force}\" or \"{Block}\": true");
            }
            return Notes.Count > Before ? null : new SettingRule(Setting, Forced, IsLocked, Shown, Blocked, Added, Selected);
        }

        private static AddedEntry? CheckEntry(JsonProperty Written, string Where, List<string> Notes)
        {
            Dictionary<string, string> Values = new(StringComparer.OrdinalIgnoreCase);
            bool IsRight = IsLine(Written.Name, 30) && Plain(Written.Name).Length > 0;
            if (Written.Value.ValueKind == JsonValueKind.Object)
            {
                foreach (JsonProperty Line in Written.Value.EnumerateObject())
                {
                    IsRight &= LinePattern().IsMatch(Line.Name) && Word(Line.Value, "True", "False", 200) is string Value && Values.TryAdd(Line.Name, Value);
                }
            }
            else if (Word(Written.Value, "True", "False", 200) is string Only)
            {
                Values.Add("", Only);
            }
            if (!IsRight || Values.Count == 0)
            {
                Notes.Add($"\"{Written.Name}\" in \"{Add}\" of {Where} needs a name with up to 30 characters and a valid value");
                return null;
            }
            return new AddedEntry(Written.Name.Trim(), Values);
        }

        private static string? Word(JsonElement Written, string Yes, string No, int Most) => Written.ValueKind switch
        {
            JsonValueKind.String when Written.GetString() is string Words && IsLine(Words, Most) => Words.Trim(),
            JsonValueKind.Number when Written.GetRawText() is string Number && IsLine(Number, Most) => Number,
            JsonValueKind.True => Yes,
            JsonValueKind.False => No,
            _ => null
        };

        private static bool IsLine(string Words, int Most) => !string.IsNullOrWhiteSpace(Words) && Words.Length <= Most && !Words.Any(char.IsControl);

        private static List<string> CheckKeys(JsonElement? Written, List<string> Notes)
        {
            if (Written is not { ValueKind: not JsonValueKind.Null } Keys)
            {
                return [];
            }
            List<string?> Found = Keys.ValueKind == JsonValueKind.Array ? [.. Keys.EnumerateArray().Select(One => One.ValueKind == JsonValueKind.String ? Word(One, "", "", 40) : null)] : [null];
            if (Found.Contains(null))
            {
                Notes.Add("\"keys\" has to be a list of keys, e.g. [ \"F8\", \"Ctrl+F9\" ]");
            }
            return [.. Found.OfType<string>().Distinct(StringComparer.OrdinalIgnoreCase)];
        }

        private static List<string> CheckIncompatible(JsonElement? Written, List<string> Notes)
        {
            List<string> Found = [];
            if (Written is not { ValueKind: not JsonValueKind.Null } All)
            {
                return Found;
            }
            foreach (JsonElement One in All.ValueKind == JsonValueKind.Array ? All.EnumerateArray().ToList() : [All])
            {
                string Name = One.ValueKind == JsonValueKind.String ? Plain(One.GetString()!).Replace("GAMES", "", StringComparison.Ordinal) : "";
                if (Stores.FirstOrDefault(Store => Plain(Store) == Name) is not string Known)
                {
                    Notes.Add($"\"incompatible\" has to be a list of stores: {string.Join(", ", Stores.Select(Store => $"\"{Store}\""))}");
                }
                else if (!Found.Contains(Known))
                {
                    Found.Add(Known);
                }
            }
            return Found;
        }

        // By checksum
        private static Dictionary<string, string> CheckOlder(JsonElement? Written, string Current, List<string> Notes)
        {
            Dictionary<string, string> Found = [];
            if (Written is not { ValueKind: not JsonValueKind.Null } All)
            {
                return Found;
            }
            if (All.ValueKind != JsonValueKind.Object)
            {
                Notes.Add("\"olderVersions\" needs version numbers with the checksum of the main .asi file, e.g. { \"1.0\": \"<sha256>\" }");
                return Found;
            }
            foreach (JsonProperty One in All.EnumerateObject())
            {
                string Where = $"\"{One.Name}\" in \"olderVersions\"";
                if (!IsLine(One.Name, 30))
                {
                    Notes.Add($"{Where} is not a valid version number");
                    continue;
                }
                List<JsonElement> Sums = One.Value.ValueKind == JsonValueKind.Array ? [.. One.Value.EnumerateArray()] : [One.Value];
                if (Sums.Count == 0 || Sums.Exists(Sum => Sum.ValueKind != JsonValueKind.String || !Sha256Pattern().IsMatch(Sum.GetString()!)))
                {
                    Notes.Add($"{Where} needs a valid \"sha256\" checksum");
                    continue;
                }
                foreach (string Sum in Sums.Select(Sum => Sum.GetString()!.ToUpperInvariant()))
                {
                    if (Sum == Current)
                    {
                        Notes.Add($"{Where} has the same checksum as the current version");
                    }
                    else if (!Found.TryAdd(Sum, One.Name.Trim()))
                    {
                        Notes.Add($"{Where} has a checksum that is listed twice");
                    }
                }
            }
            return Found;
        }

        private static List<string> CheckKeybinds(JsonElement? Written, List<string> Notes)
        {
            const string Example = "e.g. \"F9 = slomo 0.5\"";
            List<string> Lines = [];
            if (Written is not { ValueKind: not JsonValueKind.Null } All)
            {
                return Lines;
            }
            if (All.ValueKind != JsonValueKind.Array)
            {
                Notes.Add($"\"keybinds\" has to be a list of lines, {Example}");
                return Lines;
            }
            foreach (JsonElement One in All.EnumerateArray())
            {
                string Line = One.ValueKind == JsonValueKind.String ? One.GetString()!.Trim() : "";
                (string Keys, string Command) = SplitKeybind(Line);
                if (!IsLine(Line, 500) || Keys.Length == 0 || Command.Length == 0 || Line[0] is ';' or '[' || Keys.TrimStart('.', '+', '-', '!').Equals("Bindings", StringComparison.OrdinalIgnoreCase))
                {
                    Notes.Add($"\"{Line}\" in \"keybinds\" needs a key, '=' and a command, {Example}");
                }
                else if (Command.Contains('"', StringComparison.Ordinal) || (Command.Length - Command.TrimEnd('\\').Length) % 2 == 1)
                {
                    Notes.Add($"the command of \"{Line}\" in \"keybinds\" can't contain quotes or end with a backslash");
                }
                else
                {
                    Lines.Add(Line);
                }
            }
            return Lines;
        }

        public static (string Keys, string Command) SplitKeybind(string Line)
        {
            int Equal = Line.IndexOf('=', StringComparison.Ordinal);
            return Equal < 0 ? ("", "") : (Line[..Equal].Trim(), Line[(Equal + 1)..].Trim());
        }

        private static List<EngineRule> CheckEngine(JsonElement? Written, List<string> Notes)
        {
            const string Example = "{ \"SystemSettings\": { \"SkeletalMeshLODBias\": -1 } }";
            List<EngineRule> Rules = [];
            if (Written is not { ValueKind: not JsonValueKind.Null } Sections)
            {
                return Rules;
            }
            if (Sections.ValueKind != JsonValueKind.Object)
            {
                Notes.Add($"\"engine\" needs sections with values, e.g. {Example}");
                return Rules;
            }
            foreach (JsonProperty Part in Sections.EnumerateObject())
            {
                string Section = Part.Name.Trim();
                Section = Section.StartsWith('[') && Section.EndsWith(']') ? Section[1..^1].Trim() : Section;
                if (!IsLine(Section, 100) || Section.AsSpan().ContainsAny("[]|=") || Part.Value.ValueKind != JsonValueKind.Object)
                {
                    Notes.Add($"\"{Part.Name}\" in \"engine\" has to be a section with values, e.g. {Example}");
                    continue;
                }
                foreach (JsonProperty One in Part.Value.EnumerateObject())
                {
                    string Where = $"\"{One.Name}\" of \"{Section}\" in \"engine\"", Name = One.Name.Trim();
                    if (!LinePattern().IsMatch(Name))
                    {
                        Notes.Add($"{Where} is not a valid name");
                    }
                    else if (EngineObjection(Section, Name) is string Objection)
                    {
                        Notes.Add($"{Where} can't be modified: {Objection}");
                    }
                    else if (Rules.Exists(Other => Other.Section.Equals(Section, StringComparison.OrdinalIgnoreCase) && Other.Name.Equals(Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        Notes.Add($"{Where} is listed twice");
                    }
                    else if (Word(One.Value, "True", "False", 300) is not string Value)
                    {
                        Notes.Add($"{Where} needs a single-line value");
                    }
                    else
                    {
                        Rules.Add(new EngineRule(Section, Name, Value));
                    }
                }
            }
            return Rules;
        }

        public static bool IsLineName(string Name) => LinePattern().IsMatch(Name);

        public static string? EngineObjection(string Section, string Name)
        {
            if (Is(Section, "IniVersion") || Is(Section, "Configuration") || Is(Name, "IniVersion"))
            {
                return "the game would recreate the file and all settings would be lost";
            }
            if (Is(Section, "Windows.StandardUser"))
            {
                return "the game and the launcher wouldn't find the settings anymore";
            }
            return Name.Contains("Connection", StringComparison.OrdinalIgnoreCase) && (Is(Section, "Metrics") || Section.StartsWith("TaskPerf", StringComparison.OrdinalIgnoreCase))
                ? "it is only used for a developer database" : null;

            static bool Is(string One, string Other) => One.Equals(Other, StringComparison.OrdinalIgnoreCase);
        }

        public static string? EngineMismatch(string Usual, string New)
        {
            string? Wanted = KindOf(Usual);
            return Wanted == null || KindOf(New) == Wanted ? null : Wanted;

            static string? KindOf(string Value)
            {
                Value = Value.Trim();
                // e.g. 1000.f
                string Digits = Value.EndsWith("f", StringComparison.OrdinalIgnoreCase) ? Value[..^1] : Value;
                return bool.TryParse(Value, out _) ? "True or False"
                    : double.TryParse(Digits, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double Number) && double.IsFinite(Number) ? "a number"
                    : Value.StartsWith('(') && Value.EndsWith(')') ? "a value in brackets" : null;
            }
        }

        private static List<TextureRule> CheckTextures(JsonElement? Written, List<string> Notes)
        {
            const string Prefix = "TEXTUREGROUP_";
            const int Largest = 8192;
            List<TextureRule> Rules = [];
            if (Written is not { ValueKind: not JsonValueKind.Null } Groups)
            {
                return Rules;
            }
            if (Groups.ValueKind != JsonValueKind.Object)
            {
                Notes.Add("\"textureGroups\" needs the names of groups with a size for each, e.g. { \"Skybox\": 2048 }");
                return Rules;
            }
            HashSet<string> Seen = [];
            foreach (JsonProperty One in Groups.EnumerateObject())
            {
                string Where = $"\"{One.Name}\" in \"textureGroups\"", Name = One.Name.Trim();
                Name = Name.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase) ? Name[Prefix.Length..] : Name;
                int Before = Notes.Count, Size = 0;
                bool IsLocked = false;
                if (Plain(Name).Length == 0 || !IsLine(Name, 60))
                {
                    Notes.Add($"{Where} is not a valid name for a texture group");
                    continue;
                }
                if (!Seen.Add(Plain(Name)))
                {
                    Notes.Add($"{Where} is listed twice");
                    continue;
                }
                foreach ((string Part, JsonElement Value) in One.Value.ValueKind == JsonValueKind.Object ? One.Value.EnumerateObject().Select(Part => (Part.Name.ToLowerInvariant(), Part.Value)) : [("size", One.Value)])
                {
                    switch (Part)
                    {
                        case "size" when Word(Value, "", "", 10) is string Number && int.TryParse(Number, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out Size):
                            break;
                        case "size":
                            break;
                        case "lock" when Value.ValueKind is JsonValueKind.True or JsonValueKind.False:
                            IsLocked = Value.GetBoolean();
                            break;
                        case "lock":
                            Notes.Add($"\"lock\" of {Where} has to be true or false");
                            break;
                        default:
                            Notes.Add($"\"{Part}\" of {Where} is not supported, use \"size\" and \"lock\"");
                            break;
                    }
                }
                if (Size is < 1 or > Largest || !int.IsPow2(Size))
                {
                    Notes.Add($"{Where} needs a valid texture size: 1024, 2048, 4096 etc. up to {Largest}");
                }
                if (Notes.Count == Before)
                {
                    Rules.Add(new TextureRule(Name, Size, IsLocked));
                }
            }
            return Rules;
        }

        private static PluginRequirement? CheckRequirement(RequirementDocument Requirement, List<string> Mistakes)
        {
            int Before = Mistakes.Count;
            string Label = Requirement.Name ?? "a requirement";
            if (string.IsNullOrWhiteSpace(Requirement.Name))
            {
                Mistakes.Add("a requirement is missing its \"name\"");
            }
            Uri? Page = null;
            if (Requirement.Page != null && !TryHttps(Requirement.Page, out Page))
            {
                Mistakes.Add($"\"page\" of {Label} has to be an https:// link");
            }
            List<string> Files = [];
            foreach (string? File in Requirement.Files ?? [])
            {
                if (SafeGamePath(File) is string Checked)
                {
                    Files.Add(Checked);
                }
                else
                {
                    Mistakes.Add($"\"{File}\" of {Label} has to be a path inside of the main game folder");
                }
            }
            string? SearchFolder = null;
            if (Requirement.SearchFolder != null && (SearchFolder = SafeGamePath(Requirement.SearchFolder)) == null)
            {
                Mistakes.Add($"\"searchFolder\" of {Label} has to be a folder inside of the main game folder");
            }
            List<TextCheck> Contains = [];
            foreach (TextCheckDocument? Check in Requirement.Contains ?? [])
            {
                string? File = SafeGamePath(Check?.File);
                List<string> Texts = [.. (Check?.Text ?? []).Where(Text => !string.IsNullOrEmpty(Text)).Select(Text => Text!)];
                if (File == null || Texts.Count == 0)
                {
                    Mistakes.Add($"\"contains\" of {Label} needs a \"file\" inside of the main game folder and at least one \"text\"");
                    continue;
                }
                Contains.Add(new TextCheck(File, Texts));
            }
            string? ExtractFolder = null;
            if (Requirement.ExtractFolder != null && ((ExtractFolder = SafeGamePath(Requirement.ExtractFolder)) == null || ExtractFolder.Contains('\\', StringComparison.Ordinal)))
            {
                Mistakes.Add($"\"extractFolder\" of {Label} has to be a single folder name, e.g. BmGame");
            }
            List<string> RemoveOnUninstall = [];
            foreach (string? File in Requirement.RemoveOnUninstall ?? [])
            {
                string? Checked = SafeRemovePath(File);
                if (Checked == null)
                {
                    Mistakes.Add($"\"{File}\" in \"removeOnUninstall\" of {Label} has to be a file in a subfolder of the main game folder. "
                        + "* and ? only work in file names and need a folder that is at least two levels deep, e.g. BmGame/CookedPC");
                }
                else if (!RemoveOnUninstall.Contains(Checked, StringComparer.OrdinalIgnoreCase))
                {
                    RemoveOnUninstall.Add(Checked);
                }
            }
            List<string> RestoreOnUninstall = [];
            foreach (string? File in Requirement.RestoreOnUninstall ?? [])
            {
                string? Checked = SafeGamePath(File);
                if (Checked == null || !Checked.Contains('\\', StringComparison.Ordinal) || Path.GetExtension(Checked).Length == 0)
                {
                    Mistakes.Add($"\"{File}\" in \"restoreOnUninstall\" of {Label} has to be a file in a subfolder of the main game folder");
                }
                else if (RemoveOnUninstall.Any(Removed => Matches(Removed, Checked)))
                {
                    Mistakes.Add($"\"{File}\" of {Label} can't be used for both \"removeOnUninstall\" and \"restoreOnUninstall\"");
                }
                else if (!RestoreOnUninstall.Contains(Checked, StringComparer.OrdinalIgnoreCase))
                {
                    RestoreOnUninstall.Add(Checked);
                }
            }
            if (Files.Count == 0 && Contains.Count == 0 && Mistakes.Count == Before)
            {
                Mistakes.Add($"{Label} needs \"files\" or \"contains\"");
            }
            return Mistakes.Count > Before ? null : new PluginRequirement(Requirement.Name!.Trim(), string.IsNullOrWhiteSpace(Requirement.Short) ? "extra files" : Requirement.Short.Trim(),
                Page, Requirement.Instructions?.Trim() ?? "", Files, SearchFolder, Contains, ExtractFolder, RemoveOnUninstall, RestoreOnUninstall);
        }

        // Windows ignores trailing dots and spaces
        private static bool IsPlainName(string Part) => Part.Length > 0 && Part[^1] != '.' && Part.Trim() == Part && Part.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;

        public static string? SafeGamePath(string? Path_)
        {
            if (string.IsNullOrWhiteSpace(Path_))
            {
                return null;
            }
            string Normalized = Path_.Trim().Replace('/', '\\').TrimEnd('\\');
            string[] Parts = Normalized.Split('\\');
            bool Safe = !Path.IsPathRooted(Normalized) && !Normalized.Contains(':', StringComparison.Ordinal) && Parts.Length <= 16
                && Parts.All(IsPlainName);
            return Safe ? Normalized : null;
        }

        public static string? SafeRemovePath(string? Path_)
        {
            if (string.IsNullOrWhiteSpace(Path_))
            {
                return null;
            }
            string Normalized = Path_.Trim().Replace('/', '\\');
            int Slash = Normalized.LastIndexOf('\\');
            if (Slash <= 0)
            {
                return null;
            }
            string? Folder = SafeGamePath(Normalized[..Slash]);
            string Name = Normalized[(Slash + 1)..];
            if (Folder == null || Name.Length == 0 || Name.Trim('.').Length == 0)
            {
                return null;
            }
            if (!IsPattern(Name))
            {
                string? File = SafeGamePath(Normalized);
                return File != null && Path.GetExtension(File).Length > 0 ? File : null;
            }
            bool NameAllowed = Name.Replace("*", "", StringComparison.Ordinal).Replace("?", "", StringComparison.Ordinal).IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
            return NameAllowed && Folder.Contains('\\', StringComparison.Ordinal) ? Folder + "\\" + Name : null;
        }

        public static bool IsPattern(string Name) => Name.IndexOfAny(['*', '?']) >= 0;

        public static bool Matches(string Entry, string Relative)
        {
            int Slash = Entry.LastIndexOf('\\');
            string Name = Entry[(Slash + 1)..];
            if (!IsPattern(Name))
            {
                return Entry.Equals(Relative, StringComparison.OrdinalIgnoreCase);
            }
            int Other = Relative.LastIndexOf('\\');
            return Other == Slash && Relative[..Other].Equals(Entry[..Slash], StringComparison.OrdinalIgnoreCase) && NameFits(Name, Relative[(Other + 1)..]);
        }

        public static IEnumerable<string> FilesMatching(string Root, string Entry)
        {
            int Slash = Entry.LastIndexOf('\\');
            string Name = Entry[(Slash + 1)..];
            if (!IsPattern(Name))
            {
                string FilePath = Path.Combine(Root, Entry);
                return File.Exists(FilePath) ? [FilePath] : [];
            }
            string Folder = Path.Combine(Root, Entry[..Slash]);
            EnumerationOptions Options = new() { IgnoreInaccessible = true, AttributesToSkip = 0 };
            return Directory.Exists(Folder) ? Directory.EnumerateFiles(Folder, "*", Options).Where(FilePath => NameFits(Name, Path.GetFileName(FilePath))) : [];
        }

        private static bool NameFits(string Pattern, string Name)
        {
            string Expression = "^" + Regex.Escape(Pattern).Replace(@"\*", ".*", StringComparison.Ordinal).Replace(@"\?", ".", StringComparison.Ordinal) + "$";
            return Regex.IsMatch(Name, Expression, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
        }

        private static bool TryHttps(string? Text, out Uri? Url)
        {
            Url = Uri.TryCreate(Text, UriKind.Absolute, out Uri? Parsed) && Parsed.Scheme == Uri.UriSchemeHttps ? Parsed : null;
            return Url != null;
        }

        [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
        private static partial Regex IdPattern();

        [GeneratedRegex("^[0-9A-Fa-f]{64}$")]
        private static partial Regex Sha256Pattern();

        [GeneratedRegex("^[a-z0-9]+$")]
        private static partial Regex DomainPattern();

        [GeneratedRegex("^[A-Za-z][A-Za-z0-9_]{0,63}$")]
        private static partial Regex LinePattern();

        [GeneratedRegex(@"^https://(www\.)?nexusmods\.com/(?<game>[a-z0-9]+)/mods/(?<mod>[0-9]{1,9})/?(\?.*)?$", RegexOptions.CultureInvariant)]
        private static partial Regex NexusPagePattern();

        [SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by System.Text.Json.")]
        private sealed class ListDocument
        {
            public int? Schema { get; set; }
            public int? ListVersion { get; set; }
            public List<PluginDocument?>? Plugins { get; set; }
        }

        [SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by System.Text.Json.")]
        private sealed class PluginDocument
        {
            public string? Id { get; set; }
            public string? Name { get; set; }
            public string? Author { get; set; }
            public string? Description { get; set; }
            public string? Version { get; set; }
            public string? MinLauncher { get; set; }
            public string? Page { get; set; }
            public string? Download { get; set; }
            public string? Sha256 { get; set; }
            public List<FileDocument?>? Files { get; set; }
            public JsonElement? Folders { get; set; }
            public SourceDocument? Source { get; set; }
            public List<RequirementDocument?>? Requires { get; set; }

            public JsonElement? Settings { get; set; }
            public JsonElement? Keys { get; set; }
            public JsonElement? TextureGroups { get; set; }
            public JsonElement? Engine { get; set; }
            public JsonElement? Keybinds { get; set; }
            public JsonElement? Incompatible { get; set; }
            public JsonElement? OlderVersions { get; set; }
        }

        [SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by System.Text.Json.")]
        private sealed class RequirementDocument
        {
            public string? Name { get; set; }
            public string? Short { get; set; }
            public string? Page { get; set; }
            public string? Instructions { get; set; }
            public List<string?>? Files { get; set; }
            public string? SearchFolder { get; set; }
            public List<TextCheckDocument?>? Contains { get; set; }
            public string? ExtractFolder { get; set; }
            public List<string?>? RemoveOnUninstall { get; set; }
            public List<string?>? RestoreOnUninstall { get; set; }
        }

        [SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by System.Text.Json.")]
        private sealed class TextCheckDocument
        {
            public string? File { get; set; }
            public List<string?>? Text { get; set; }
        }

        [SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by System.Text.Json.")]
        private sealed class FileDocument
        {
            public string? From { get; set; }
            public string? To { get; set; }
            public string? Sha256 { get; set; }
            public bool? Keep { get; set; }
        }

        [SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by System.Text.Json.")]
        private sealed class SourceDocument
        {
            public string? Type { get; set; }
            public string? Url { get; set; }
            public string? GameDomain { get; set; }
            public int? ModId { get; set; }
        }
    }
}
