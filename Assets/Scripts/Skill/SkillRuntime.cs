using System;
using System.Linq;
using UnityEngine;
[System.Serializable]
public class SkillRuntime
{
    public SkillBase originSkillData;
    private SkillBase currentSkillData;
    private float cooldownRemaining=0;
    private int currentStage=-1;
    private float timer=0;
    private int nextComboIndex = 0;
    public float nextComboWindowTimer = 0;
    private SkillCastData currentCastData;

    public float CooldownRemaining => cooldownRemaining;
    public float SkillCooldown => originSkillData.BaseCooldown;


    public SkillBase CurrentSkillData
    {
        get => currentSkillData;
        set
        {
            if (currentSkillData == value)
                return;

            currentSkillData = value;
            OnCurrentSkillChanged?.Invoke(currentSkillData);
        }
    }

    public event Action<SkillBase> OnCurrentSkillChanged;
    public event Action OnSkillFinish;

    public bool CanUse(Vector3 casterPosition, Transform target)
    {
        if (currentSkillData.RequireTarget())
        {
            if (!target
                || !target.GetComponent<Health>()
                || !currentSkillData.IsTargetInEffectiveRange(Vector3.Distance(casterPosition,target.position))       
               )
                return false;
        }
        return cooldownRemaining<=0;
    }

    public void Excute(float deltaTime)
    {
        timer += deltaTime;
        for(int i=0;i< currentSkillData.Stages.Count();i++)
        {
            if(timer>= currentSkillData.Stages[i]&&currentStage<i)
            {
                currentStage = i;
                currentSkillData.ExcuteStage(currentCastData, currentStage);
                return;
            }
        }
        if (currentStage >= currentSkillData.Stages.Count()-1)
        {
            Finish();
        }
    }

    public void Tick(float deltaTime)
    {
        if (cooldownRemaining > 0)
        {
            cooldownRemaining -= deltaTime;
        }
        if(nextComboWindowTimer>0)
        {
            nextComboWindowTimer -= deltaTime;
            if(nextComboWindowTimer<=0)
            {
                ResetSkill();
            }
        }
    }

    public SkillRuntime(SkillBase skillData) {
        this.originSkillData = skillData;
        currentSkillData = skillData;
    }

    public void Finish()
    {
        timer = 0;
        currentStage = -1; 
        OnSkillFinish?.Invoke();
        
        if(originSkillData.NextCombos.Count()>nextComboIndex)
        {
            nextComboWindowTimer = originSkillData.ComboWindow;
            CurrentSkillData = originSkillData.NextCombos[nextComboIndex++];
        }
        else
        {
            ResetSkill();
        }
    }

    public void StandBy(SkillCastData castData)
    {
        nextComboWindowTimer = 0;
        this.currentCastData = castData;
    }

    private void ResetSkill()
    {
        if (currentSkillData != originSkillData)
        {
            nextComboIndex = 0;
            nextComboWindowTimer = 0;
            CurrentSkillData = originSkillData;
        }
        cooldownRemaining = originSkillData.BaseCooldown;
    }

    public void Interupt()
    {
        timer = 0;
        currentStage = -1;
        ResetSkill();
    }
}