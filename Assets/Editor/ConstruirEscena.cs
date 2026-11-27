#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Herramienta de editor: arma toda la escena del juego con un clic.
// Menú: Juego > Construir escena completa
public static class ConstruirEscena
{
    const string RutaEscena = "Assets/Escenas/Nivel.unity";

    // Si la escena todavía no existe, se construye sola al recargar scripts
    [InitializeOnLoadMethod]
    static void ConstruirSiFalta()
    {
        if (!File.Exists(RutaEscena))
            EditorApplication.delayCall += Construir;
    }

    [MenuItem("Juego/Construir escena completa")]
    public static void Construir()
    {
        if (TMP_Settings.instance == null)
        {
            EditorUtility.DisplayDialog("Falta TextMeshPro",
                "Importa primero: Window > TextMeshPro > Import TMP Essential Resources", "OK");
            return;
        }

        CrearCarpeta("Assets/Escenas");
        CrearCarpeta("Assets/Materiales");
        foreach (string t in new[] { "Interruptor", "Obstaculo", "ZonaCaida", "Meta" }) AsegurarTag(t);

        var escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // ---------- Materiales ----------
        Material mPlat = Mat("MatPlataforma", new Color(0.35f, 0.40f, 0.50f));
        Material mSalto = Mat("MatPlataformaSalto", new Color(0.30f, 0.55f, 0.65f));
        Material mPuerta = Mat("MatPuerta", new Color(0.85f, 0.45f, 0.10f));
        Material mPuente = Mat("MatPuente", new Color(0.60f, 0.85f, 1.00f));
        Material mObst = Mat("MatObstaculo", new Color(0.65f, 0.15f, 0.75f));
        Material mInt = Mat("MatInterruptor", Color.red);
        Material mMeta = Mat("MatMeta", new Color(0.1f, 0.9f, 0.2f));
        Material mCuerpo = Mat("MatRobotCuerpo", new Color(0.15f, 0.40f, 0.90f));
        Material mGris = Mat("MatRobotGris", new Color(0.75f, 0.75f, 0.80f));
        Material mVisor = Mat("MatRobotVisor", new Color(0.1f, 0.95f, 1f));

        // ---------- Plataformas ----------
        GameObject mundo = new GameObject("Mundo");
        Cubo("Plat_Inicio", new Vector3(0, -0.5f, 0), new Vector3(8, 1, 10), mPlat, mundo.transform);
        Cubo("Plat_Tramo1", new Vector3(0, -0.5f, 15), new Vector3(6, 1, 20), mPlat, mundo.transform);
        Cubo("Plat_Tramo2", new Vector3(0, -0.5f, 31), new Vector3(6, 1, 12), mPlat, mundo.transform);
        Cubo("Plat_Salto1", new Vector3(-1.5f, -0.5f, 41), new Vector3(3, 1, 3), mSalto, mundo.transform);
        Cubo("Plat_Salto2", new Vector3(1.5f, -0.5f, 46), new Vector3(3, 1, 3), mSalto, mundo.transform);
        Cubo("Plat_Salto3", new Vector3(0, -0.5f, 51), new Vector3(4, 1, 3), mSalto, mundo.transform);
        Cubo("Plat_Tramo3", new Vector3(0, -0.5f, 69), new Vector3(6, 1, 13), mPlat, mundo.transform);
        Cubo("Plat_Final", new Vector3(0, -0.5f, 84), new Vector3(6, 1, 16), mPlat, mundo.transform);

        GameObject puente = Cubo("Puente", new Vector3(0, -0.5f, 57.5f), new Vector3(3, 1, 10), mPuente, mundo.transform);
        GameObject puerta1 = Cubo("Puerta1", new Vector3(0, 2, 25.25f), new Vector3(6, 4, 0.5f), mPuerta, mundo.transform);
        GameObject puerta2 = Cubo("Puerta2", new Vector3(0, 2, 75.75f), new Vector3(6, 4, 0.5f), mPuerta, mundo.transform);

        // ---------- Interruptores ----------
        CrearInterruptor("Interruptor1", new Vector3(2.5f, 0.6f, 21), mInt, InterruptorPuerta.TipoAccion.AbrirPuerta, puerta1);
        CrearInterruptor("Interruptor2", new Vector3(1.2f, 0.6f, 51), mInt, InterruptorPuerta.TipoAccion.ActivarPuente, puente);
        CrearInterruptor("Interruptor3", new Vector3(-2.5f, 0.6f, 72), mInt, InterruptorPuerta.TipoAccion.AbrirPuerta, puerta2);

        // ---------- Obstáculos móviles ----------
        CrearObstaculo("Obstaculo1", new Vector3(0, 0.5f, 12), new Vector3(2, 1, 0.6f), mObst, ObstaculoMovil.Tipo.Deslizar, 0f);
        CrearObstaculo("Obstaculo2", new Vector3(0, 0.5f, 66), new Vector3(2.5f, 1, 0.6f), mObst, ObstaculoMovil.Tipo.Deslizar, 1.5f);
        CrearObstaculo("BarraGiratoria", new Vector3(0, 0.6f, 31), new Vector3(5, 0.5f, 0.4f), mObst, ObstaculoMovil.Tipo.Girar, 0f);

        // ---------- Zona de caída ----------
        GameObject zona = new GameObject("ZonaCaida");
        zona.transform.position = new Vector3(0, -12, 45);
        BoxCollider bz = zona.AddComponent<BoxCollider>();
        bz.isTrigger = true;
        bz.size = new Vector3(100, 2, 160);
        zona.tag = "ZonaCaida";

        // ---------- Meta ----------
        GameObject meta = Cubo("Meta", new Vector3(0, 1.5f, 90), new Vector3(6, 3, 2), mMeta, null);
        meta.GetComponent<BoxCollider>().isTrigger = true;
        meta.tag = "Meta";

        // ---------- Jugador ----------
        GameObject jugador = CrearJugador(mCuerpo, mGris, mVisor);

        // ---------- Cámara ----------
        Camera cam = Camera.main;
        cam.transform.position = new Vector3(0, 5.1f, -10);
        CameraFollow cf = cam.gameObject.AddComponent<CameraFollow>();
        cf.objetivo = jugador.transform;

        // ---------- UI + GameManager ----------
        CrearUI();

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena, RutaEscena);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(RutaEscena, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Escena construida y guardada en " + RutaEscena);
    }

