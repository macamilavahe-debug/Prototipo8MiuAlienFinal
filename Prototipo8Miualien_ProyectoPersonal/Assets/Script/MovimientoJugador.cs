using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 5f;
    public float velocidadRotacion = 10f;
    public float fuerzaSalto = 7f;

    private Rigidbody rb;
    private Transform camaraTransform;
    private bool estaEnElSuelo = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (Camera.main != null)
        {
            camaraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 cameraForward = camaraTransform.forward;
        Vector3 cameraRight = camaraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;
        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 direccionDeseada = (cameraForward * vertical + cameraRight * horizontal).normalized;

        if (direccionDeseada.magnitude > 0.1f)
        {
            transform.position += direccionDeseada * velocidad * Time.deltaTime;
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccionDeseada);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, velocidadRotacion * Time.deltaTime);
        }

        // Salto condicionado
        if (Input.GetKeyDown(KeyCode.Space) && estaEnElSuelo)
        {
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            estaEnElSuelo = false; // Desactiva el salto inmediatamente al despegar
        }
    }

    // Detectar cuando el collider vuelve a tocar el suelo
    private void OnCollisionEnter(Collision collision)
    {
        // Se vuelve a activar el salto al chocar con cualquier superficie sólida
        estaEnElSuelo = true;
    }
}