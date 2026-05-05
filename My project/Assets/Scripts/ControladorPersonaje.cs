using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControladorPersonaje : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 8f;

    [Header("Salto")]
    public float jumpForce = 12f;

    [Header("Dash")]
    public float dashForce = 20f;
    public float dashTime = 0.2f;
    private bool isDashing;
    private float dashTimer;

    [Header("Wall Jump")]
    public float wallJumpForceX = 8f;
    public float wallJumpForceY = 12f;

    [Header("Detecciones")]
    public Transform groundCheck;
    public float groundRadius = 0.2f;
    public LayerMask groundLayer;

    public Transform wallCheck;
    public float wallRadius = 0.2f;
    public LayerMask wallLayer;

    private Rigidbody2D rb;

    private Vector2 moveInput;
    private bool jumpPressed;
    private bool dashPressed;

    private bool isGrounded;
    private bool isTouchingWall;
    private bool facingRight = true;

    [Header("Ajustes de Salto Variable")]
    public float buttonReleaseJumpCut = 0.5f; // Multiplicador de velocidad al soltar
    private bool isJumping;

    [Header("Ajustes Wall Jump")]
    private float wallJumpCounter;
    public float wallJumpTime = 0.2f; // Tiempo que pierde el control tras saltar de pared

    private bool jumpCanceled; // Para el salto variable

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // INPUT SYSTEM EVENTS
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    // MODIFICACIÓN EN ONJUMP
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            jumpPressed = true;
            jumpCanceled = false;
            Debug.Log("Salto iniciado"); // Ver en consola
        }

        if (context.canceled)
        {
            jumpCanceled = true;
            Debug.Log("Botón soltado"); // Si esto no sale, el Input System está mal configurado
        }
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.started)
            dashPressed = true;
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
        isTouchingWall = Physics2D.OverlapCircle(wallCheck.position, wallRadius, wallLayer);

        // Salto Normal
        if (jumpPressed && isGrounded && !isDashing)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isJumping = true;
            jumpPressed = false; // Consumimos el input aquí
        }

        // Wall Jump
        if (jumpPressed && isTouchingWall && !isGrounded)
        {
            float dir = facingRight ? -1 : 1;
            wallJumpCounter = wallJumpTime;
            rb.linearVelocity = new Vector2(dir * wallJumpForceX, wallJumpForceY);
            if ((dir > 0 && !facingRight) || (dir < 0 && facingRight)) Flip();

            isJumping = true; // El wall jump también es un salto
            jumpPressed = false;
        }

        // SALTO VARIABLE (Lógica mejorada)
        // Si detectamos que se soltó el botón (jumpCanceled) y el personaje aún está subiendo
        if (jumpCanceled && isJumping)
        {
            if (rb.linearVelocity.y > 0)
            {
                // Reducimos la velocidad actual por el factor de corte
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * buttonReleaseJumpCut);
            }
            isJumping = false; // Ya aplicamos el corte, no lo hacemos más veces
        }

        if (isGrounded && rb.linearVelocity.y <= 0)
        {
            isJumping = false;
        }
        jumpPressed = false;
        {
            // Detectar suelo
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

            // Detectar pared
            isTouchingWall = Physics2D.OverlapCircle(wallCheck.position, wallRadius, wallLayer);

            // Salto
            if (jumpPressed && isGrounded && !isDashing)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }

            // Wall Jump
            if (jumpPressed && isTouchingWall && !isGrounded)
            {
                float dir = facingRight ? -1 : 1;
                rb.linearVelocity = Vector2.zero;
                rb.AddForce(new Vector2(dir * wallJumpForceX, wallJumpForceY), ForceMode2D.Impulse);
            }

            // Dash
            if (dashPressed && !isDashing)
            {
                isDashing = true;
                dashTimer = dashTime;

                float dir = facingRight ? 1 : -1;
                rb.linearVelocity = new Vector2(dir * dashForce, 0);
            }

            jumpPressed = false;
            dashPressed = false;

            // Girar personaje
            if (moveInput.x > 0 && !facingRight)
                Flip();
            else if (moveInput.x < 0 && facingRight)
                Flip();
        }
    }
        void FixedUpdate()
        {
            if (!isDashing)
            {
                // Solo permitimos movernos si no estamos en el pequeño cooldown del wall jump
                if (wallJumpCounter <= 0)
                {
                    rb.linearVelocity = new Vector2(moveInput.x * speed, rb.linearVelocity.y);
                }
                else
                {
                    wallJumpCounter -= Time.fixedDeltaTime;
                }
            }

            if (isDashing)
            {
                dashTimer -= Time.fixedDeltaTime;
                if (dashTimer <= 0)
                {
                    isDashing = false;
                }
            }
        }

        void Flip()
        {
            facingRight = !facingRight;
            transform.localScale = new Vector3(facingRight ? 1 : -1, 1, 1);
        }
    }
