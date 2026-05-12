using UnityEngine;

public class smoothcamera : MonoBehaviour
{
    public Transform target;

    public float smoothSpeed = 0.125f;
    public Vector3 offset;

    void FixedUpdate()
    {
        Vector3 desiredPosition = target.position = offset;
        Vector3 smoothhedposition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothhedposition;

        transform.LookAt(target);
    }

}