using UnityEngine;
using UnityEngine.UIElements;
public class Meteor:Projectile
{
    [SerializeField] Vector3 startPositionOffset;
    Vector3 direction;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Initialize(ProjectileConfig projectileConfig,DamageInfo damageInfo,Vector3 targetPosion,float impactTime)
    {
        this.damageInfo = damageInfo;
        transform.position = targetPosion + startPositionOffset;
        Vector3 direction = targetPosion- transform.position;
        transform.LookAt(targetPosion);
        projectileConfig.speed = direction.magnitude / impactTime;
        this.direction = direction.normalized;
        base.Initialize(projectileConfig, damageInfo);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direction.normalized * config.speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            Explode();
            StartCoroutine(DestroyCoroutine());
        }
    }
}
