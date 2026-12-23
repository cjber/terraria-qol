using TerrariaQoL.Common;

int failures = 0;
void Check(string name, bool passed, string detail = "")
{
    if (passed)
    {
        Console.WriteLine($"ok   {name}");
        return;
    }
    Console.WriteLine($"FAIL {name}{(detail.Length > 0 ? ": " + detail : "")}");
    failures++;
}

void CheckInt(string name, int actual, int expected)
{
    Check(name, actual == expected, $"expected {expected}, got {actual}");
}

void CheckFloat(string name, float actual, float expected)
{
    Check(name, MathF.Abs(actual - expected) < 1e-4f, $"expected {expected}, got {actual}");
}

// Cursor opacity and held item rules.
Check("opaque is 100 percent", CursorOpacityRules.AlphaPercent(CursorOpacity.Opaque) == 100);
Check("translucent is 60 percent", CursorOpacityRules.AlphaPercent(CursorOpacity.Translucent) == 60);
Check("near-transparent is 25 percent", CursorOpacityRules.AlphaPercent(CursorOpacity.NearTransparent) == 25);
Check("default opacity is translucent", CursorOpacityRules.DefaultOpacity == CursorOpacity.Translucent);

CheckInt("custom opacity uses its percentage", CursorOpacityRules.AlphaPercent(CursorOpacity.Custom, 40), 40);
CheckInt("custom opacity clamps below 5 percent", CursorOpacityRules.AlphaPercent(CursorOpacity.Custom, 0), 5);
CheckInt("custom opacity clamps above 100 percent", CursorOpacityRules.AlphaPercent(CursorOpacity.Custom, 200), 100);
Check("default custom opacity is 40 percent", CursorOpacityRules.DefaultCustomPercent == 40);

CheckInt("opaque in UI uses 100 percent", CursorOpacityRules.EffectivePercent(CursorOpacity.Custom, 30, true, true), 100);
CheckInt("custom opacity outside UI", CursorOpacityRules.EffectivePercent(CursorOpacity.Custom, 30, true, false), 30);

Check("cursor feature defaults on", CursorOpacityRules.DefaultEnabled);

Check("UI closed with no flags", !CursorOpacityRules.IsUiOpen(false, false, false, false, false, false));
Check("game menu counts as UI", CursorOpacityRules.IsUiOpen(true, false, false, false, false, false));
Check("options window counts as UI", CursorOpacityRules.IsUiOpen(false, true, false, false, false, false));
Check("map counts as UI", CursorOpacityRules.IsUiOpen(false, false, true, false, false, false));
Check("inventory counts as UI", CursorOpacityRules.IsUiOpen(false, false, false, true, false, false));
Check("mouse over UI counts as UI", CursorOpacityRules.IsUiOpen(false, false, false, false, true, false));
Check("chat counts as UI", CursorOpacityRules.IsUiOpen(false, false, false, false, false, true));

Check("held item shows when enabled in world",
    CursorOpacityRules.ShouldShowHeldItem(true, true, false, false, true));
Check("held item hidden when toggled off",
    !CursorOpacityRules.ShouldShowHeldItem(false, true, false, false, true));
Check("held item hidden in menus",
    !CursorOpacityRules.ShouldShowHeldItem(true, false, false, false, true));
Check("held item hidden while UI is open",
    !CursorOpacityRules.ShouldShowHeldItem(true, true, true, false, true));
Check("held item hidden while dead",
    !CursorOpacityRules.ShouldShowHeldItem(true, true, false, true, true));
Check("held item hidden with an empty hand",
    !CursorOpacityRules.ShouldShowHeldItem(true, true, false, false, false));
Check("held item hidden when the cursor feature is off",
    !CursorOpacityRules.ShouldShowHeldItem(false, true, true, false, false, true));

Check("held item scale defaults to 1", CursorOpacityRules.DefaultHeldItemScale == 1f);
Check("held item scale clamps low", CursorOpacityRules.ClampHeldItemScale(0.1f) == 0.5f);
Check("held item scale clamps high", CursorOpacityRules.ClampHeldItemScale(2f) == 1.5f);
Check("held item scale accepts a middle value", CursorOpacityRules.ClampHeldItemScale(1.25f) == 1.25f);
CheckInt("UI open and opaque option off keeps the chosen percentage", CursorOpacityRules.EffectivePercent(CursorOpacity.NearTransparent, 40, false, true), 25);
CheckInt("unknown mode falls back to opaque", CursorOpacityRules.AlphaPercent((CursorOpacity)99), 100);
CheckInt("held item opacity keeps a middle value", CursorOpacityRules.ClampHeldItemPercent(50), 50);
CheckInt("held item opacity clamps low", CursorOpacityRules.ClampHeldItemPercent(1), 20);
CheckInt("held item opacity clamps high", CursorOpacityRules.ClampHeldItemPercent(200), 100);

