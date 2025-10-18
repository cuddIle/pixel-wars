
using Unity.Mathematics;
using UnityEngine;

enum EnemyState
{
    Idle,
    Chasing,
    Attacking,
    Hit,
    Die
}

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackCooldown = 1f;

    [SerializeField] private float attackRange = 1f;
    [SerializeField] private float lineOfSightLength = 3f;

    private Rigidbody2D rb;
    private Animator animator;
    private Transform playerTransform;
    private float lastAttackTime;
    private bool canAttack => Time.time - lastAttackTime >= attackCooldown;
    private EnemyState currentState = EnemyState.Idle;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        SelectState();
        HandleState();
    }

    private void HandleState()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        switch (currentState)
        {
            case EnemyState.Idle:
                animator.Play("Idle");
                break;
            case EnemyState.Chasing:
                MoveTowardsPlayer();
                animator.Play("Run");
                break;
            case EnemyState.Attacking:
                Attack();
                break;
        }
    }

    private void SelectState()
    {
        if (playerTransform != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);
            if (distanceToPlayer < attackRange)
            {
                currentState = EnemyState.Attacking;
            }
            else if (distanceToPlayer < lineOfSightLength)
            {
                currentState = EnemyState.Chasing;
            }
            else
            {
                currentState = EnemyState.Idle;
            }
        }
        else
        {
            currentState = EnemyState.Idle;
        }
    }

    private void MoveTowardsPlayer()
    {
        if (playerTransform != null)
        {
            Vector2 direction = (playerTransform.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);
            
            if (rb.linearVelocity.x > 0)
                transform.localScale = new Vector3(-math.abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            else if (rb.linearVelocity.x < 0)
                transform.localScale = new Vector3(math.abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Health playerHealth = collision.gameObject.GetComponent<Health>();
        if (playerHealth != null)
        {
            playerHealth.DealDamage(damage);
        }
    }

    private void Attack()
    {
        if (canAttack && playerTransform != null)
        {
            animator.Play("Attack");
            lastAttackTime = Time.time;
        }
    }

}