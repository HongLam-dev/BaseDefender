
using UnityEngine;

public abstract class DamageSkill:SkillBase
{
    [Header("Damage Settings")]
    [SerializeField] protected int baseDamage = 10;
    [SerializeField] protected int force = 1;
    [SerializeField] protected float stunTime;

    protected virtual DamageInfo CalculateDamgeInfo(ISkillCaster caster, Vector3 hitDirection)
    {
        return new DamageInfo(caster,
            CalculateDamage(caster.Atk),
            force + caster.KnockBackForce,
            hitDirection, stunTime
            );
    }
    protected abstract int CalculateDamage(int atk);

    protected void DealDameInGeometry(ISkillCaster caster, Vector3 position,Vector3 direction,SkillGeometryData geometryData)
    {

        Collider[] colliders = Physics.OverlapSphere(
      position,
      geometryData.GetBoundingRadius());

        foreach (Collider col in colliders)
        {
            if (col is MeshCollider mesh && !mesh.convex)
                continue;

            Health health = col.GetComponent<Health>();
            if (health)
            {
                Vector3 closestPoint = col.ClosestPoint(position);
                if (!geometryData.Contains(
                    position,
                    direction,
                    closestPoint))
                    continue;
                Vector3 hitDirection = col.transform.position - position;
                health.TakeDamage(CalculateDamgeInfo(caster, hitDirection));
            }
        }
    }
}

