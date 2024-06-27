using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

namespace Resources.Scripts
{
    public class NavMeshAgentAR : MonoBehaviour
    {
        public Transform target; // The destination point
        private LineRenderer lineRenderer; // The line renderer component
        private NavMeshPath path; // The calculated path

        void Start()
        {
            lineRenderer = GetComponent<LineRenderer>();
            if (lineRenderer == null)
            {
                Debug.LogError("LineRenderer component not found on GameObject. Please add a LineRenderer component.");
                return;
            }

            path = new NavMeshPath();
            if (target == null)
            {
                Debug.LogWarning("Target not assigned. Please assign a target in the inspector.");
            }

            // Snap the GameObject to the nearest point on the NavMesh
            SnapToNavMesh();

            Debug.Log("PathDrawer initialized successfully.");
        }

        void Update()
        {
            if (target == null)
            {
                Debug.LogWarning("Target is not assigned. Skipping path calculation.");
                return;
            }

            Vector3 startPosition = transform.position;
            Vector3 targetPosition = target.position;

            Debug.Log("Calculating path from " + startPosition + " to " + targetPosition);

            if (NavMesh.CalculatePath(startPosition, targetPosition, NavMesh.AllAreas, path))
            {
                Debug.Log("Path calculated successfully.");
                DrawPath();
            }
            else
            {
                Debug.LogError("Failed to calculate path.");
                DebugPathCalculationFailure(startPosition, targetPosition);
            }
        }

        void DrawPath()
        {
            if (path.corners.Length < 2)
            {
                Debug.LogWarning("Path does not have enough corners to draw a line.");
                return;
            }

            lineRenderer.positionCount = path.corners.Length;
            lineRenderer.SetPositions(path.corners);
            Debug.Log("Path drawn with " + path.corners.Length + " corners.");
        }

        void DebugPathCalculationFailure(Vector3 start, Vector3 end)
        {
            // Check if the start or end points are outside the NavMesh
            NavMeshHit hit;
            if (!NavMesh.SamplePosition(start, out hit, 1.0f, NavMesh.AllAreas))
            {
                Debug.LogError("Start position " + start + " is not on the NavMesh.");
            }
            if (!NavMesh.SamplePosition(end, out hit, 1.0f, NavMesh.AllAreas))
            {
                Debug.LogError("End position " + end + " is not on the NavMesh.");
            }

            // Check for other potential issues
            Debug.LogError("Additional NavMesh issues might need to be investigated.");
        }

        void SnapToNavMesh()
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(transform.position, out hit, 10.0f, NavMesh.AllAreas))
            {
                transform.position = hit.position;
                Debug.Log("Snapped GameObject to NavMesh at position: " + hit.position);
            }
            else
            {
                Debug.LogError("Failed to snap GameObject to NavMesh. Please ensure the initial position is near a valid NavMesh area.");
            }
        }
    }
}
