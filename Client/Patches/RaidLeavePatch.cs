using System.Reflection;
using EFT;
using HarmonyLib;
using Il2CppSystem.Threading.Tasks;
using SPTushonka.Reflection.Patching;

namespace LowerTextureResolution.Client;

internal class RaidLeavePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TarkovApplication), nameof(TarkovApplication.ComebackToMainMenu));
    }

    [PatchPostfix]
    private static void Postfix(Task __result)
    {
        RaidState.SetLeaving(__result);
    }
}
