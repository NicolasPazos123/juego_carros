using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 15f;      // velocidad de avance
    public float turnSpeed = 60f;  // grados por segundo

    // Límites de la carretera
    public float xRange = 8.5f;    // ancho: de -8.5 a 8.5 en X
    public float zMin = -12f;      // inicio de la carretera
    public float zMax = 185f;      // final de la carretera

    private float horizontalInput;
    private float forwardInput;

    void Update()
    {
        // A/D o ←/→ y W/S o ↑/↓ (valores de -1 a 1)
        horizontalInput = Input.GetAxis("Horizontal");
        forwardInput = Input.GetAxis("Vertical");

        // Avanzar o retroceder en su propio eje Z
        transform.Translate(Vector3.forward * speed * forwardInput * Time.deltaTime);

        // Girar sobre el eje Y
        transform.Rotate(Vector3.up, turnSpeed * horizontalInput * Time.deltaTime);

        // No dejar que el vehículo salga de la carretera
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -xRange, xRange);
        pos.z = Mathf.Clamp(pos.z, zMin, zMax);
        transform.position = pos;
    }
}
