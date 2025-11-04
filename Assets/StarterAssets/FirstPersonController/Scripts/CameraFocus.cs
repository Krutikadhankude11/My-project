using UnityEngine;

public class CameraFocus : MonoBehaviour
{
    public Transform focusTarget;
    public float rotationSpeed = 2f;

    void Update()
    {
        if (focusTarget != null)
        {
            Vector3 direction = focusTarget.position - transform.position;
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}