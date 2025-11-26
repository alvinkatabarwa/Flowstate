using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BrushStroke : MonoBehaviour
{
    public float minDistance = 0.005f;
    private LineRenderer lineRenderer;
    private Vector3 lastPoint;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 0;
    }

    public void Init(Vector3 startPos)
    {
        lineRenderer.positionCount = 1;
        lineRenderer.SetPosition(0, startPos);
        lastPoint = startPos;
    }

    public void AddPoint(Vector3 newPos)
    {
        if (Vector3.Distance(newPos, lastPoint) < minDistance) return;

        int i = lineRenderer.positionCount;
        lineRenderer.positionCount = i + 1;
        lineRenderer.SetPosition(i, newPos);
        lastPoint = newPos;
    }

    // ✅ New: let VRPainter choose the material (color) for this stroke
    public void SetMaterial(Material mat)
    {
        if (lineRenderer == null)
            lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.material = mat;
    }
}
