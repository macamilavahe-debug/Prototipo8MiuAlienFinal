using UnityEngine;

public class Combustible : MonoBehaviour
{
    public AudioClip sonidoRecoleccion; // Arrastra aquí el efecto de sonido al recoger el combustible

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Usa el AudioSource que ya tiene el Jugador para que suene fuerte en 2D y no se corte al destruir la bolita
            AudioSource audioJugador = other.GetComponent<AudioSource>();
            if (audioJugador != null && sonidoRecoleccion != null)
            {
                audioJugador.PlayOneShot(sonidoRecoleccion);
            }

            Debug.Log("¡Combustible recolectado!");
            // Recordar poner despues un contador de combustible
            if (ControladorUI.instancia != null)
                ControladorUI.instancia.SumarCombustible();

            Destroy(gameObject); // Hace desaparecer la bolita de combustible cuando la toque
        }
    }
}