Check("opacity cycle goes opaque to translucent", CursorOpacityRules.NextOpacity(CursorOpacity.Opaque) == CursorOpacity.Translucent);
Check("opacity cycle goes translucent to near-transparent", CursorOpacityRules.NextOpacity(CursorOpacity.Translucent) == CursorOpacity.NearTransparent);
Check("opacity cycle goes near-transparent to custom", CursorOpacityRules.NextOpacity(CursorOpacity.NearTransparent) == CursorOpacity.Custom);
Check("opacity cycle goes custom to opaque", CursorOpacityRules.NextOpacity(CursorOpacity.Custom) == CursorOpacity.Opaque);
Check("opacity cycle falls back to the default", CursorOpacityRules.NextOpacity((CursorOpacity)99) == CursorOpacityRules.DefaultOpacity);

// Tile grid rules.
const float VanillaPeak = 0.7f;
CheckFloat("100% keeps the vanilla alpha", GridOpacity.Scale(VanillaPeak, 100), VanillaPeak);
CheckFloat("50% halves the alpha", GridOpacity.Scale(VanillaPeak, 50), 0.35f);
CheckFloat("0% hides the grid", GridOpacity.Scale(VanillaPeak, 0), 0f);
CheckFloat("default is half strength", GridOpacity.Scale(1f, GridOpacity.DefaultPercent), 0.5f);
CheckFloat("fading alpha scales too", GridOpacity.Scale(0.2f, 25), 0.05f);
CheckFloat("zero alpha stays zero", GridOpacity.Scale(0f, 80), 0f);
CheckFloat("percent above 100 brightens", GridOpacity.Scale(VanillaPeak, 200), 1.4f);
CheckFloat("percent above the maximum clamps", GridOpacity.Scale(VanillaPeak, 900), VanillaPeak * 3f);
CheckFloat("negative percent clamps", GridOpacity.Scale(VanillaPeak, -40), 0f);

CheckInt("clamp keeps 0", GridOpacity.ClampPercent(-10), 0);
CheckInt("clamp keeps a brighter value", GridOpacity.ClampPercent(140), 140);
CheckInt("clamp stops at the maximum", GridOpacity.ClampPercent(900), 300);
CheckInt("clamp keeps in-range value", GridOpacity.ClampPercent(35), 35);

CheckInt("configured opacity draws as set", GridOpacity.EffectivePercent(35, false, false, false, false), 35);
CheckInt("configured opacity clamps above the maximum", GridOpacity.EffectivePercent(450, false, false, false, false), 300);
CheckInt("configured opacity clamps below 0", GridOpacity.EffectivePercent(-20, false, false, false, false), 0);
CheckInt("quick toggle hides the grid", GridOpacity.EffectivePercent(35, true, false, false, false), 0);
CheckInt("hold to reveal draws at 100", GridOpacity.EffectivePercent(35, false, true, false, false), 100);
CheckInt("hold to reveal keeps a brighter configured opacity", GridOpacity.EffectivePercent(200, false, true, false, false), 200);
CheckInt("hold to reveal wins over quick toggle", GridOpacity.EffectivePercent(35, true, true, false, false), 100);
CheckInt("hide during boss hides when a boss is alive", GridOpacity.EffectivePercent(35, false, false, true, true), 0);
CheckInt("hide during boss leaves opacity when no boss is alive", GridOpacity.EffectivePercent(35, false, false, false, true), 35);
CheckInt("hide during boss off ignores a live boss", GridOpacity.EffectivePercent(35, false, false, true, false), 35);
CheckInt("quick toggle wins over hide during boss off", GridOpacity.EffectivePercent(35, true, false, true, false), 0);
CheckInt("tile grid feature off keeps vanilla opacity",
    GridOpacity.EffectivePercent(false, 35, true, false, true, true), 100);
CheckInt("tile grid feature on uses configured opacity",
    GridOpacity.EffectivePercent(true, 35, false, false, false, true), 35);
Check("tile grid feature defaults on", GridOpacity.DefaultEnabled);

CheckFloat("100% movement fade keeps the target", GridOpacity.MovementFadeTarget(0.2f, 100), 0.2f);
CheckFloat("0% movement fade raises to peak", GridOpacity.MovementFadeTarget(0.2f, 0), VanillaPeak);
CheckFloat("50% movement fade halves the distance to peak", GridOpacity.MovementFadeTarget(0.2f, 50), 0.45f);
CheckFloat("movement fade at peak stays at peak", GridOpacity.MovementFadeTarget(VanillaPeak, 0), VanillaPeak);
CheckFloat("movement fade percent above 100 clamps", GridOpacity.MovementFadeTarget(0.2f, 250), 0.2f);
CheckFloat("movement fade negative percent clamps", GridOpacity.MovementFadeTarget(0.2f, -40), VanillaPeak);
CheckFloat("tile grid feature off keeps vanilla movement fade", GridOpacity.MovementFadeTarget(0.2f, false, 0), 0.2f);
CheckFloat("tile grid feature on applies movement fade", GridOpacity.MovementFadeTarget(0.2f, true, 0), VanillaPeak);

