using UnityEngine;

public class Ataque : MonoBehaviour
{
    public int daño = 10;

    private void OnTriggerEnter2D(Collider2D collision)
    {

        Ghost fantasma = collision.GetComponentInParent<Ghost>();
        if (fantasma != null)
        {
            fantasma.RecibirDaño(daño, transform.root.position);
        }
    }
}