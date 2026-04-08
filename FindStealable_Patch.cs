using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;

namespace Mod_PandaStealPreciousMod
{
    [HarmonyPatch(typeof(ThingContainer), "FindStealable")]
    public static class FindStealable_Patch
    {
        static void Postfix(ThingContainer __instance, ref Thing __result)
        {
            if (__result != null)
                return;

            if (__instance == null)
                return;

            foreach (Thing t in __instance)
            {
                if (t == null)
                    continue;

                Card c = t;
                if (IsPrecious(c) && c.c_lockLv <= 0)
                {
                    __result = t;
                    return;
                }
            }
        }

        public static bool IsPrecious(Card c)
        {
            if (c == null)
                return false;

            return c.rarity == Rarity.Artifact;
        }

    }
}
