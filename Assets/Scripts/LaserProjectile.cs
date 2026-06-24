using UnityEngine;

public class LaserProjectile : MonoBehaviour
{
    public float speed = 10f;
    public float maxDistance = 10f;
    private Vector2 direction;
    private Vector2 startPos;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);

        // Destroy after traveling too far
        if (Vector2.Distance(startPos, transform.position) >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Laser hit player!");

            // ✅ Call RespawnController to respawn the player
            if (RespawnController.Instance != null)
                RespawnController.Instance.RespawnPlayer();

            // Destroy the laser after hit
            Destroy(gameObject);
        }
    }
}
