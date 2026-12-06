using UnityEngine;

public class CircleGeometryData : SkillGeometryData
{
    public override GeometryShape Shape => GeometryShape.Circle;

    private float radius = 5f;

    public float Radius => radius;
    
    public CircleGeometryData(float radius)
    {
        this.radius = radius;
    }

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