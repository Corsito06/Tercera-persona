using UnityEngine;

public class JefeFinal : MonoBehaviour
{
    [Header("Estadísticas")]
    public float vida = 100f;
    
    [Header("Botín Final")]
    public GameObject monedaJefePrefab; // Acá vamos a cargar tu esfera

    // Esta función la vamos a llamar cuando le dispares
    public void RecibirDano(float cantidad)
    {
        vida -= cantidad;
        Debug.Log("Vida del jefe: " + vida);

        if (vida <= 0)
        {
            Morir();
        }
    }

    void Morir()
    {
        Debug.Log("¡El Jefe ha sido derrotado!");

        // 1. Hacemos aparecer la esfera justo donde está parado el jefe
        Instantiate(monedaJefePrefab, transform.position, Quaternion.identity);

        // 2. Eliminamos al jefe de la escena
        Destroy(gameObject);
    }
}