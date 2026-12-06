using UnityEngine;
using UnityEngine.UIElements;

public class ConeGeometryData : SkillGeometryData
{
    public override GeometryShape Shape => GeometryShape.Cone;
    private float range = 5f;

    private float angle = 90f;

    public float Range => range;
    public float Angle => angle;

    public ConeGeometryData(float range,float angle)
    {
        this.range = range;
        this.angle = angle;
    }

    public override bool Contains(
        Vector3 origin,
        Vector3 direction,
        Vector3 targetPosition)
    {
        Vector3 offset = targetPosition - origin;

        offset.y = 0f;
        direction.y = 0f;

        if (offset.sqrMagnitude > range * range)
            return false;

        if (offset.sqrMagnitude < 0.0001f)
            return true;

        if (direction.sqrMagnitude < 0.0001f)
            return false;

        float targetAngle = Vector3.Angle(
            direction.normalized,
            offset.normalized
        );

        return targetAngle <= angle * 0.5f;
    }

    public override float GetBoundingRadius()
    {
        return range;
    }
}