using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 10.0f;
    public float height = 5.0f;
    public float damping = 2.0f;

    // Zoom settings
    public float minDistance = 2.0f;
    public float maxDistance = 20.0f;
    public float zoomSpeed = 2.0f;

    void LateUpdate()
    {
        if (!target) return;

        // Mouse ScrollWheel Input
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance -= scroll * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        float currentAngle = transform.eulerAngles.y;
        float desiredAngle = target.eulerAngles.y;
        float angle = Mathf.LerpAngle(currentAngle, desiredAngle, Time.deltaTime * damping);

        Quaternion rotation = Quaternion.Euler(0, angle, 0);
        transform.position = target.position - (rotation * Vector3.forward * distance) + (Vector3.up * height);
        transform.LookAt(target);
    }
}
