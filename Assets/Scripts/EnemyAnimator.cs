using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    public Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator.SetBool("isRunning", true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
