using System.Globalization;
using System.Text.RegularExpressions;
using ArkhamLauncher;

namespace ListChecker
{
    internal sealed partial class RuleCheck
    {
        private sealed record Setting(string Name, List<string>? Values, (int From, int To)? Numbers, List<string> Lines, bool IsKey, bool TakesModifiers, bool IsResolution);

        private readonly Dictionary<string, Setting> Settings = [];

        private readonly Dictionary<string, (string Name, int Smallest)> Groups = [];

        private readonly Dictionary<string, (string Section, string Name, string Value)>? Engine;
        private readonly Dictionary<string, string> OfSettings = new(StringComparer.OrdinalIgnoreCase);

        private readonly HashSet<string> ActionKeys = new(StringComparer.OrdinalIgnoreCase), OtherKeys = new(StringComparer.OrdinalIgnoreCase), Never = new(StringComparer.OrdinalIgnoreCase);

        [GeneratedRegex("`([^`]+)`")]
        private static partial Regex Quoted();

        [GeneratedRegex(@"^(?<Modifier>ctrl|control|shift|alt)\s*\+\s*(?=\S)", RegexOptions.IgnoreCase)]
        private static partial Regex ModifierPrefix();

        [GeneratedRegex("^- `([^`]+)` = `([^`]*)`$")]
        private static partial Regex EngineValue();

        public RuleCheck(string Catalogue, string? EngineValues = null)
        {
            Engine = EngineValues == null ? null : ReadEngine(EngineValues);
            string Section = "";
            foreach (string Line in Catalogue.Split('\n').Select(Line => Line.Trim()))
            {
                if (Line.StartsWith("## ", StringComparison.Ordinal))
                {
                    Section = Line[3..];
                }
                else if (Line.StartsWith("| ", StringComparison.Ordinal) && !Line.StartsWith("| Setting |", StringComparison.Ordinal) && !Line.StartsWith("| Action |", StringComparison.Ordinal) && Section is "Settings" or "Actions")
                {
                    string[] Cells = [.. Line.Trim('|').Split('|').Select(Cell => Cell.Trim())];
                    if (Cells.Length >= 2)
                    {
                        Add(Cells, Section == "Actions");
                    }
                }
                else if (Section == "Texture groups" && Line.StartsWith("| ", StringComparison.Ordinal) && Line.Trim('|').Split('|') is { Length: >= 2 } Group
                    && int.TryParse(Group[1].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int Smallest))
                {
                    Groups[CuratedListFormat.Plain(Group[0])] = (Group[0].Trim(), Smallest);
                }
                else if (Section == "Key names" && Line.StartsWith("- ", StringComparison.Ordinal))
                {
                    HashSet<string> Into = Line.StartsWith("- Never", StringComparison.Ordinal) ? Never : Line.StartsWith("- Only", StringComparison.Ordinal) ? OtherKeys : ActionKeys;
                    Into.UnionWith(Quoted().Matches(Line).Select(Found => Found.Groups[1].Value));
                }
            }
            if (Settings.Count == 0 || ActionKeys.Count == 0 || Groups.Count == 0)
            {
                throw new InvalidDataException("Could not find the settings, texture groups and key names in SETTINGS.md.");
            }
        }

        private Dictionary<string, (string, string, string)> ReadEngine(string Text)
        {
            Dictionary<string, (string, string, string)> Found = new(StringComparer.OrdinalIgnoreCase);
            string Section = "";
            foreach (string Line in Text.Split('\n').Select(Line => Line.Trim()))
            {
                if (Line.StartsWith("### [", StringComparison.Ordinal))
                {
                    Section = Line[5..].TrimEnd(']');
                }
                else if (EngineValue().Match(Line) is { Success: true } One)
                {
                    Found[Section + "|" + One.Groups[1].Value] = (Section, One.Groups[1].Value, One.Groups[2].Value);
                }
                else if (Line.StartsWith("| `", StringComparison.Ordinal) && Line.Trim('|').Split('|') is [string Name, string Setting])
                {
                    OfSettings[Name.Trim().Trim('`')] = Setting.Trim();
                }
            }
            return Found.Count > 0 ? Found : throw new InvalidDataException("Could not find any values in ENGINE.md.");
        }

