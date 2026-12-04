
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class DashedCircle : MonoBehaviour
{
    [SerializeField] private float radius = 5f;

    [SerializeField] private float dashSpacing = 0.5f;

    private LineRenderer line;

    private void Awake()
    {
        line = GetComponent<LineRenderer>();

        line.useWorldSpace = false;
        line.loop = true;
        line.textureMode = LineTextureMode.Tile;
    }


    private void Update()
    {
        GenerateCircle();
    }
    private void GenerateCircle()
    {
        float circumference = 2f * Mathf.PI * radius;

        int dashCount = Mathf.Max(
            3,
            Mathf.RoundToInt(circumference / dashSpacing)
        );

        line.positionCount = dashCount;

        for (int i = 0; i < dashCount; i++)
        {
            float angle = i * Mathf.PI * 2f / dashCount;

            Vector3 point = new Vector3(
                Mathf.Sin(angle) * radius,
                0f,
                Mathf.Cos(angle) * radius
            );

            line.SetPosition(i, point);
        }

        // One texture repetition per dash.
        line.textureScale = new Vector2(1f, 1f);
    }

    public void SetRadius(float value)
    {
        radius = value;
        GenerateCircle();
    }
}
