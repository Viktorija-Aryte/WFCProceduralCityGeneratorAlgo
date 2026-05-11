using UnityEngine;

public class DirectionVisualizer : MonoBehaviour
{
    [Header("Visualization Settings")]
    [SerializeField] private float arrowLength = 5f;
    [SerializeField] private bool showLabels = true;
    [SerializeField] private Color northColor = Color.blue;
    [SerializeField] private Color eastColor = Color.red;
    [SerializeField] private Color southColor = Color.cyan;
    [SerializeField] private Color westColor = Color.yellow;

    private void OnDrawGizmos()
    {
        Vector3 center = transform.position;

        // North (+Z)
        DrawDirectionArrow(center, Vector3.forward, northColor, "NORTH (+Z)");
        
        // East (+X)
        DrawDirectionArrow(center, Vector3.right, eastColor, "EAST (+X)");
        
        // South (-Z)
        DrawDirectionArrow(center, Vector3.back, southColor, "SOUTH (-Z)");
        
        // West (-X)
        DrawDirectionArrow(center, Vector3.left, westColor, "WEST (-X)");

        // Draw center sphere
        Gizmos.color = Color.white;
        Gizmos.DrawSphere(center, 0.3f);
    }

    private void DrawDirectionArrow(Vector3 start, Vector3 direction, Color color, string label)
    {
        Gizmos.color = color;
        Vector3 end = start + direction * arrowLength;
        
        // Main arrow line
        Gizmos.DrawLine(start, end);
        
        // Arrow head
        Vector3 right = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 180 + 20, 0) * Vector3.forward;
        Vector3 left = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 180 - 20, 0) * Vector3.forward;
        Gizmos.DrawRay(end, right * 1f);
        Gizmos.DrawRay(end, left * 1f);

#if UNITY_EDITOR
        // Draw label
        if (showLabels)
        {
            UnityEditor.Handles.Label(end + Vector3.up * 0.5f, label);
        }
#endif
    }
}