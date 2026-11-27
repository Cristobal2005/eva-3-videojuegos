using UnityEngine;

// Cámara en tercera persona: sigue al jugador.
// Clic derecho + mover el mouse = girar y inclinar la cámara.
// Rueda del mouse = acercar / alejar. Q / E también giran.
public class CameraFollow : MonoBehaviour
{
    public Transform objetivo;                           // arrastra aquí al Jugador
    public Vector3 desfase = new Vector3(0f, 5f, -8f);   // posición inicial respecto al jugador
    public float suavizado = 8f;
    public float alturaMirada = 1.5f;                    // punto al que mira (pecho/cabeza)
    public float velocidadRotacion = 90f;                // grados/seg con Q y E

    [Header("Mouse")]
    public float sensibilidad = 3f;                      // giro con clic derecho
    public float velocidadZoom = 4f;                     // rueda del mouse
    public float inclinacionMin = 5f;
    public float inclinacionMax = 80f;
    public float distanciaMin = 3f;
    public float distanciaMax = 20f;

    float giro;         // ángulo horizontal actual
    float inclinacion;  // ángulo vertical actual
    float distancia;    // distancia al jugador

    void Start()
    {
        // Saca el ángulo y la distancia iniciales a partir del desfase
        distancia = desfase.magnitude;
        inclinacion = Mathf.Atan2(desfase.y, -desfase.z) * Mathf.Rad2Deg;

        if (objetivo != null)
        {
            transform.position = objetivo.position + Posicion();
            transform.LookAt(objetivo.position + Vector3.up * alturaMirada);
        }
    }

    // Posición de la cámara respecto al jugador según giro, inclinación y distancia
    Vector3 Posicion()
    {
        return Quaternion.Euler(inclinacion, giro, 0f) * (Vector3.back * distancia);
    }

    void LateUpdate()
    {
        if (objetivo == null) return;

        // No mover la cámara con el juego en pausa o terminado
        if (Time.timeScale > 0f)
        {
            if (Input.GetKey(KeyCode.Q)) giro -= velocidadRotacion * Time.deltaTime;
            if (Input.GetKey(KeyCode.E)) giro += velocidadRotacion * Time.deltaTime;

            // Clic derecho: girar y inclinar
            if (Input.GetMouseButton(1))
            {
                giro += Input.GetAxis("Mouse X") * sensibilidad;
                inclinacion -= Input.GetAxis("Mouse Y") * sensibilidad;
                inclinacion = Mathf.Clamp(inclinacion, inclinacionMin, inclinacionMax);
            }

            // Rueda: zoom
            float rueda = Input.GetAxis("Mouse ScrollWheel");
            if (rueda != 0f)
                distancia = Mathf.Clamp(distancia - rueda * velocidadZoom * 10f, distanciaMin, distanciaMax);
        }

        Vector3 deseada = objetivo.position + Posicion();
        float t = 1f - Mathf.Exp(-suavizado * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, deseada, t);
        transform.LookAt(objetivo.position + Vector3.up * alturaMirada);
    }
}
