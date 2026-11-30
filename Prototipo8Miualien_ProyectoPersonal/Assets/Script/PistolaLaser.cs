using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class PistolaLaser : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject prefabLaser;
    public Transform puntoDisparo;
    public AudioClip sonidoDisparo;

    [Header("Mira Láser con Mouse")]
    public LineRenderer lineaMira;
    public float alcanceMaximo = 25f;

    [Header("Configuración de Cargas")]
    public int disparosMaximos = 3;
    public int disparosRestantes;
    public float tiempoRecarga = 10f;
    public float cadenciaEntreTiros = 0.35f;

    private bool estaRecargando = false;
    private float siguienteDisparo = 0f;
    private AudioSource fuenteAudio;
    private Vector3 puntoObjetivoMouse;

    void Start()
    {
        disparosRestantes = disparosMaximos;
        fuenteAudio = GetComponent<AudioSource>();

        if (lineaMira == null && puntoDisparo != null)
        {
            lineaMira = puntoDisparo.GetComponent<LineRenderer>();
        }
    }

    void Update()
    {
        // <--- 2. BLOQUE NUEVO AQUÍ (evita disparar en pausa o sobre botones)
        if (Time.timeScale == 0f) return;

        CalcularObjetivoMouse();
        ActualizarMira();

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        // <--- FIN DEL BLOQUE NUEVO

        // Dispara con clic izquierdo del mouse
        if (Input.GetMouseButtonDown(0) && Time.time >= siguienteDisparo)
        {
            IntentarDisparar();
        }
    }

    void CalcularObjetivoMouse()
    {
        if (Camera.main == null || puntoDisparo == null) return;

        // Lanza un rayo desde la cámara hacia la posición del cursor en pantalla
        Ray rayoCamara = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(rayoCamara, out RaycastHit hit, 100f))
        {
            // Si el cursor toca un enemigo (incluso los chaparritos), apunta directo al centro de su cuerpo
            if (hit.collider.GetComponentInParent<IAEnemigo>() != null)
            {
                puntoObjetivoMouse = hit.collider.bounds.center;
            }
            else
            {
                // Si apunta al suelo en bajada o subida, sube 0.25m para que el láser siga el terreno sin enterrarse
                puntoObjetivoMouse = hit.point + Vector3.up * 0.25f;
            }
        }
        else
        {
            puntoObjetivoMouse = rayoCamara.GetPoint(alcanceMaximo);
        }
    }

    void ActualizarMira()
    {
        if (lineaMira == null || puntoDisparo == null) return;

        if (estaRecargando)
        {
            lineaMira.enabled = false;
            return;
        }

        lineaMira.enabled = true;
        Vector3 inicio = puntoDisparo.position;
        Vector3 direccion = (puntoObjetivoMouse - inicio).normalized;
        Vector3 fin = inicio + direccion * alcanceMaximo;

        // Si hay un enemigo u obstáculo en la trayectoria, corta la mira ahí mismo
        if (Physics.Raycast(inicio, direccion, out RaycastHit hitObstaculo, alcanceMaximo))
        {
            fin = hitObstaculo.point;
        }

        lineaMira.SetPosition(0, inicio);
        lineaMira.SetPosition(1, fin);
    }

    void IntentarDisparar()
    {
        if (estaRecargando)
        {
            Debug.Log("Pistola recargando... espera unos segundos.");
            return;
        }

        if (disparosRestantes > 0)
        {
            Disparar();
        }
    }

    void Disparar()
    {
        siguienteDisparo = Time.time + cadenciaEntreTiros;
        disparosRestantes--;

        // Actualiza las bolitas verdes de la pistola en el Canvas
        if (ControladorUI.instancia != null)
        {
            ControladorUI.instancia.ActualizarCargasPistola(disparosRestantes);
        }

        if (prefabLaser != null && puntoDisparo != null)
        {
            Vector3 direccionDisparo = (puntoObjetivoMouse - puntoDisparo.position).normalized;

            // Orienta al personaje hacia el punto donde disparó (solo en el eje horizontal Y)
            Vector3 mirarHorizontal = new Vector3(direccionDisparo.x, 0f, direccionDisparo.z);
            if (mirarHorizontal != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(mirarHorizontal);
            }

            // Instancia el láser mirando exactamente hacia el cursor del mouse
            Quaternion rotacionLaser = Quaternion.LookRotation(direccionDisparo);
            Instantiate(prefabLaser, puntoDisparo.position, rotacionLaser);
        }

        if (fuenteAudio != null && sonidoDisparo != null)
        {
            fuenteAudio.PlayOneShot(sonidoDisparo);
        }

        Debug.Log("¡Disparo láser! Tiros restantes: " + disparosRestantes);

        if (disparosRestantes <= 0)
        {
            StartCoroutine(RecargarPistola());
        }
    }

    private IEnumerator RecargarPistola()
    {
        estaRecargando = true;
        Debug.Log("Sin energía. Recargando pistola en " + tiempoRecarga + " segundos...");

        yield return new WaitForSeconds(tiempoRecarga);

        disparosRestantes = disparosMaximos;
        estaRecargando = false;

        // Vuelve a encender las 3 bolitas verdes en el Canvas al terminar la recarga
        if (ControladorUI.instancia != null)
        {
            ControladorUI.instancia.ActualizarCargasPistola(disparosRestantes);
        }

        Debug.Log("¡Pistola recargada! 3 disparos listos.");
    }
}