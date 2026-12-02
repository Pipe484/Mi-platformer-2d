using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SaludJugador : MonoBehaviour
{
    [Header("Configuración de Salud")]
    public int saludMaxima = 100;
    public int saludActual;
    public int danioPinchos = 25;
    public float tiempoInvulnerable = 0.5f;
    private bool esInvulnerable = false;

    public Image barraSalud;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        saludActual = saludMaxima;
        ActualizarBarraSalud();
    }

    public void RecibirDaño(int cantidad)
    {
        if (esInvulnerable || saludActual <= 0) return;

        saludActual -= cantidad;
        saludActual = Mathf.Clamp(saludActual, 0, saludMaxima);

        ActualizarBarraSalud();

        if (saludActual <= 0)
        {
            Morir();
        }
        else
        {
            StartCoroutine(ActivarInvulnerabilidad());
        }
    }

    public void Curar(int cantidad)
    {
        if (saludActual <= 0) return;

        saludActual += cantidad;
        saludActual = Mathf.Clamp(saludActual, 0, saludMaxima);

        ActualizarBarraSalud();
    }

    private void ActualizarBarraSalud()
    {
        if (barraSalud != null)
        {
            barraSalud.fillAmount = (float)saludActual / saludMaxima;
        }
    }

    private IEnumerator ActivarInvulnerabilidad()
    {
        esInvulnerable = true;

        float tiempoTranscurrido = 0f;
        while (tiempoTranscurrido < tiempoInvulnerable)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
            }
            yield return new WaitForSeconds(0.1f);
            tiempoTranscurrido += 0.1f;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }

        esInvulnerable = false;
    }

    private void Morir()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("spikes"))
        {
            RecibirDaño(danioPinchos);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("spikes"))
        {
            RecibirDaño(danioPinchos);
        }
    }
}