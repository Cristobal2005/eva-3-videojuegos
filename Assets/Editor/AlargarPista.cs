#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Alarga la pista: agrega más tramos, saltos y obstáculos después de la zona final,
// y mueve la Meta al nuevo final. Los 3 interruptores se mantienen.
public static class AlargarPista
{
    [MenuItem("Juego/Alargar pista")]
    public static void Alargar()
    {
        GameObject mundo = GameObject.Find("Mundo");
        if (mundo == null) { Debug.LogError("No existe el objeto Mundo"); return; }
        if (GameObject.Find("Plat_Tramo4") != null) { Debug.Log("La pista ya está alargada"); return; }

        Material mPlat = Cargar("MatPlataforma");
        Material mSalto = Cargar("MatPlataformaSalto");
        Material mObst = Cargar("MatObstaculo");

        // ---------- Plataformas nuevas ----------
        Plataforma("Plat_Tramo4", new Vector3(0, -0.5f, 100), new Vector3(6, 1, 16), mPlat, mundo.transform);
        Plataforma("Plat_Salto4", new Vector3(-1.5f, -0.5f, 111), new Vector3(3, 1, 3), mSalto, mundo.transform);
        Plataforma("Plat_Salto5", new Vector3(1.5f, -0.5f, 116), new Vector3(3, 1, 3), mSalto, mundo.transform);
        Plataforma("Plat_Salto6", new Vector3(-1.5f, -0.5f, 121), new Vector3(3, 1, 3), mSalto, mundo.transform);
        Plataforma("Plat_Tramo5", new Vector3(0, -0.5f, 137.5f), new Vector3(6, 1, 26), mPlat, mundo.transform);
        Plataforma("Plat_Meta", new Vector3(0, -0.5f, 157), new Vector3(6, 1, 13), mPlat, mundo.transform);

        // ---------- Obstáculos nuevos ----------
        // Tramo final original (después de la Puerta2)
        Obstaculo("Obstaculo6", new Vector3(0, 0.5f, 82), new Vector3(2.5f, 1, 0.6f), mObst, ObstaculoMovil.Tipo.Deslizar, 0f, 2.2f, 0f);
        Obstaculo("Obstaculo7", new Vector3(0, 0.5f, 88), new Vector3(2.5f, 1, 0.6f), mObst, ObstaculoMovil.Tipo.Deslizar, 3.1f, 2.2f, 0f);
        // Tramo 4
        Obstaculo("Obstaculo3", new Vector3(0, 0.5f, 96), new Vector3(2.5f, 1, 0.6f), mObst, ObstaculoMovil.Tipo.Deslizar, 0f, 2.6f, 0f);
        Obstaculo("BarraGiratoria2", new Vector3(0, 0.6f, 104), new Vector3(5, 0.5f, 0.4f), mObst, ObstaculoMovil.Tipo.Girar, 0f, 0f, -120f);
        // Tramo 5
        Obstaculo("Obstaculo4", new Vector3(0, 0.5f, 128), new Vector3(2.5f, 1, 0.6f), mObst, ObstaculoMovil.Tipo.Deslizar, 0f, 3f, 0f);
        Obstaculo("Obstaculo5", new Vector3(0, 0.5f, 134), new Vector3(2.5f, 1, 0.6f), mObst, ObstaculoMovil.Tipo.Deslizar, 1.57f, 3f, 0f);
        Obstaculo("BarraGiratoria3", new Vector3(0, 0.6f, 142), new Vector3(5, 0.5f, 0.4f), mObst, ObstaculoMovil.Tipo.Girar, 0f, 0f, 150f);
        // Antes de la meta
        Obstaculo("Obstaculo8", new Vector3(0, 0.5f, 153), new Vector3(2.5f, 1, 0.6f), mObst, ObstaculoMovil.Tipo.Deslizar, 0.8f, 3.2f, 0f);

        // ---------- Zona de caída más grande ----------
        GameObject zona = GameObject.Find("ZonaCaida");
        if (zona != null)
        {
            zona.transform.position = new Vector3(0, -12, 80);
            zona.GetComponent<BoxCollider>().size = new Vector3(100, 2, 260);
        }

        // ---------- Meta al nuevo final ----------
        GameObject meta = GameObject.Find("Meta");
        if (meta != null) meta.transform.position = new Vector3(0, 1.5f, 160);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Pista alargada y escena guardada");
    }

    static Material Cargar(string nombre)
    {
        return AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/" + nombre + ".mat");
    }

    static void Plataforma(string nombre, Vector3 pos, Vector3 esc, Material mat, Transform padre)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = nombre;
        g.transform.position = pos;
        g.transform.localScale = esc;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        g.transform.SetParent(padre, true);
    }

    static void Obstaculo(string nombre, Vector3 pos, Vector3 esc, Material mat, ObstaculoMovil.Tipo tipo,
                          float fase, float velocidad, float velocidadGiro)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = nombre;
        g.transform.position = pos;
        g.transform.localScale = esc;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        g.tag = "Obstaculo";
        ObstaculoMovil om = g.AddComponent<ObstaculoMovil>(); // agrega el Rigidbody
        om.tipo = tipo;
        om.fase = fase;
        if (tipo == ObstaculoMovil.Tipo.Deslizar) om.velocidad = velocidad;
        else om.velocidadGiro = velocidadGiro;
        Rigidbody rb = g.GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }
}
#endif
