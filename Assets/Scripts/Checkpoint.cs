using UnityEngine;

// Bandera de control. Al tocarla, el jugador guarda su progreso:
// si pierde, puede reaparecer aquí con el botón "Reaparecer".
// Necesita un Collider con "Is Trigger" activado.
public class Checkpoint : MonoBehaviour
{
    public Renderer bandera;          // la tela de la bandera
    public Material materialActivo;   // material verde al activarse

    bool activado;

    void OnTriggerEnter(Collider otro)
    {
        if (activado || !otro.CompareTag("Player")) return;
        activado = true;

        if (bandera != null && materialActivo != null) bandera.sharedMaterial = materialActivo;
        if (GameManager3D.Instance != null) GameManager3D.Instance.RegistrarCheckpoint(transform.position);
    }
}
