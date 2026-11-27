using System.Collections;
using UnityEngine;

// Dispara un Raycast con clic izquierdo hacia el mouse.
// Va en el objeto "Jugador". Si golpea un "Interruptor" lo activa.
public class RaycastInteract : MonoBehaviour
{
    [Header("Raycast")]
    public Camera camaraJuego;               // si está vacío usa Camera.main
    public float distanciaMaximaRayo = 100f; // largo del rayo desde la cámara
    public float alcanceJugador = 15f;       // distancia máx. jugador -> interruptor
    public string tagInterruptor = "Interruptor";

    [Header("Láser visual")]
    public Transform origenLaser;            // punto de salida (ej: pecho del robot)
    public float duracionLaser = 0.2f;
    public float grosorLaser = 0.06f;
    public Color colorLaser = Color.red;
    public Color colorLaserAcierto = Color.green;

    LineRenderer linea;
    Coroutine rutinaLaser;

    void Awake()
    {
        // Crea el LineRenderer por código si no existe
        linea = GetComponent<LineRenderer>();
        if (linea == null) linea = gameObject.AddComponent<LineRenderer>();

        linea.positionCount = 2;
        linea.useWorldSpace = true;
        linea.startWidth = grosorLaser;
        linea.endWidth = grosorLaser;
        linea.material = new Material(Shader.Find("Sprites/Default"));
        linea.enabled = false;
    }

    void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (GameManager3D.Instance != null && !GameManager3D.Instance.Jugando) return;
        // Si el clic es sobre un botón de la interfaz (ej. Pausa), no se dispara el rayo
        if (UnityEngine.EventSystems.EventSystem.current != null &&
            UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) return;
        Disparar();
    }

    void Disparar()
    {
        Camera cam = camaraJuego != null ? camaraJuego : Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("RaycastInteract: no hay cámara con tag MainCamera.");
            return;
        }

        // Rayo desde la cámara hacia la posición del mouse
        Ray rayo = cam.ScreenPointToRay(Input.mousePosition);

        // Golpes ordenados por distancia (ignora triggers como la zona de caída)
        RaycastHit[] golpes = Physics.RaycastAll(rayo, distanciaMaximaRayo, ~0, QueryTriggerInteraction.Ignore);
        System.Array.Sort(golpes, (a, b) => a.distance.CompareTo(b.distance));

        Vector3 origen = origenLaser != null ? origenLaser.position : transform.position + Vector3.up * 1.2f;
        Vector3 puntoFinal = rayo.origin + rayo.direction * distanciaMaximaRayo;
        InterruptorPuerta interruptor = null;

        foreach (RaycastHit golpe in golpes)
        {
            // Ignora al propio jugador
            if (golpe.collider.transform.IsChildOf(transform)) continue;

            puntoFinal = golpe.point;

            if (golpe.collider.CompareTag(tagInterruptor))
            {
                float distancia = Vector3.Distance(transform.position, golpe.point);
                if (distancia <= alcanceJugador)
                    interruptor = golpe.collider.GetComponentInParent<InterruptorPuerta>();
                else
                    Mensaje("Interruptor muy lejos, acércate", 1.5f);
            }
            break; // solo importa el primer objeto golpeado
        }

        bool acierto = interruptor != null;

        // Retroalimentación visual: Debug.DrawRay (se ve en la pestaña Scene) + láser
        Debug.DrawRay(rayo.origin, rayo.direction * distanciaMaximaRayo, Color.yellow, 2f);
        Debug.DrawLine(origen, puntoFinal, acierto ? Color.green : Color.red, 2f);
        MostrarLaser(origen, puntoFinal, acierto ? colorLaserAcierto : colorLaser);

        if (acierto)
        {
            Debug.Log("Raycast golpeó: " + interruptor.name);
            interruptor.Activar();
        }
    }

    void MostrarLaser(Vector3 desde, Vector3 hasta, Color color)
    {
        if (rutinaLaser != null) StopCoroutine(rutinaLaser);
        rutinaLaser = StartCoroutine(RutinaLaser(desde, hasta, color));
    }

    IEnumerator RutinaLaser(Vector3 desde, Vector3 hasta, Color color)
    {
        linea.startColor = color;
        linea.endColor = color;
        linea.SetPosition(0, desde);
        linea.SetPosition(1, hasta);
        linea.enabled = true;
        yield return new WaitForSeconds(duracionLaser);
        linea.enabled = false;
    }

    void Mensaje(string texto, float segundos)
    {
        if (GameManager3D.Instance != null) GameManager3D.Instance.MostrarMensaje(texto, segundos);
    }
}
