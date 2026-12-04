using System;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Windows;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;
using static UnityEngine.GraphicsBuffer;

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
            if (!targetHealth||targetHealth.TeamID==stats.TeamID)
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
        if (skillIndex >= skills.Count())
            return false;

        Transform target = null;
        float distance = input.magnitude * skills[skillIndex].CastRange;

        Vector3 direction = new Vector3(input.x, 0f, input.y);
        Vector3 targetPosition = transform.position + direction.normalized * distance;
        if (runtimeSkills[skillIndex].skillData.RequireTarget())
        {
            target = FindNearestTargetInRange(targetPosition, findTargetCircleRange);
            if (!target)
                return false;
            targetPosition = target.position;
        }

        return TryUseSkill(runtimeSkills[skillIndex], targetPosition, target);
    }

    public bool TryUseSkillWithAutoTarget(int skillIndex)
    {
        if (skillIndex >= skills.Count())
            return false;
        Transform target = FindNearestTargetInRange(transform.position, skills[skillIndex].CastRange);
        Vector3 targetPosition = transform.position+transform.forward;
        if(target)
        {
            targetPosition = target.position;
        }
        return TryUseSkill(runtimeSkills[skillIndex], targetPosition, target);
    }
}
