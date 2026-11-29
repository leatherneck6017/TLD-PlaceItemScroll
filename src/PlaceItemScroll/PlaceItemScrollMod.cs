using HarmonyLib;
using Il2Cpp;
using MelonLoader;

namespace PlaceItemScroll
{
    internal class PlaceItemScrollMod : MelonMod
    {
    }

    [HarmonyPatch(typeof(Panel_GearSelect), nameof(Panel_GearSelect.Update))]
    internal static class GearSelectUpdatePatch
    {
        private static void Postfix(Panel_GearSelect __instance)
        {
            float scroll = InputManager.GetScroll(InputManager.m_CurrentContext);
            if (scroll == 0f || !__instance.IsEnabled() || __instance.m_IsStruggleWeaponSelection) return;

            // wheel up = < and wheel down = >
            if (scroll > 0f) __instance.PreviousGear();
            else __instance.NextGear();
        }
    }
}