CheckInt("default opacity is 50 percent", GridOpacity.DefaultPercent, 50);
CheckInt("default movement fade is 100 percent", GridOpacity.DefaultMovementFadePercent, 100);
Check("default hide during bosses is off", !GridOpacity.DefaultHideDuringBosses);

// Particle effects policy (ported from cb/mod-standards).
bool Active(bool enabled, bool onlyDuringBossFights, bool includeEvents, bool bossActive, bool eventActive)
{
    return ParticleEffectsPolicy.SuppressionActive(enabled, onlyDuringBossFights, includeEvents, bossActive, eventActive);
}

bool Dust(bool enabled, bool disableDust, bool onlyDuringBossFights, bool includeEvents, bool bossActive, bool eventActive)
{
    return ParticleEffectsPolicy.SuppressDust(enabled, disableDust, onlyDuringBossFights, includeEvents, bossActive, eventActive);
}

bool Particles(bool enabled, bool disableParticles, bool onlyDuringBossFights, bool includeEvents, bool bossActive, bool eventActive)
{
    return ParticleEffectsPolicy.SuppressParticleEffects(enabled, disableParticles, onlyDuringBossFights, includeEvents, bossActive, eventActive);
}

bool Gore(bool enabled, bool disableGore, bool onlyDuringBossFights, bool includeEvents, bool bossActive, bool eventActive)
{
    return ParticleEffectsPolicy.SuppressGore(enabled, disableGore, onlyDuringBossFights, includeEvents, bossActive, eventActive);
}

Check("enabled suppresses by default outside fights", Active(true, false, false, false, false));
Check("enabled suppresses by default during fights", Active(true, false, false, true, false));
Check("master off stops suppression outside fights", !Active(false, false, false, false, false));
Check("master off stops suppression during fights", !Active(false, false, true, true, true));
Check("master off overrides boss-only mode", !Active(false, true, true, true, true));
Check("boss-only waits outside boss fights", !Active(true, true, false, false, false));
Check("boss-only suppresses during boss fights", Active(true, true, false, true, false));
Check("boss-only suppresses during a boss even without events", Active(true, true, false, true, true));
Check("boss-only skips events when events are not included", !Active(true, true, false, false, true));
Check("boss-only includes events when enabled", Active(true, true, true, false, true));
Check("boss-only with events still suppresses bosses", Active(true, true, true, true, false));
Check("boss-only with events still waits with neither active", !Active(true, true, true, false, false));
Check("dust suppressed when enabled", Dust(true, true, false, false, false, false));
Check("dust kept when dust switch is off", !Dust(true, false, false, false, false, false));
Check("dust kept when master is off", !Dust(false, true, false, false, true, true));
Check("dust waits outside boss fights", !Dust(true, true, true, false, false, false));
Check("dust waits outside events when events are excluded", !Dust(true, true, true, false, false, true));
Check("dust suppressed during events when events are included", Dust(true, true, true, true, false, true));
Check("particles suppressed when enabled", Particles(true, true, false, false, false, false));
Check("particles kept when particle switch is off", !Particles(true, false, false, false, false, false));
Check("particles kept when master is off", !Particles(false, true, false, false, true, true));
Check("particles waits outside boss fights", !Particles(true, true, true, false, false, false));
Check("particles waits outside events when events are excluded", !Particles(true, true, true, false, false, true));
Check("particles suppressed during events when events are included", Particles(true, true, true, true, false, true));
Check("gore suppressed when enabled", Gore(true, true, false, false, false, false));
Check("gore kept when gore switch is off", !Gore(true, false, false, false, false, false));
Check("gore kept when master is off", !Gore(false, true, false, false, true, true));
Check("gore stays suppressed when dust and particles are kept", Gore(true, true, false, false, false, false));
Check("dust stays suppressed when gore is kept", Dust(true, true, false, false, false, false));
Check("gore waits outside boss fights", !Gore(true, true, true, false, false, false));
Check("gore waits outside events when events are excluded", !Gore(true, true, true, false, false, true));
Check("gore suppressed during events when events are included", Gore(true, true, true, true, false, true));
Check("invasions count as an event", ParticleEffectsPolicy.EventInProgress(true, false, false, false, false, false));
Check("Blood Moon counts as an event", ParticleEffectsPolicy.EventInProgress(false, true, false, false, false, false));
Check("Solar Eclipse counts as an event", ParticleEffectsPolicy.EventInProgress(false, false, true, false, false, false));
Check("Frost Moon counts as an event", ParticleEffectsPolicy.EventInProgress(false, false, false, true, false, false));
Check("Pumpkin Moon counts as an event", ParticleEffectsPolicy.EventInProgress(false, false, false, false, true, false));
Check("Slime Rain counts as an event", ParticleEffectsPolicy.EventInProgress(false, false, false, false, false, true));
Check("no event when all flags are off", !ParticleEffectsPolicy.EventInProgress(false, false, false, false, false, false));
Check("particle defaults match source", !ParticleEffectsPolicy.DefaultEnabled
    && ParticleEffectsPolicy.DefaultDisableDust
    && ParticleEffectsPolicy.DefaultDisableParticles
    && ParticleEffectsPolicy.DefaultDisableGore
    && !ParticleEffectsPolicy.DefaultOnlyDuringBossFights
    && !ParticleEffectsPolicy.DefaultIncludeEvents);