        private IEnumerable<string> EngineProblems(CuratedPlugin Plugin)
        {
            if (Plugin.Engine?.Count > 0 && Engine == null)
            {
                yield return $"'{Plugin.Name}': Could not find ENGINE.md. \"engine\" was not checked";
                yield break;
            }
            foreach (EngineRule Rule in Plugin.Engine ?? [])
            {
                string Where = $"'{Plugin.Name}': \"{Rule.Name}\" of \"{Rule.Section}\"";
                if (OfSettings.TryGetValue(Rule.Name, out string? Setting))
                {
                    yield return $"{Where} is part of the launcher setting {Setting}. Use \"{(Rule.Name.StartsWith("TEXTUREGROUP_", StringComparison.OrdinalIgnoreCase) ? "textureGroups" : "settings")}\" instead";
                }
                else if (!Engine!.TryGetValue(Rule.Section + "|" + Rule.Name, out var Line))
                {
                    string[] Elsewhere = [.. Engine.Values.Where(One => One.Name.Equals(Rule.Name, StringComparison.OrdinalIgnoreCase)).Select(One => One.Section)];
                    string? Close = Engine.Values.Where(One => One.Section.Equals(Rule.Section, StringComparison.OrdinalIgnoreCase)).Select(One => One.Name).MinBy(Name => Distance(Name.ToUpperInvariant(), Rule.Name.ToUpperInvariant()));
                    yield return $"{Where} doesn't exist in BmEngine.ini. {(Elsewhere.Length > 0 ? $"It exists in {string.Join(" and ", Elsewhere)}" : Close != null && Distance(Close.ToUpperInvariant(), Rule.Name.ToUpperInvariant()) <= 3 ? $"Closest match: {Close}" : "See ENGINE.md for all values")}";
                }
                else if (CuratedListFormat.EngineMismatch(Line.Value, Rule.Value) is string Needed)
                {
                    yield return $"{Where} can't be \"{Rule.Value}\". It has to be {Needed}, e.g. {Line.Value}";
                }
            }
        }

        private string? KeybindProblem(string Line)
        {
            string Keys = CuratedListFormat.SplitKeybind(Line).Keys, Key = Keys;
            HashSet<string> Modifiers = new(StringComparer.OrdinalIgnoreCase);
            while (ModifierPrefix().Match(Key) is { Success: true } Found)
            {
                if (!Modifiers.Add(Found.Groups["Modifier"].Value.ToUpperInvariant() is "CONTROL" or "CTRL" ? "CTRL" : Found.Groups["Modifier"].Value))
                {
                    return "uses the same modifier twice";
                }
                Key = Key[Found.Length..].Trim();
            }
            if (Key.Equals("Unbound", StringComparison.OrdinalIgnoreCase))
            {
                return Modifiers.Count > 0 ? "has a modifier but no key" : null;
            }
            return Never.Contains(Key) || Never.Contains(Keys.Replace(" ", "", StringComparison.Ordinal)) ? "uses a reserved key"
                : IsKey(Key, true, false) ? null : $"uses \"{Key}\", which is not a valid key. See SETTINGS.md for all keys";
        }

        private void Add(string[] Cells, bool IsAction)
        {
            List<string> Values = [.. Quoted().Matches(Cells[1]).Select(Found => Found.Groups[1].Value)];
            string[] Range = Cells[1].Split(" to ");
            (int, int)? Numbers = !IsAction && Range.Length == 2 && int.TryParse(Range[0], NumberStyles.None, CultureInfo.InvariantCulture, out int From) && int.TryParse(Range[1], NumberStyles.None, CultureInfo.InvariantCulture, out int To) ? (From, To) : null;
            Settings[CuratedListFormat.Plain(Cells[0])] = new Setting(Cells[0], IsAction || Numbers != null ? null : Values, Numbers, Cells.Length > 2 && !IsAction ? [.. Quoted().Matches(Cells[2]).Select(Found => Found.Groups[1].Value)] : [],
                IsAction, IsAction && Cells[1].Contains("Ctrl", StringComparison.Ordinal), Cells[1].Contains("1920x1080", StringComparison.Ordinal));
        }

