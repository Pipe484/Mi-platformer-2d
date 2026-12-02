using UnityEngine;

public class Flecha : MonoBehaviour
{
    public float velocidad = 14f;
    public int danio = 15;
    public float tiempoVida = 3f;

    private Rigidbody2D rb2d;

    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    public void Lanzar(Vector2 direccion)
    {
        rb2d.linearVelocity = direccion.normalized * velocidad;
    }

    private void Update()
    {
        if (rb2d.linearVelocity.sqrMagnitude > 0.01f)
        {
            float angulo = Mathf.Atan2(rb2d.linearVelocity.y, rb2d.linearVelocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angulo);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.GetComponent<Flecha>() != null) return;

        Ghost ghost = collision.GetComponent<Ghost>() ?? collision.GetComponentInParent<Ghost>();
        if (ghost != null)
        {
            ghost.RecibirDaño(danio, transform.position);
            Destroy(gameObject);
            return;
        }

        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}