using System;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using static UnityEngine.AdaptivePerformance.Provider.AdaptivePerformanceSubsystemDescriptor;

public class TargetSelectVisualizer : BaseAimShapeVisualizer
{
    [SerializeField] float checkRange = 2.0f;

    [SerializeField] private TargetUI targetUI;
    public override void Draw(ISkillCaster caster, Vector2 input, SkillBase skillData, Vector3 position)
    {
        Transform selectedTarget = FindNearestTargetInRange(position, checkRange,caster,skillData);
        if(selectedTarget)
        {
            if (targetUI != null)
                targetUI.SetTargetIndicator(selectedTarget.position);
        }
        else
        {
            if (targetUI != null)
                targetUI.HideTargetIndicator();
        }
    }
    Transform FindNearestTargetInRange(Vector3 center, float castRadius, ISkillCaster caster, SkillBase skillData)
    {
        Collider[] hits = Physics.OverlapSphere(center, castRadius);
        Transform bestTarget = null;
        float closestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            Health targetHealth = hit.GetComponent<Health>();

            if (!targetHealth)
                continue;

            if (skillData.TargetingType == TargetingType.Enemy&&targetHealth.TeamID== caster.TeamID)
            {
                continue;
            }
            else if(skillData.TargetingType == TargetingType.Teammate && targetHealth.TeamID != caster.TeamID)
            {
                continue;
            }

            float distanceFromCheckCenter = Vector3.Distance(
            center,
            hit.transform.position
            );

            float distanceFromCaster = Vector3.Distance(caster.CasterTransform.position, hit.transform.position);
            if (distanceFromCaster > skillData.EffectiveRange)
                continue;

            if (distanceFromCheckCenter < closestDistance)
            {
                closestDistance = distanceFromCheckCenter;
                bestTarget = hit.transform;
            }
        }
        return bestTarget;
    }

    private void OnDisable()
    {
        if (targetUI != null)
            targetUI.HideTargetIndicator();
    }
}
