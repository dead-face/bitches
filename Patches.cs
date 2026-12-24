using HarmonyLib;
using JetBrains.Annotations;
using Kingmaker.Blueprints;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.UI.MVVM._PCView.CharGen.Phases.Race;
using Kingmaker.UI.MVVM._VM.CharGen;
using Kingmaker.UI.MVVM._VM.CharGen.Phases.Race;
using Kingmaker.UnitLogic.Class.LevelUp;

namespace Bitches;

using static Kingmaker.UnitLogic.Class.LevelUp.LevelUpState;

[HarmonyPatch(typeof(CharGenVM))]
static class CharGenVM_Patch
{
    [HarmonyPatch(nameof(CharGenVM.NeedRacePhase)), HarmonyPrefix]
    static bool NeedRacePhase_Prefix(CharGenVM __instance, ref bool __result)
    {
        if (__instance.Mode == CharBuildMode.CharGen && __instance.m_LevelUpController.State.Unit.Unit.IsPet)
        {
            __result = true;
            return false;
        }
        return true;
    }
}

[HarmonyPatch(typeof(CharGenRacePhaseVM))]
static class CharGenRacePhaseVM_Patch
{
    [HarmonyPatch(MethodType.Constructor, [typeof(LevelUpController)]), HarmonyPostfix]
    static void CharGenRacePhaseVM_Postfix(CharGenRacePhaseVM __instance, LevelUpController levelUpController)
    {
        var state = levelUpController.State;
        if (state.Mode == CharBuildMode.CharGen && state.Unit.Unit.IsPet)
        {
            __instance.SelectedRaceVM.Value = null;
            __instance.m_RacesVMs.Clear();
            __instance.RaceSelector.EntitiesCollection.Clear();
        }
    }

    [HarmonyPatch(nameof(CharGenRacePhaseVM.SelectGenderInMechanic)), HarmonyPostfix]
    static void SelectGenderInMechanic_Postfix(CharGenRacePhaseVM __instance, Gender? gender)
    {
        if (__instance.LevelUpController.Unit.IsPet && __instance.LevelUpController.Unit.Descriptor.CustomGender != gender)
        {
            __instance.m_LevelUpController.SelectGender(gender.Value);
        }
    }
}

[HarmonyPatch(typeof(LevelUpState))]
static class LevelUpState_Patch
{
    [HarmonyPatch(MethodType.Constructor, [typeof(UnitEntityData), typeof(CharBuildMode), typeof(bool)]), HarmonyPostfix]
    static void LevelUpState_Postfix(LevelUpState __instance, [NotNull] UnitEntityData unit, CharBuildMode mode, bool isPregen)
    {
        if (mode == CharBuildMode.CharGen && unit.IsPet)
        {
            __instance.CanSelectRace = false;
            return;
        }
    }
}

[HarmonyPatch(typeof(CharGenRacePhaseDetailedPCView))]
static class CharGenRacePhaseDetailedPCView_Patch
{
    [HarmonyPatch(nameof(CharGenRacePhaseDetailedPCView.BindViewImplementation)), HarmonyPrefix]
    static bool BindViewImplementation_Prefix(CharGenRacePhaseDetailedPCView __instance)
    {
        if (!__instance.ViewModel.LevelUpController.Unit.IsPet || __instance.ViewModel.DollState is not null)
            return true;
        __instance.m_RaceSelectorPCView.gameObject.SetActive(false);
        __instance.m_DollRoom.Bind(__instance.ViewModel.LevelUpController.Unit);
        __instance.m_DollRoom.SetTransform(__instance.m_TargetSizeInfoDollTransform);
        __instance.m_GenderSelectorPCView.Bind(__instance.ViewModel.GenderSelector);
        __instance.Show();
        return false;
    }
}

[HarmonyPatch(typeof(CharGenRacePhaseRoadmapPCView))]
static class CharGenRacePhaseRoadmapPCView_Patch
{
    [HarmonyPatch(nameof(CharGenRacePhaseRoadmapPCView.BindViewImplementation)), HarmonyPostfix]
    static void BindViewImplementation_Postfix(CharGenRacePhaseRoadmapPCView __instance)
    {
        if (!__instance.ViewModel.LevelUpController.Unit.IsPet || __instance.ViewModel.DollState is not null)
            return;
        __instance.m_SelectedRace.enabled = false;
    }

}