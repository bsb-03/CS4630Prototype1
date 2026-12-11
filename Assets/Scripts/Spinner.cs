using UnityEngine;

/// <summary>
/// Spins the GameObject around its own (local) Y axis.
/// Positive speed = positive rotation, negative speed = negative rotation.
/// If a Rigidbody is attached, rotation is applied through physics so
/// collisions with the player behave correctly.
/// </summary>
public class SpinningObstacle : MonoBehaviour
{
    [Tooltip("Rotation speed in degrees per second. Negative values spin the other way.")]
    [SerializeField] private float rotationSpeed = 90f;

    private Rigidbody rb;

    public float RotationSpeed
    {
        get => rotationSpeed;
        set => rotationSpeed = value;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            // A spinning obstacle should push things, not be pushed.
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }
    }

    private void Update()
    {
        if (rb != null) return; // physics path handles it

        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.Self);
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        // Rotate about the object's local Y axis.
        Quaternion delta = Quaternion.AngleAxis(rotationSpeed * Time.fixedDeltaTime, Vector3.up);
        rb.MoveRotation(rb.rotation * delta);
    }
}