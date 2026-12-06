using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkill",
    menuName = "Game/Skills/Healing Pulse"
)]
public class HealingPulseSkill : SkillBase
{
    public override SkillOriginMode OriginMode =>
    SkillOriginMode.TargetPosition;
    [SerializeField]
    private GameObject prefab;
    [SerializeField]
    private int healTime = 1;

    [SerializeField]
    private float healInterval = 1;

    [SerializeField] private float targetingRange=10;

    public override float EffectiveRange => targetingRange;

    override public void ExcuteStage(SkillCastData castData, int state)
    {
        GameObject healObject=Instantiate(prefab, castData.target.position, Quaternion.identity);
        healObject.transform.SetParent(castData.target);

        HealingPulse healingPulse = healObject.GetComponent<HealingPulse>();
        Health target = castData.target.GetComponent<Health>();
        healingPulse.Initialize(CalculateDamage(castData.caster.Atk),healInterval,healTime,target);
    }

    protected override int CalculateDamage(int atk)
    {
        return baseDamage;
    }

    protected override SkillGeometryData CreateGeometry()
    {
        return null;
    }
}
