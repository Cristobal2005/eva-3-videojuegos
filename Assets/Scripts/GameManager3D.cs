/*
 * ==========================================================
 *  PROYECTO: Carrera de Obstáculos 3D con Interruptores
 *  INTEGRANTES: Cristobal Sandoval
 * ==========================================================
 */
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// Controla el HUD, el tiempo, la victoria, la derrota y el reinicio.
[RequireComponent(typeof(AudioSource))]
public class GameManager3D : MonoBehaviour
{
    public static GameManager3D Instance { get; private set; }

    [Header("HUD (TextMeshPro)")]
    public TMP_Text textoInterruptores;
    public TMP_Text textoEstado;
    public TMP_Text textoTiempo;

    [Header("Paneles")]
    public GameObject panelVictoria;
    public GameObject panelDerrota;
    public TMP_Text textoDerrota;          // opcional: muestra el motivo
    public TMP_Text textoTiempoVictoria;   // opcional: muestra el tiempo final
    public Button botonReiniciarVictoria;
    public Button botonReiniciarDerrota;
    public Button botonReaparecer;         // solo aparece si ya pasaste un checkpoint

    [Header("Pausa")]
    public GameObject panelPausa;
    public Button botonPausa;              // botón "Pausa" del HUD
    public Button botonContinuar;
    public Button botonReiniciarPausa;

    [Header("Audio")]
    public AudioClip sonidoVictoria;
    public AudioClip sonidoDerrota;
    public AudioClip sonidoCheckpoint;
    public AudioSource musica;             // música de fondo (en bucle)

    public bool Jugando { get; private set; }
    bool enPausa;
    bool hayCheckpoint;
    Vector3 puntoReaparicion;

    int interruptoresTotales;
    int interruptoresActivados;
    float tiempo;
    float tiempoMensaje;
    AudioSource audioSource;

    const string MensajeBase = "Clic izquierdo sobre los interruptores";

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f; // por si venimos de un reinicio
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // Cuenta los interruptores que hay en la escena
        interruptoresTotales = GameObject.FindGameObjectsWithTag("Interruptor").Length;

        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(false);
        if (panelPausa != null) panelPausa.SetActive(false);

        if (botonReiniciarVictoria != null) botonReiniciarVictoria.onClick.AddListener(Reiniciar);
        if (botonReiniciarDerrota != null) botonReiniciarDerrota.onClick.AddListener(Reiniciar);
        if (botonReaparecer != null) botonReaparecer.onClick.AddListener(ReaparecerEnCheckpoint);
        if (botonPausa != null) botonPausa.onClick.AddListener(AlternarPausa);
        if (botonContinuar != null) botonContinuar.onClick.AddListener(Reanudar);
        if (botonReiniciarPausa != null) botonReiniciarPausa.onClick.AddListener(Reiniciar);

        Jugando = true;
        ActualizarHUD();
        MostrarMensaje(MensajeBase, 4f);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) Reiniciar(); // atajo útil para probar
        if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape)) AlternarPausa();

        if (!Jugando) return;

        tiempo += Time.deltaTime;
        if (textoTiempo != null) textoTiempo.text = "Tiempo: " + tiempo.ToString("F1") + " s";

        // Vuelve al mensaje base cuando termina el temporizador
        if (tiempoMensaje > 0f)
        {
            tiempoMensaje -= Time.deltaTime;
            if (tiempoMensaje <= 0f && textoEstado != null) textoEstado.text = MensajeBase;
        }
    }

    // Lo llama cada InterruptorPuerta al activarse
    public void RegistrarInterruptor()
    {
        interruptoresActivados++;
        ActualizarHUD();
        MostrarMensaje("¡Interruptor " + interruptoresActivados + " activado!", 2.5f);
    }

    public void MostrarMensaje(string texto, float segundos)
    {
        if (textoEstado != null) textoEstado.text = texto;
        tiempoMensaje = segundos;
    }

    public void Ganar()
    {
        if (!Jugando) return;
        Jugando = false;

        if (textoTiempoVictoria != null) textoTiempoVictoria.text = "Tiempo: " + tiempo.ToString("F1") + " s";
        if (panelVictoria != null) panelVictoria.SetActive(true);
        if (musica != null) musica.Stop();
        if (sonidoVictoria != null) audioSource.PlayOneShot(sonidoVictoria);

        Time.timeScale = 0f;
    }

    public void Perder(string motivo)
    {
        if (!Jugando) return;
        Jugando = false;

        if (textoDerrota != null) textoDerrota.text = motivo;
        if (panelDerrota != null) panelDerrota.SetActive(true);
        if (botonReaparecer != null) botonReaparecer.gameObject.SetActive(hayCheckpoint);
        if (musica != null) musica.Pause();
        if (sonidoDerrota != null) audioSource.PlayOneShot(sonidoDerrota);

        Time.timeScale = 0f;
    }

    // Lo llama cada Checkpoint cuando el jugador lo toca
    public void RegistrarCheckpoint(Vector3 posicion)
    {
        if (hayCheckpoint && posicion.z <= puntoReaparicion.z) return; // solo se avanza
        hayCheckpoint = true;
        puntoReaparicion = posicion;
        MostrarMensaje("¡Checkpoint guardado!", 2.5f);
        if (sonidoCheckpoint != null) audioSource.PlayOneShot(sonidoCheckpoint);
    }

    // Botón "Reaparecer": vuelve al último checkpoint sin reiniciar el nivel
    public void ReaparecerEnCheckpoint()
    {
        if (!hayCheckpoint) return;

        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            Rigidbody rb = jugador.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.position = puntoReaparicion;
            }
            jugador.transform.position = puntoReaparicion;
        }

        if (panelDerrota != null) panelDerrota.SetActive(false);
        if (musica != null) musica.UnPause();
        Jugando = true;
        Time.timeScale = 1f;
        MostrarMensaje("Reapareciste en el checkpoint", 2.5f);
    }

    public void AlternarPausa()
    {
        if (enPausa) Reanudar();
        else Pausar();
    }

    public void Pausar()
    {
        if (!Jugando) return; // no se pausa si el juego ya terminó
        Jugando = false;
        enPausa = true;
        if (panelPausa != null) panelPausa.SetActive(true);
        if (musica != null) musica.Pause();
        Time.timeScale = 0f;
    }

    public void Reanudar()
    {
        if (!enPausa) return;
        enPausa = false;
        Jugando = true;
        if (panelPausa != null) panelPausa.SetActive(false);
        if (musica != null) musica.UnPause();
        Time.timeScale = 1f;
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f; // importante: si no, queda congelado
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ActualizarHUD()
    {
        if (textoInterruptores != null)
            textoInterruptores.text = "Interruptores: " + interruptoresActivados + "/" + interruptoresTotales;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
