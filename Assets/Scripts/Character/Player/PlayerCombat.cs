using System.Linq;
using UnityEngine;

public class PlayerCombat : CharacterCombat {

    [SerializeField] private float findTargetCircleRange = 2;
    Transform FindNearestTargetInRange(Vector3 center,float castRadius)
    {
        Collider[] hits= Physics.OverlapSphere(center, castRadius);
        Transform bestTarget = null;
        float closestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            Health targetHealth = hit.GetComponent<Health>();
            if (!targetHealth||targetHealth.TeamID==stats.TeamID||targetHealth.IsDead)
            {
                continue;
            }
            float distance = Vector3.Distance(
                center,
                hit.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                bestTarget = hit.transform;
            }
        }
        return bestTarget;
    }

    public bool TryUseSkillWithManualAim(int skillIndex,Vector2 input)
    {
        if (skillIndex >= Skills.Count())
            return false;

        Transform target = null;
        float distance = input.magnitude * Skills[skillIndex].CurrentSkillData.EffectiveRange;

        Vector3 direction = new Vector3(input.x, 0f, input.y);
        Vector3 targetPosition = transform.position + direction.normalized * distance;
        if (Skills[skillIndex].CurrentSkillData.RequireTarget())
        {
            target = FindNearestTargetInRange(targetPosition, findTargetCircleRange);
            if (!target)
                return false;
            targetPosition = target.position;
        }

        return TryUseSkill(Skills[skillIndex], targetPosition, target);
    }

    public bool TryUseSkillWithAutoTarget(int skillIndex)
    {
        if (skillIndex >= Skills.Count())
            return false;
        Transform target = FindNearestTargetInRange(transform.position, Skills[skillIndex].CurrentSkillData.EffectiveRange);
        Vector3 targetPosition = transform.position+transform.forward;
        if(target)
        {
            targetPosition = target.position;
        }
        return TryUseSkill(Skills[skillIndex], targetPosition, target);
    }
}
