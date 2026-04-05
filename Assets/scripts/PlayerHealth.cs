using UnityEngine;
using System.Collections;
using UnityEngine.UI; // IMPORTANT: Required for Slider

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int _currentHealth;

    [Header("UI Reference")]
    public Slider healthSlider; // Drag your HealthBar here

    [Header("I-Frames")]
    public float invincibilityDuration = 1.5f;
    private bool _isInvincible = false;
    private SpriteRenderer _sprite;

    void Awake()
    {
        _currentHealth = maxHealth;
        _sprite = GetComponent<SpriteRenderer>();
        
        // Initialize the slider
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = maxHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        if (_isInvincible) return;

        _currentHealth -= damage;
        SoundManager.Instance.PlaySound(SoundManager.Instance.playerHurt);
        
        // Update the UI Slider
        if (healthSlider != null)
        {
            healthSlider.value = _currentHealth;
        }

        if (_currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvincibilityRoutine());
        }
    }

    // This handles a Health Upgrade if you add one later
    public void IncreaseMaxHealth(int amount)
    {
        maxHealth += amount;
        _currentHealth += amount;
        
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = _currentHealth;
        }
    }

    private IEnumerator InvincibilityRoutine()
    {
        _isInvincible = true;
        
        // Flicker effect: turns sprite on and off
        float timer = 0;
        while (timer < invincibilityDuration)
        {
            _sprite.enabled = !_sprite.enabled; // Toggle visibility
            yield return new WaitForSeconds(0.1f); // Speed of flicker
            timer += 0.1f;
        }

        _sprite.enabled = true; // Ensure sprite is visible at the end
        _isInvincible = false;
    }

    void Die()
    {
        Debug.Log("Player Died!");
    
        // Tell the GameManager to show the end screen
        if (GameManager.Instance != null)
        {
            GameManager.Instance.EndGame();
        }

        // Instead of destroying the player, we just disable the visuals/controls
        // so the camera doesn't break.
        gameObject.SetActive(false);
    }
}