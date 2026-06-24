using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(HingeJoint2D))]
public class PendulumPhysics : MonoBehaviour
{
    [Header("Swing Settings")]
    [Tooltip("Angular speed in degrees per second (constant).")]
    public float swingSpeed = 120f;

    [Tooltip("Max angle from center (degrees).")]
    public float maxAngle = 45f;

    [Tooltip("If true, freeze X position in Rigidbody2D constraints for stability.")]
    public bool freezeXPosition = true;

    private Rigidbody2D rb;
    private HingeJoint2D hinge;
    private int direction = 1; // 1 => CW (positive angularVelocity), -1 => CCW

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        hinge = GetComponent<HingeJoint2D>();

        // Ensure motor is OFF
        hinge.useMotor = false;

        // (Optional) freeze X so the pendulum doesn't drift horizontally
       // if (freezeXPosition)
       //     rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
      //  else
        //    rb.constraints = RigidbodyConstraints2D.None;

        // We will control angularVelocity directly; unfreeze rotation so hinge can rotate
        rb.constraints &= ~RigidbodyConstraints2D.FreezeRotation;

        // Give an initial angular velocity so it starts moving
        rb.angularVelocity = direction * swingSpeed;
    }

    void Update()
    {
        // Read local Z rotation and normalize to [-180, 180]
        float z = transform.localEulerAngles.z;
        if (z > 180f) z -= 360f;

        // If we've passed maxAngle on the positive side, reverse
        if (z >= maxAngle && direction == 1)
        {
            ReverseDirection();
        }
        // If passed negative maxAngle, reverse
        else if (z <= -maxAngle && direction == -1)
        {
            ReverseDirection();
        }

        // Ensure angular velocity stays at the constant speed (in case physics changed it)
        float desiredAngularVelocity = direction * Mathf.Abs(swingSpeed);
        if (!Mathf.Approximately(rb.angularVelocity, desiredAngularVelocity))
        {
            rb.angularVelocity = desiredAngularVelocity;
        }
    }

    // Reverse direction smoothly (reset angular velocity and flip sign)
    private void ReverseDirection()
    {
        direction *= -1;
        rb.angularVelocity = direction * Mathf.Abs(swingSpeed);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            if (RespawnController.Instance != null)
                RespawnController.Instance.RespawnPlayer();
        }
    }
}
