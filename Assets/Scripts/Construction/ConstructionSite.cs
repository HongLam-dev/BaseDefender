using System;
using System.Collections;
using UnityEngine;

public class ConstructionSite : MonoBehaviour,IWork
{
    [SerializeField] BuildingData data;
    [SerializeField] int remainingWorkLoad = 100;
    [SerializeField] int baseProgressPerSecond=5;
    [SerializeField] Transform constructionSiteModel;

    [SerializeField] ParticleSystem finishEffect;
    [SerializeField] float finishEffectTime = 1;

    private float timer;
    public event Action OnWorkDone;
    public event Action<int> OnWorkProgress;

    public void Work(float deltaTime, IWorker worker)
    {
        timer += deltaTime;
        if(timer>=1&&remainingWorkLoad>0)
        {
            remainingWorkLoad -= baseProgressPerSecond + (int)worker.GetWorkPower(WorkType.Building);
            OnWorkProgress?.Invoke(remainingWorkLoad);
            timer = 0;
            if(remainingWorkLoad<=0)
            {
                OnWorkDone?.Invoke();
                StartCoroutine(FinishCoroutine());
            }
        }
    }
    public WorkInfo GetWorkInfo()
    {
        return new WorkInfo(data.workLoad,remainingWorkLoad, WorkType.Building, transform.position, data.icon);
    }
    IEnumerator FinishCoroutine()
    {
        if(finishEffect)
        {
            finishEffect.gameObject.SetActive(true);
            finishEffect.Clear();
            finishEffect.Play();
        }
        yield return new WaitForSeconds(finishEffectTime);
        Instantiate(data.prefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public bool IsDone()
    {
        return remainingWorkLoad <= 0;
    }

    public void SetBuilding(BuildingData data)
    {
        remainingWorkLoad = data.workLoad;
        this.data = data;
    }
}
