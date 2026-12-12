
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkill",
    menuName = "Game/Skills/Black Hole"
)]
public class BlackHoleSkill:DamageSkill
{
    [Header("Black Hole Settings")]
    [SerializeField] float maxCastDistance = 5f;
    [SerializeField] float blackHoleDuration = 5f;
    [SerializeField] float effectRadius = 3f;
    [SerializeField] float damageInterval = 0.5f;
    [SerializeField] float pullForce = 100;
    [SerializeField] protected BlackHole blackHolePrefab;
    public override float EffectiveRange => maxCastDistance;
    public override SkillOriginMode OriginMode => SkillOriginMode.TargetPosition;
    override public void ExcuteStage(SkillCastData castData, int state)
    {
       GameObject blackHoleObj= ObjectPoolManager.Instance.GetObject(blackHolePrefab.gameObject);
       BlackHole blackHole = blackHoleObj.GetComponent<BlackHole>();
       blackHole.Initialize(CalculateDamgeInfo(castData.caster, Vector3.zero),pullForce,damageInterval,blackHoleDuration,effectRadius);
       blackHole.transform.position = castData.targetCastPosition;
    }

    protected override SkillGeometryData CreateGeometry()
    {
        return new CircleGeometryData(effectRadius);
    }

    protected override int CalculateDamage(int atk)
    {
        return atk/3 + baseDamage;
    }
}
