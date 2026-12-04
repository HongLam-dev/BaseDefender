using UnityEngine;

public class ConeVisualizer : BaseAimShapeVisualizer
{
    public override void Draw(Vector3 position, Vector2 input, SkillBase skillData)
    {
        if (skillData.geometry is not ConeGeometryData coneData)
            return;
        baseSprite.transform.localScale = Vector3.one * coneData.Range;
        baseSprite.fillAmount = coneData.Angle / 360;
        float coneAngle = coneData.Angle;
        float halfAngle = coneAngle * 0.5f;

        float inputAngle = Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg;

        float rotationY = inputAngle - halfAngle;

        transform.rotation = Quaternion.Euler(90f, rotationY, 0f);
    }

}
