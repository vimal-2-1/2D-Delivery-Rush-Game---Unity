using UnityEngine;

public class LaserShooter : MonoBehaviour
{
    public GameObject laserPrefab;
    public Transform firePoint;
    public float fireInterval = 2f;
    public bool faceRight = true;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= fireInterval)
        {
            Fire();
            timer = 0f;
        }
    }

    private void Fire()
    {
        if (laserPrefab == null || firePoint == null)
        {
            Debug.LogError("LaserShooter missing prefab or fire point!");
            return;
        }

        GameObject laser = Instantiate(laserPrefab, firePoint.position, Quaternion.identity);
        Vector2 shootDir = faceRight ? Vector2.right : Vector2.left;

        LaserProjectile lp = laser.GetComponent<LaserProjectile>();
        if (lp != null)
        {
            lp.SetDirection(shootDir);
        }
    }
}
