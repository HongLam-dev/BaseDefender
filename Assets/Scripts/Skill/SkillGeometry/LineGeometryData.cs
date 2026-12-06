using UnityEngine;

[CreateAssetMenu(
    fileName = "New Line Geometry",
    menuName = "Skills/Geometry/Line"
)]
public class LineGeometryData : SkillGeometryData
{
    public override GeometryShape Shape => GeometryShape.Line;
    [SerializeField, Min(0f)]
    private float length = 8f;

    [SerializeField, Min(0f)]
    private float width = 1f;

    public float Length => length;
    public float Width => width;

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