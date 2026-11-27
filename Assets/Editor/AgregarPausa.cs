#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Agrega a la escena el botón "Pausa" y el panel de pausa, y los conecta al GameManager.
public static class AgregarPausa
{
    [MenuItem("Juego/Agregar pausa")]
    public static void Agregar()
    {
        GameObject canvas = GameObject.Find("Canvas");
        GameManager3D gm = GameObject.Find("GameManager").GetComponent<GameManager3D>();
        if (canvas == null || gm == null) { Debug.LogError("Falta Canvas o GameManager"); return; }
        if (canvas.transform.Find("PanelPausa") != null) { Debug.Log("La pausa ya existe"); return; }

        Transform c = canvas.transform;

        // Botón del HUD (arriba a la derecha, bajo el tiempo)
        Button bPausa = Boton("BotonPausa", c, "Pausa", new Vector2(1, 1), new Vector2(-30, -110), new Vector2(260, 80), 40);

        // Panel de pausa
        GameObject panel = new GameObject("PanelPausa", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(c, false);
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0f, 0f, 0.15f, 0.8f);

        Texto("Titulo", panel.transform, "PAUSA", 100, new Vector2(0, 180), new Vector2(1200, 150));
        Button bCont = Boton("BotonContinuar", panel.transform, "Continuar", new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(380, 100), 48);
        Button bReini = Boton("BotonReiniciarPausa", panel.transform, "Reiniciar", new Vector2(0.5f, 0.5f), new Vector2(0, -110), new Vector2(380, 100), 48);
        panel.SetActive(false);

        SerializedObject so = new SerializedObject(gm);
        so.FindProperty("panelPausa").objectReferenceValue = panel;
        so.FindProperty("botonPausa").objectReferenceValue = bPausa;
        so.FindProperty("botonContinuar").objectReferenceValue = bCont;
        so.FindProperty("botonReiniciarPausa").objectReferenceValue = bReini;
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Pausa agregada y escena guardada");
    }

    static Button Boton(string nombre, Transform padre, string etiqueta, Vector2 ancla, Vector2 pos, Vector2 tam, float fuente)
    {
        GameObject g = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
        g.transform.SetParent(padre, false);
        RectTransform rt = g.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = ancla;
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        Image img = g.GetComponent<Image>();
        img.color = new Color(0.15f, 0.55f, 0.95f);
        g.GetComponent<Button>().targetGraphic = img;

        TextMeshProUGUI t = Texto("Texto", g.transform, etiqueta, fuente, Vector2.zero, Vector2.zero);
        t.rectTransform.anchorMin = Vector2.zero;
        t.rectTransform.anchorMax = Vector2.one;
        t.rectTransform.offsetMin = Vector2.zero;
        t.rectTransform.offsetMax = Vector2.zero;
        return g.GetComponent<Button>();
    }

    static TextMeshProUGUI Texto(string nombre, Transform padre, string contenido, float fuente, Vector2 pos, Vector2 tam)
    {
        GameObject g = new GameObject(nombre, typeof(RectTransform));
        g.transform.SetParent(padre, false);
        TextMeshProUGUI t = g.AddComponent<TextMeshProUGUI>();
        t.text = contenido;
        t.fontSize = fuente;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        t.raycastTarget = false;
        RectTransform rt = t.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        return t;
    }
}
#endif
