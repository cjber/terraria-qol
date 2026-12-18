using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using TerrariaQoL.Content.Items;

namespace TerrariaQoL.Common;

public class SurveyorPlayer : ModPlayer
{
    private const string TrackKey = "track";

    /// <summary>The flag colour the compass follows, or <see cref="SurveyorRules.TrackAll"/>.</summary>
    public int Track { get; set; } = SurveyorRules.TrackAll;

    /// <summary>True while a Surveyor's Compass sits anywhere in the inventory, ammo and coin slots included.</summary>
    public bool HasCompass { get; private set; }

    public static string TrackName(int track)
    {
        return track == SurveyorRules.TrackAll
            ? Language.GetTextValue("Mods.TerrariaQoL.Messages.TrackAll")
            : Language.GetTextValue($"Mods.TerrariaQoL.Messages.Colour{SurveyorRules.NormalizeTrack(track)}");
    }

    public override void PostUpdate()
    {
        if (Player.whoAmI != Main.myPlayer)
        {
            return;
        }

        int type = ModContent.ItemType<SurveyorCompass>();
        bool found = false;
        for (int i = 0; i < 58 && !found; i++)
        {
            found = Player.inventory[i].type == type;
        }

        HasCompass = found;
    }

    public override void SaveData(TagCompound tag)
    {
        if (Track != SurveyorRules.TrackAll)
        {
            tag[TrackKey] = Track;
        }
    }

    public override void LoadData(TagCompound tag)
    {
        Track = tag.ContainsKey(TrackKey) ? SurveyorRules.NormalizeTrack(tag.GetInt(TrackKey)) : SurveyorRules.TrackAll;
    }
}
