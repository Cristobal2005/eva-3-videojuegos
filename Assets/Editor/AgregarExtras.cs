#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Agrega a la escena: checkpoints, música de fondo, plataformas móviles y un tramo final
// con plataforma de transporte. Conecta todo con el GameManager.
public static class AgregarExtras
{
    [MenuItem("Juego/Agregar checkpoints, musica y plataformas")]
    public static void Agregar()
    {
        if (GameObject.Find("Checkpoints") != null) { Debug.Log("Los extras ya están agregados"); return; }
        GameObject mundo = GameObject.Find("Mundo");
        GameObject gmGO = GameObject.Find("GameManager");
        GameObject canvas = GameObject.Find("Canvas");
        if (mundo == null || gmGO == null || canvas == null) { Debug.LogError("Falta Mundo, GameManager o Canvas"); return; }
        GameManager3D gm = gmGO.GetComponent<GameManager3D>();

        Material mInact = Mat("MatBanderaInactiva", new Color(0.65f, 0.65f, 0.65f));
        Material mAct = Mat("MatBanderaActiva", new Color(0.1f, 0.9f, 0.2f));
        Material mPoste = Mat("MatPoste", new Color(0.25f, 0.25f, 0.28f));
        Material mMovil = Mat("MatPlataformaMovil", new Color(0.95f, 0.65f, 0.15f));
        Material mPlat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/MatPlataforma.mat");
        Material mObst = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/MatObstaculo.mat");

        // ---------- Checkpoints ----------
        GameObject grupo = new GameObject("Checkpoints");
        float[] zs = { 36.2f, 64f, 93f, 126f, 165f, 249.5f, 276.3f };
        for (int i = 0; i < zs.Length; i++)
            CrearCheckpoint("Checkpoint" + (i + 1), zs[i], grupo.transform, mInact, mAct, mPoste);

        // ---------- Plataformas móviles (los saltos) ----------
        Mover("Plat_Salto2", Vector3.right, 1.5f, 1.2f, 0f, mMovil);
        Mover("Plat_Salto8", Vector3.forward, 1.2f, 1.0f, 0f, mMovil);
        Mover("Plat_Salto9", Vector3.forward, 1.2f, 1.3f, 1.5f, mMovil);
        Mover("Plat_Salto10", Vector3.forward, 1.2f, 1.6f, 3f, mMovil);

        // ---------- Tramo final con plataforma de transporte ----------
        GameObject transporte = Cubo("Plat_Transporte", new Vector3(0, -0.5f, 289), new Vector3(4, 1, 4), mMovil, mundo.transform);
        PlataformaMovil pm = transporte.AddComponent<PlataformaMovil>();
        pm.direccion = Vector3.forward;
        pm.distancia = 10f;
        pm.velocidad = 0.35f;

        Cubo("Plat_Meta3", new Vector3(0, -0.5f, 306), new Vector3(8, 1, 12), mPlat, mundo.transform);

        GameObject muro = Cubo("Obstaculo15", new Vector3(0, 1.6f, 303), new Vector3(6.6f, 3.2f, 0.6f), mObst, null);
        muro.tag = "Obstaculo";
        ObstaculoMovil om = muro.AddComponent<ObstaculoMovil>();
        om.tipo = ObstaculoMovil.Tipo.Deslizar;
        om.distancia = 2f;
        om.velocidad = 3f;
        Rigidbody rbm = muro.GetComponent<Rigidbody>();
        rbm.isKinematic = true;
        rbm.useGravity = false;

        GameObject meta = GameObject.Find("Meta");
        if (meta != null) meta.transform.position = new Vector3(0, 1.5f, 308);

        // ---------- Música de fondo ----------
        GameObject musicaGO = new GameObject("Musica");
        AudioSource src = musicaGO.AddComponent<AudioSource>();
        src.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/musica_fondo.ogg");
        src.loop = true;
        src.playOnAwake = true;
        src.volume = 0.35f;
        src.spatialBlend = 0f;

        // ---------- Botón "Reaparecer" en el panel de derrota ----------
        Transform panelD = canvas.transform.Find("PanelDerrota");
        Button bRea = null;
        if (panelD != null)
        {
            bRea = Boton("BotonReaparecer", panelD, "Reaparecer", new Vector2(0, -230));
            bRea.gameObject.SetActive(false);
        }

        // ---------- Conexión con el GameManager ----------
        SerializedObject so = new SerializedObject(gm);
        so.FindProperty("musica").objectReferenceValue = src;
        so.FindProperty("sonidoCheckpoint").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/checkpoint.ogg");
        if (bRea != null) so.FindProperty("botonReaparecer").objectReferenceValue = bRea;
        so.ApplyModifiedProperties();

        // ---------- Zona de caída cubre todo el largo ----------
        GameObject zona = GameObject.Find("ZonaCaida");
        if (zona != null)
        {
            zona.transform.position = new Vector3(0, -12, 140);
            zona.GetComponent<BoxCollider>().size = new Vector3(100, 2, 480);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Checkpoints, música y plataformas móviles agregados. Escena guardada");
    }

    static void CrearCheckpoint(string nombre, float z, Transform padre, Material mInact, Material mAct, Material mPoste)
    {
        GameObject cp = new GameObject(nombre);
        cp.transform.SetParent(padre, false);
        cp.transform.position = new Vector3(0, 0.1f, z);

        BoxCollider bc = cp.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.center = new Vector3(0, 2f, 0);
        bc.size = new Vector3(6, 4, 1);

        GameObject poste = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        poste.name = "Poste";
        poste.transform.SetParent(cp.transform, false);
        poste.transform.localPosition = new Vector3(2.6f, 1.2f, 0);
        poste.transform.localScale = new Vector3(0.12f, 1.2f, 0.12f);
        poste.GetComponent<Renderer>().sharedMaterial = mPoste;
        Object.DestroyImmediate(poste.GetComponent<Collider>());

        GameObject tela = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tela.name = "Bandera";
        tela.transform.SetParent(cp.transform, false);
        tela.transform.localPosition = new Vector3(2.1f, 2.0f, 0);
        tela.transform.localScale = new Vector3(1f, 0.6f, 0.06f);
        tela.GetComponent<Renderer>().sharedMaterial = mInact;
        Object.DestroyImmediate(tela.GetComponent<Collider>());

        Checkpoint c = cp.AddComponent<Checkpoint>();
        c.bandera = tela.GetComponent<Renderer>();
        c.materialActivo = mAct;
    }

    static void Mover(string nombre, Vector3 dir, float dist, float vel, float fase, Material mat)
    {
        GameObject g = GameObject.Find(nombre);
        if (g == null) { Debug.LogWarning("No se encontró " + nombre); return; }
        PlataformaMovil pm = g.AddComponent<PlataformaMovil>();
        pm.direccion = dir;
        pm.distancia = dist;
        pm.velocidad = vel;
        pm.fase = fase;
        g.GetComponent<Renderer>().sharedMaterial = mat;
    }

    static GameObject Cubo(string nombre, Vector3 pos, Vector3 esc, Material mat, Transform padre)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = nombre;
        g.transform.position = pos;
        g.transform.localScale = esc;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        if (padre != null) g.transform.SetParent(padre, true);
        return g;
    }

    static Material Mat(string nombre, Color color)
    {
        string ruta = "Assets/Materiales/" + nombre + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m == null)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, ruta);
        }
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Button Boton(string nombre, Transform padre, string etiqueta, Vector2 pos)
    {
        GameObject g = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
        g.transform.SetParent(padre, false);
        RectTransform rt = g.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(380, 100);
        Image img = g.GetComponent<Image>();
        img.color = new Color(0.15f, 0.55f, 0.95f);
        g.GetComponent<Button>().targetGraphic = img;

        GameObject tg = new GameObject("Texto", typeof(RectTransform));
        tg.transform.SetParent(g.transform, false);
        TextMeshProUGUI t = tg.AddComponent<TextMeshProUGUI>();
        t.text = etiqueta;
        t.fontSize = 48;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        t.raycastTarget = false;
        t.rectTransform.anchorMin = Vector2.zero;
        t.rectTransform.anchorMax = Vector2.one;
        t.rectTransform.offsetMin = Vector2.zero;
        t.rectTransform.offsetMax = Vector2.zero;
        return g.GetComponent<Button>();
    }
}
#endif
