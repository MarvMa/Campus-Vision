using UnityEngine;
using UnityEngine.AI;

public class RouteDrawer : MonoBehaviour
{
    public NavMeshAgent agent;
    public GameObject arrowPrefab;
    public float arrowSpacing = 1.0f; // Abstand zwischen den Pfeilen

    private LineRenderer lineRenderer;
    private Vector3[] pathCorners;

    void Start()
    {
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.material.color = Color.red;
    }

    void Update()
    {
        if (agent.hasPath)
        {
            pathCorners = agent.path.corners;
            lineRenderer.positionCount = pathCorners.Length;
            lineRenderer.SetPositions(pathCorners);

            DrawArrowsAlongPath();
        }
    }

    void DrawArrowsAlongPath()
    {
        // Entferne bestehende Pfeile
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        // Zeichne neue Pfeile entlang des Pfades
        for (int i = 0; i < pathCorners.Length - 1; i++)
        {
            Vector3 start = pathCorners[i];
            Vector3 end = pathCorners[i + 1];
            Vector3 direction = (end - start).normalized;

            float distance = Vector3.Distance(start, end);
            int arrowCount = Mathf.FloorToInt(distance / arrowSpacing);

            for (int j = 0; j < arrowCount; j++)
            {
                Vector3 arrowPosition = start + direction * arrowSpacing * (j + 1);
                Quaternion arrowRotation = Quaternion.LookRotation(direction);

                Instantiate(arrowPrefab, arrowPosition, arrowRotation, transform);
            }
        }
    }
}
