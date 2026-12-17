using UnityEngine;
using UnityEngine.AI;

public class EnemyFollow : MonoBehaviour
{
    public Transform target;
    public Animator animator;

    public float attackRange = 2f;      // slightly larger than the agent's Stopping Distance
    public float attackCooldown = 1.5f; // seconds between jabs

    public Collider handHitbox;         // the sphere collider on the hand
    public EnemyHitbox hitboxScript;    // the EnemyHitbox script on the hand

    private NavMeshAgent agent;
    private float nextAttackTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (target == null)
            target = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, target.position);

        agent.SetDestination(target.position);
        animator.SetFloat("Speed", agent.velocity.magnitude);

        // Face the player when in range
        if (distance <= attackRange)
        {
            Vector3 look = target.position - transform.position;
            look.y = 0;
            if (look != Vector3.zero)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 10f * Time.deltaTime);
        }

        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            animator.SetTrigger("Jab");
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    // Called by Animation Events on the jab clip
    public void EnableHitbox()
    {
        hitboxScript.ResetHit();
        handHitbox.enabled = true;
    }

    public void DisableHitbox()
    {
        handHitbox.enabled = false;
    }
}