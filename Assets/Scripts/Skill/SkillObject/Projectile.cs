using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Explosion))]
public abstract class Projectile : MonoBehaviour, IPoolable
{
    ObjectPool<GameObject> ownerPool;
    protected Rigidbody rb;
    [SerializeField] private GameObject mainProjectile;
    [SerializeField] private float explosionEffectTime = 2;
    private Explosion explosion;
    private float currentLifeTime;
    protected ProjectileConfig config;
    protected DamageInfo damageInfo;
    protected void Initialize(ProjectileConfig config,DamageInfo damageInfo)
    {
        this.config = config;
        this.damageInfo = damageInfo;
        currentLifeTime = config.Lifetime;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        explosion = GetComponent<Explosion>();
    }

    // Update is called once per frame
    void Update()
    {
        if(currentLifeTime>0)
        {
            currentLifeTime -= Time.deltaTime;
            if (currentLifeTime <= 0)
            {
                StartCoroutine(DestroyCoroutine());
            }
        }
    }

    protected IEnumerator DestroyCoroutine()
    {
        config.speed = 0;
        mainProjectile.SetActive(false);
        GetComponentInChildren<Collider>().enabled = false;
        yield return new WaitForSeconds(explosionEffectTime);
        gameObject.SetActive(false);
        ownerPool.Release(gameObject);
    }

    public void ResetObject()
    {
        mainProjectile.SetActive(true);
        explosion.DisableVFX();
        GetComponentInChildren<Collider>().enabled = true;
        currentLifeTime = config.Lifetime;
    }
    protected void Explode()
    {
        DamageInfo explosionDamageInfo = damageInfo;
        explosionDamageInfo.Damage = config.explosionDamage;
        explosion.Explode(explosionDamageInfo,transform.position,config.explosionRadius);
    }
    public void SetPool(ObjectPool<GameObject> owner)
    {
        this.ownerPool = owner;
    }
}