        private Setting? Find(string Name, out bool IsOneOfTwo)
        {
            string Plain = CuratedListFormat.Plain(Name);
            IsOneOfTwo = false;
            if (Settings.TryGetValue(Plain, out Setting? Found))
            {
                return Found;
            }
            foreach (string End in new[] { "PRIMARY", "SECONDARY" })
            {
                if (Plain.EndsWith(End, StringComparison.Ordinal) && Settings.TryGetValue(Plain[..^End.Length], out Found) && Found.IsKey)
                {
                    IsOneOfTwo = true;
                    return Found;
                }
            }
            return null;
        }

        public IEnumerable<string> Problems(CuratedPlugin Plugin)
        {
            foreach (string Key in Plugin.Keys ?? [])
            {
                if (!IsKey(Key, true, true))
                {
                    yield return $"'{Plugin.Name}': \"{Key}\" in \"keys\" is not a valid key. See SETTINGS.md for all keys";
                }
            }
            foreach (string Line in Plugin.Keybinds ?? [])
            {
                if (KeybindProblem(Line) is string Problem)
                {
                    yield return $"'{Plugin.Name}': \"{Line}\" in \"keybinds\" {Problem}";
                }
            }
            foreach (string Problem in EngineProblems(Plugin))
            {
                yield return Problem;
            }
            foreach (TextureRule Rule in Plugin.TextureGroups ?? [])
            {
                string Where = $"'{Plugin.Name}': \"{Rule.Group}\"", Plain = CuratedListFormat.Plain(Rule.Group);
                if (!Groups.TryGetValue(Plain, out (string Name, int Smallest) Group))
                {
                    KeyValuePair<string, (string Name, int Smallest)> Close = Groups.MinBy(Known => Distance(Known.Key, Plain));
                    yield return $"{Where} is not a valid texture group. {(Distance(Close.Key, Plain) <= 3 ? $"Closest match: {Close.Value.Name}" : "See SETTINGS.md for all groups")}";
                }
                else if (Rule.Size < Group.Smallest)
                {
                    yield return $"{Where} can't have the size {Rule.Size}. The minimum is {Group.Smallest}";
                }
            }
            foreach (SettingRule Rule in Plugin.Settings ?? [])
            {
                string Where = $"'{Plugin.Name}': \"{Rule.Setting}\"";
                if (Find(Rule.Setting, out _) is not Setting One)
                {
                    string? Close = Settings.MinBy(Known => Distance(Known.Key, CuratedListFormat.Plain(Rule.Setting))) is { Value: not null } Best && Distance(Best.Key, CuratedListFormat.Plain(Rule.Setting)) <= 3 ? Best.Value.Name : null;
                    yield return $"{Where} is not a valid setting. {(Close != null ? $"Closest match: {Close}" : "See SETTINGS.md for all settings")}";
                    continue;
                }
                List<string> New = [];
                foreach (AddedEntry Entry in Rule.Added)
                {
                    if (One.Lines.Count == 0)
                    {
                        yield return $"{Where} doesn't support new values";
                        break;
                    }
                    if (One.Lines.Count == 1 && Entry.Values.Count == 1 && Entry.Values.ContainsKey("") || (Entry.Values.Count == One.Lines.Count && One.Lines.All(Entry.Values.ContainsKey)))
                    {
                        New.Add(CuratedListFormat.Plain(Entry.Name));
                        continue;
                    }
                    yield return $"{Where}: the new value \"{Entry.Name}\" needs {(One.Lines.Count == 1 ? "a value for the line" : "values for these lines:")} {string.Join(", ", One.Lines)}";
                }
                if (Rule.Force != null && !(New.Contains(CuratedListFormat.Plain(Rule.Force)) || Knows(One, Rule.Force)))
                {
                    yield return $"{Where} can't be \"{Rule.Force}\". It can be {Possible(One)}";
                }
                if (Rule.Selected != null && One.IsKey)
                {
                    yield return $"{Where} is an action and doesn't support \"select\". Use \"force\" instead";
                }
                else if (Rule.Selected != null && !(New.Contains(CuratedListFormat.Plain(Rule.Selected)) || Knows(One, Rule.Selected)))
                {
                    yield return $"{Where} can't be \"{Rule.Selected}\". It can be {Possible(One)}";
                }
                foreach (string Value in Rule.Blocked)
                {
                    bool IsRight = One.Numbers is (int From, int To) ? NumbersIn(Value) is (int First, int Last) && First <= To && Last >= From : !One.IsKey && (New.Contains(CuratedListFormat.Plain(Value)) || Knows(One, Value));
                    if (!IsRight)
                    {
                        yield return One.IsKey ? $"{Where} is an action and only supports \"block\": true. Use \"keys\" to reserve keys" : $"{Where} can't be \"{Value}\". It can be {Possible(One)}";
                    }
                }
                if (Rule.Text != null && (One.Values == null || One.Values is ["On", "Off"] or ["Off"]))
                {
                    yield return $"{Where} is not a dropdown and can't display \"{Rule.Text}\"";
                }
            }
        }

