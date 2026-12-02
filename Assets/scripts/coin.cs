using UnityEngine;

public class Coin : MonoBehaviour
{
    public int valor = 1;
    public float velocidadAtraccion = 8f;
    public float distanciaRecoleccion = 0.15f;
    public float distanciaMaximaSeguimiento = 5f;

    public Collider2D colliderFisico;

    private Transform objetivoJugador;
    private Rigidbody2D rb;
    private bool siendoAtraida = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !siendoAtraida)
        {
            objetivoJugador = collision.transform;
            siendoAtraida = true;

            if (colliderFisico != null)
            {
                colliderFisico.enabled = false;
            }

            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && siendoAtraida)
        {
            DetenerAtraccion();
        }
    }

    private void Update()
    {
        if (!siendoAtraida || objetivoJugador == null) return;

        float distancia = Vector2.Distance(transform.position, objetivoJugador.position);

        if (distancia > distanciaMaximaSeguimiento)
        {
            DetenerAtraccion();
            return;
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            objetivoJugador.position,
            velocidadAtraccion * Time.deltaTime
        );

        if (distancia <= distanciaRecoleccion)
        {
            Recolectar();
        }
    }

    private void DetenerAtraccion()
    {
        siendoAtraida = false;
        objetivoJugador = null;

        rb.bodyType = RigidbodyType2D.Dynamic;

        if (colliderFisico != null)
        {
            colliderFisico.enabled = true;
        }
    }

    private void Recolectar()
    {
        if (ContadorCoins.instancia != null)
        {
            ContadorCoins.instancia.SumarMonedas(valor);
        }
        Destroy(gameObject);
    }
}