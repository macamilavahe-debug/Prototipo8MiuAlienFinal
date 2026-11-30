using UnityEngine;
using UnityEngine.SceneManagement;

public class DatosJuego : MonoBehaviour
{
    public static DatosJuego instancia;

    [Header("Datos de la Partida")]
    public string nombreJugador = "Astronauta";
    public int muertesTotales = 0;
    public float tiempoTranscurrido = 0f;
    public bool cronometroActivo = false;

    void Awake()
    {
        // Singleton persistente: si ya existe uno, destruye el duplicado
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        // El reloj avanza únicamente mientras estás jugando (y se congela si pausas con Time.timeScale = 0)
        if (cronometroActivo && Time.timeScale > 0f)
        {
            tiempoTranscurrido += Time.deltaTime;
        }
    }

    public void IniciarNuevaPartida(string nombreIngresado)
    {
        if (!string.IsNullOrWhiteSpace(nombreIngresado))
        {
            nombreJugador = nombreIngresado;
        }
        else
        {
            nombreJugador = "MiuAlien";
        }

        muertesTotales = 0;
        tiempoTranscurrido = 0f;
        cronometroActivo = true;
    }

    public void RegistrarMuerteDefinitiva()
    {
        muertesTotales++;
    }

    public void DetenerCronometro()
    {
        cronometroActivo = false;
    }

    // Formatea los segundos en formato limpio "00:00"
    public string ObtenerTiempoFormateado()
    {
        int minutos = Mathf.FloorToInt(tiempoTranscurrido / 60f);
        int segundos = Mathf.FloorToInt(tiempoTranscurrido % 60f);
        return string.Format("{0:00}:{1:00}", minutos, segundos);
    }
}