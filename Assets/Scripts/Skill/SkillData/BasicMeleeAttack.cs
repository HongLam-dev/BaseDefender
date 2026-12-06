using System;
using Unity.VisualScripting;
using UnityEngine;
using static Unity.VectorGraphics.VectorUtils;
using static UnityEngine.UI.Image;

[CreateAssetMenu( fileName = "NewSkill",
    menuName = "Game/Skills/MeleAttack"
)]
class BasicMeleeAttack : SkillBase
{
    [SerializeField] float damageRange=2.0f;
    [SerializeField] float damageAngle = 120f;
    public override SkillOriginMode OriginMode =>
    SkillOriginMode.Caster;
    public override float EffectiveRange => damageRange;
    override public void ExcuteStage(SkillCastData castData, int state)
    {    
        Collider[] colliders = Physics.OverlapSphere(
        castData.caster.CasterTransform.position,
        geometry.GetBoundingRadius()
        );

        foreach (Collider col in colliders)
        {
            if (col is MeshCollider mesh && !mesh.convex)
                continue;

            Vector3 castDirection = castData.targetPosition - castData.caster.CasterTransform.position;
            Vector3 closestPoint = col.ClosestPoint(castData.caster.CasterTransform.position);
            if (!geometry.Contains(
                castData.caster.CasterTransform.position,
                castDirection,
                closestPoint))
                continue;

            Health health = col.GetComponent<Health>();
            if (health)
            {
                Vector3 hitDirection = col.transform.position - castData.caster.CasterTransform.position;
                if (Vector3.Dot(castDirection, hitDirection) >= 0)
                    health.TakeDamage(CalculateDamgeInfo(castData, hitDirection));
            }
        }
    }

    protected override int CalculateDamage(int atk)
    {
        return baseDamage + atk;
    }

    protected override SkillGeometryData CreateGeometry()
    {
        return new ConeGeometryData(damageRange, damageAngle);
    }
}