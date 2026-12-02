using System.Collections;
using UnityEngine;

public class Ghost : MonoBehaviour
{
    [Header("Salud y Retroceso")]
    public int vidaMaxima = 30;
    public float tiempoInvulnerable = 1f;
    public float retrocesoAlRecibirGolpe = 8f;
    public float duracionRetroceso = 0.2f;
    private int vidaActual;
    private bool esInvulnerable = false;
    private float tiempoAturdido = 0f;

    [Header("Detección y Movimiento")]
    public Transform objetivoJugador;
    public float rangoDeteccion = 5f;
    public float velocidadPersecucion = 3f;
    public float retrasoTrasDespertar = 0.8f;

    [Header("Daño y Empuje al Jugador")]
    public int daño = 10;
    public float fuerzaEmpujeJugador = 7f;
    public float retrocesoFantasma = 3f;
    public float tiempoIntangible = 1.2f;

    [Header("Recompensas al Morir")]
    public GameObject prefabMoneda;
    public int cantidadMonedas = 3;
    public float dispersionMonedas = 0.5f;
    public float fuerzaSaltoMonedas = 4f;

    private Rigidbody2D rb;
    private Collider2D colliderFantasma;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool estaDespierto = false;
    private bool puedePerseguir = false;

    private void Awake()
    {
        vidaActual = vidaMaxima;
        rb = GetComponent<Rigidbody2D>();
        colliderFantasma = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (objetivoJugador == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) objetivoJugador = player.transform;
        }
    }

    private void Start()
    {
        if (animator != null)
        {
            animator.speed = 0f;
        }
    }

    private void Update()
    {
        if (objetivoJugador == null) return;

        float distancia = Vector2.Distance(transform.position, objetivoJugador.position);

        if (!estaDespierto && distancia <= rangoDeteccion)
        {
            Despertar();
        }

        if (puedePerseguir && spriteRenderer != null)
        {
            spriteRenderer.flipX = objetivoJugador.position.x < transform.position.x;
        }
    }

    private void FixedUpdate()
    {
        if (tiempoAturdido > 0f)
        {
            tiempoAturdido -= Time.fixedDeltaTime;
            return;
        }

        if (!puedePerseguir || objetivoJugador == null) return;

        Vector2 direccion = (objetivoJugador.position - transform.position).normalized;
        rb.linearVelocity = direccion * velocidadPersecucion;
    }

    public void RecibirDaño(int cantidad, Vector2 posicionAtacante)
    {
        if (esInvulnerable || vidaActual <= 0) return;

        vidaActual -= cantidad;
        Debug.Log("Golpe recibido. Vida restante del Ghost: " + vidaActual);
        if (!estaDespierto)
        {
            Despertar();
        }

        if (rb != null)
        {
            tiempoAturdido = duracionRetroceso;
            Vector2 direccionEmpuje = ((Vector2)transform.position - posicionAtacante).normalized;
            rb.linearVelocity = direccionEmpuje * retrocesoAlRecibirGolpe;
        }

        if (vidaActual <= 0)
        {
            Morir();
        }
        else
        {
            StartCoroutine(EfectoDaño());
        }
    }

    private IEnumerator EfectoDaño()
    {
        esInvulnerable = true;

        if (spriteRenderer != null)
        {
            spriteRenderer.material.SetFloat("_FlashAmount", 1f);
            yield return new WaitForSeconds(tiempoInvulnerable);
            spriteRenderer.material.SetFloat("_FlashAmount", 0f);
        }
        else
        {
            yield return new WaitForSeconds(tiempoInvulnerable);
        }

        esInvulnerable = false;
    }

    private void Despertar()
    {
        estaDespierto = true;

        if (animator != null)
        {
            animator.speed = 1f;
            animator.SetTrigger("Despertar");
        }

        Invoke(nameof(IniciarPersecucion), retrasoTrasDespertar);
    }

    private void IniciarPersecucion()
    {
        puedePerseguir = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (esInvulnerable || tiempoAturdido > 0f) return;
        if (collision.collider.gameObject.CompareTag("Player") && collision.collider.transform == collision.transform.root)
        {
            AtacarJugador(collision.gameObject, collision.collider);
        }
    }

    private void AtacarJugador(GameObject jugador, Collider2D colliderJugador)
    {
        SaludJugador salud = jugador.GetComponent<SaludJugador>();
        if (salud != null)
        {
            salud.RecibirDaño(daño);
        }

        float direccionX = Mathf.Sign(jugador.transform.position.x - transform.position.x);
        Vector2 direccionEmpuje = new Vector2(direccionX, 0.4f);

        PlayerMovement movimiento = jugador.GetComponent<PlayerMovement>();
        if (movimiento != null)
        {
            movimiento.Empuje(direccionEmpuje, fuerzaEmpujeJugador, 0.2f);
        }

        tiempoAturdido = 0.2f;
        rb.linearVelocity = new Vector2(-direccionX * retrocesoFantasma, 0f);

        if (colliderFantasma != null && colliderJugador != null)
        {
            StartCoroutine(IgnorarColisionTemporalmente(colliderJugador));
        }
    }

    private IEnumerator IgnorarColisionTemporalmente(Collider2D colliderJugador)
    {
        Physics2D.IgnoreCollision(colliderFantasma, colliderJugador, true);
        yield return new WaitForSeconds(tiempoIntangible);

        if (colliderFantasma != null && colliderJugador != null)
        {
            Physics2D.IgnoreCollision(colliderFantasma, colliderJugador, false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
    }

    private void Morir()
    {
        SoltarMonedas();
        Destroy(gameObject);
    }

    private void SoltarMonedas()
    {
        if (prefabMoneda == null) return;

        for (int i = 0; i < cantidadMonedas; i++)
        {
            Vector2 offset = new Vector2(Random.Range(-dispersionMonedas, dispersionMonedas), 0.2f);
            Vector2 posicionSpawn = (Vector2)transform.position + offset;

            GameObject moneda = Instantiate(prefabMoneda, posicionSpawn, Quaternion.identity);

            Rigidbody2D rbMoneda = moneda.GetComponent<Rigidbody2D>();
            if (rbMoneda != null)
            {
                Vector2 impulso = new Vector2(Random.Range(-2f, 2f), fuerzaSaltoMonedas);
                rbMoneda.AddForce(impulso, ForceMode2D.Impulse);
            }
        }
    }
}