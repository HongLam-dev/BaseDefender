using UnityEngine;
using UnityEngine.UI;

public class LineVisualizer : BaseAimShapeVisualizer
{
    [Header("Arrow Components")]
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private Image arrowHead;
    [SerializeField] private Image arrowTail;

    [Header("Settings")]
    [SerializeField] private float arrowHeadLength = 1.5f;
    [SerializeField] private float arrowTailLength = 1.5f;


    public override void Draw(ISkillCaster caster, Vector2 input, SkillBase skillData, Vector3 position)
    {
        if (skillData.SkillGeometry is not LineGeometryData lineData)
            return;

        Vector3 direction = new Vector3(input.x, 0f, input.y);

        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        SetArrow(
            position,
            direction,
            lineData.Length,
            lineData.Width
        );
    }
    private void SetArrow(
        Vector3 position,
        Vector3 direction,
        float length,
        float width)
    {
        Vector3 origin = new Vector3(
            position.x,
            transform.position.y,
            position.z
        );

        Vector3 endpoint = origin + direction * length;
        transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

        float tailOffset = Mathf.Min(arrowTailLength, length);
        float headOffset = Mathf.Min(arrowHeadLength, length);

        Vector3 bodyStart = origin + direction * tailOffset;
        Vector3 bodyEnd = endpoint - direction * headOffset;

        lineRenderer.useWorldSpace = true;
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = width;
        lineRenderer.endWidth = width;

        lineRenderer.SetPosition(0, bodyStart);
        lineRenderer.SetPosition(1, bodyEnd);

        float scaleMultiplier = width;
        arrowHead.transform.position = endpoint;
        arrowTail.transform.position = origin;

        arrowHead.transform.rotation =
            transform.rotation * Quaternion.Euler(90f, 0f, 0f);

        arrowTail.transform.rotation =
            transform.rotation * Quaternion.Euler(90f, 0f, 0f);

        arrowHead.transform.localScale =
            new Vector3(scaleMultiplier,1,1) ;

        arrowTail.transform.localScale =
            new Vector3(scaleMultiplier, 1, 1);
    }
}