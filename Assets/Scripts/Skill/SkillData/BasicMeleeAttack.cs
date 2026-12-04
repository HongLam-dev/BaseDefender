using UnityEngine;
using static Unity.VectorGraphics.VectorUtils;
using static UnityEngine.UI.Image;

[CreateAssetMenu( fileName = "NewSkill",
    menuName = "Game/Skills/MeleAttack"
)]
class BasicMeleeAttack : SkillBase
{
    override public void ExcuteStage(SkillCastData castData, int state)
    {    
        Collider[] colliders = Physics.OverlapSphere(
        castData.caster.CasterTransform.position,
        geometry.GetBoundingRadius()
        );

        foreach (Collider col in colliders)
        {
            Vector3 castDirection = castData.targetPosition - castData.caster.CasterTransform.position;
            if (!geometry.Contains(
                castData.caster.CasterTransform.position,
                castDirection,
                col.transform.position))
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
}