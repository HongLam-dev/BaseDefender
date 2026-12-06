using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public enum TargetingType
{
    Teammate,
    Enemy,
    Any
}

public enum SkillOriginMode
{
    Caster,
    TargetPosition
}

public abstract class SkillBase : ScriptableObject
{
    [SerializeField]  private string animation = "MeleeAttack";

    [SerializeField] float[] stages;

    [SerializeField] protected int baseDamage = 10;

    [SerializeField] protected int force = 1;
    [SerializeField] protected float stunTime;

    [SerializeField] protected float baseCooldown = 1;

    public abstract SkillOriginMode OriginMode { get; }

    public abstract float EffectiveRange { get; }

    [SerializeField] private float speedMultiplier = 0;

    [SerializeField] private Sprite icon;

    public TargetingType TargetingType=TargetingType.Enemy;
    public SkillGeometryData geometry;

    public Sprite Icon=>icon;
    public float BaseCooldown => baseCooldown;
    public float[] Stages => stages;
    public float SpeedMultiplier => speedMultiplier;
    public string Animation => animation;

    protected abstract int CalculateDamage(int atk);

    public abstract void ExcuteStage(SkillCastData castData,int state);
    protected abstract SkillGeometryData CreateGeometry();
    public virtual bool IsTargetInEffectiveRange(float distance)
    {
        if (distance>EffectiveRange)
            return false;
        return true;
    }

    protected virtual DamageInfo CalculateDamgeInfo(SkillCastData castData,Vector3 hitDirection)
    {
        return new DamageInfo(castData.caster,
            CalculateDamage(castData.caster.Atk), 
            force+castData.caster.KnockBackForce,
            hitDirection, stunTime
            );
    }

    public virtual bool RequireTarget()
    {
        return false;
    }

    protected virtual void OnEnable()
    {
        RefreshGeometry();
    }

    protected virtual void OnValidate()
    {
        RefreshGeometry();
    }

    private void RefreshGeometry()
    {
        geometry = CreateGeometry();
    }
}

