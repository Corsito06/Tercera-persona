using UnityEngine;

public class PuertaJefe : MonoBehaviour
{
    [Header("Configuración")]
    public int monedasNecesarias = 2;
    private int monedasActuales = 0;

    // Esta función la van a llamar las monedas cuando las toques
    public void AgregarMoneda()
    {
        monedasActuales++;
        Debug.Log("Moneda agarrada. Llevas: " + monedasActuales);

        if (monedasActuales >= monedasNecesarias)
        {
            Debug.Log("¡Se abre la puerta!");
            gameObject.SetActive(false); // Hace desaparecer la puerta y su colisión
        }
    }
}