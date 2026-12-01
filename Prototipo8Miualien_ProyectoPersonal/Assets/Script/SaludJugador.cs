using UnityEngine;
using UnityEngine.SceneManagement;

public class SaludJugador : MonoBehaviour
{
    public int vidasMaximas = 3;

    // ENCAPSULACIÓN: Campo privado protegido por una propiedad con get y set validado
    private int _vidasActuales;
    public int VidasActuales
    {
        get { return _vidasActuales; }
        set { _vidasActuales = Mathf.Clamp(value, 0, vidasMaximas); }
    }

    public string nombreMaterialDano = "Acido";

    [Header("Audio")]
    public AudioClip sonidoDano; // Arrastra aquí el efecto de sonido cuando el marcianito recibe daño
    private AudioSource fuenteAudio;

    private Vector3 puntoRespawnInicial;
    private bool estaMuriendo = false;

    void Start()
    {
        VidasActuales = vidasMaximas;
        // Posicion Inicial del Marcianito junto a la nave
        puntoRespawnInicial = transform.position;
        fuenteAudio = GetComponent<AudioSource>();
    }

    // ABSTRACCIÓN: Gestiona el flujo de daño, HUD, audio, reaparición o muerte sin exponer los detalles internos
    public void RecibirDano(int cantidad)
    {
        if (estaMuriendo) return;

        VidasActuales -= cantidad;

        if (ControladorUI.instancia != null)
            ControladorUI.instancia.ActualizarVidas(VidasActuales);

        Debug.Log("Vidas restantes: " + VidasActuales);

        // Reproduce el sonido de daño sin cortarse
        if (fuenteAudio != null && sonidoDano != null)
        {
            fuenteAudio.PlayOneShot(sonidoDano);
        }

        if (VidasActuales <= 0)
        {
            estaMuriendo = true;
            // Espera 0.3 segundos para que alcance a escucharse el golpe antes de reiniciar
            Invoke(nameof(Morir), 0.3f);
        }
        else
        {
            // Regresar al punto inicial si aún le quedan vidas al Marcianito
            Reaparecer();
        }
    }

    void Reaparecer()
    {
        // Reubicar al marcianito en el punto inicial
        transform.position = puntoRespawnInicial;

        // Resetear la velocidad para que caiga como al inicio del juego el marcianito
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    void Morir()
    {
        Debug.Log("¡Juego Terminado! Reiniciando nivel...");

        // Suma 1 muerte definitiva antes de que la escena se reinicie
        if (DatosJuego.instancia != null)
        {
            DatosJuego.instancia.RegistrarMuerteDefinitiva();
        }

        // Reinicia la escena actual cuando se pierden las 3 vidas
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Ayuda temporal de codigo hasta que haga un modelo por separado del acido (Ya ni modo se queda asi, falta de tiempo)
    // Detecta el material específico bajo los pies al chocar con la malla
    private void OnCollisionEnter(Collision collision)
    {
        ComprobarMaterialSuelo(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        // Opcional: si el jugador se queda parado sobre el ácido
        ComprobarMaterialSuelo(collision);
    }

    // ABSTRACCIÓN: Oculta la consulta de rayos, sub-mallas y materiales para devolver solo si hay daño por ácido
    private void ComprobarMaterialSuelo(Collision collision)
    {
        foreach (ContactPoint contacto in collision.contacts)
        {
            // Lanza un pequeño rayo hacia la normal de contacto de la malla
            RaycastHit hit;
            Ray rayo = new Ray(contacto.point + Vector3.up * 0.1f, Vector3.down);

            if (Physics.Raycast(rayo, out hit, 0.5f))
            {
                Renderer rendererMalla = hit.collider.GetComponent<Renderer>();

                if (rendererMalla != null && rendererMalla.sharedMaterials.Length > 1)
                {
                    // Si el objeto usa varios materiales en sub-mallas
                    int submeshIndex = ObtenerIndiceSubmesh(hit);

                    if (submeshIndex >= 0 && submeshIndex < rendererMalla.sharedMaterials.Length)
                    {
                        Material matTocado = rendererMalla.sharedMaterials[submeshIndex];
                        if (matTocado != null && matTocado.name.Contains(nombreMaterialDano))
                        {
                            RecibirDano(1);
                            break;
                        }
                    }
                }
                else if (rendererMalla != null && rendererMalla.sharedMaterial != null)
                {
                    // Si el objeto tiene solo un material activo
                    if (rendererMalla.sharedMaterial.name.Contains(nombreMaterialDano))
                    {
                        RecibirDano(1);
                        break;
                    }
                }
            }
        }
    }

    // Calcula cuál sub-malla/material específico tocó el rayo en la malla 3D
    private int ObtenerIndiceSubmesh(RaycastHit hit)
    {
        MeshFilter meshFilter = hit.collider.GetComponent<MeshFilter>();
        if (meshFilter == null || meshFilter.sharedMesh == null) return 0;

        Mesh mesh = meshFilter.sharedMesh;
        int triangleIndex = hit.triangleIndex;
        if (triangleIndex < 0) return 0;

        int acumuladoTriangulos = 0;
        for (int i = 0; i < mesh.subMeshCount; i++)
        {
            int numTriangulosSubmesh = (int)mesh.GetIndexCount(i) / 3;
            if (triangleIndex < acumuladoTriangulos + numTriangulosSubmesh)
            {
                return i;
            }
            acumuladoTriangulos += numTriangulosSubmesh;
        }

        return 0;
    }
}