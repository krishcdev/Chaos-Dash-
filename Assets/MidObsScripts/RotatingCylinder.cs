using UnityEngine;

public class RotatingCylinder : MonoBehaviour
{
    public float rotationSpeed = 50f;
    public Vector3 rotationAxis = Vector3.forward;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        rb.MoveRotation(
            rb.rotation *
            Quaternion.Euler(rotationAxis * rotationSpeed * Time.fixedDeltaTime)
        );
    }
}