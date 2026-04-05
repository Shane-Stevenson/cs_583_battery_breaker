using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public float speed = 8f;
    public float lifeTime = 4f;
    public int damage = 1; // Enemy damage is usually an integer (1 pip of health)

    void Start()
    {
        // Set the speed immediately on spawn
        GetComponent<Rigidbody2D>().linearVelocity = transform.up * speed;
        
        // Cleanup after lifeTime seconds
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Only trigger if we hit the Player
        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }

            // 2. Destroy the bullet after hitting the player
            Destroy(gameObject);
        }

        // Optional: Destroy if it hits a wall
        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}