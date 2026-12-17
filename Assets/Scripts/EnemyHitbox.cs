using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    public int damage = 10;
    private bool hasHit = false;

    public void ResetHit() { hasHit = false; }

    void OnTriggerEnter(Collider other) { TryHit(other); }
    void OnTriggerStay(Collider other) { TryHit(other); }

    void TryHit(Collider other)
    {
        if (hasHit) return;

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null) return;

        health.TakeDamage(damage);
        hasHit = true;
    }
}