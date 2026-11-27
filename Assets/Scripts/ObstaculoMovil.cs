using UnityEngine;

// Obstáculo que se desliza de lado a lado o gira. Tag: "Obstaculo".
// Al tocar al jugador, PlayerController3D activa la derrota.
[RequireComponent(typeof(Rigidbody))]
public class ObstaculoMovil : MonoBehaviour
{
    public enum Tipo { Deslizar, Girar }

    public Tipo tipo = Tipo.Deslizar;

    [Header("Deslizar")]
    public Vector3 direccion = Vector3.right; // eje de movimiento
    public float distancia = 2f;              // cuánto se aleja del centro
    public float velocidad = 2f;
    public float fase = 0f;                   // desfase para que no vayan sincronizados

    [Header("Girar")]
    public Vector3 eje = Vector3.up;
    public float velocidadGiro = 90f;         // grados por segundo

    Rigidbody rb;
    Vector3 posInicial;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;   // se mueve por código, no por física
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        posInicial = transform.position;
    }

    void FixedUpdate()
    {
        if (tipo == Tipo.Deslizar)
        {
            float desfase = Mathf.Sin(Time.time * velocidad + fase) * distancia;
            rb.MovePosition(posInicial + direccion.normalized * desfase);
        }
        else
        {
            Quaternion giro = Quaternion.Euler(eje.normalized * velocidadGiro * Time.fixedDeltaTime);
            rb.MoveRotation(rb.rotation * giro);
        }
    }
}
