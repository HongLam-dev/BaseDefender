using System.Collections;
using UnityEngine;
using UnityEngine.Pool;
using static UnityEngine.Rendering.STP;
[RequireComponent(typeof(Explosion))]
public class Meteor:MonoBehaviour, IPoolable
{
    [SerializeField] private Transform meteor;
    [SerializeField] Vector3 startPositionOffset;
    [SerializeField] private float explosionEffectTime = 1;
    ObjectPool<GameObject> ownerPool;
    private Vector3 direction;
    private Rigidbody rb;
    private float speed;
    DamageInfo damageInfo;
    private Explosion explosion;
    private float explosionRadius;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        explosion = GetComponent<Explosion>();
    }

    public void Initialize(DamageInfo damageInfo,Vector3 targetPosion,float explosionRadius, float impactTime)
    {
        this.damageInfo = damageInfo;
        transform.position = targetPosion + startPositionOffset;
        Vector3 direction = targetPosion- transform.position;
        transform.LookAt(targetPosion);
        speed = direction.magnitude / impactTime;
        this.direction = direction.normalized;
        this.explosionRadius = explosionRadius;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            Explode();
            StartCoroutine(DestroyCoroutine());
        }
    }

    private void Explode()
    {
        explosion.Explode(damageInfo, transform.position,explosionRadius);
    }
    private IEnumerator DestroyCoroutine()
    {
        speed = 0;
        meteor.gameObject.SetActive(false);
        GetComponentInChildren<Collider>().enabled = false;
        yield return new WaitForSeconds(explosionEffectTime);

        gameObject.SetActive(false);
        ownerPool.Release(gameObject);
    }
    public void SetPool(ObjectPool<GameObject> owner)
    {
        this.ownerPool = owner;
    }

    public void ResetObject()
    {
        meteor.gameObject.SetActive(true);
        explosion.DisableVFX();
        GetComponentInChildren<Collider>().enabled = true;
    }
}
