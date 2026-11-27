#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AsignarSonidos
{
    [MenuItem("Juego/Asignar sonidos")]
    public static void Asignar()
    {
        AudioClip salto = Cargar("salto_retro");
        AudioClip interruptor = Cargar("interruptor_ui");
        AudioClip victoria = Cargar("victoria_retro");
        AudioClip derrota = Cargar("derrota_retro");

        Poner(GameObject.Find("Jugador").GetComponent<PlayerController3D>(), "sonidoSalto", salto);
        foreach (string n in new[] { "Interruptor1", "Interruptor2", "Interruptor3" })
            Poner(GameObject.Find(n).GetComponent<InterruptorPuerta>(), "sonidoActivar", interruptor);
        GameManager3D gm = GameObject.Find("GameManager").GetComponent<GameManager3D>();
        Poner(gm, "sonidoVictoria", victoria);
        Poner(gm, "sonidoDerrota", derrota);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Sonidos asignados y escena guardada");
    }

    static AudioClip Cargar(string nombre)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/" + nombre + ".ogg");
    }

    static void Poner(Object obj, string campo, AudioClip clip)
    {
        SerializedObject so = new SerializedObject(obj);
        so.FindProperty(campo).objectReferenceValue = clip;
        so.ApplyModifiedProperties();
    }
}
#endif
