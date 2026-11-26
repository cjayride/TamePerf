using System;
using BepInEx.Configuration;

namespace Cjayride.TamePerf
{
    internal static class ModConfig
    {
        internal static ConfigEntry<bool> Enabled;

        internal static ConfigEntry<bool> CheapCensus;

        internal static ConfigEntry<bool> RestIdleTames;
        internal static ConfigEntry<bool> DeferRestToIdleBeasts;
        internal static ConfigEntry<bool> RequireTrough;
        internal static ConfigEntry<string> TroughNameContains;
        internal static ConfigEntry<float> TroughRadius;
        internal static ConfigEntry<float> WakeDistance;
        internal static ConfigEntry<float> RestInterval;
        internal static ConfigEntry<float> FarDistance;
        internal static ConfigEntry<float> FarInterval;

        internal static ConfigEntry<bool> ThrottleIdleSounds;
        internal static ConfigEntry<float> IdleSoundPlayerDistance;
        internal static ConfigEntry<bool> MuteHorseIdleSoundsWhenIdle;

        internal static string[] TroughTokens = Array.Empty<string>();

        internal static void Bind(ConfigFile config)
        {
            Enabled = config.Bind("General", "Enabled", true,
                "Master switch.");

            CheapCensus = config.Bind("Breeding", "CheapCensus", true,
                "Replace vanilla per-animal world scans during breeding with one shared count of loaded tames. Same caps and ranges; much cheaper on large herds.");

            RestIdleTames = config.Bind("Rest", "RestIdleTames", true,
                "Idle tamed animals think about once per RestInterval instead of every physics tick. Skipped when IdleBeasts is installed if DeferRestToIdleBeasts is true.");
            DeferRestToIdleBeasts = config.Bind("Rest", "DeferRestToIdleBeasts", true,
                "If Einherjer IdleBeasts is loaded, do not rest/throttle AI (IdleBeasts already does that). Census and idle-sound rules still run.");
            RequireTrough = config.Bind("Rest", "RequireTrough", true,
                "Only rest tames within TroughRadius of a piece whose name matches TroughNameContains (FeedingTrough). Far throttle still applies without a trough.");
            TroughNameContains = config.Bind("Rest", "TroughNameContains", "trough,feed",
                "Comma-separated substrings matched against piece prefab names (case-insensitive).");
            TroughRadius = config.Bind("Rest", "TroughRadius", 24f,
                "Metres from a matching trough to count as 'in the ranch'.");
            WakeDistance = config.Bind("Rest", "WakeDistance", 20f,
                "Tames rest only while every player is farther than this (metres).");
            RestInterval = config.Bind("Rest", "RestInterval", 1f,
                "Seconds between AI ticks while resting (vanilla is ~0.02).");
            FarDistance = config.Bind("Rest", "FarDistance", 50f,
                "Beyond this distance from every player, idle tames use FarInterval even without a trough.");
            FarInterval = config.Bind("Rest", "FarInterval", 0.25f,
                "Seconds between AI ticks for far idle tames.");

            ThrottleIdleSounds = config.Bind("Audio", "ThrottleIdleSounds", true,
                "Skip vanilla idle creature SFX when no player is within IdleSoundPlayerDistance.");
            IdleSoundPlayerDistance = config.Bind("Audio", "IdleSoundPlayerDistance", 24f,
                "Metres. Idle sounds play only if a player is this close.");
            MuteHorseIdleSoundsWhenIdle = config.Bind("Audio", "MuteHorseIdleSoundsWhenIdle", true,
                "Also skip idle SFX on tamed horses (OdinHorse / name contains horse) unless a player is within WakeDistance.");

            TroughNameContains.SettingChanged += (_, __) => RefreshTokens();
            RefreshTokens();
        }

        internal static void RefreshTokens()
        {
            string raw = TroughNameContains != null ? TroughNameContains.Value : "trough,feed";
            TroughTokens = raw.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < TroughTokens.Length; i++)
            {
                TroughTokens[i] = TroughTokens[i].Trim();
            }
        }
    }
}
