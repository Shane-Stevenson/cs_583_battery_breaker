using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 15f;
    public float lifeTime = 3f;
    public float damage = 1f;

    void Start()
    {
        // Set the speed immediately on spawn
        GetComponent<Rigidbody2D>().linearVelocity = transform.up * speed;
        
        // Cleanup after lifeTime seconds
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Only trigger if we hit an Enemy
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
            
            // 2. Destroy the bullet after it deals damage
            Destroy(gameObject);
        }
        
        // Optional: Destroy if it hits a wall
        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}