using UnityEngine;
using UnityEngine.UI;
public abstract class BaseAimShapeVisualizer:MonoBehaviour
{
    [SerializeField] protected Image baseSprite;

    public abstract void Draw(Vector3 position,Vector2 input, SkillBase skillData);
}
