using UnityEngine;
using UnityEngine.SceneManagement;

public class NaveVictoria : MonoBehaviour
{
    public int combustibleNecesario = 3;
    public string nombreEscenaGanaste = "PantallaGanaste";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (ControladorUI.instancia != null)
            {
                int combustibleRecolectado = ControladorUI.instancia.ObtenerCombustibleActual();

                if (combustibleRecolectado >= combustibleNecesario)
                {
                    Debug.Log("¡Combustible completo! Despegando hacia la victoria...");
                    SceneManager.LoadScene(nombreEscenaGanaste);
                }
                else
                {
                    int faltantes = combustibleNecesario - combustibleRecolectado;
                    Debug.Log("Aún te falta recolectar " + faltantes + " combustible(s) para encender la nave.");
                }
            }
        }
    }
}