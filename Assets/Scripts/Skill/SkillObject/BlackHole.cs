using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using static UnityEngine.Rendering.STP;
[RequireComponent(typeof(SphereCollider))]
public class BlackHole : MonoBehaviour, IPoolable
{
    ObjectPool<GameObject> ownerPool;
    float remainingLifeTime = 1;
    List<Health> inRangeHealths=new();
    List<Character> inRangeCharacters=new();
    DamageInfo damageInfo;
    float damageInterval=0.5f;
    float timer = 0;
    float forcePerSecond = 100;
    public void Initialize(DamageInfo damageInfo,float pullForce,float damageInterval,float lifeTime,float radius)
    {
        this.damageInfo = damageInfo;
        this.damageInterval = damageInterval;
        this.forcePerSecond = pullForce;
        this.remainingLifeTime = lifeTime;
        transform.localScale = Vector3.one *( radius / 2);
        
    }

    private void Awake()
    {
    }

    void Update()
    {
        remainingLifeTime -= Time.deltaTime;
        if (remainingLifeTime <= 0)
        {
            ownerPool.Release(gameObject);
            return;
        }
        timer += Time.deltaTime;
        if(timer>=damageInterval)
        {
            foreach (Health target in inRangeHealths)
            {
                target.TakeDamage(damageInfo);
            }
            timer = 0;
        }
        foreach (Character character in inRangeCharacters)
        {
            Vector3 direction = transform.position - character.transform.position;
            direction.y = 0;
            character.ApplyForce(direction,forcePerSecond*Time.deltaTime);
        }
    }
    public void SetPool(ObjectPool<GameObject> owner)
    {
        this.ownerPool = owner;
    }
    public void ResetObject()
    {
        timer = 0;
        inRangeCharacters.Clear();
        inRangeHealths.Clear();
    }

    private void OnTriggerEnter(Collider other)
    {
        Health targetHealth = other.GetComponent<Health>();
        Character targetCharacter = other.GetComponent<Character>();
        if(targetHealth&&targetHealth.TeamID!=damageInfo.caster.TeamID)
        {
            inRangeHealths.Add(targetHealth);
        }
        if(targetCharacter&&targetCharacter.stats.TeamID!= damageInfo.caster.TeamID)
        {
            inRangeCharacters.Add(targetCharacter);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Health targetHealth = other.GetComponent<Health>();
        Character targetCharacter = other.GetComponent<Character>();
        if (inRangeHealths.Contains(targetHealth))
        {
            inRangeHealths.Remove(targetHealth);
        }
        if (targetCharacter)
        {
            inRangeCharacters.Remove(targetCharacter);
        }
    }
}
