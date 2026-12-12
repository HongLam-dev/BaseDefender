
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkill",
    menuName = "Game/Skills/Ground Smash"
)]
class GroundSmash : DamageSkill
{
    [SerializeField] float maxJumpDistance = 5f;
    [SerializeField] float jumpDuration = 0.5f;
    [SerializeField] float damageRadius = 3f;
    [SerializeField] protected PoolableVFX smashVFX;
    public override float EffectiveRange => maxJumpDistance;
    public override SkillOriginMode OriginMode => SkillOriginMode.TargetPosition;
    override public void ExcuteStage(SkillCastData castData, int state)
    {
        if (state == 0)
            Jump(castData);
        else if(state==1)
        {
            Smash(castData);
        }
    }

    void Jump(SkillCastData castData)
    {
        CharacterMovement movement = castData.caster.CasterTransform.GetComponent<CharacterMovement>();
        if (movement)
        {
            Vector3 direction = castData.targetCastPosition - castData.caster.CasterTransform.position;
            movement.Dash(direction,direction.magnitude, jumpDuration);        
        }
    }

    void Smash(SkillCastData castData)
    {
        Vector3 casterPosition = castData.caster.CasterTransform.position;
        DealDameInGeometry(castData.caster, casterPosition,Vector3.zero,geometry);
        if (smashVFX)
        {
            GameObject vfxObject = ObjectPoolManager.Instance.GetVFX(smashVFX,1);
            PoolableVFX pooledVFX = vfxObject.GetComponent<PoolableVFX>();
            vfxObject.transform.position = new Vector3(casterPosition.x,0,casterPosition.z);
            pooledVFX.Play();
        }
    }

    protected override SkillGeometryData CreateGeometry()
    {
        return new CircleGeometryData(damageRadius);
    }

    protected override int CalculateDamage(int atk)
    {
        return atk+baseDamage;
    }
}