    // ================= JUGADOR =================
    static GameObject CrearJugador(Material cuerpo, Material gris, Material visor)
    {
        GameObject j = new GameObject("Jugador");
        j.tag = "Player";
        j.transform.position = new Vector3(0, 0.1f, -2);

        CapsuleCollider cc = j.AddComponent<CapsuleCollider>();
        cc.center = new Vector3(0, 1, 0);
        cc.radius = 0.4f;
        cc.height = 2f;

        PlayerController3D pc = j.AddComponent<PlayerController3D>(); // agrega Rigidbody y AudioSource
        j.AddComponent<RaycastInteract>();

        Rigidbody rb = j.GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation; // congela X, Y, Z
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        GameObject modelo = new GameObject("Modelo");
        modelo.transform.SetParent(j.transform, false);
        pc.modelo = modelo.transform;

        Pieza("Cuerpo", PrimitiveType.Cube, modelo.transform, new Vector3(0, 1, 0), new Vector3(0.8f, 0.9f, 0.5f), cuerpo);
        Pieza("Cabeza", PrimitiveType.Cube, modelo.transform, new Vector3(0, 1.75f, 0), new Vector3(0.55f, 0.5f, 0.55f), gris);
        Pieza("Visor", PrimitiveType.Cube, modelo.transform, new Vector3(0, 1.78f, 0.28f), new Vector3(0.45f, 0.18f, 0.1f), visor);
        Pieza("Brazo_Izq", PrimitiveType.Capsule, modelo.transform, new Vector3(-0.55f, 1.05f, 0), new Vector3(0.2f, 0.45f, 0.2f), gris);
        Pieza("Brazo_Der", PrimitiveType.Capsule, modelo.transform, new Vector3(0.55f, 1.05f, 0), new Vector3(0.2f, 0.45f, 0.2f), gris);
        Pieza("Pierna_Izq", PrimitiveType.Cube, modelo.transform, new Vector3(-0.2f, 0.27f, 0), new Vector3(0.25f, 0.55f, 0.3f), gris);
        Pieza("Pierna_Der", PrimitiveType.Cube, modelo.transform, new Vector3(0.2f, 0.27f, 0), new Vector3(0.25f, 0.55f, 0.3f), gris);

        GameObject origen = new GameObject("OrigenLaser");
        origen.transform.SetParent(j.transform, false);
        origen.transform.localPosition = new Vector3(0, 1.2f, 0.3f);
        j.GetComponent<RaycastInteract>().origenLaser = origen.transform;

        return j;
    }

    static void Pieza(string nombre, PrimitiveType tipo, Transform padre, Vector3 pos, Vector3 esc, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(tipo);
        g.name = nombre;
        g.transform.SetParent(padre, false);
        g.transform.localPosition = pos;
        g.transform.localScale = esc;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        Object.DestroyImmediate(g.GetComponent<Collider>()); // el robot solo usa el collider del padre
    }

