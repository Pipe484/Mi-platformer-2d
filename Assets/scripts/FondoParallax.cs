using UnityEngine;

public class FondoParallax : MonoBehaviour
{
    [Header("Configuración Parallax")]
    [Range(0f, 1f)]
    public float efectoParallaxX = 0.5f;
    public float efectoParallaxY = 1f;

    private Transform camara;
    private Vector3 ultimaPosicionCamara;
    private float anchoTextura;

    private void Start()
    {
        camara = Camera.main.transform;
        ultimaPosicionCamara = camara.position;

        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        Texture2D textura = sprite.texture;
        anchoTextura = textura.width / sprite.pixelsPerUnit;
    }

    private void LateUpdate()
    {
        Vector3 movimientoCamara = camara.position - ultimaPosicionCamara;
        transform.position += new Vector3(
            movimientoCamara.x * efectoParallaxX,
            movimientoCamara.y * efectoParallaxY,
            0f
        );
        ultimaPosicionCamara = camara.position;
        if (Mathf.Abs(camara.position.x - transform.position.x) >= anchoTextura)
        {
            float desplazamientoX = (camara.position.x - transform.position.x) % anchoTextura;
            transform.position = new Vector3(camara.position.x + desplazamientoX, transform.position.y, transform.position.z);
        }
    }
}