// Remove Fog policy.
bool Near(float actual, float expected) => MathF.Abs(actual - expected) < 0.0001f;

float Resolve(bool enabled, float vanilla, float rain, float graveyard, int rainOpacity, int graveyardOpacity)
{
    return FogPolicy.EffectiveFogPower(enabled, vanilla, rain, graveyard, rainOpacity, graveyardOpacity);
}

Check("enabled zeroes rain mist power", Resolve(true, 0.75f, 0.75f, 0f, 0, 0) == 0f);
Check("enabled zeroes graveyard fog power", Resolve(true, 0.92f, 0f, 1f, 0, 0) == 0f);
Check("enabled zeroes mixed rain and graveyard fog", Resolve(true, 0.8f, 0.6f, 0.8f, 0, 0) == 0f);
Check("enabled skips fog draw when both layers are removed", !FogPolicy.DrawsFogOverlay(Resolve(true, 0.75f, 0.75f, 0f, 0, 0)));
Check("disabled preserves rain mist power", Resolve(false, 0.75f, 0.75f, 0f, 0, 0) == 0.75f);
Check("disabled preserves graveyard fog power", Resolve(false, 0.92f, 0f, 1f, 0, 0) == 0.92f);
Check("disabled preserves power with partial opacities", Resolve(false, 0.4f, 0.4f, 2f, 25, 50) == 0.4f);
Check("disabled draws fog when power is positive", FogPolicy.DrawsFogOverlay(Resolve(false, 0.5f, 0f, 0f, 0, 0)));
Check("rain mist opacity 0 keeps graveyard fog", Near(Resolve(true, 0.92f, 0.5f, 1f, 0, 100), 0.92f));
Check("graveyard opacity 0 keeps rain mist", Near(Resolve(true, 0.6f, 0.6f, 1f, 100, 0), 0.6f));
Check("rain mist wins when it is the larger kept layer", Near(Resolve(true, 0.6f, 0.6f, 0.4f, 100, 100), 0.6f));
Check("graveyard wins when it is the larger kept layer", Near(Resolve(true, 0.92f, 0.3f, 1f, 100, 100), 0.92f));
Check("both layers at 100 keep vanilla power", Resolve(true, 0.99f, 0.3f, 0.5f, 100, 100) == 0.99f);
Check("half rain mist opacity halves the layer", Near(Resolve(true, 0.8f, 0.8f, 0f, 50, 0), 0.4f));
Check("half graveyard opacity halves the layer", Near(Resolve(true, 0.92f, 0f, 1f, 0, 50), 0.46f));
Check("quarter graveyard opacity scales the layer", Near(Resolve(true, 0f, 0f, 2f, 0, 25), 0.46f));
Check("largest scaled layer wins", Near(Resolve(true, 0.84f, 0.8f, 0.5f, 75, 100), 0.6f));
Check("negative opacity clamps to zero", Resolve(true, 0.8f, 0.8f, 1f, -20, -1) == 0f);
Check("over-range opacity clamps to 100", Near(Resolve(true, 0.92f, 0.3f, 1f, 500, 500), 0.92f));
Check("percent clamp keeps limits", FogPolicy.ClampPercent(-5) == 0 && FogPolicy.ClampPercent(150) == 100);
Check("negative source values are floored at zero", Resolve(true, 0f, -0.5f, -2f, 100, 100) == 0f);
Check("draw guard ignores zero", !FogPolicy.DrawsFogOverlay(0f));
Check("draw guard ignores negative", !FogPolicy.DrawsFogOverlay(-0.1f));
Check("draw guard draws tiny positive", FogPolicy.DrawsFogOverlay(0.0001f));
Check("fog defaults match source", FogPolicy.DefaultEnabled && FogPolicy.DefaultOpacityPercent == 0);

