using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 3f;
    public float health = 3f;
    
    protected Transform _player;

    void Start()
    {
        // Find the player by searching for the object with the PlayerController script
        GameObject playerObj = GameObject.FindObjectOfType<PlayerController>().gameObject;
        if (playerObj != null)
        {
            _player = playerObj.transform;
        }
    }

    void Update()
    {
        if (_player != null)
        {
            // 1. Calculate the direction to the player
            Vector2 lookDir = _player.position - transform.position;

            // 2. Handle Rotation (Face the player)
            // Note: I used -90f here assuming your sprite faces UP. 
            // If it faces DOWN, use +90f. If it faces RIGHT, use 0f.
            float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0, 0, angle);

            // 3. Move forward (transform.up is the direction the enemy's nose is pointing)
            transform.Translate(Vector2.up * speed * Time.deltaTime);
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Tell the WaveManager one less enemy is on the field
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.EnemyDied();
        }

        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the thing we touched is the Player
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1);
            
                // Optional: Should the enemy die when it hits the player?
                // If yes, uncomment the line below:
                // Die(); 
            }
        }
    }
}