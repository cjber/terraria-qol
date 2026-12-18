using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace TerrariaQoL.Common;

public class QoLConfig : ModConfig
{
    public static QoLConfig Instance;

    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Header("Cursor")]
    [DefaultValue(CursorOpacityRules.DefaultEnabled)]
    public bool CursorEnabled { get; set; } = CursorOpacityRules.DefaultEnabled;

    [DefaultValue(CursorOpacityRules.DefaultOpacity)]
    [DrawTicks]
    public CursorOpacity CursorOpacityMode { get; set; } = CursorOpacityRules.DefaultOpacity;

    [DefaultValue(CursorOpacityRules.DefaultCustomPercent)]
    [Range(CursorOpacityRules.MinCustomPercent, CursorOpacityRules.MaxCustomPercent)]
    [Increment(5)]
    [Slider]
    public int CursorCustomOpacityPercent { get; set; } = CursorOpacityRules.DefaultCustomPercent;

    [DefaultValue(CursorOpacityRules.DefaultShowHeldItem)]
    public bool CursorShowHeldItem { get; set; } = CursorOpacityRules.DefaultShowHeldItem;

    [DefaultValue(CursorOpacityRules.DefaultKeepOpaqueInUi)]
    public bool CursorKeepOpaqueInUi { get; set; } = CursorOpacityRules.DefaultKeepOpaqueInUi;

    [DefaultValue(CursorOpacityRules.DefaultHeldItemScale)]
    [Range(CursorOpacityRules.MinHeldItemScale, CursorOpacityRules.MaxHeldItemScale)]
    [Increment(0.05f)]
    [Slider]
    public float CursorHeldItemScale { get; set; } = CursorOpacityRules.DefaultHeldItemScale;

    [DefaultValue(CursorOpacityRules.DefaultHeldItemOpacityPercent)]
    [Range(CursorOpacityRules.MinHeldItemOpacityPercent, CursorOpacityRules.MaxHeldItemOpacityPercent)]
    [Increment(5)]
    [Slider]
    public int CursorHeldItemOpacityPercent { get; set; } = CursorOpacityRules.DefaultHeldItemOpacityPercent;

    [Header("TileGrid")]
    [DefaultValue(GridOpacity.DefaultEnabled)]
    public bool TileGridEnabled { get; set; } = GridOpacity.DefaultEnabled;

    [DefaultValue(GridOpacity.DefaultPercent)]
    [Range(GridOpacity.MinPercent, GridOpacity.MaxPercent)]
    [Increment(5)]
    [Slider]
    public int TileGridOpacityPercent { get; set; } = GridOpacity.DefaultPercent;

    [DefaultValue(GridOpacity.DefaultMovementFadePercent)]
    [Range(GridOpacity.MinPercent, GridOpacity.VanillaPercent)]
    [Increment(5)]
    [Slider]
    public int TileGridMovementFadePercent { get; set; } = GridOpacity.DefaultMovementFadePercent;

    [DefaultValue(GridOpacity.DefaultHideDuringBosses)]
    public bool TileGridHideDuringBosses { get; set; } = GridOpacity.DefaultHideDuringBosses;

    [Header("ParticleEffects")]
    [DefaultValue(ParticleEffectsPolicy.DefaultEnabled)]
    public bool ParticleEffectsEnabled { get; set; } = ParticleEffectsPolicy.DefaultEnabled;

    [DefaultValue(ParticleEffectsPolicy.DefaultDisableDust)]
    public bool ParticleEffectsDisableDust { get; set; } = ParticleEffectsPolicy.DefaultDisableDust;

    [DefaultValue(ParticleEffectsPolicy.DefaultDisableParticles)]
    public bool ParticleEffectsDisableParticles { get; set; } = ParticleEffectsPolicy.DefaultDisableParticles;

    [DefaultValue(ParticleEffectsPolicy.DefaultDisableGore)]
    public bool ParticleEffectsDisableGore { get; set; } = ParticleEffectsPolicy.DefaultDisableGore;

    [DefaultValue(ParticleEffectsPolicy.DefaultOnlyDuringBossFights)]
    public bool ParticleEffectsOnlyDuringBossFights { get; set; } = ParticleEffectsPolicy.DefaultOnlyDuringBossFights;

    [DefaultValue(ParticleEffectsPolicy.DefaultIncludeEvents)]
    public bool ParticleEffectsIncludeEvents { get; set; } = ParticleEffectsPolicy.DefaultIncludeEvents;

    [Header("RemoveFog")]
    [DefaultValue(FogPolicy.DefaultEnabled)]
    public bool RemoveFogEnabled { get; set; } = FogPolicy.DefaultEnabled;

    [DefaultValue(FogPolicy.DefaultOpacityPercent)]
    [Range(FogPolicy.MinOpacityPercent, FogPolicy.MaxOpacityPercent)]
    [Slider]
    public int RemoveFogRainMistOpacity { get; set; } = FogPolicy.DefaultOpacityPercent;

    [DefaultValue(FogPolicy.DefaultOpacityPercent)]
    [Range(FogPolicy.MinOpacityPercent, FogPolicy.MaxOpacityPercent)]
    [Slider]
    public int RemoveFogGraveyardFogOpacity { get; set; } = FogPolicy.DefaultOpacityPercent;

    [Header("PackSearch")]
    [DefaultValue(true)]
    public bool PackSearchEnabled { get; set; } = true;

    [DefaultValue(true)]
    public bool PackSearchRememberLastQuery { get; set; } = true;

    [DefaultValue(true)]
    public bool PackSearchAccentInsensitive { get; set; } = true;

    [DefaultValue(true)]
    public bool PackSearchAvailablePacks { get; set; } = true;

    [DefaultValue(true)]
    public bool PackSearchEnabledPacks { get; set; } = true;

    [Header("Surveyor")]
    [DefaultValue(SurveyorRules.DefaultEnabled)]
    public bool SurveyorEnabled { get; set; } = SurveyorRules.DefaultEnabled;
}
