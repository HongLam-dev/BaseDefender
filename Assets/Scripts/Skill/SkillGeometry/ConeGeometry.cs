using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(
    fileName = "New Cone Geometry",
    menuName = "Skills/Geometry/Cone"
)]
public class ConeGeometryData : SkillGeometryData
{
    public override GeometryShape Shape => GeometryShape.Cone;
    [SerializeField, Min(0f)]
    private float range = 5f;

    [SerializeField, Range(0f, 360f)]
    private float angle = 90f;

    public float Range => range;
    public float Angle => angle;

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