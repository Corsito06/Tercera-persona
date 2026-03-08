using UnityEngine;
using UnityEngine.AI; // Necesario para apagar el NavMeshAgent

public class VidaEnemigo : MonoBehaviour
{
    [Header("Estadísticas")]
    public int vidaMaxima = 100;
    private int vidaActual;

    [Header("Recompensas (Opcional)")]
    public GameObject prefabMoneda;

    private Animator animator;

    void Start()
    {
        vidaActual = vidaMaxima;
        // Buscamos el Animator en el monstruo
        animator = GetComponent<Animator>(); 
    }

    public void RecibirDano(int dano)
    {
        vidaActual -= dano;
        Debug.Log("Vida restante: " + vidaActual);

        if (vidaActual <= 0)
        {
            Morir();
        }
    }

    void Morir()
    {
        // 1. Activa la animación de desplomarse
        if (animator != null)
        {
            animator.SetTrigger("Morir");
        }

        // 2. Suelta la monedita si le asignaste una
        if (prefabMoneda != null)
        {
            Instantiate(prefabMoneda, transform.position, Quaternion.identity);
        }

        // 3. APAGAMOS TODO PARA QUE DEJE DE MOLESTAR
        GetComponent<Collider>().enabled = false; // Para que no puedas chocar contra el cadáver
        
        if (GetComponent<NavMeshAgent>() != null)
        {
            GetComponent<NavMeshAgent>().enabled = false; // Le corta las piernas
        }
        
        if (GetComponent<IAJefe>() != null)
        {
            GetComponent<IAJefe>().enabled = false; // Le apaga el cerebro (tu script de persecución)
        }

        // 4. Destruye el cuerpo recién después de 3 segundos (para dar tiempo a que termine la animación)
        Debug.Log("¡Enemigo eliminado!");
        Destroy(gameObject, 3f); 
    }
}