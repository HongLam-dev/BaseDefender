using UnityEngine;

public abstract class TargetedSkill : SkillBase
{
    public override SkillOriginMode OriginMode =>
    SkillOriginMode.TargetPosition;
    [SerializeField] protected float targetingRange = 10f;

    public override float EffectiveRange => targetingRange;
    protected override SkillGeometryData CreateGeometry()
    {
        return null;
    }
}