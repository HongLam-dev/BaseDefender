using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;
using static UnityEngine.Rendering.STP;

[CreateAssetMenu(fileName = "NewSkill",
    menuName = "Game/Skills/Meteor Strike"
)]
public class MeteorStrikeSkill: DamageSkill
{
    [Header("Meteor strike settings")]
    [SerializeField] private GameObject meteorPrefab;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float impactTime = 2.0f;
    public override SkillOriginMode OriginMode =>
    SkillOriginMode.TargetPosition;
    [SerializeField] private float castRange = 10f;
    public override float EffectiveRange => castRange;
    override public void ExcuteStage(SkillCastData castData, int state)
    {
        GameObject meteorObj = ObjectPoolManager.Instance.GetObject(meteorPrefab);
        Meteor meteor = meteorObj.GetComponent<Meteor>();
        meteor.Initialize(CalculateDamgeInfo(castData.caster, Vector3.zero), castData.targetCastPosition,explosionRadius, impactTime);
    }

    protected override int CalculateDamage(int atk)
    {
        return baseDamage;
    }
    protected override SkillGeometryData CreateGeometry()
    { 
        return new CircleGeometryData(explosionRadius);
    }
}