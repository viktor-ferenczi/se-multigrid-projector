using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using Sandbox.Engine.Networking;
using VRage.Game;
using VRage.GameServices;

// Test only: the test server and client run without Steam, so they can't download the world's
// Workshop mods. This takes them from the Mods folder, see rig.link_mods.
//
// Must not be in a namespace, or the loader doesn't find it.
// ReSharper disable once CheckNamespace
// ReSharper disable once UnusedType.Global
public static class Preloader
{
    // ReSharper disable once UnusedMember.Global
    public static void Finish()
    {
        new Harmony("LocalMods").Patch(
            AccessTools.Method(
                typeof(MyWorkshop),
                nameof(MyWorkshop.DownloadWorldModsBlockingInternal)
            ),
            new HarmonyMethod(typeof(Preloader), nameof(Prefix))
        );
    }

    private static bool Prefix(
        List<MyObjectBuilder_Checkpoint.ModItem> mods,
        // ReSharper disable once InconsistentNaming
        ref MyWorkshop.ResultData __result
    )
    {
        __result = new MyWorkshop.ResultData(MyGameServiceCallResult.OK, false);
        for (var i = 0; i < (mods?.Count ?? 0); i++)
        {
            // ModItem is a struct
            var mod = mods[i];
            var path = mod.GetPath();
            if (!Directory.Exists(path))
            {
                Console.WriteLine($"LocalMods: {mod.Name} is missing, {path}");
                __result = new MyWorkshop.ResultData(MyGameServiceCallResult.Fail, false);
                return false;
            }

            var item = new MyWorkshopItem { Id = mod.PublishedFileId, Title = mod.FriendlyName };
            AccessTools
                .PropertySetter(typeof(MyWorkshopItem), nameof(MyWorkshopItem.Folder))
                .Invoke(item, new object[] { path });
            mod.SetModData(item);
            mods[i] = mod;
            Console.WriteLine($"LocalMods: {mod.Name} from {path}");
        }

        return false;
    }
}
