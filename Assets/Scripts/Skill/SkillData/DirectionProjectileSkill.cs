using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkill",
    menuName = "Game/Skills/Direction Projectile"
)]
public class DirectionProjectileSkill: ProjectileSkill
{
    public override SkillOriginMode OriginMode =>
    SkillOriginMode.Caster;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private bool destroyOnHit=true;
    [SerializeField] private float projectileSize;
    public float ProjectileSpeed => config.speed;
    public override float EffectiveRange => config.maxTravelDistance;

    override public void ExcuteStage(SkillCastData castData,int state)
    {
        GameObject projectileObj = ObjectPoolManager.Instance.GetObject(projectilePrefab);
        DirectionProjectile projectile= projectileObj.GetComponent<DirectionProjectile>();
        projectileObj.transform.position = castData.projectileOrigin;
        Vector3 direction = castData.targetCastPosition - castData.projectileOrigin;

        if (direction == Vector3.zero)
            direction = castData.caster.CasterTransform.forward;
        
        projectile.transform.localScale = Vector3.one;
        projectile.Initialize(config,CalculateDamgeInfo(castData.caster, direction),direction,destroyOnHit);
    }

    protected override int CalculateDamage(int atk)
    {
        return baseDamage + atk;
    }

    protected override SkillGeometryData CreateGeometry()
    {
       return new LineGeometryData(EffectiveRange, projectileSize);
    }
}
