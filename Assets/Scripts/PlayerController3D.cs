using UnityEngine;

// Movimiento, salto y colisiones del jugador (Rigidbody + Collider).
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(AudioSource))]
public class PlayerController3D : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 6f;
    public float fuerzaSalto = 7f;
    public float suavizadoGiro = 12f;
    public float tiempoCoyote = 0.12f;   // margen para saltar justo al borde
    public float limiteCaida = -30f;     // seguridad si falla la zona de caída
    public Transform modelo;             // hijo con los cubos/esferas del robot

    [Header("Audio")]
    public AudioClip sonidoSalto;

    Rigidbody rb;
    CapsuleCollider capsula;
    AudioSource audioSource;
    Transform camTransform;

    Vector3 direccionInput;
    bool saltoSolicitado;
    bool contactoSuelo;      // se marcó suelo en el último paso de física
    float tiempoSinSuelo;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsula = GetComponent<CapsuleCollider>();
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;

        // Evita que el personaje se vuelque
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.sleepThreshold = 0f; // nunca "se duerme" (si no, deja de detectar el suelo)

        // Material sin fricción para no pegarse a las paredes
        PhysicsMaterial mat = new PhysicsMaterial("SinFriccion");
        mat.dynamicFriction = 0f;
        mat.staticFriction = 0f;
        mat.frictionCombine = PhysicsMaterialCombine.Minimum;
        capsula.material = mat;
    }

    void Update()
    {
        if (!JuegoActivo())
        {
            direccionInput = Vector3.zero;
            saltoSolicitado = false;
            return;
        }

        if (camTransform == null && Camera.main != null)
            camTransform = Camera.main.transform;

        // Entrada (Input Manager clásico)
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // Movimiento relativo a la cámara (sin inclinación vertical)
        Vector3 adelante = camTransform != null ? camTransform.forward : Vector3.forward;
        Vector3 derecha = camTransform != null ? camTransform.right : Vector3.right;
        adelante.y = 0f; derecha.y = 0f;
        adelante.Normalize(); derecha.Normalize();

        direccionInput = adelante * v + derecha * h;
        if (direccionInput.sqrMagnitude > 1f) direccionInput.Normalize();

        if (Input.GetKeyDown(KeyCode.Space)) saltoSolicitado = true;

        // Gira solo el modelo visual hacia donde camina
        if (modelo != null && direccionInput.sqrMagnitude > 0.01f)
        {
            Quaternion objetivo = Quaternion.LookRotation(direccionInput, Vector3.up);
            modelo.rotation = Quaternion.Slerp(modelo.rotation, objetivo, suavizadoGiro * Time.deltaTime);
        }

        // Seguridad: si cae demasiado, pierde
        if (transform.position.y < limiteCaida)
            GameManager3D.Instance?.Perder("Caíste al vacío");
    }

    void FixedUpdate()
    {
        // Detección de suelo (con margen "coyote")
        if (contactoSuelo) tiempoSinSuelo = 0f;
        else tiempoSinSuelo += Time.fixedDeltaTime;
        contactoSuelo = false;
        bool enSuelo = tiempoSinSuelo <= tiempoCoyote;

        // Movimiento horizontal, conserva la velocidad vertical
        Vector3 vel = rb.linearVelocity;
        Vector3 objetivo = direccionInput * velocidad;
        rb.linearVelocity = new Vector3(objetivo.x, vel.y, objetivo.z);

        // Salto
        if (saltoSolicitado)
        {
            if (enSuelo)
            {
                rb.linearVelocity = new Vector3(objetivo.x, fuerzaSalto, objetivo.z);
                tiempoSinSuelo = tiempoCoyote + 1f; // evita doble salto
                Reproducir(sonidoSalto);
            }
            saltoSolicitado = false;
        }
    }

    // ---------- COLISIONES ----------
    void OnCollisionEnter(Collision c)
    {
        if (!JuegoActivo()) return;

        // Obstáculo móvil = derrota
        if (c.collider.CompareTag("Obstaculo"))
        {
            GameManager3D.Instance?.Perder("Te golpeó un obstáculo");
            return;
        }
        RevisarSuelo(c);
    }

    void OnCollisionStay(Collision c)
    {
        RevisarSuelo(c);
    }

    // Es suelo si la superficie mira hacia arriba y no vamos subiendo
    void RevisarSuelo(Collision c)
    {
        if (rb.linearVelocity.y > 1f) return;
        for (int i = 0; i < c.contactCount; i++)
        {
            if (c.GetContact(i).normal.y > 0.5f)
            {
                contactoSuelo = true;
                return;
            }
        }
    }

    // ---------- TRIGGERS ----------
    void OnTriggerEnter(Collider otro)
    {
        if (!JuegoActivo()) return;

        if (otro.CompareTag("ZonaCaida"))
            GameManager3D.Instance?.Perder("Caíste al vacío");
        else if (otro.CompareTag("Meta"))
            GameManager3D.Instance?.Ganar();
    }

    // ---------- AUXILIARES ----------
    bool JuegoActivo()
    {
        return GameManager3D.Instance == null || GameManager3D.Instance.Jugando;
    }

    void Reproducir(AudioClip clip)
    {
        if (clip != null && audioSource != null) audioSource.PlayOneShot(clip);
    }
}
