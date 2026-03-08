using UnityEngine;

public class MonedaJefe : MonoBehaviour
{
    void OnTriggerEnter(Collider otro)
    {
        // Si el que la toca es el jugador...
        if (otro.CompareTag("Player"))
        {
            Debug.Log("¡AGARRASTE LA MONEDA DEL JEFE! ¡GANASTE EL JUEGO!");
            
            // Acá más adelante podemos hacer que aparezca un Canvas de "VICTORIA"
            // o que suene una música épica.
            
            // La moneda desaparece
            Destroy(gameObject);
        }
    }
}