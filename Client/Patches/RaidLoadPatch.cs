using System.Reflection;
using EFT;
using HarmonyLib;
using Il2CppSystem.Threading.Tasks;
using SPTushonka.Reflection.Patching;

namespace LowerTextureResolution.Client;

internal class RaidLoadPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TarkovApplication), nameof(TarkovApplication.LoadMapAndData));
    }

    [PatchPrefix]
    private static void Prefix()
    {
        RaidState.StartLoading();
    }

    [PatchPostfix]
    private static void Postfix(Task<ClientGameWorld> __result)
    {
        RaidState.SetLoading(__result);
    }
}
