#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Hace los obstáculos más difíciles:
//  - Muros deslizantes: más anchos (casi todo el ancho de la plataforma) y más altos que el salto,
//    así no se pasan por una esquina ni saltando; hay que cruzar justo cuando se abre el lado.
//  - Barras giratorias: más largas que la plataforma, así no hay esquina segura; hay que saltarlas.
public static class AumentarDificultad
{
    [MenuItem("Juego/Aumentar dificultad")]
    public static void Aumentar()
    {
        int muros = 0, barras = 0;
        GameObject[] obstaculos = GameObject.FindGameObjectsWithTag("Obstaculo");

        foreach (GameObject g in obstaculos)
        {
            ObstaculoMovil om = g.GetComponent<ObstaculoMovil>();
            if (om == null) continue;

            float z = g.transform.position.z;
            bool tramoAncho = z > 222f && z < 238f;   // el tramo 7 mide 8 de ancho; el resto 6
            Vector3 pos = g.transform.position;
            Vector3 esc = g.transform.localScale;

            if (om.tipo == ObstaculoMovil.Tipo.Deslizar)
            {
                float ancho = tramoAncho ? 6.6f : 4.6f;
                om.distancia = tramoAncho ? 2f : 1.8f;
                g.transform.localScale = new Vector3(ancho, 3.2f, 0.6f);
                g.transform.position = new Vector3(pos.x, 1.6f, pos.z);
                muros++;
            }
            else
            {
                if (esc.x < 4f) { /* viga angosta: se deja igual */ }
                else
                {
                    float largo = tramoAncho ? 8.6f : 6.8f;
                    g.transform.localScale = new Vector3(largo, 0.8f, 0.5f);
                    g.transform.position = new Vector3(pos.x, 0.6f, pos.z);
                    barras++;
                }
            }
            EditorUtility.SetDirty(om);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Dificultad aumentada: " + muros + " muros y " + barras + " barras. Escena guardada");
    }
}
#endif
