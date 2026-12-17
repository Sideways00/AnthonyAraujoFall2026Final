using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AoEAttack : MonoBehaviour
{
    [Header("Input")]
    public KeyCode attackKey = KeyCode.Q;

    [Header("Attack")]
    public float radius = 6f;
    public int damage = 25;
    public float cooldown = 10f;
    public LayerMask enemyLayers = ~0;      // ~0 = everything
    public bool startOnCooldown = false;

    [Header("Shockwave Visual")]
    public bool showShockwave = true;
    public Color shockwaveColor = Color.cyan;
    public Material shockwaveMaterial;      // optional; leave empty to use the default material
    public float shockwaveDuration = 0.4f;
    public float groundOffset = 0.05f;      // raise slightly so it doesn't clip into the floor

    [Header("Optional")]
    public GameObject effectPrefab;         // optional particle prefab, safe to leave empty

    private float nextUseTime = 0f;

    // Read these from a UI script for a cooldown bar or timer
    public float CooldownRemaining => Mathf.Max(0f, nextUseTime - Time.time);
    public float CooldownPercent => Mathf.Clamp01(CooldownRemaining / cooldown);
    public bool IsReady => Time.time >= nextUseTime;

    void Start()
    {
        if (startOnCooldown)
            nextUseTime = Time.time + cooldown;
    }

    void Update()
    {
        if (!Input.GetKeyDown(attackKey)) return;

        if (IsReady)
        {
            DoAoE();
            nextUseTime = Time.time + cooldown;
        }
        else
        {
            Debug.Log("AoE ready in " + CooldownRemaining.ToString("F1") + "s");
        }
    }

    void DoAoE()
    {
        Vector3 center = transform.position + Vector3.up;

        // Damage everything in range, once per enemy
        Collider[] hits = Physics.OverlapSphere(center, radius, enemyLayers);
        HashSet<EnemyHealth> alreadyHit = new HashSet<EnemyHealth>();

        foreach (Collider col in hits)
        {
            EnemyHealth enemy = col.GetComponentInParent<EnemyHealth>();
            if (enemy == null) continue;
            if (!alreadyHit.Add(enemy)) continue;

            enemy.TakeDamage(damage);
        }

        // Visuals
        if (showShockwave)
            StartCoroutine(Shockwave());

        if (effectPrefab != null)
        {
            GameObject fx = Instantiate(effectPrefab, center, Quaternion.identity);
            Destroy(fx, 3f);
        }
    }

    IEnumerator Shockwave()
    {
        GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(disc.GetComponent<Collider>());   // purely visual, must not block anything

        Renderer rend = disc.GetComponent<Renderer>();
        if (shockwaveMaterial != null)
            rend.material = shockwaveMaterial;
        rend.material.color = shockwaveColor;
        rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        disc.transform.position = transform.position + Vector3.up * groundOffset;

        float t = 0f;
        while (t < shockwaveDuration)
        {
            t += Time.deltaTime;
            float p = t / shockwaveDuration;
            float size = Mathf.Lerp(0.5f, radius * 2f, p);

            disc.transform.position = transform.position + Vector3.up * groundOffset;
            disc.transform.localScale = new Vector3(size, 0.02f, size);
            yield return null;
        }

        Destroy(disc);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.up, radius);
    }
}