using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class ControladorUI : MonoBehaviour
{
    public static ControladorUI instancia;

    [Header("Vidas, Cargas y Combustible")]
    public GameObject[] iconosVidas;
    public GameObject[] iconosCargasPistola;
    public GameObject[] iconosCombustible;

    [Header("Textos del HUD (TextMeshPro)")]
    public TextMeshProUGUI textoTiempo;
    public TextMeshProUGUI textoMuertes;
    public TextMeshProUGUI textoNombre;

    [Header("Paneles de Pausa e Info")]
    public GameObject panelPausa;
    public GameObject panelInfo;

    private int combustibleActual = 0;
    private bool juegoPausado = false;

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        ActualizarCombustible(0);

        if (panelPausa != null) panelPausa.SetActive(false);
        if (panelInfo != null) panelInfo.SetActive(false);

        if (DatosJuego.instancia != null)
        {
            DatosJuego.instancia.cronometroActivo = true;

            if (textoNombre != null)
                textoNombre.text = "NOMBRE: " + DatosJuego.instancia.nombreJugador;

            if (textoMuertes != null)
                textoMuertes.text = "MUERTES: " + DatosJuego.instancia.muertesTotales;
        }
    }

    void Update()
    {
        if (DatosJuego.instancia != null && textoTiempo != null)
        {
            textoTiempo.text = "TIEMPO: " + DatosJuego.instancia.ObtenerTiempoFormateado();
        }

        if (Keyboard.current != null)
        {
            // Pausa o reanuda con la tecla P
            if (Keyboard.current.pKey.wasPressedThisFrame)
            {
                AlternarPausa();
            }

            // Abre o cierra el panel de información con la tecla Tab
            if (Keyboard.current.tabKey.wasPressedThisFrame)
            {
                if (panelInfo != null && panelInfo.activeSelf)
                    CerrarPanelInfo();
                else
                    AbrirPanelInfo();
            }
        }
    }

    // --- BOTÓN PAUSA (||) Y SUS BOTONES INTERNOS ---
    public void AlternarPausa()
    {
        // Si estaba abierto el panel de info, lo cierra primero
        if (panelInfo != null && panelInfo.activeSelf)
            panelInfo.SetActive(false);

        juegoPausado = !juegoPausado;

        if (juegoPausado)
        {
            Time.timeScale = 0f;
            if (panelPausa != null) panelPausa.SetActive(true);
        }
        else
        {
            ReanudarJuego();
        }
    }

    public void ReanudarJuego()
    {
        juegoPausado = false;
        Time.timeScale = 1f;
        if (panelPausa != null) panelPausa.SetActive(false);
    }

    public void ReiniciarNivelActual()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VolverAMenuInicio()
    {
        Time.timeScale = 1f;
        if (DatosJuego.instancia != null)
            DatosJuego.instancia.DetenerCronometro();

        SceneManager.LoadScene("PantallaInicio");
    }

    // --- BOTÓN INFO (?) Y SU BOTÓN DE CERRAR ---
    public void AbrirPanelInfo()
    {
        if (panelPausa != null && panelPausa.activeSelf)
            panelPausa.SetActive(false);

        juegoPausado = true;
        Time.timeScale = 0f;
        if (panelInfo != null) panelInfo.SetActive(true);
    }

    public void CerrarPanelInfo()
    {
        juegoPausado = false;
        Time.timeScale = 1f;
        if (panelInfo != null) panelInfo.SetActive(false);
    }

    // --- ICONOS DEL HUD ---
    public void ActualizarVidas(int vidasRestantes)
    {
        for (int i = 0; i < iconosVidas.Length; i++)
            if (iconosVidas[i] != null) iconosVidas[i].SetActive(i < vidasRestantes);
    }

    public void ActualizarCargasPistola(int disparosRestantes)
    {
        for (int i = 0; i < iconosCargasPistola.Length; i++)
            if (iconosCargasPistola[i] != null) iconosCargasPistola[i].SetActive(i < disparosRestantes);
    }

    public void SumarCombustible()
    {
        combustibleActual++;
        ActualizarCombustible(combustibleActual);
    }

    public void ActualizarCombustible(int cantidad)
    {
        for (int i = 0; i < iconosCombustible.Length; i++)
            if (iconosCombustible[i] != null) iconosCombustible[i].SetActive(i < cantidad);
    }

    public int ObtenerCombustibleActual()
    {
        return combustibleActual;
    }
}