// Resource pack search: matching, syntax and accents.
bool Match(
    string query,
    string? name = "Forest HD",
    string? author = "Pixel Grove",
    string? description = "Lush green trees and warm lighting",
    string? fileName = "ForestHD",
    SearchOptions options = default)
{
    return SearchFilter.Matches(query, name!, author!, description!, fileName!, options);
}

Check("empty query matches every pack", Match("", options: SearchOptions.Default));
Check("whitespace query matches every pack", Match("   \t ", options: SearchOptions.Default));
Check("name substring matches", Match("forest", options: SearchOptions.Default));
Check("matching ignores case", Match("FOREST hd", options: SearchOptions.Default));
Check("author matches", Match("pixel", options: SearchOptions.Default));
Check("description matches", Match("lighting", options: SearchOptions.Default));
Check("file name matches", Match("ForestHD", options: SearchOptions.Default));
Check("file name extension matches", Match(".zip", fileName: "Autumn.zip", options: SearchOptions.Default));
Check("multi-word query requires all tokens", Match("forest pixel", options: SearchOptions.Default));
Check("token can match a different field", Match("forest lighting", options: SearchOptions.Default));
Check("missing token does not match", !Match("forest desert", options: SearchOptions.Default));
Check("unrelated query does not match", !Match("ocean", options: SearchOptions.Default));
Check("leading and trailing whitespace is ignored", Match("  pixel  ", options: SearchOptions.Default));
Check("repeated whitespace splits tokens", Match("forest\t\tpixel", options: SearchOptions.Default));
Check("null name does not break matching", Match("pixel", name: null, options: SearchOptions.Default));
Check(
    "all null fields only match empty query",
    Match("", null, null, null, null, SearchOptions.Default) && !Match("forest", null, null, null, null, SearchOptions.Default));
Check("empty field never matches a token", !Match("forest", name: "", author: "", description: "", fileName: "", options: SearchOptions.Default));
Check("punctuation in pack name matches", Match("pack", name: "My Pack!", options: SearchOptions.Default));
Check("query token with punctuation matches", Match("pack!", name: "My Pack!", options: SearchOptions.Default));
Check("matching is an AND across tokens", !Match("forest pixel desert", options: SearchOptions.Default));
Check("short one-character token matches", Match("f", options: SearchOptions.Default));
Check("name prefix only searches the name", Match("name:forest", options: SearchOptions.Default));
Check("author prefix only searches the author", Match("author:pixel", options: SearchOptions.Default));
Check("desc prefix searches the description", Match("desc:lighting", options: SearchOptions.Default));
Check("description prefix searches the description", Match("description:lighting", options: SearchOptions.Default));
Check("file prefix searches the file name", Match("file:.zip", fileName: "Autumn.zip", options: SearchOptions.Default));
Check("name prefix does not match another field", !Match("name:pixel", options: SearchOptions.Default));
Check("author prefix does not match another field", !Match("author:forest", options: SearchOptions.Default));
Check("prefix is case-insensitive", Match("NAME:forest", options: SearchOptions.Default));
Check("unknown prefix is treated as text", !Match("kind:forest", options: SearchOptions.Default) && Match("kind:forest", name: "kind:forest pack", options: SearchOptions.Default));
Check("empty prefix value matches every pack", Match("name:", options: SearchOptions.Default));
Check("negative term excludes a match", Match("forest -desert", options: SearchOptions.Default));
Check("negative term rejects a matching pack", !Match("forest -pixel", options: SearchOptions.Default));
Check("negative field term rejects a matching field", !Match("-author:pixel", options: SearchOptions.Default));
Check("negative field term allows another field", Match("-author:someone", options: SearchOptions.Default));
Check("quoted phrase matches contiguous words", Match("\"lush green\"", options: SearchOptions.Default));
Check("quoted phrase does not match reversed words", !Match("\"green lush\"", options: SearchOptions.Default));
Check("quoted phrase works with a field prefix", Match("name:\"forest hd\"", options: SearchOptions.Default));
Check("unclosed quote reads to the end", Match("name:\"forest hd", options: SearchOptions.Default));
Check("escaped quote stays in the phrase", Match("\"say \\\"hi\\\"\"", description: "Packs that say \"hi\"", options: SearchOptions.Default));
Check("query with only a prefix has no terms", !SearchFilter.HasTerms("name:"));
Check("query with whitespace has no terms", !SearchFilter.HasTerms("   "));
Check("query with a term has terms", SearchFilter.HasTerms("name:forest"));
Check("empty quoted phrase has no terms", !SearchFilter.HasTerms("\"\""));

List<SearchTerm> parsed = SearchSyntax.Parse("-author:\"Pixel Grove\" forest");
Check("parser returns both terms", parsed.Count == 2);
Check(
    "parser reads negated quoted field term",
    parsed[0].Field == SearchField.Author && parsed[0].Text == "Pixel Grove" && parsed[0].Negated);
