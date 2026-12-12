using System;
using System.ComponentModel.Design.Serialization;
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
    public override SkillOriginMode OriginMode =>
    SkillOriginMode.Caster;
    public override float EffectiveRange => damageRange;

    [Header("Optional VFX")]
    [SerializeField] protected PoolableVFX vfx;
    override public void ExcuteStage(SkillCastData castData, int state)
    {
        ForwardAttack(castData,geometry);
    }

    protected void ForwardAttack(SkillCastData castData,SkillGeometryData geometryData)
    {
        Transform casterTransform = castData.caster.CasterTransform;
        DealDameInGeometry(castData.caster, casterTransform.position,casterTransform.forward,geometryData);
        TryCreateSlashVFX(casterTransform);
    }

    protected void TryCreateSlashVFX(Transform casterTransform)
    {
        if (vfx)
        {
            GameObject vfxObject = ObjectPoolManager.Instance.GetVFX(vfx, 1);
            PoolableVFX pooledVFX = vfxObject.GetComponent<PoolableVFX>();
            vfxObject.transform.position = casterTransform.position;
            vfxObject.transform.eulerAngles = new Vector3(0, casterTransform.eulerAngles.y, 0);
            pooledVFX.Play();
        }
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