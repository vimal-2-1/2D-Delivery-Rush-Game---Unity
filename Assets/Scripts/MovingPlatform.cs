using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    [Header("Platform Options")]
    public bool loop = true;       // should the platform move back and forth forever
    public bool moveOnStart = true; // should it start moving automatically

    private Vector3 targetPoint;
    private bool movingToB = true;
    private bool isMoving;

    private void Start()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogWarning("⚠️ Missing pointA or pointB on " + gameObject.name);
            enabled = false;
            return;
        }

        targetPoint = pointB.position;
        isMoving = moveOnStart;
    }

    private void Update()
    {
        if (!isMoving) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPoint, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPoint) < 0.05f)
        {
            if (movingToB)
                targetPoint = pointA.position;
            else
                targetPoint = pointB.position;

            movingToB = !movingToB;

            if (!loop)
                isMoving = false;
        }
    }

    // Optional: Player sticks to platform when standing
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.transform.SetParent(transform);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.transform.SetParent(null);
    }

}