Check("parser reads plain term", parsed[1].Field == SearchField.Any && parsed[1].Text == "forest" && !parsed[1].Negated);
Check("parser maps description prefix", SearchSyntax.Parse("description:trees")[0].Field == SearchField.Description);
Check("parser maps file prefix", SearchSyntax.Parse("file:zip")[0].Field == SearchField.File);
Check("parser keeps unknown prefix text", SearchSyntax.Parse("http://x")[0].Text == "http://x");
Check("parser treats a lone hyphen as text", SearchSyntax.Parse("-")[0].Text == "-" && !SearchSyntax.Parse("-")[0].Negated);

Check("fold removes an acute accent", TextNormalizer.Fold("Café") == "Cafe");
Check("fold removes a ring and diaeresis", TextNormalizer.Fold("Ångström") == "Angstrom");
Check("fold expands sharp s", TextNormalizer.Fold("Straße") == "Strasse");
Check("fold expands ae ligature", TextNormalizer.Fold("Æther") == "AEther");
Check("fold handles empty input", TextNormalizer.Fold("") == "");
Check("accent-insensitive search matches unaccented query", Match("cafe", name: "Café Pack", options: SearchOptions.Default));
Check("accent-insensitive search matches accented query", Match("café", name: "Cafe Pack", options: SearchOptions.Default));
Check("accent-insensitive search folds ligatures", Match("strasse", name: "Straße Pack", options: SearchOptions.Default));
Check("accent-sensitive search rejects unaccented query", !Match("cafe", name: "Café Pack", options: new SearchOptions(false)));
Check("accent-sensitive search matches exact accent", Match("café", name: "Café Pack", options: new SearchOptions(false)));

QueryHistory history = new();
Check("new history has no query", history.LastQuery == "");
history.Record("forest");
Check("history records a query", history.LastQuery == "forest");
Check("remember on returns the last query", history.InitialQuery(true) == "forest");
Check("remember off clears the last query", history.InitialQuery(false) == "" && history.LastQuery == "");
history.Record("desert");
history.Reset();
Check("reset clears the last query", history.LastQuery == "");
history.Record(null!);
Check("null query records as empty", history.LastQuery == "");

(string Name, string Author, string Description, string FileName, bool Enabled)[] availablePacks =
{
    ("Forest HD", "Pixel Grove", "Lush green trees", "ForestHD", false),
    ("Desert Oasis", "Sunstone Studio", "Warm sand dunes", "DesertOasis", false),
    ("Ocean Depths", "Coral Echo", "Deep blue water", "OceanDepths", false)
};
(string Name, string Author, string Description, string FileName, bool Enabled)[] enabledPacks =
{
    ("Glowing Mushroom", "Mossy Lantern", "Glowing cave biome", "GlowingMushroom", true),
    ("Forest HD Redrawn", "Pixel Grove", "Lush green trees redrawn", "ForestHDRedrawn", true),
    ("Starry Night", "Nova Ink", "Night sky interface", "StarryNight", true)
};

string[] MatchingNames((string Name, string Author, string Description, string FileName, bool Enabled)[] packs, string query)
{
    return packs
        .Where(pack => SearchFilter.Matches(query, pack.Name, pack.Author, pack.Description, pack.FileName, SearchOptions.Default))
        .Select(pack => pack.Name)
        .ToArray();
}

string[] availableMatches = MatchingNames(availablePacks, "forest");
string[] enabledMatches = MatchingNames(enabledPacks, "forest");
Check("available list filters by the query", availableMatches.Length == 1 && availableMatches[0] == "Forest HD");
Check("enabled list filters by the query", enabledMatches.Length == 1 && enabledMatches[0] == "Forest HD Redrawn");
Check("available filtered count is matched out of total", $"{availableMatches.Length} of {availablePacks.Length}" == "1 of 3");
Check("enabled filtered count is matched out of total", $"{enabledMatches.Length} of {enabledPacks.Length}" == "1 of 3");
Check("clear query restores all available packs", MatchingNames(availablePacks, "").Length == availablePacks.Length);
Check("clear query restores all enabled packs", MatchingNames(enabledPacks, "").Length == enabledPacks.Length);
Check(
    "filtering keeps pack enabled state and order",
    availablePacks[0].Name == "Forest HD"
    && !availablePacks[0].Enabled
    && enabledPacks[0].Name == "Glowing Mushroom"
    && enabledPacks[0].Enabled
    && enabledPacks[1].Name == "Forest HD Redrawn"
    && enabledPacks[1].Enabled);
Check("file name search works across both lists", MatchingNames(enabledPacks, "file:ForestHD")[0] == "Forest HD Redrawn");

