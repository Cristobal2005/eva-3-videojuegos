using System.Collections.Generic;
using UnityEngine;

// Plataforma que se mueve de ida y vuelta y lleva al jugador encima.
// Se mueve con un Rigidbody kinematic (no la afecta la gravedad).
[RequireComponent(typeof(Rigidbody))]
public class PlataformaMovil : MonoBehaviour
{
    public Vector3 direccion = Vector3.right;  // eje de movimiento
    public float distancia = 2f;               // cuánto se aleja del centro
    public float velocidad = 1f;               // rapidez de la oscilación
    public float fase = 0f;                    // desfase para que no vayan sincronizadas

    Rigidbody rb;
    Collider col;
    Vector3 posInicial;
    readonly HashSet<Rigidbody> pasajeros = new HashSet<Rigidbody>();

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        col = GetComponent<Collider>();
        posInicial = transform.position;
    }

    void FixedUpdate()
    {
        float desfase = Mathf.Sin(Time.time * velocidad + fase) * distancia;
        Vector3 nueva = posInicial + direccion.normalized * desfase;
        Vector3 movimiento = nueva - rb.position;

        rb.MovePosition(nueva);

        // Arrastra a quien esté parado encima
        foreach (Rigidbody p in pasajeros)
            if (p != null) p.position += movimiento;
        pasajeros.Clear(); // OnCollisionStay los vuelve a agregar si siguen encima
    }

    void OnCollisionStay(Collision c)
    {
        if (c.rigidbody == null || c.rigidbody.isKinematic) return;
        // Solo si está encima (la parte baja del jugador está sobre la cara superior)
        if (c.collider.bounds.min.y >= col.bounds.max.y - 0.2f)
            pasajeros.Add(c.rigidbody);
    }
}
