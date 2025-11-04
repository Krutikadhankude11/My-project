using UnityEngine;

public class GunSway : MonoBehaviour
{
    public float swayAmount = 0.05f;
    public float smooth = 6f;

    private Vector3 initialPosition;

    void Start()
    {
        initialPosition = transform.localPosition;
    }

    void Update()
    {
        float moveX = -Input.GetAxis("Mouse X") * swayAmount;
        float moveY = -Input.GetAxis("Mouse Y") * swayAmount;

        Vector3 finalPos = new Vector3(moveX, moveY, 0) + initialPosition;
        transform.localPosition = Vector3.Lerp(transform.localPosition, finalPos, Time.deltaTime * smooth);
    }
}