// PvP lock rules, notices and command parsing.
Check("unlocked requires nothing", PvpLockRules.Required(PvpLockMode.Unlocked) is null);
Check("always on requires hostile", PvpLockRules.Required(PvpLockMode.AlwaysOn) == true);
Check("always off requires peaceful", PvpLockRules.Required(PvpLockMode.AlwaysOff) == false);
foreach (bool hostile in new[] { true, false })
{
    Check($"unlocked keeps hostile={hostile}", PvpLockRules.Resolve(PvpLockMode.Unlocked, hostile) == hostile);
    Check($"unlocked never corrects hostile={hostile}", !PvpLockRules.NeedsCorrection(PvpLockMode.Unlocked, hostile));
    Check($"always on resolves hostile={hostile} to on", PvpLockRules.Resolve(PvpLockMode.AlwaysOn, hostile));
    Check($"always off resolves hostile={hostile} to off", !PvpLockRules.Resolve(PvpLockMode.AlwaysOff, hostile));
}
Check("always on corrects a player who turned PvP off", PvpLockRules.NeedsCorrection(PvpLockMode.AlwaysOn, false));
Check("always on leaves a hostile player alone", !PvpLockRules.NeedsCorrection(PvpLockMode.AlwaysOn, true));
Check("always off corrects a player who turned PvP on", PvpLockRules.NeedsCorrection(PvpLockMode.AlwaysOff, true));
Check("always off leaves a peaceful player alone", !PvpLockRules.NeedsCorrection(PvpLockMode.AlwaysOff, false));
Check("unlocked is not locked", !PvpLockRules.IsLocked(PvpLockMode.Unlocked));
Check("always on is locked", PvpLockRules.IsLocked(PvpLockMode.AlwaysOn));
Check("always off is locked", PvpLockRules.IsLocked(PvpLockMode.AlwaysOff));
Check("unknown mode value acts as unlocked", PvpLockRules.Required((PvpLockMode)99) is null);
Check("always on toggle notice is locked on", PvpLockRules.ToggleNoticeKey(PvpLockMode.AlwaysOn, true) == "Mods.TerrariaQoL.Messages.LockedOn");
Check("always off toggle notice is locked off", PvpLockRules.ToggleNoticeKey(PvpLockMode.AlwaysOff, true) == "Mods.TerrariaQoL.Messages.LockedOff");
Check("unlocked has no toggle notice", PvpLockRules.ToggleNoticeKey(PvpLockMode.Unlocked, true) is null);
Check("notices can be turned off", PvpLockRules.ToggleNoticeKey(PvpLockMode.AlwaysOn, false) is null);
Check("always on label key", PvpLockRules.ModeLabelKey(PvpLockMode.AlwaysOn) == "Mods.TerrariaQoL.Configs.PvpLockMode.AlwaysOn.Label");
Check("always off label key", PvpLockRules.ModeLabelKey(PvpLockMode.AlwaysOff) == "Mods.TerrariaQoL.Configs.PvpLockMode.AlwaysOff.Label");
Check("unlocked label key", PvpLockRules.ModeLabelKey(PvpLockMode.Unlocked) == "Mods.TerrariaQoL.Configs.PvpLockMode.Unlocked.Label");
Check("unknown label key falls back to unlocked", PvpLockRules.ModeLabelKey((PvpLockMode)99) == "Mods.TerrariaQoL.Configs.PvpLockMode.Unlocked.Label");
Check("console may change the lock", PvpLockRules.CanChangeLock(true, false));
Check("host may change the lock", PvpLockRules.CanChangeLock(false, true));
Check("a guest may not change the lock", !PvpLockRules.CanChangeLock(false, false));

PvpCommand Parse(params string[] args) => PvpLockRules.ParseCommand(args);
Check("no arguments show status", Parse() is { Kind: PvpCommandKind.Status });
Check("status shows status", Parse("status") is { Kind: PvpCommandKind.Status });
Check("help shows help", Parse("help") is { Kind: PvpCommandKind.Help });
Check("on sets always on", Parse("on") is { Kind: PvpCommandKind.Set, Mode: PvpLockMode.AlwaysOn });
Check("alwayson sets always on", Parse("alwayson") is { Kind: PvpCommandKind.Set, Mode: PvpLockMode.AlwaysOn });
Check("always-on sets always on", Parse("always-on") is { Kind: PvpCommandKind.Set, Mode: PvpLockMode.AlwaysOn });
Check("on is case insensitive", Parse("ON") is { Kind: PvpCommandKind.Set, Mode: PvpLockMode.AlwaysOn });
Check("off sets always off", Parse("off") is { Kind: PvpCommandKind.Set, Mode: PvpLockMode.AlwaysOff });
Check("alwaysoff sets always off", Parse("alwaysoff") is { Kind: PvpCommandKind.Set, Mode: PvpLockMode.AlwaysOff });
Check("always-off sets always off", Parse("always-off") is { Kind: PvpCommandKind.Set, Mode: PvpLockMode.AlwaysOff });
Check("unlocked sets unlocked", Parse("unlocked") is { Kind: PvpCommandKind.Set, Mode: PvpLockMode.Unlocked });
Check("unknown subcommand is invalid", Parse("lock") is { Kind: PvpCommandKind.Invalid });
Check("extra arguments are invalid", Parse("on", "now") is { Kind: PvpCommandKind.Invalid });
Check("unlock verb is not accepted", Parse("unlock") is { Kind: PvpCommandKind.Invalid });

