using UnityEngine;

public class ProyectilLaser : MonoBehaviour
{
    public float velocidad = 20f;
    public float duracionAturdimiento = 4f; // Segundos que el enemigo queda paralizado
    public float tiempoVida = 3f; // Se destruye solo si no choca con nada

    void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        // Avanza recto hacia adelante
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Ignora al propio jugador al salir de la pistola
        if (other.CompareTag("Player")) return;

        // Busca si el objeto tocado (o su padre) es un enemigo
        IAEnemigo enemigo = other.GetComponentInParent<IAEnemigo>();
        if (enemigo != null)
        {
            enemigo.Aturdir(duracionAturdimiento);
            Destroy(gameObject);
        }
        else if (!other.isTrigger)
        {
            // Si choca contra una pared o piedra, el láser desaparece
            Destroy(gameObject);
        }
    }
}
