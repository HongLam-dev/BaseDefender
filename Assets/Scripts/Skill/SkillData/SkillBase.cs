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
    [Header("General skill settings")]
    [SerializeField] float[] stages;

    [SerializeField] private float speedMultiplier = 0;
    [SerializeField] protected float baseCooldown = 1;
    public bool CooldownOnCast = false;

    [SerializeField] protected bool canInterupt;

    public abstract SkillOriginMode OriginMode { get; }
    public TargetingType TargetingType = TargetingType.Enemy;
    protected SkillGeometryData geometry;

    public SkillGeometryData SkillGeometry => geometry;
    public bool CanInterupt => canInterupt;
    public abstract float EffectiveRange { get; }


    [Header("Optional Next Combo")]
    public SkillBase[] NextCombos;
    public float ComboWindow = 2;

    [Header("UI")]
    [SerializeField] private string animationName = "MeleeAttack";

    [SerializeField] private Sprite icon;

    public Sprite Icon=>icon;
    public float BaseCooldown => baseCooldown;
    public float[] Stages => stages;
    public float SpeedMultiplier => speedMultiplier;
    public string Animation => animationName;

    public abstract void ExcuteStage(SkillCastData castData,int state);
    protected abstract SkillGeometryData CreateGeometry();
    public virtual bool IsTargetInEffectiveRange(float distance)
    {
        if (distance>EffectiveRange)
            return false;
        return true;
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

