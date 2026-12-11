using UnityEngine;

/// <summary>
/// Moves the GameObject back and forth along its own (local) Z axis.
/// The starting position is the midpoint: the object travels 'offset'
/// units forward and 'offset' units backward from where it starts.
/// If a Rigidbody is attached, movement is applied through physics so
/// collisions with the player behave correctly.
/// </summary>
public class Oscillator : MonoBehaviour
{
    [Tooltip("Distance from the midpoint to each end of the movement (world units).")]
    [SerializeField] private float offset = 2f;

    [Tooltip("Full back-and-forth cycles per second. Negative values start the movement backward.")]
    [SerializeField] private float speed = 0.5f;

    private Rigidbody rb;
    private Vector3 startPosition;   // local position (no Rigidbody) or world position (Rigidbody)
    private Vector3 moveAxis;        // local Z at start, in the matching space
    private float elapsed;

    public float Offset { get => offset; set => offset = value; }
    public float Speed { get => speed; set => speed = value; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            // An obstacle should push things, not be pushed.
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            startPosition = rb.position;
            moveAxis = transform.forward;                        // world-space local Z
        }
        else
        {
            startPosition = transform.localPosition;
            moveAxis = transform.localRotation * Vector3.forward; // local Z in parent space
        }
    }

    private void Update()
    {
        if (rb != null) return; // physics path handles it

        elapsed += Time.deltaTime;
        transform.localPosition = startPosition + moveAxis * CurrentDisplacement();
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        elapsed += Time.fixedDeltaTime;
        rb.MovePosition(startPosition + moveAxis * CurrentDisplacement());
    }

    // sin(0) = 0, so the object begins exactly at the midpoint.
    private float CurrentDisplacement()
    {
        return Mathf.Sin(elapsed * speed * 2f * Mathf.PI) * offset;
    }

    // Shows the movement range in the Scene view.
    private void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying && rb != null ? startPosition
                       : Application.isPlaying && transform.parent != null ? transform.parent.TransformPoint(startPosition)
                       : Application.isPlaying ? startPosition
                       : transform.position;
        Vector3 axis = Application.isPlaying && rb == null && transform.parent != null
                       ? transform.parent.TransformDirection(moveAxis)
                       : Application.isPlaying ? moveAxis
                       : transform.forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(center - axis * offset, center + axis * offset);
        Gizmos.DrawWireSphere(center - axis * offset, 0.1f);
        Gizmos.DrawWireSphere(center + axis * offset, 0.1f);
    }
}
