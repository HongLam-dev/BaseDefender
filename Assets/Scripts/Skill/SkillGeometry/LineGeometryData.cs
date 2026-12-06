using UnityEngine;

public class LineGeometryData : SkillGeometryData
{
    public override GeometryShape Shape => GeometryShape.Line;
    private float length = 8f;

    private float width = 1f;

    public float Length => length;
    public float Width => width;

    public LineGeometryData(float length,float width)
    {
        this.length = length;
        this.width = width;
    }
    
    public override bool Contains(
        Vector3 origin,
        Vector3 direction,
        Vector3 targetPosition)
    {
        Vector3 forward = direction;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.0001f)
            return false;

        forward.Normalize();

        Vector3 offset = targetPosition - origin;
        offset.y = 0f;

        float forwardDistance = Vector3.Dot(offset, forward);

        if (forwardDistance < 0f || forwardDistance > length)
            return false;

        float sideDistance = Vector3.Cross(forward, offset).magnitude;

        return sideDistance <= width * 0.5f;
    }

    public override float GetBoundingRadius()
    {
        return Mathf.Sqrt(
            length * length + (width * width * 0.25f)
        );
    }

}