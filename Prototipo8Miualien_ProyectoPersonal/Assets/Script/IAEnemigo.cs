using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class IAEnemigo : MonoBehaviour
{
    public Transform jugador;
    public float rangoDeteccion = 10f; // Distancia en metros a la que detecta al jugador
    public int danoAtaque = 3;

    // HERENCIA: 'protected' permite que EnemigoChiquito y EnemigoGrande accedan a estos campos
    protected NavMeshAgent agente;
    protected bool estaAturdido = false;

    // HERENCIA + POLIMORFISMO: 'virtual' permite que las clases hijas amplíen Start() con 'override'
    protected virtual void Start()
    {
        agente = GetComponent<NavMeshAgent>();

        // Si no asignaste el jugador en el Inspector, lo busca por su Tag "Player"
        if (jugador == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                jugador = playerObj.transform;
            }
        }
    }

    void Update()
    {
        // Si está aturdido o fuera de la malla del NavMesh, no persigue al jugador
        if (estaAturdido || jugador == null || agente == null || !agente.isOnNavMesh) return;

        // Calculamos la distancia actual entre el enemigo y el jugador
        float distanciaAlJugador = Vector3.Distance(transform.position, jugador.position);

        // Si el jugador está dentro del rango, lo persigue
        if (distanciaAlJugador <= rangoDeteccion)
        {
            agente.SetDestination(jugador.position);
        }
        else if (agente.hasPath)
        {
            // Si sale del rango y tenía una ruta activa, el enemigo se detiene
            agente.ResetPath();
        }
    }

    // ABSTRACCIÓN + POLIMORFISMO: Método base virtual que las hijas sobrescriben para cambiar su ataque
    protected virtual void IntentarDanarJugador(GameObject objetivo)
    {
        if (estaAturdido) return; // No hace daño mientras está paralizado

        if (objetivo.CompareTag("Player"))
        {
            SaludJugador salud = objetivo.GetComponent<SaludJugador>();
            if (salud != null)
            {
                salud.RecibirDano(danoAtaque);
            }
        }
    }

    // Método público que llama el ProyectilLaser al impactar con el enemigo
    public void Aturdir(float duracion)
    {
        if (!estaAturdido)
        {
            StartCoroutine(RutinaAturdimiento(duracion));
        }
    }

    private IEnumerator RutinaAturdimiento(float duracion)
    {
        estaAturdido = true;

        if (agente != null && agente.isOnNavMesh)
        {
            agente.isStopped = true;
            agente.ResetPath();
        }

        Debug.Log(gameObject.name + " aturdido por " + duracion + " segundos");
        yield return new WaitForSeconds(duracion);

        if (agente != null && agente.isOnNavMesh)
        {
            agente.isStopped = false;
        }

        estaAturdido = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        IntentarDanarJugador(collision.gameObject);
    }

    // Se activa si el Collider del Enemigo O del Jugador SÍ tiene 'Is Trigger'
    private void OnTriggerEnter(Collider other)
    {
        IntentarDanarJugador(other.gameObject);
    }

    // Dibuja una esfera roja transparente en la vista Scene para visualizar el rango
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
    }
}