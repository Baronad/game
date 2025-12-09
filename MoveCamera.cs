using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    public Transform cameraPosition;  // Reference to target position (e.g., a child empty)

    private void Update()
    {
        // Move this object to match cameraPosition
        transform.position = cameraPosition.position;
    }
}