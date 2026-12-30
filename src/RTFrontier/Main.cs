using System;
using System.Reflection;
using HarmonyLib;
using Kingmaker.Modding;
using RTFrontier.Campaign;
using RTFrontier.Core;
using UnityModManagerNet;

namespace RTFrontier
{
    /// <summary>
    /// Hybrid entry point for RTFrontier.
    ///
    /// * Info.json (UnityModManager) invokes <see cref="Load"/>.
    /// * OwlcatModificationManifest / the Owlcat template build invokes
    ///   <see cref="OwlcatInitialize"/> via [OwlcatModificationEnterPoint].
    ///
    /// Both funnel into one idempotent bootstrap so the two loaders never patch
    /// twice in the same game process.
    /// </summary>
    public static class Main
    {
        public const string ModId = RTFrontierCampaignIds.UniqueName;

        private static readonly object InitLock = new object();
        private static bool s_Initialized;
        private static Harmony s_Harmony;

        // UMM entry: Info.json -> "EntryMethod": "RTFrontier.Main.Load"
        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            RTFrontierLog.SetSink(s => modEntry.Logger?.Log(s));
            Initialize(modEntry.Info?.Id ?? ModId);
            return true;
        }

        // Owlcat entry: template's [OwlcatModificationEnterPoint] convention.
        [OwlcatModificationEnterPoint]
        public static void OwlcatInitialize(OwlcatModification modification)
        {
            RTFrontierLog.SetSink(s => modification.Logger?.Log(s));
            Initialize(modification.UniqueName ?? ModId);
        }

        private static void Initialize(string harmonyId)
        {
            lock (InitLock)
            {
                if (s_Initialized)
                    return;
                s_Initialized = true;

                RTFrontierLog.Info("Loading RTFrontier scaffold.");
                s_Harmony = new Harmony(harmonyId);
                s_Harmony.PatchAll(Assembly.GetExecutingAssembly());
                RTFrontierMod.OnLoad();
                RTFrontierLog.Info("RTFrontier scaffold ready.");
            }
        }
    }
}
