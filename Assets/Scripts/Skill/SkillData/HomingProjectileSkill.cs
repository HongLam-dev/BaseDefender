using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkill",
    menuName = "Game/Skills/Homing Projectile"
)]
public class HomingProjectileSkill : ProjectileSkill
{
    [SerializeField]private GameObject projectilePrefab;
    [SerializeField] private float rotationSpeed=10;
    [SerializeField] float maxLifeTime=5;

    override public void ExcuteStage(SkillCastData castData, int state)
    {
        GameObject projectileObj = ProjectileManager.Instance.GetProjectile(projectilePrefab);
        HomingProjectile projectile = projectileObj.GetComponent<HomingProjectile>();
        projectileObj.transform.position = castData.projectileOrigin;
        config.lifeTime = maxLifeTime;
        projectile.Initialize(config,CalculateDamgeInfo(castData, Vector3.zero),castData.target,rotationSpeed);
    }

    protected override int CalculateDamage(int atk)
    {
        return baseDamage + atk;
    }

    public override bool RequireTarget()
    {
        return true;
    }
}
