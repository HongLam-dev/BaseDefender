using System;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.SceneManagement;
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
    [SerializeField] protected SkillVFXEntry[] stageVFX;
    override public void ExcuteStage(SkillCastData castData, int stage)
    {
        ForwardAttack(castData,geometry,stage);
    }

    protected void ForwardAttack(SkillCastData castData,SkillGeometryData geometryData,int stage)
    {
        Transform casterTransform = castData.caster.CasterTransform;
        DealDameInGeometry(castData.caster, casterTransform.position,casterTransform.forward,geometryData);
        TryCreateSlashVFX(casterTransform,stage);
    }

    protected void TryCreateSlashVFX(Transform casterTransform,int stage)
    {
        if (stageVFX.Count() > stage && stageVFX[stage]!=null)
        {
            GameObject vfxObject = ObjectPoolManager.Instance.GetVFX(stageVFX[stage].prefab, 1,casterTransform);
            PoolableVFX pooledVFX = vfxObject.GetComponent<PoolableVFX>();
            vfxObject.transform.localPosition =stageVFX[stage].offsetPosition;
            vfxObject.transform.eulerAngles = new Vector3(stageVFX[stage].offsetRotation.x, casterTransform.eulerAngles.y+ stageVFX[stage].offsetRotation.y, stageVFX[stage].offsetRotation.z);
            vfxObject.transform.localScale = stageVFX[stage].offsetScale;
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