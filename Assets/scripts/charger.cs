using UnityEngine;
using System.Collections;

public class EnemyCharger : Enemy 
{
    [Header("Charge Settings")]
    public float chargeSpeed = 15f;
    public float chargeTriggerDistance = 4f;
    public float windUpTime = 0.5f;
    
    private bool _isCharging = false;

    void Update()
    {
        if (_player == null || _isCharging) return;

        float distance = Vector2.Distance(transform.position, _player.position);

        // Face player
        Vector2 lookDir = _player.position - transform.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        if (distance <= chargeTriggerDistance)
        {
            StartCoroutine(ChargeRoutine());
        }
        else
        {
            // Normal slow movement
            transform.Translate(Vector2.up * speed * Time.deltaTime);
        }
    }

    IEnumerator ChargeRoutine()
    {
        _isCharging = true;

        // Visual cue: Flash red or stay still for a moment
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Color oldColor = sr.color;
        sr.color = Color.red;
        
        yield return new WaitForSeconds(windUpTime);

        // Rush forward for a short duration
        float chargeTimer = 0.4f;
        while (chargeTimer > 0)
        {
            transform.Translate(Vector2.up * chargeSpeed * Time.deltaTime);
            chargeTimer -= Time.deltaTime;
            yield return null;
        }

        sr.color = oldColor;
        _isCharging = false;
        
        // Brief pause after charging
        yield return new WaitForSeconds(1f);
    }
}