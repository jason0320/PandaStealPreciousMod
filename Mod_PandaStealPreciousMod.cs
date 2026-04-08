using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BepInEx;
using HarmonyLib;

namespace PandaStealPreciousMod
{
    [BepInPlugin("panda.stealprecious.mod", "Panda's Steal Precious Mod", "1.0.0.0")]

    public class Mod_PandaStealPreciousMod : BaseUnityPlugin
    {
        private void Start()
        {
            var harmony = new Harmony("Panda's Steal Precious Mod");
            harmony.PatchAll();
        }
    }
}
