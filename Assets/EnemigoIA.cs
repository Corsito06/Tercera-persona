using UnityEngine;
using UnityEngine.AI; // Súper importante: le avisa a Unity que vamos a usar Inteligencia Artificial

public class EnemigoIA : MonoBehaviour
{
    public Transform jugador; // El objetivo a perseguir
    private NavMeshAgent agente;

    void Start()
    {
        // Agarra el componente GPS que le pusimos recién
        agente = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // Si el jugador existe, le decimos al GPS que recalcule la ruta hacia él constantemente
        if (jugador != null)
        {
            agente.SetDestination(jugador.position);
        }
    }
}