using HarmonyLib;
using UnityModManagerNet;

namespace Bitches;

using static UnityModManager;

#if DEBUG
[EnableReloading]
#endif
public static class Mod
{
    static Harmony Patcher;

    public static bool Init(ModEntry entry)
    {
        Patcher = new(entry.Info.Id);
        entry.OnToggle = OnToggle;
        return true;
    }

    static bool OnToggle(ModEntry entry, bool on)
    {
        if (on)
            Patcher.PatchAll(entry.Assembly);
        else
            Patcher.UnpatchAll(entry.Info.Id);
        return true;
    }
}