using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorGanaste : MonoBehaviour
{
    [Header("Textos de Resultados (TextMeshPro)")]
    public TextMeshProUGUI textoNombre;
    public TextMeshProUGUI textoMuertes;
    public TextMeshProUGUI textoTiempo;

    public string escenaInicio = "PantallaInicio";

    void Start()
    {
        if (DatosJuego.instancia != null)
        {
            DatosJuego.instancia.DetenerCronometro();

            if (textoNombre != null)
                textoNombre.text = DatosJuego.instancia.nombreJugador.ToUpper();

            if (textoMuertes != null)
                textoMuertes.text = "MORISTE: " + DatosJuego.instancia.muertesTotales;

            if (textoTiempo != null)
                textoTiempo.text = "TARDASTE: " + DatosJuego.instancia.ObtenerTiempoFormateado();
        }
    }

    public void BotonReiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaInicio);
    }
}