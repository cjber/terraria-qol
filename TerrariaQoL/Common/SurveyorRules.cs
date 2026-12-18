using System;
using System.Collections.Generic;

namespace TerrariaQoL.Common;

/// <summary>A placed Surveyor's Flag: its top tile and its colour index.</summary>
public readonly record struct FlagPoint(int X, int Y, int Colour);

/// <summary>Terraria-free rules for Surveyor's Flags and the Surveyor's Compass.</summary>
public static class SurveyorRules
{
    public const int ColourCount = 4;
    public const int TrackAll = -1;
    public const bool DefaultEnabled = true;

    /// <summary>The compass reads "here" inside this many tiles of a flag.</summary>
    public const double ArrivedTiles = 4;

    /// <summary>The next flag colour when a flag is right-clicked: red, blue, green, gold, then red again.</summary>
    public static int NextColour(int colour)
    {
        return colour is >= 0 and < ColourCount - 1 ? colour + 1 : 0;
    }

    /// <summary>The next compass setting: every flag, then each colour, then every flag again.</summary>
    public static int NextTrack(int track)
    {
        return track is >= 0 and < ColourCount - 1 ? track + 1 : track < 0 ? 0 : TrackAll;
    }

    public static int NormalizeTrack(int track)
    {
        return track is >= 0 and < ColourCount ? track : TrackAll;
    }

    public static bool Tracks(int track, int colour)
    {
        return track == TrackAll || track == colour;
    }

    /// <summary>Terraria counts one tile as two feet, as the depth meter does.</summary>
    public static int Feet(double tiles)
    {
        return (int)Math.Round(tiles * 2);
    }

    public static bool Arrived(double tiles)
    {
        return tiles < ArrivedTiles;
    }

    /// <summary>
    /// Index of the flag nearest the point that the setting tracks, or -1 when none qualifies.
    /// Positions are in tiles; ties go to the flag listed first.
    /// </summary>
    public static int Nearest(IReadOnlyList<FlagPoint> flags, double x, double y, int track, out double tiles)
    {
        int best = -1;
        double bestSquared = double.MaxValue;
        for (int i = 0; i < flags.Count; i++)
        {
            if (!Tracks(track, flags[i].Colour))
            {
                continue;
            }

            double dx = flags[i].X - x;
            double dy = flags[i].Y - y;
            double squared = dx * dx + dy * dy;
            if (squared < bestSquared)
            {
                bestSquared = squared;
                best = i;
            }
        }

        tiles = best < 0 ? 0 : Math.Sqrt(bestSquared);
        return best;
    }
}
