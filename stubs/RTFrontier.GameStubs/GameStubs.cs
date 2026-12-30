// Compile-only reference surface for RTFrontier.
//
// These types mirror the real Rogue Trader / Unity / UMM / Harmony API surface
// used by src/RTFrontier so the mod assembly can be type-checked without a game
// install. They are NEVER shipped as part of the mod. Type and member shapes
// were checked against xADDBx/RogueTraderDecompiled (master) and
// OwlcatOpenSource/RTModificationTemplate.

using System;
using System.Reflection;
using Kingmaker.Localization;

namespace UnityEngine
{
    public class Object
    {
        public string name { get; set; }
    }

    public class ScriptableObject : Object
    {
    }
}

namespace Kingmaker.Blueprints
{
    public class BlueprintScriptableObject : UnityEngine.ScriptableObject
    {
    }
}

namespace Kingmaker.Localization
{
    public class LocalizedString
    {
        public string Key { get; set; }
    }
}

namespace Kingmaker.Blueprints.Root
{
    // Mirrors Code/Kingmaker/Blueprints/Root/BlueprintCampaign.cs
    // TypeId: c2a033e22d0c431fa1c6ee6ded847c56
    public class BlueprintCampaign : Kingmaker.Blueprints.BlueprintScriptableObject
    {
        public LocalizedString Title;
        public LocalizedString Description;
        public bool ComingSoon;
        public bool HideInRelease;
        public bool HideInUI;
        public bool ToBeContinued;
        public bool IsDungeon;
        public bool AllowMythicChange;
        public bool IsMainGameContent;
    }
}

namespace Owlcat.Runtime.Core.Logging
{
    public class LogChannel
    {
        public void Log(string message) { }
        public void LogWarning(string message) { }
        public void LogError(string message) { }
    }
}

namespace Kingmaker.Modding
{
    [AttributeUsage(AttributeTargets.Method)]
    public class OwlcatModificationEnterPointAttribute : Attribute
    {
    }

    public class OwlcatModificationManifest
    {
        [Serializable]
        public class Dependency
        {
            public string Name = "";
            public string Version = "";
        }

        public string UniqueName = "";
        public string Version = "";
        public string DisplayName = "";
        public string Description = "";
        public string Author = "";
        public string Repository = "";
        public string HomePage = "";
        public Dependency[] Dependencies = new Dependency[0];
    }

    public class OwlcatModification
    {
        public readonly OwlcatModificationManifest Manifest;
        public readonly Owlcat.Runtime.Core.Logging.LogChannel Logger;
        public string UniqueName => Manifest != null ? Manifest.UniqueName : null;
    }
}

namespace HarmonyLib
{
    public class Harmony
    {
        public Harmony(string id) { }
        public void PatchAll(Assembly assembly) { }
    }
}

namespace UnityModManagerNet
{
    public class UnityModManager
    {
        public class ModEntry
        {
            public ModLogger Logger;
            public ModInfo Info;

            public class ModLogger
            {
                public void Log(string message) { }
                public void Warning(string message) { }
                public void Error(string message) { }
            }
        }
    }

    public class ModInfo
    {
        public string Id;
        public string Version;
    }
}
