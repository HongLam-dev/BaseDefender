
using UnityEngine;

public class CircleVisualizer:BaseAimShapeVisualizer
{
    public override void Draw(ISkillCaster caster, Vector2 input, SkillBase skillData, Vector3 position)
    {
        if (skillData.SkillGeometry is not CircleGeometryData circleData)
            return;
        baseSprite.transform.localScale = Vector3.one * circleData.Radius;
    }
}
