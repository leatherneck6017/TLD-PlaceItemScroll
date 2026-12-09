using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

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
            if (!__instance.IsEnabled() || __instance.m_IsStruggleWeaponSelection) return;

            ScrollList list = __instance.m_ScrollList;
            int count = list != null && list.m_ScrollObjects != null ? list.m_ScrollObjects.Count : 0;
            var context = InputManager.m_CurrentContext;

            if (count > 0 && InputManager.GetKeyDown(context, KeyCode.Home))
            {
                JumpTo(list, 0);
                return;
            }
            if (count > 0 && InputManager.GetKeyDown(context, KeyCode.End))
            {
                JumpTo(list, count - 1);
                return;
            }

            float scroll = InputManager.GetScroll(context);
            if (scroll == 0f) return;

            // wheel up = < and wheel down = >
            if (scroll > 0f) __instance.PreviousGear();
            else __instance.NextGear();
        }

        private static void JumpTo(ScrollList list, int index)
        {
            if (list.GetTweenTargetIndex() == index) return;

            // animate=false snaps straight there; animating steps one item at a time
            list.SetTargetIndex(index, false);
            GameAudioManager.PlayGUIButtonClick();
        }
    }
}
