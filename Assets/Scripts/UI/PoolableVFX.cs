using UnityEngine;
using UnityEngine.Pool;
public class PoolableVFX :MonoBehaviour, IPoolable
{
    float remainingLifeTime;
    ObjectPool<GameObject> ownerPool;
    [SerializeField] ParticleSystem[] particleSystems;
    public void SetPool(ObjectPool<GameObject> owner)
    {
        this.ownerPool = owner;
    }
    public void ResetObject()
    {
        foreach(ParticleSystem particle in particleSystems)
        {
            particle.Clear();
        }
    }
    public void Play()
    {
        gameObject.SetActive(true);
        foreach (ParticleSystem particle in particleSystems)
        {
            particle.Play();
        }
    }
    private void Update()
    {
        remainingLifeTime -= Time.deltaTime;
        if (remainingLifeTime <= 0)
            ownerPool.Release(gameObject);
    }

    public void SetLifeTime(float lifeTime)
    {
        this.remainingLifeTime = lifeTime;
    }
}
