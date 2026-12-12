using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkill",
    menuName = "Game/Skills/Homing Projectile"
)]
public class HomingProjectileSkill : ProjectileSkill
{
    public override SkillOriginMode OriginMode =>
SkillOriginMode.TargetPosition;
    [SerializeField]private GameObject projectilePrefab;
    [SerializeField] private float rotationSpeed=10;
    [SerializeField] private float targetingRange = 10;
    public override float EffectiveRange =>targetingRange;
    override public void ExcuteStage(SkillCastData castData, int state)
    {
        GameObject projectileObj = ObjectPoolManager.Instance.GetObject(projectilePrefab);
        HomingProjectile projectile = projectileObj.GetComponent<HomingProjectile>();
        projectileObj.transform.position = castData.projectileOrigin;
        projectile.Initialize(config,CalculateDamgeInfo(castData.caster, Vector3.zero),castData.target,rotationSpeed);
    }

    protected override int CalculateDamage(int atk)
    {
        return baseDamage + atk;
    }

    public override bool RequireTarget()
    {
        return true;
    }
    protected override SkillGeometryData CreateGeometry()
    {
        return null;
    }
}
