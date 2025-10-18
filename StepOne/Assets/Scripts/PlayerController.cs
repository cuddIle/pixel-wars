using NUnit.Framework;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR;

enum PlayerState
    {
        Idle,
        Running,
        Jumping,
        Falling,
        Attacking,
        Upward,
    }

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float attackUpForce = 10f;
    [SerializeField] private float attackDownForce = 10f;
    [SerializeField] private int damage = 1;

    [SerializeField] private ContactFilter2D contactFilter;
    [SerializeField] private Collider2D characterCollider;

    [SerializeField] private GameObject fireBallPrefab;
    [SerializeField] private GameObject fireLinePrefab;

    private float groundCheckDistance = 0.1f;
    private float attackDuration = 0.5f;

    private PlayerState currentState = PlayerState.Idle;
    private bool isGrounded;
    private bool attackLock;
    private bool IsAttacking;
    private bool downwardAttack;

    private Rigidbody2D rb;
    private InputManager inputManager;
    private Animator animator;
    private RaycastHit2D[] groundHits = new RaycastHit2D[1];


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inputManager = GetComponent<InputManager>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        CheckGrounded();
        SelectState();
        HandleState();
        HandleMovement();
    }

    private void HandleState()
    {

        switch (currentState)
        {
            case PlayerState.Idle:
                animator.Play("Idle");
                break;

            case PlayerState.Running:
                animator.Play("Run");
                break;
            case PlayerState.Upward:
                animator.Play("Jump");
                break;

            case PlayerState.Jumping:
                animator.Play("Jump");
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                break;

            case PlayerState.Falling:
                animator.Play("Fall");
                break;

            case PlayerState.Attacking:
                if (isGrounded && downwardAttack)
                {
                    downwardAttack = false;
                    IsAttacking = false;
                }

                if (IsAttacking) break;

                if (inputManager.BasicAttackTriggered)
                {
                    if (inputManager.MoveInput.y > 0)
                    {
                        animator.Play("UpwardAttack");
                        rb.linearVelocity = new Vector2(rb.linearVelocity.x, attackUpForce);
                        StartCoroutine(SetAttackingFalseAfterDelay(attackDuration));

                    }
                    else if (inputManager.MoveInput.y < 0)
                    {
                        animator.Play("DownwardAttack");
                        rb.linearVelocity = new Vector2(rb.linearVelocity.x, -attackDownForce);
                        downwardAttack = true;
                    }
                    else
                    {
                        animator.Play("BasicAttack");
                        StartCoroutine(SetAttackingFalseAfterDelay(attackDuration));
                    }
                }
                IsAttacking = true;
                break;
        }
    }

    private void SelectState()
    {
        if ((inputManager.isAttackTriggered || IsAttacking) && !attackLock)
            currentState = PlayerState.Attacking;
        else if (inputManager.JumpHeld && isGrounded)
            currentState = PlayerState.Jumping;
        else if (rb.linearVelocity.y > 0)
            currentState = PlayerState.Upward;
        else if (rb.linearVelocity.y < 0)
            currentState = PlayerState.Falling;
        else if (inputManager.MoveInput.x != 0 && isGrounded)
            currentState = PlayerState.Running;
        else
            currentState = PlayerState.Idle;
    }

    private void HandleMovement()
    {
        Vector2 moveInput = inputManager.MoveInput;

        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);

        if (rb.linearVelocity.x > 0)
            transform.localScale = new Vector3(math.abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (rb.linearVelocity.x < 0)
            transform.localScale = new Vector3(-math.abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

    private void CheckGrounded()
    {
        isGrounded = characterCollider.Cast(Vector2.down, contactFilter, groundHits, groundCheckDistance) > 0;
        if (isGrounded)
            attackLock = false;
    }

    private System.Collections.IEnumerator SetAttackingFalseAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        attackLock = true;
        IsAttacking = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject enemy = collision.gameObject;
        Health enemyHealth = collision.GetComponent<Health>();
        if (enemyHealth == null) return;

        enemyHealth.DealDamage(damage);
        Debug.Log("Dealt " + damage + " damage to 1" + enemy.name);
    }
    // private void SpawnFireball()
    // {
    //     Vector3 spawnPosition = transform.position + new Vector3(transform.localScale.x * 1f, 0.5f, 0);
    //     GameObject fireball = Instantiate(fireBallPrefab, spawnPosition, Quaternion.identity);
    //     Rigidbody2D fireballRb = fireball.GetComponent<Rigidbody2D>();
    //     float fireballSpeed = 10f;
    //     fireballRb.linearVelocity = new Vector2(fireballSpeed, 0);
    // }

    // private void SpawnFireline()
    // {
    //     Vector3 spawnPosition = transform.position + new Vector3(2f, 0.5f, 0);
    //     GameObject fireline = Instantiate(fireLinePrefab, spawnPosition, Quaternion.identity);
    //     Animator firelineAnimator = fireline.GetComponent<Animator>();
    //     firelineAnimator.Play("FireLineSpell");
    // }

}