using UnityEngine;

public class Bala : MonoBehaviour
{
    public float velocidad = 40f;
    public int dano = 25; // Le saca 25 de vida. ¡Con 4 tiros bien dados lo liquidás!

    void Start()
    {
        // Destruye la bala a los 3 segundos si no chocó con nada
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        // El motor de la bala
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
    }

    // Esta función se activa automáticamente cuando la bala atraviesa otro Collider
    void OnTriggerEnter(Collider otro)
    {
        // Busca si el objeto que chocamos tiene el script de vida
        VidaEnemigo enemigo = otro.GetComponent<VidaEnemigo>();

        if (enemigo != null)
        {
            // Si tiene el script, le restamos el daño
            enemigo.RecibirDano(dano);
        }

        // Ya sea que chocó contra un demonio, un árbol o el piso, la bala se destruye
        Destroy(gameObject);
    }
}