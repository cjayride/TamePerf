using BepInEx;
using BepInEx.Bootstrap;
using HarmonyLib;

namespace Cjayride.TamePerf
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGUID = "cjayride.tameperf";
        public const string PluginName = "TamePerf";
        public const string PluginVersion = "1.0.0";

        internal const string IdleBeastsGuid = "anwo.IdleBeasts";

        internal static Plugin Instance;
        internal static Harmony Harmony;
        internal static bool IdleBeastsPresent;

        private void Awake()
        {
            Instance = this;
            ModConfig.Bind(Config);
            IdleBeastsPresent = Chainloader.PluginInfos != null
                && Chainloader.PluginInfos.ContainsKey(IdleBeastsGuid);
            Harmony = new Harmony(PluginGUID);
            Harmony.PatchAll();
            Logger.LogInfo("TamePerf " + PluginVersion + " loaded."
                + (IdleBeastsPresent ? " IdleBeasts detected — AI rest deferred." : " AI rest enabled (no IdleBeasts)."));
        }
    }
}
