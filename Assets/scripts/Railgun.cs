using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Railgun : MonoBehaviour
{
    [Header("Settings")]
    public float damage = 10f;
    public float range = 20f;
    public float beamDuration = 0.2f;

    [Header("References")]
    public LineRenderer lineRenderer;

    public void Fire()
    {
        // 1. Calculate the end of the beam
        Vector2 beamStart = transform.position;
        Vector2 beamEnd = beamStart + (Vector2)transform.up * range;

        // 2. PIERCING DAMAGE: Find every enemy in a line
        // RaycastAll returns an array of EVERYTHING it hit
        RaycastHit2D[] hits = Physics2D.RaycastAll(beamStart, transform.up, range);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider.CompareTag("Enemy"))
            {
                Enemy enemy = hit.collider.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }
        }

        // 3. Start the visual beam
        StartCoroutine(ShowBeam(beamStart, beamEnd));
    }

    IEnumerator ShowBeam(Vector2 start, Vector2 end)
    {
        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);

        float timer = 0;
        while (timer < beamDuration)
        {
            timer += Time.deltaTime;
            
            // Fade the width of the beam out over time
            float width = Mathf.Lerp(0.3f, 0f, timer / beamDuration);
            lineRenderer.startWidth = width;
            lineRenderer.endWidth = width;

            yield return null;
        }

        lineRenderer.enabled = false;
    }
}