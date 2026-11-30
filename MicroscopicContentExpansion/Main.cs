global using static MicroscopicContentExpansion.Globals;
global using static MicroscopicContentExpansion.Main;
using HarmonyLib;
using MicroscopicContentExpansion.ModLogic;
using MicroscopicContentExpansion.NewComponents;
using MicroscopicContentExpansion.NewContent.AnimalCompanions;
using TabletopTweaks.Core.Utilities;
using UnityModManagerNet;

namespace MicroscopicContentExpansion;

public static class Main
{
    public static ModContextMCEBase MCEContext;
    public static Harmony HarmonyInstance;

    public static bool IsTTTBasePresent => UnityModManager.modEntries.Any(x => x.Info?.Id == "TabletopTweaks-Base" && x.Enabled && !x.ErrorOnLoading);
    public static bool Load(UnityModManager.ModEntry modEntry)
    {
        HarmonyInstance = new Harmony(modEntry.Info.Id);
        MCEContext = new ModContextMCEBase(modEntry);
        MCEContext.LoadAllSettings();
        MCEContext.ModEntry.OnSaveGUI = OnSaveGUI;
        MCEContext.ModEntry.OnGUI = UMMSettingsUI.OnGUI;
        HarmonyInstance.CreateClassProcessor(typeof(BlueprintInitLoader)).Patch();
        HarmonyInstance.CreateClassProcessor(typeof(NightmareMountOffsetPatch)).Patch();
        HarmonyInstance.CreateClassProcessor(typeof(CrusaderMonkWeaponUnlockPatch)).Patch();
        PostPatchInitializer.Initialize(MCEContext);
        return true;
    }

    static void OnSaveGUI(UnityModManager.ModEntry modEntry)
    {
        MCEContext.SaveAllSettings();
    }
}