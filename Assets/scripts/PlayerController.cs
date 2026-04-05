using UnityEngine;
using UnityEngine.InputSystem; 

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 7f;
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;
    private bool _isDashing;

    [Header("Combat Settings")]
    public GameObject bulletPrefab;      // Basic
    public GameObject strongBulletPrefab; // Right Click (1 Energy)
    public GameObject bombPrefab;         // Q (3 Energy)
    public Transform firePoint; 
    public float bulletDamage = 1f;
    public float fireRate = 0.25f; 
    private float _nextFireTime;

    private Rigidbody2D rb;
    private Camera mainCam;
    private EnergySystem _energy; // Reference to our new system
    
    private Vector2 _moveInput;
    private Vector2 _mousePos;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;
        _energy = GetComponent<EnergySystem>(); // Finds the script on the same object
    }

    void Update()
    {
        if (_isDashing) return; // Don't allow shooting/turning while dashing

        // 1. Movement Input
        float moveX = 0; float moveY = 0;
        if (Keyboard.current.wKey.isPressed) moveY = 1;
        if (Keyboard.current.sKey.isPressed) moveY = -1;
        if (Keyboard.current.aKey.isPressed) moveX = -1;
        if (Keyboard.current.dKey.isPressed) moveX = 1;
        _moveInput = new Vector2(moveX, moveY);

        // 2. Mouse Position
        Vector2 mousePixelPos = Mouse.current.position.ReadValue();
        _mousePos = mainCam.ScreenToWorldPoint(mousePixelPos);

        // --- COMBAT LOGIC ---

        // Basic Attack (Left Click) - 0 Energy
        if (Mouse.current.leftButton.isPressed && Time.time >= _nextFireTime)
        {
            Shoot(bulletPrefab);
            _nextFireTime = Time.time + fireRate;
        }

        // Stronger Weapon (Right Click) - 1 Energy
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            if (_energy.UseEnergy(1)) Shoot(strongBulletPrefab);
        }

        // Dash (Left Shift) - 1 Energy (or 0, per your doc balance)
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && !_isDashing)
        {
            // CHECK ENERGY HERE: Change '1' to '0' if you want Dash to be free
            if (_energy.UseEnergy(1)) 
            {
                StartCoroutine(DashRoutine());
            }
            else 
            {
                Debug.Log("Not enough energy to dash!");
            }
        }

        // Railgun (Space) - 2 Energy
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (_energy.UseEnergy(2)) FireRailgun();
        }

        // Bomb (Q) - 3 Energy
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (_energy.UseEnergy(3)) DropBomb();
        }
    }

void Shoot(GameObject prefab)
{
    if (prefab != null && firePoint != null)
    {
        GameObject bullet = Instantiate(prefab, firePoint.position, firePoint.rotation);
        
        // --- NEW: Tell the bullet how much damage to do ---
        Projectile proj = bullet.GetComponent<Projectile>();
        if (proj != null)
        {
            // If it's the strong bullet, maybe it does 3x your current base damage
            if (prefab == strongBulletPrefab) {
                SoundManager.Instance.PlaySound(SoundManager.Instance.shootStrong);
                proj.damage = bulletDamage * 3f;
            }
            else {
                proj.damage = bulletDamage;
                SoundManager.Instance.PlaySound(SoundManager.Instance.shootBasic);
            }
        }

        // Add recoil for strong bullet
        if (prefab == strongBulletPrefab)
        {
            rb.AddForce(-transform.up * 15f, ForceMode2D.Impulse);
        }
    }
}

    void FireRailgun()
    {
        // Find the Railgun script on our firePoint and trigger it
        Railgun railgun = firePoint.GetComponent<Railgun>();
        if (railgun != null)
        {
            SoundManager.Instance.PlaySound(SoundManager.Instance.railgun);
            railgun.Fire();
        }
    }

    void DropBomb()
    {
        if (bombPrefab != null)
        {
            SoundManager.Instance.PlaySound(SoundManager.Instance.bomb);
            Instantiate(bombPrefab, transform.position, Quaternion.identity);
        }
    }

    private System.Collections.IEnumerator DashRoutine()
    {
        _isDashing = true;
        // Dash in the direction the player is currently moving
        Vector2 dashDir = _moveInput.normalized;
        if (dashDir == Vector2.zero) dashDir = transform.up; // Dash forward if standing still

        SoundManager.Instance.PlaySound(SoundManager.Instance.dash);

        rb.linearVelocity = dashDir * dashSpeed;
        yield return new WaitForSeconds(dashDuration);
        
        rb.linearVelocity = Vector2.zero;
        _isDashing = false;
    }

    void FixedUpdate()
    {
        if (_isDashing) return;

        // --- NEW MOVEMENT LOGIC ---
        // Instead of MovePosition, we set velocity. 
        // This allows AddForce (Recoil) to actually work.
        rb.linearVelocity = _moveInput.normalized * moveSpeed;

        // Handle Rotation (This stays the same)
        Vector2 lookDir = _mousePos - rb.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = angle;
    }
}