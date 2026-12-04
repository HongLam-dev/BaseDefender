using UnityEngine;

[CreateAssetMenu(
    fileName = "New Circle Geometry",
    menuName = "Skills/Geometry/Circle"
)]
public class CircleGeometryData : SkillGeometryData
{
    public override GeometryShape Shape => GeometryShape.Circle;

    [SerializeField, Min(0f)]
    private float radius = 5f;

    public float Radius => radius;

    public override bool Contains(
        Vector3 origin,
        Vector3 direction,
        Vector3 targetPosition)
    {
        Vector3 offset = targetPosition - origin;

        offset.y = 0f;

        return offset.sqrMagnitude <= radius * radius;
    }

    public override float GetBoundingRadius()
    {
        return radius;
    }
}