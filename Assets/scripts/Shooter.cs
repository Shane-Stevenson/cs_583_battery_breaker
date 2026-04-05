using UnityEngine;

public class EnemyShooter : Enemy // Inherits from your base Enemy script
{
    [Header("Ranged Settings")]
    public float stopDistance = 6f;
    public float fireRate = 2f;
    public GameObject bulletPrefab;
    public Transform firePoint;

    private float _nextFireTime;

    void Update()
    {
        if (_player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, _player.position);

        // 1. Handle Rotation (Face Player)
        Vector2 lookDir = _player.position - transform.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // 2. Handle Movement (Stop when in range)
        if (distanceToPlayer > stopDistance)
        {
            transform.Translate(Vector2.up * speed * Time.deltaTime);
        }

        // 3. Handle Shooting
        if (Time.time >= _nextFireTime)
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            _nextFireTime = Time.time + fireRate;
        }
    }
}