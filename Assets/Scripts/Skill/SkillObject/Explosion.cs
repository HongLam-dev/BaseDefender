using UnityEngine;
using static UnityEngine.Rendering.STP;
class Explosion:MonoBehaviour
{
    [SerializeField] private ParticleSystem[] explosionEffect;
    public void Explode(DamageInfo damageInfo,Vector3 position, float explosionRadius)
    {
        if (explosionRadius != 0)
        {
            Collider[] hits = Physics.OverlapSphere(position, explosionRadius);
            foreach (Collider hit in hits)
            {
                Health health = hit.GetComponent<Health>();
                if (health && health.TeamID != damageInfo.caster.TeamID)
                {

                    DamageInfo damage = damageInfo;
                    damageInfo.knockBackDirection = health.transform.position - position;
                    health.TakeDamage(damage);
                }
            }
        }
        foreach (ParticleSystem explosionEffect in explosionEffect)
        {
            explosionEffect.gameObject.SetActive(true);
            explosionEffect.Clear();
            explosionEffect.Play();
        }
    }


    public void DisableVFX()
    {
        foreach (ParticleSystem explosionEffect in explosionEffect)
        {
            explosionEffect.gameObject.SetActive(false);
        }
    }
}
