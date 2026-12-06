using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;
using static UnityEngine.Rendering.STP;

[CreateAssetMenu(fileName = "NewSkill",
    menuName = "Game/Skills/Meteor Strike"
)]
public class MeteorStrikeSkill: SkillBase
{
    [SerializeField] private GameObject meteorPrefab;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float impactTime = 2.0f;
    public override SkillOriginMode OriginMode =>
    SkillOriginMode.TargetPosition;
    [SerializeField] private float castRange = 10f;
    public override float EffectiveRange => castRange;
    override public void ExcuteStage(SkillCastData castData, int state)
    {
        GameObject meteorObj = ProjectileManager.Instance.GetProjectile(meteorPrefab);
        Meteor meteor = meteorObj.GetComponent<Meteor>();
        ProjectileConfig projectileConfig=new();
        projectileConfig.explosionDamage = CalculateDamage(castData.caster.Atk);
        projectileConfig.explosionRadius = explosionRadius;
        projectileConfig.maxTravelDistance = 1000;
        meteor.Initialize(projectileConfig, CalculateDamgeInfo(castData, Vector3.zero), castData.targetCastPosition, impactTime);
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