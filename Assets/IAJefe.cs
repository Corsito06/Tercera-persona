using UnityEngine;

public class IAJefe : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform jugador; 

    [Header("Estadísticas de Combate")]
    public float velocidad = 3f;
    public float distanciaDeteccion = 15f; // ¡NUEVO! A cuántos metros te detecta
    public float distanciaAtaque = 2f; 
    public float tiempoEntreAtaques = 2f; 

    private Animator animator;
    private float temporizadorAtaque;

    void Start()
    {
        // Busca el Animator adentro de la carpeta (en el objeto Demon)
        animator = GetComponentInChildren<Animator>();
        
        if (jugador == null)
        {
            jugador = GameObject.FindGameObjectWithTag("Player").transform;
        }
    }

    void Update()
    {
        // Si no hay jugador o no encontró el Animator, no hace nada
        if (jugador == null || animator == null) return;

        float distancia = Vector3.Distance(transform.position, jugador.position);

        // 1. Si estás MUY LEJOS, se queda quieto (Idle)
        if (distancia > distanciaDeteccion)
        {
            animator.SetBool("Caminando", false);
        }
        // 2. Si entrás a la arena (rango visual) pero lejos para pegar, te persigue
        else if (distancia <= distanciaDeteccion && distancia > distanciaAtaque)
        {
            PerseguirJugador();
        }
        // 3. Si estás al lado suyo, te faja
        else
        {
            AtacarJugador();
        }
    }

    void PerseguirJugador()
    {
        transform.LookAt(new Vector3(jugador.position.x, transform.position.y, jugador.position.z));
        transform.position += transform.forward * velocidad * Time.deltaTime;
        
        // ¡Activa la animación de correr!
        animator.SetBool("Caminando", true);
    }

    void AtacarJugador()
    {
        animator.SetBool("Caminando", false);
        temporizadorAtaque += Time.deltaTime;
        
        if (temporizadorAtaque >= tiempoEntreAtaques)
        {
            animator.SetTrigger("Atacar");
            
            VidaJugador scriptVida = jugador.GetComponent<VidaJugador>();
            if (scriptVida != null)
            {
                scriptVida.RecibirDano(1);
            }
            temporizadorAtaque = 0f;
        }
    }
}