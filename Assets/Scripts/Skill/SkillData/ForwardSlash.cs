
using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "NewSkill",
    menuName = "Game/Skills/Forward Slash"
)]
class ForwardSlash:BasicMeleeAttack
{
    [SerializeField] float maxDashDistance = 3f;
    [SerializeField] float maxDashDuration = 0.5f;
    [SerializeField] LayerMask characterLayer=8;
    [SerializeField] float stopRange = 1;

    public override float EffectiveRange => maxDashDistance;
    private ConeGeometryData slashGeometry;
    override public void ExcuteStage(SkillCastData castData, int state)
    {
        if (state == 0)
            Dash(castData);
        else
        {
            ForwardAttack(castData,slashGeometry,state);
        }
    }

    void Dash(SkillCastData castData)
    {
        CharacterMovement movement = castData.caster.CasterTransform.GetComponent<CharacterMovement>();
        if (movement)
        {
            Vector3 direction = castData.targetCastPosition - castData.caster.CasterTransform.position;
            RaycastHit[] hits = Physics.SphereCastAll(
                castData.caster.CasterTransform.position,
                1,
                direction,
                maxDashDistance,
                characterLayer
            );

            float nearestDistance = maxDashDistance;

            foreach (RaycastHit hit in hits)
            {
                Health health = hit.collider.GetComponentInParent<Health>();

                if (health == null)
                    continue;

                if (health.TeamID == castData.caster.TeamID||health.IsDead)
                    continue;

                nearestDistance = Mathf.Min(nearestDistance, hit.distance);
            }
            float dashDistance = Mathf.Max(0f, nearestDistance - stopRange);
            float dashDuration = maxDashDuration * dashDistance / maxDashDistance;

            if (stageVFX[0]!=null)
            {
                GameObject dashTrailObj = ObjectPoolManager.Instance.GetVFX(stageVFX[0].prefab, dashDuration);
                dashTrailObj.transform.SetParent(castData.caster.CasterTransform,false);
            }
            movement.Dash(direction, dashDistance, dashDuration);
        }
    }

    protected override SkillGeometryData CreateGeometry()
    {
        slashGeometry = new ConeGeometryData(damageRange,damageAngle);
        return new LineGeometryData(maxDashDistance,1);
    }
}
