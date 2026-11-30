using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorInstrucciones : MonoBehaviour
{
    public string escenaInicio = "PantallaInicio";

    public void BotonVolver()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaInicio);
    }
}