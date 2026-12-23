using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance { get; private set; }
    [SerializeField] private int maxPoolSize=20;
    Dictionary<GameObject, ObjectPool<GameObject>> pools=new();
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public GameObject GetObject(GameObject prefab)
    {
        if(!pools.ContainsKey(prefab))
        {
            pools[prefab] = CreatePool(prefab);
        }

        return pools[prefab].Get();
    }

    public GameObject GetVFX(PoolableVFX vfxPrefab,float intendedLifeTime, Transform parent=null)
    {
        GameObject vfx = GetObject(vfxPrefab.gameObject);
        vfx.GetComponent<PoolableVFX>().SetLifeTime(intendedLifeTime);
        if(parent)
        {
            vfx.transform.SetParent(parent);
        }
        return vfx;
    }

    protected ObjectPool<GameObject> CreatePool(GameObject prefab)
    {
        ObjectPool<GameObject> pool = null;

        pool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                GameObject obj = Instantiate(prefab, transform);

                IPoolable poolable = obj.GetComponent<IPoolable>();
                poolable?.SetPool(pool);

                OnObjectCreated(obj);

                return obj;
            },
            actionOnGet: obj =>
            {
                obj.SetActive(true);
                OnObjectGet(obj);
            },
            actionOnRelease: obj =>
            {
                OnObjectRelease(obj);
                obj.SetActive(false);
            },
            maxSize: maxPoolSize
        );

        return pool;
    }

    protected virtual void OnObjectCreated(GameObject obj) { }
    protected virtual void OnObjectGet(GameObject obj) {
        IPoolable poolable = obj.GetComponent<IPoolable>();
        poolable.ResetObject();
    }
    protected virtual void OnObjectRelease(GameObject obj) { }
}
