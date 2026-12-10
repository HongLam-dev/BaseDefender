
using UnityEngine;

public abstract class DamageSkill:SkillBase
{
    [Header("Damage Settings")]
    [SerializeField] protected int baseDamage = 10;
    [SerializeField] protected int force = 1;
    [SerializeField] protected float stunTime;

    protected virtual DamageInfo CalculateDamgeInfo(SkillCastData castData, Vector3 hitDirection)
    {
        return new DamageInfo(castData.caster,
            CalculateDamage(castData.caster.Atk),
            force + castData.caster.KnockBackForce,
            hitDirection, stunTime
            );
    }
    protected abstract int CalculateDamage(int atk);

    protected void DealDameInGeometry(SkillCastData castData, Vector3 position)
    {

        Collider[] colliders = Physics.OverlapSphere(
      position,
      geometry.GetBoundingRadius());

        foreach (Collider col in colliders)
        {
            if (col is MeshCollider mesh && !mesh.convex)
                continue;

            Health health = col.GetComponent<Health>();
            if (health)
            {
                Vector3 castDirection = castData.caster.CasterTransform.forward;
                Vector3 closestPoint = col.ClosestPoint(position);
                if (!geometry.Contains(
                    position,
                    castDirection,
                    closestPoint))
                    continue;
                Vector3 hitDirection = col.transform.position - position;
                health.TakeDamage(CalculateDamgeInfo(castData, hitDirection));
            }
        }
    }
}

