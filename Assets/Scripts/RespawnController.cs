using UnityEngine;
using System.Collections;

public class RespawnController : MonoBehaviour
{
    public static RespawnController Instance;

    [Header("Respawn Settings")]
    public Transform respawnPoint;
    public float fallThreshold = -10f;
    public float respawnDelay = .15f; // 🕒 delay before respawning

    private Transform player;
    private SpriteRenderer playerRenderer;
    private bool isRespawning = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerRenderer = player.GetComponent<SpriteRenderer>();

        if (respawnPoint == null)
            respawnPoint = player;
    }

    private void Update()
    {
        if (!isRespawning && player.position.y < fallThreshold)
        {
            StartCoroutine(SmoothRespawn());
        }
    }

    public void RespawnPlayer()
    {
        if (!isRespawning)
            StartCoroutine(SmoothRespawn());
    }

    private IEnumerator SmoothRespawn()
    {
        isRespawning = true;

        // Optional: Disable player control
        PlayerController controller = player.GetComponent<PlayerController>();
        if (controller != null) controller.enabled = false;

        // Fade out player
        if (playerRenderer != null)
        {
            for (float t = 0; t < 1; t += Time.deltaTime * 2f)
            {
                Color c = playerRenderer.color;
                c.a = Mathf.Lerp(1, 0, t);
                playerRenderer.color = c;
                yield return null;
            }
        }

        // Wait before respawning
        yield return new WaitForSeconds(respawnDelay);

        // Move to checkpoint
        player.position = respawnPoint.position;

        // Reset velocity
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.velocity = Vector2.zero;

        // Fade in player
        if (playerRenderer != null)
        {
            for (float t = 0; t < 1; t += Time.deltaTime * 1f)
            {
                Color c = playerRenderer.color;
                c.a = Mathf.Lerp(0, 1, t);
                playerRenderer.color = c;
                yield return null;
            }
        }

        // Re-enable player control
        if (controller != null) controller.enabled = true;

        Debug.Log("Player smoothly respawned at " + respawnPoint.position);
        isRespawning = false;
    }

    public void UpdateCheckpoint(Transform newCheckpoint)
    {
        respawnPoint = newCheckpoint;
        Debug.Log("Checkpoint updated to: " + respawnPoint.position);
    }

    public Vector3 GetLastCheckpointPosition()
    {
        return respawnPoint.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            RespawnPlayer();
        }
    }
}
