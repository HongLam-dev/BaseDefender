
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "NewSkill",
    menuName = "Game/Skills/Forward Slash"
)]
class ForwardSlash:BasicMeleeAttack
{
    [SerializeField] float dashDistance = 3f;
    [SerializeField] float dashDuration = 0.5f;
    public override float EffectiveRange => dashDistance;
    override public void ExcuteStage(SkillCastData castData, int state)
    {
        if (state == 0)
            Dash(castData);
        else
        {
            ForwardAttack(castData);
        }
    }

    void Dash(SkillCastData castData)
    {
        CharacterMovement movement = castData.caster.CasterTransform.GetComponent<CharacterMovement>();
        if(movement)
        {
            Vector3 direction = castData.targetCastPosition - castData.caster.CasterTransform.position;
            movement.Dash(direction, dashDistance, dashDuration);
        }
    }

    protected override SkillGeometryData CreateGeometry()
    {
        return new LineGeometryData(dashDistance,1);
    }
}