        private static int Distance(string A, string B)
        {
            int[] Row = [.. Enumerable.Range(0, B.Length + 1)];
            for (int i = 1; i <= A.Length; i++)
            {
                (int Corner, Row[0]) = (Row[0], i);
                for (int j = 1; j <= B.Length; j++)
                {
                    (Corner, Row[j]) = (Row[j], Math.Min(Math.Min(Row[j], Row[j - 1]) + 1, Corner + (A[i - 1] == B[j - 1] ? 0 : 1)));
                }
            }
            return Row[^1];
        }

        private static string Possible(Setting One) => One.Numbers is (int From, int To) ? $"{From} to {To}" : One.IsKey ? "a key" + (One.TakesModifiers ? ", also with Ctrl, Shift or Alt" : ", without Ctrl, Shift or Alt") : One.IsResolution ? "a resolution, e.g. 1920x1080" : string.Join(", ", One.Values!);

        private static (int From, int To)? NumbersIn(string Text)
        {
            string[] Parts = Text.Split('-');
            return Parts.Length <= 2 && int.TryParse(Parts[0], NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.InvariantCulture, out int From)
                && int.TryParse(Parts[^1], NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.InvariantCulture, out int To) && From <= To ? (From, To) : null;
        }

        private bool Knows(Setting One, string Value)
        {
            string Plain = CuratedListFormat.Plain(Value);
            if (One.Numbers is (int From, int To))
            {
                return int.TryParse(Value, NumberStyles.None, CultureInfo.InvariantCulture, out int Number) && Number >= From && Number <= To;
            }
            if (One.IsKey)
            {
                // Default console key
                const string Console = "Open Console";
                return Plain == "UNBOUND" ? One.Name != Console : (One.Name == Console && Plain is "F2" or "F3") || IsKey(Value, false, One.TakesModifiers);
            }
            if (One.IsResolution && Value.Trim().Split('x', 'X') is { Length: 2 } Parts && Parts.All(Part => Part.Length is > 1 and < 6 && Part.All(char.IsAsciiDigit) && Part[0] != '0'))
            {
                return true;
            }
            if (One.Values is ["On", "Off"] or ["Off"])
            {
                return Plain is "OFF" or "FALSE" or "NO" or "DISABLED" or "0" || (One.Values.Count == 2 && Plain is "ON" or "TRUE" or "YES" or "ENABLED" or "1");
            }
            return Plain.Length > 0 && One.Values!.Exists(Own => CuratedListFormat.Plain(Own) == Plain);
        }

        private bool IsKey(string Text, bool IsForPlugin, bool TakesModifiers)
        {
            string Key = Text.Trim();
            bool HasModifier = false;
            if (ModifierPrefix().Match(Key) is { Success: true } Found)
            {
                Key = Key[Found.Length..].Trim();
                HasModifier = true;
            }
            return IsForPlugin ? ActionKeys.Contains(Key) || OtherKeys.Contains(Key) || Never.Contains(Key) : ActionKeys.Contains(Key) && (TakesModifiers || !HasModifier) && !Never.Contains(Key) && !Never.Contains(Text.Replace(" ", "", StringComparison.Ordinal));
        }
    }
}
