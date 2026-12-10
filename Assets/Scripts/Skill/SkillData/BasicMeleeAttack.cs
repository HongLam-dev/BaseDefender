using System;
using Unity.VisualScripting;
using UnityEngine;
using static Unity.VectorGraphics.VectorUtils;
using static UnityEngine.UI.Image;

[CreateAssetMenu( fileName = "NewSkill",
    menuName = "Game/Skills/MeleeAttack"
)]
class BasicMeleeAttack : DamageSkill
{

    [Header("Melee Attack settings")]
    [SerializeField] protected float damageRange=2.0f;
    [SerializeField] protected float damageAngle = 120f;
    [SerializeField] protected PoolableVFX vfx;
    public override SkillOriginMode OriginMode =>
    SkillOriginMode.Caster;
    public override float EffectiveRange => damageRange;
    override public void ExcuteStage(SkillCastData castData, int state)
    {
        ForwardAttack(castData);
        if (vfx)
        {
            GameObject vfxObject = ObjectPoolManager.Instance.GetObject(vfx.gameObject);
            PoolableVFX pooledVFX = vfxObject.GetComponent<PoolableVFX>();
            vfxObject.transform.position = castData.caster.CasterTransform.position;
            pooledVFX.Play();
        }
    }

    protected void ForwardAttack(SkillCastData castData)
    {
        DealDameInGeometry(castData, castData.caster.CasterTransform.position);
    }

    protected override int CalculateDamage(int atk)
    {
        return baseDamage + atk;
    }

    protected override SkillGeometryData CreateGeometry()
    {
        return new ConeGeometryData(damageRange, damageAngle);
    }
}