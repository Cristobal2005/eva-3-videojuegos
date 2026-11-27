using System.Collections;
using UnityEngine;

// Interruptor: cambia de rojo a verde, suena y abre una puerta o activa un puente.
// Va en cada objeto con Tag "Interruptor".
[RequireComponent(typeof(AudioSource))]
public class InterruptorPuerta : MonoBehaviour
{
    public enum TipoAccion { AbrirPuerta, ActivarPuente }

    [Header("Acción")]
    public TipoAccion accion = TipoAccion.AbrirPuerta;
    public GameObject objetivo;                                   // la puerta o el puente
    public Vector3 desplazamientoPuerta = new Vector3(0f, 4.5f, 0f); // hacia dónde sube la puerta
    public float duracionApertura = 1.5f;

    [Header("Colores")]
    public Color colorInactivo = Color.red;
    public Color colorActivo = Color.green;

    [Header("Audio")]
    public AudioClip sonidoActivar;

    public bool Activado { get; private set; }

    Renderer rend;
    AudioSource audioSource;

    void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;

        AplicarColor(colorInactivo);

        // El puente empieza oculto
        if (accion == TipoAccion.ActivarPuente && objetivo != null)
            objetivo.SetActive(false);
    }

    // Lo llama RaycastInteract cuando el rayo golpea este interruptor
    public bool Activar()
    {
        if (Activado) return false; // solo se activa una vez
        Activado = true;

        AplicarColor(colorActivo);

        if (sonidoActivar != null) audioSource.PlayOneShot(sonidoActivar);

        if (objetivo != null)
        {
            if (accion == TipoAccion.AbrirPuerta) StartCoroutine(MoverPuerta());
            else objetivo.SetActive(true); // aparece el puente
        }
        else
        {
            Debug.LogWarning("InterruptorPuerta: falta asignar el objeto 'objetivo' en " + name);
        }

        if (GameManager3D.Instance != null) GameManager3D.Instance.RegistrarInterruptor();
        return true;
    }

    IEnumerator MoverPuerta()
    {
        Vector3 inicio = objetivo.transform.position;
        Vector3 fin = inicio + desplazamientoPuerta;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, duracionApertura);
            objetivo.transform.position = Vector3.Lerp(inicio, fin, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        objetivo.transform.position = fin;
    }

    // Funciona con URP (_BaseColor) y con render clásico (_Color)
    void AplicarColor(Color color)
    {
        if (rend == null) return;
        Material m = rend.material;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
    }
}