    // ================= INTERRUPTORES / OBSTÁCULOS =================
    static void CrearInterruptor(string nombre, Vector3 pos, Material mat, InterruptorPuerta.TipoAccion accion, GameObject objetivo)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        g.name = nombre;
        g.transform.position = pos;
        g.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
        g.GetComponent<Renderer>().sharedMaterial = mat;
        g.tag = "Interruptor";
        InterruptorPuerta ip = g.AddComponent<InterruptorPuerta>();
        ip.accion = accion;
        ip.objetivo = objetivo;
    }

    static void CrearObstaculo(string nombre, Vector3 pos, Vector3 esc, Material mat, ObstaculoMovil.Tipo tipo, float fase)
    {
        GameObject g = Cubo(nombre, pos, esc, mat, null);
        g.tag = "Obstaculo";
        ObstaculoMovil om = g.AddComponent<ObstaculoMovil>(); // agrega Rigidbody
        om.tipo = tipo;
        om.fase = fase;
        Rigidbody rb = g.GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    // ================= UI =================
    static void CrearUI()
    {
        GameObject canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler cs = canvasGO.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.matchWidthOrHeight = 0.5f;

        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        Transform c = canvasGO.transform;

        // HUD
        TextMeshProUGUI tInt = Texto("TextoInterruptores", c, "Interruptores: 0/3", 44, TextAlignmentOptions.TopLeft,
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -25), new Vector2(700, 70));
        TextMeshProUGUI tEst = Texto("TextoEstado", c, "Clic izquierdo sobre los interruptores", 36, TextAlignmentOptions.Top,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(1000, 70));
        TextMeshProUGUI tTie = Texto("TextoTiempo", c, "Tiempo: 0.0 s", 44, TextAlignmentOptions.TopRight,
            new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-30, -25), new Vector2(600, 70));

        // Panel victoria
        GameObject pV = Panel("PanelVictoria", c, new Color(0.0f, 0.25f, 0.05f, 0.85f));
        Texto("Titulo", pV.transform, "¡GANASTE!", 100, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 180), new Vector2(1200, 150));
        TextMeshProUGUI tTV = Texto("TextoTiempoVictoria", pV.transform, "", 50, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 50), new Vector2(1000, 90));
        Button bV = Boton("BotonReiniciarVictoria", pV.transform, "Reiniciar", new Vector2(0, -110));

        // Panel derrota
        GameObject pD = Panel("PanelDerrota", c, new Color(0.30f, 0.0f, 0.0f, 0.85f));
        Texto("Titulo", pD.transform, "PERDISTE", 100, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 180), new Vector2(1200, 150));
        TextMeshProUGUI tD = Texto("TextoDerrota", pD.transform, "", 50, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 50), new Vector2(1000, 90));
        Button bD = Boton("BotonReiniciarDerrota", pD.transform, "Reiniciar", new Vector2(0, -110));

        // GameManager
        GameObject gmGO = new GameObject("GameManager");
        GameManager3D gm = gmGO.AddComponent<GameManager3D>();
        gm.textoInterruptores = tInt;
        gm.textoEstado = tEst;
        gm.textoTiempo = tTie;
        gm.panelVictoria = pV;
        gm.panelDerrota = pD;
        gm.textoDerrota = tD;
        gm.textoTiempoVictoria = tTV;
        gm.botonReiniciarVictoria = bV;
        gm.botonReiniciarDerrota = bD;

        pV.SetActive(false);
        pD.SetActive(false);
    }

    static GameObject Panel(string nombre, Transform padre, Color color)
    {
        GameObject g = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        g.transform.SetParent(padre, false);
        RectTransform rt = g.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        g.GetComponent<Image>().color = color;
        return g;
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
        Button b = g.GetComponent<Button>();
        b.targetGraphic = img;

        TextMeshProUGUI t = Texto("Texto", g.transform, etiqueta, 48, TextAlignmentOptions.Center,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        t.rectTransform.offsetMin = Vector2.zero;
        t.rectTransform.offsetMax = Vector2.zero;
        return b;
    }

    static TextMeshProUGUI Texto(string nombre, Transform padre, string contenido, float tam, TextAlignmentOptions alin,
        Vector2 anclaMin, Vector2 anclaMax, Vector2 pivote, Vector2 pos, Vector2 tamano)
    {
        GameObject g = new GameObject(nombre, typeof(RectTransform));
        g.transform.SetParent(padre, false);
        TextMeshProUGUI t = g.AddComponent<TextMeshProUGUI>();
        t.text = contenido;
        t.fontSize = tam;
        t.alignment = alin;
        t.color = Color.white;
        t.raycastTarget = false;
        RectTransform rt = t.rectTransform;
        rt.anchorMin = anclaMin;
        rt.anchorMax = anclaMax;
        rt.pivot = pivote;
        rt.anchoredPosition = pos;
        rt.sizeDelta = tamano;
        return t;
    }

    // ================= AUXILIARES =================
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

    static void CrearCarpeta(string ruta)
    {
        if (!AssetDatabase.IsValidFolder(ruta))
            AssetDatabase.CreateFolder(Path.GetDirectoryName(ruta).Replace("\\", "/"), Path.GetFileName(ruta));
    }

    static void AsegurarTag(string tag)
    {
        SerializedObject tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tags = tm.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tm.ApplyModifiedProperties();
    }
}
#endif
