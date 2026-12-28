using EFT;
using EFT.Ballistics;
using UnityEngine;

namespace LowerTextureResolution.Client;

internal static class KillingShot
{
    private const EDamageType Hits = EDamageType.Bullet | EDamageType.Sniper | EDamageType.Melee | EDamageType.GrenadeFragment
        | EDamageType.Btr | EDamageType.MachineGunner | EDamageType.SniperBlackDivision;

    public static bool TryFindBone(Player player, EDamageType damageType, out Transform bone, out Vector3 direction)
    {
        bone = null;
        direction = Vector3.up;
        if ((damageType & Hits) == 0)
        {
            return false;
        }

        DamageInfo damage = player.LastDamageInfo;
        Collider collider = damage.HitCollider;
        BodyPartCollider part = collider == null ? null : collider.GetComponent<BodyPartCollider>();
        if (part == null || !part.transform.IsChildOf(player.PlayerBody.transform))
        {
            return false;
        }

        switch (part.BodyPartType)
        {
            case EBodyPart.Head:
                bone = player.PlayerBones.Head.Original;
                break;
            case EBodyPart.LeftArm:
            case EBodyPart.RightArm:
            case EBodyPart.LeftLeg:
            case EBodyPart.RightLeg:
                bone = part.transform;
                break;
        }

        if (damage.Direction.sqrMagnitude > 0.01f)
        {
            direction = damage.Direction;
        }
        return bone != null && bone.parent != null;
    }
}
