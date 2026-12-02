using TMPro;
using UnityEngine;

public class ContadorCoins : MonoBehaviour
{

    public static ContadorCoins instancia;

    public int Actuales = 0;
    public TMP_Text textoCoins;

    private void Awake()
    {
        instancia = this;
    }

    private void Start()
    {
        ActualizarUI();
    }

    public void SumarMonedas(int cantidad)
    {
        Actuales += cantidad;
        ActualizarUI();
    }

    private void ActualizarUI()
    {
        if (textoCoins != null)
        {
            textoCoins.text = ": " + Actuales;
        }
    }
}