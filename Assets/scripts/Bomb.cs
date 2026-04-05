using UnityEngine;
using System.Collections;

public class Bomb : MonoBehaviour
{
    [Header("Combat Settings")]
    public float explosionRadius = 6f;
    public float explosionDamage = 20f;
    public float knockbackForce = 15f;

    [Header("Visual Settings")]
    public float visualDuration = 0.3f;
    public SpriteRenderer blastSprite; // Assign the Sprite child here

    void Start()
    {
        // 1. Do the logic immediately (Damage + Knockback)
        Explode();

        // 2. Start the visual expansion and fade out
        StartCoroutine(BlastVisualRoutine());
    }

    void Explode()
    {
        // Find every object with a collider inside the explosion circle
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (Collider2D hit in hits)
        {
            // Only affect objects tagged "Enemy"
            if (hit.CompareTag("Enemy"))
            {
                // --- DEAL DAMAGE ---
                Enemy enemy = hit.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(explosionDamage);
                }

                // --- APPLY KNOCKBACK ---
                Rigidbody2D enemyRb = hit.GetComponent<Rigidbody2D>();
                if (enemyRb != null)
                {
                    // Calculate direction: from Bomb center to Enemy position
                    Vector2 knockbackDir = (hit.transform.position - transform.position).normalized;
                    
                    // Reset their current velocity so the blast feels consistent
                    enemyRb.linearVelocity = Vector2.zero; 
                    
                    // Apply the force
                    enemyRb.AddForce(knockbackDir * knockbackForce, ForceMode2D.Impulse);
                }
            }
        }

        Debug.Log("Instant Bomb Exploded!");
    }

    IEnumerator BlastVisualRoutine()
    {
        float timer = 0;
        
        // Start tiny, end at the size of the explosion radius
        Vector3 startScale = Vector3.zero;
        Vector3 endScale = new Vector3(explosionRadius * 2, explosionRadius * 2, 1);

        // Fade from current color to transparent
        Color startColor = blastSprite.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0);

        while (timer < visualDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / visualDuration;

            // Expand the circle
            transform.localScale = Vector3.Lerp(startScale, endScale, progress);
            
            // Fade out the sprite
            blastSprite.color = Color.Lerp(startColor, endColor, progress);

            yield return null;
        }

        // Clean up the object once the visual is finished
        Destroy(gameObject);
    }

    // This lets you see the explosion size in the Scene View while building
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}