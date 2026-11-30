using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorInicio : MonoBehaviour
{
    [Header("Referencias UI")]
    public TMP_InputField campoNombre; // el nombre aqui

    [Header("Nombres de Escenas")]
    public string escenaJuego = "EscenaDeJuegoMiuAlien";
    public string escenaInstrucciones = "Instrucciones";

    public void BotonJugar()
    {
        if (DatosJuego.instancia != null && campoNombre != null)
        {
            DatosJuego.instancia.IniciarNuevaPartida(campoNombre.text);
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaJuego);
    }

    public void BotonInstrucciones()
    {
        SceneManager.LoadScene(escenaInstrucciones);
    }

    public void BotonCerrar()
    {
        Debug.Log("Cerrando juego...");
        Application.Quit();
    }
}