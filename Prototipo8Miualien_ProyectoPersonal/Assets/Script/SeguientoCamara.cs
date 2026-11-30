using UnityEngine;

public class SeguientoCamara : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0, 3, -6);
    public float mouseSensitivity = 3.0f;
    public float limitYMin = -20f;
    public float limitYMax = 70f;

    private float currentX = 0.0f;
    private float currentY = 0.0f;

    void Start()
    {
        // Bloquea el puntero en el centro para facilitar el control de cámara
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Lectura del movimiento del ratón
        currentX += Input.GetAxis("Mouse X") * mouseSensitivity;
        currentY -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        currentY = Mathf.Clamp(currentY, limitYMin, limitYMax);

        // REcoerdar  este maneja la rotación a partir de los ángulos
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);

        // Rotación
        transform.position = player.position + rotation * offset;

        // Apnto a donde estta mi Marcianito
        transform.LookAt(player.position + Vector3.up * 1.5f);
    }
}