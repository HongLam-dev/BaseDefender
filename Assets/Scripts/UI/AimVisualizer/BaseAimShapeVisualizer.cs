using UnityEngine;
using UnityEngine.UI;
public abstract class BaseAimShapeVisualizer:MonoBehaviour
{
    [SerializeField] protected Image baseSprite;

    public abstract void Draw(ISkillCaster caster,Vector2 input, SkillBase skillData,Vector3 position);
}
