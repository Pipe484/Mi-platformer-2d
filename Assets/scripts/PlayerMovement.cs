using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb2d;
    public float movespeed = 5f;
    float horizontalmovement;
    public float jumpHeight = 5f;
    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.25f, 0.25f);
    public LayerMask groundLayer;
    private float tiempoEmpuje = 0f;
    private bool isGrounded;
    float verticalMovement;

    public float cooldownAtaque = 0.35f;
    private float siguienteAtaque = 0f;
    [Header("Ataque con Arco")]
    public GameObject prefabFlecha;
    public Transform puntoDisparo;
    [Range(0f, 1f)]
    public float elevacionInicial = 0.15f;
    private SpriteRenderer spriteRenderer;

    private Animator animator;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();


    }

    public void Update()
    {
        checkFlip();
        UpdateGroundedState();
        animator.SetFloat("horizontal", math.abs(horizontalmovement));
        animator.SetBool("isgrounded", isGrounded);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (tiempoEmpuje > 0f)
        {
            tiempoEmpuje -= Time.fixedDeltaTime;
            return;
        }
        rb2d.linearVelocity = new Vector2(horizontalmovement * movespeed, rb2d.linearVelocity.y);
    }



    public void Move(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();
        horizontalmovement = input.x;
        verticalMovement = input.y;
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (Time.time < siguienteAtaque) return;
        siguienteAtaque = Time.time + cooldownAtaque;

        // Revisa si W (o Flecha Arriba) está presionada en el momento del clic izquierdo
        bool apuntandoArriba = (Keyboard.current != null &&
            (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed))
            || verticalMovement > 0.5f;

        if (apuntandoArriba)
        {
            animator.SetTrigger("attackUp");
        }
        else
        {
            animator.SetTrigger("attack");
        }
    }


    public void AtaqueArco(InputAction.CallbackContext context)
    {

        if (!context.performed) return;

        if (Time.time < siguienteAtaque) return;
        siguienteAtaque = Time.time + cooldownAtaque;

        if (animator != null)
        {
            animator.SetTrigger("attackBow");
        }
        DispararFlecha();
    }

    public void DispararFlecha()
    {
        if (prefabFlecha == null || puntoDisparo == null) return;
        float direccionX = transform.localScale.x < 0f ? -1f : 1f;

        GameObject nuevaFlecha = Instantiate(prefabFlecha, puntoDisparo.position, Quaternion.identity);
        Flecha scriptFlecha = nuevaFlecha.GetComponent<Flecha>();
        if (scriptFlecha != null)
        {
            Vector2 direccionDisparo = new Vector2(direccionX, elevacionInicial);
            scriptFlecha.Lanzar(direccionDisparo);
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, jumpHeight);
            animator.SetTrigger("jump");
        }
        if (context.canceled && rb2d.linearVelocity.y > 0f)
        {
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, rb2d.linearVelocity.y * 0.5f);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawCube(groundCheck.position, groundCheckSize);
    }

    void UpdateGroundedState()
    {
        isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0, groundLayer);
    }

    void checkFlip()
    {
        if (horizontalmovement == 0)
            return;

        bool movingRigth = horizontalmovement > 0;
        bool facingRigth = transform.localScale.x > 0;

        if (movingRigth != facingRigth)
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }

    }
    public void Empuje(Vector2 direccion, float fuerza, float duracion = 0.2f)
    {
        tiempoEmpuje = duracion;
        rb2d.linearVelocity = Vector2.zero;
        rb2d.AddForce(direccion.normalized * fuerza, ForceMode2D.Impulse);
    }

}
