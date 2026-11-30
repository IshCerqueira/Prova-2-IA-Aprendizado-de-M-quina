using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector2 movementDirection;
    
    public Vector2 CurrentDirection { get { return movementDirection; } }
    public Vector2 CurrentVelocity { get { return movementDirection * speed; } }
    public float MaxSpeed { get { return speed; } }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        movementDirection = Vector2.zero;

        Moving();

        // Verifica se o jogador está andando
        bool isWalking = movementDirection != Vector2.zero;

        // Atualiza a animação
        animator.SetBool("IsWalking", isWalking);
    }

    private void FixedUpdate()
    {
        if (movementDirection != Vector2.zero)
        {
            rb.MovePosition(
                rb.position +
                movementDirection * speed * Time.fixedDeltaTime
            );
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        rb.linearVelocity = Vector2.zero;
    }

    public void Moving()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            movementDirection.x = -1;
            spriteRenderer.flipX = true;
        }

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
          
        {
            movementDirection.x = 1;
            spriteRenderer.flipX = false;
        }

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
        {
            movementDirection.y = 1;
        }

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
        {
            movementDirection.y = -1;
        }

        movementDirection = movementDirection.normalized;
    }
}