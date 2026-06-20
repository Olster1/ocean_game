using UnityEngine;

public class CameraExponentialLerp : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform targetTransform;
    
    [Header("Movement Settings")]
    [Tooltip("Higher values mean faster tracking.")]
    [SerializeField] private float speed = 5f;
    
    // Cached variables to avoid re-allocating memory on the stack every frame
    private Vector3 currentPosition;
    private Vector3 targetPosition;

    void Update()
    {
        // Early exit if no target is assigned
        if (targetTransform == null) return;

        currentPosition = transform.position;
        targetPosition = targetTransform.position;

        // Calculate squared distance purely on the X and Y axes
        // Using squared magnitude avoids a costly square root operation (Vector3.Distance)
        // float deltaX = targetPosition.x - currentPosition.x;
        // float deltaY = targetPosition.y - currentPosition.y;
        // float sqrDistanceXY = (deltaX * deltaX) + (deltaY * deltaY);

        // Compare against the squared leeway boundary
        // if (sqrDistanceXY > (leewayBoundary * leewayBoundary))
        {
            // Frame-independent exponential decay factor
            float t = 1f - Mathf.Exp(-speed * Time.deltaTime);
            
            // Interpolate only X and Y, keeping the camera's original Z intact
            currentPosition.x = Mathf.Lerp(currentPosition.x, targetPosition.x, t);
            currentPosition.y = Mathf.Lerp(currentPosition.y, targetPosition.y, t);
        }

        // Apply the updated position back to the transform
        transform.position = currentPosition;
    }
}