// Surveyor's Flags and Compass.
CheckInt("colour cycle red to blue", SurveyorRules.NextColour(0), 1);
CheckInt("colour cycle gold back to red", SurveyorRules.NextColour(3), 0);
CheckInt("colour cycle repairs an out of range value", SurveyorRules.NextColour(9), 0);
CheckInt("one map colour per flag colour", SurveyorRules.MapColours.Length, SurveyorRules.ColourCount);
CheckInt("first frame column is red", SurveyorRules.ColourOfFrame(0), 0);
CheckInt("blue frame column picks the blue map entry", SurveyorRules.ColourOfFrame(18), 1);
CheckInt("gold frame column picks the gold map entry", SurveyorRules.ColourOfFrame(54), 3);
CheckInt("frame past the last colour stays gold", SurveyorRules.ColourOfFrame(180), 3);
Check("blue map entry is blue", SurveyorRules.MapColours[1].B > SurveyorRules.MapColours[1].R);
Check("map colours are all different", SurveyorRules.MapColours.Distinct().Count() == SurveyorRules.ColourCount);
CheckInt("compass cycle all to red", SurveyorRules.NextTrack(SurveyorRules.TrackAll), 0);
CheckInt("compass cycle gold back to all", SurveyorRules.NextTrack(3), SurveyorRules.TrackAll);
CheckInt("compass cycle blue to green", SurveyorRules.NextTrack(1), 2);
CheckInt("compass setting normalises junk to all", SurveyorRules.NormalizeTrack(7), SurveyorRules.TrackAll);
Check("all setting tracks every colour", SurveyorRules.Tracks(SurveyorRules.TrackAll, 2));
Check("colour setting skips other colours", !SurveyorRules.Tracks(1, 2));
CheckInt("one tile is two feet", SurveyorRules.Feet(1), 2);
CheckInt("feet round to the nearest foot", SurveyorRules.Feet(10.26), 21);
Check("compass reads here close to a flag", SurveyorRules.Arrived(3.9) && !SurveyorRules.Arrived(4));
var flags = new List<FlagPoint> { new(100, 50, 0), new(110, 50, 1), new(90, 50, 1) };
CheckInt("nearest flag of any colour", SurveyorRules.Nearest(flags, 104, 50, SurveyorRules.TrackAll, out double near), 0);
CheckFloat("nearest flag distance in tiles", (float)near, 4f);
CheckInt("nearest flag respects the colour", SurveyorRules.Nearest(flags, 104, 50, 1, out double nearBlue), 1);
CheckFloat("nearest blue flag distance", (float)nearBlue, 6f);
CheckInt("no flag of that colour", SurveyorRules.Nearest(flags, 0, 0, 3, out _), -1);
CheckInt("no flags at all", SurveyorRules.Nearest(new List<FlagPoint>(), 0, 0, SurveyorRules.TrackAll, out _), -1);
var labelRight = SurveyorRules.LabelBottomCentre(false, 1, 0);
CheckFloat("label sits over an arrow on the right", (float)labelRight.X, (float)SurveyorRules.ArrowRadius);
CheckFloat("label bottom is above the arrow", (float)labelRight.Y, (float)-SurveyorRules.LabelGap);
var labelLeftUp = SurveyorRules.LabelBottomCentre(false, -0.6, -0.8);
CheckFloat("label follows an arrow on the left horizontally", (float)labelLeftUp.X, (float)(-0.6 * SurveyorRules.ArrowRadius));
CheckFloat("label follows an arrow up and left vertically", (float)labelLeftUp.Y, (float)(-0.8 * SurveyorRules.ArrowRadius - SurveyorRules.LabelGap));
var labelHere = SurveyorRules.LabelBottomCentre(true, 0, 0);
CheckFloat("here label is centred over the player", (float)labelHere.X, 0f);
CheckFloat("here label is above the player", (float)labelHere.Y, (float)-SurveyorRules.HereLift);
CheckInt("a tie goes to the first listed", SurveyorRules.Nearest(flags, 100, 50, 1, out _), 1);



Console.WriteLine(failures == 0 ? "all tests passed" : $"{failures} test(s) failed");
return failures == 0 ? 0 : 1;
