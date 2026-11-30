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
    Transform FindSuitableTargetInCastRange(Vector3 casterPosition,float castRadius)
    {
        Collider[] hits= Physics.OverlapSphere(casterPosition, castRadius);
        foreach(Collider hit in hits)
        {
            Health hitTarget = hit.GetComponent<Health>();
            if (hitTarget&&hitTarget.TeamID!=TeamID)
            {
                return hit.transform;
            }
        }
        return null;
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
            target = FindSuitableTargetInCastRange(targetPosition, findTargetCircleRange);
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
        Transform target = FindSuitableTargetInCastRange(transform.position, skills[skillIndex].CastRange);
        Vector3 targetPosition = transform.position+transform.forward;
        if(target)
        {
            targetPosition = target.position;
        }
        return TryUseSkill(runtimeSkills[skillIndex], targetPosition, target);
    }
}
