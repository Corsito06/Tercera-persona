using UnityEngine;

public class ControlDisparo : MonoBehaviour
{
    [Header("Configuración del Arma")]
    public GameObject prefabBala;
    public Transform puntoDisparo; // Acá va tu Barrel_Location

    private Animator animator; // El cerebro de las animaciones

    void Start()
    {
        // Busca el Animator en el cuerpo de tu personaje
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // Dispara con el clic izquierdo del mouse
        if (Input.GetButtonDown("Fire1"))
        {
            Disparar();
        }
    }

    void Disparar()
    {
        // 1. ANIMACIÓN: Activa el gatillo "Disparo" en tu Animator
        if (animator != null)
        {
            animator.SetTrigger("Disparo"); 
        }

        // 2. PUNTERÍA: Tira un láser invisible desde el centro de la cámara
        Ray rayoCamara = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit golpe;
        Vector3 puntoObjetivo;

        if (Physics.Raycast(rayoCamara, out golpe))
        {
            puntoObjetivo = golpe.point; // Chocó con algo
        }
        else
        {
            puntoObjetivo = rayoCamara.GetPoint(100); // Apunta lejos al cielo
        }

        // 3. DISPARO: Crea la bala y la orienta directo hacia el objetivo
        Vector3 direccionDeLaBala = puntoObjetivo - puntoDisparo.position;
        Instantiate(prefabBala, puntoDisparo.position, Quaternion.LookRotation(direccionDeLaBala));
    }
}