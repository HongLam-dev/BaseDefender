using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkill",
    menuName = "Game/Skills/Healing Pulse"
)]
public class HealingPulseSkill : TargetedSkill
{
    [SerializeField]
    private GameObject prefab;
    [SerializeField]
    private int healTime = 1;

    [SerializeField]
    private float healInterval = 1;


    override public void ExcuteStage(SkillCastData castData, int state)
    {
        GameObject healObject=Instantiate(prefab, castData.target.position, Quaternion.identity);
        healObject.transform.SetParent(castData.target);

        HealingPulse healingPulse = healObject.GetComponent<HealingPulse>();
        Health target = castData.target.GetComponent<Health>();
        healingPulse.Initialize(CalculateHealAmount(castData.caster),healInterval,healTime,target);
    }

    protected int CalculateHealAmount(ISkillCaster caster)
    {
        return caster.Atk;
    }

}
