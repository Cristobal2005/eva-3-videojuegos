#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Segunda ampliación: pista más larga, 3 interruptores nuevos (algunos se mueven),
// 2 puertas y 1 puente más, vigas angostas, más saltos y obstáculos más rápidos.
public static class AlargarPista2
{
    [MenuItem("Juego/Alargar pista 2")]
    public static void Alargar()
    {
        GameObject mundo = GameObject.Find("Mundo");
        if (mundo == null) { Debug.LogError("No existe el objeto Mundo"); return; }
        if (GameObject.Find("Plat_Tramo6") != null) { Debug.Log("La ampliación 2 ya existe"); return; }

        Material mPlat = Cargar("MatPlataforma");
        Material mSalto = Cargar("MatPlataformaSalto");
        Material mPuerta = Cargar("MatPuerta");
        Material mPuente = Cargar("MatPuente");
        Material mObst = Cargar("MatObstaculo");
        Material mInt = Cargar("MatInterruptor");
        Transform m = mundo.transform;

        // ---------- Puerta 3 (al final de la plataforma anterior) ----------
        GameObject puerta3 = Cubo("Puerta3", new Vector3(0, 2, 163.25f), new Vector3(6, 4, 0.5f), mPuerta, m);

        // ---------- Tramo 6 ----------
        Cubo("Plat_Tramo6", new Vector3(0, -0.5f, 174), new Vector3(6, 1, 21), mPlat, m);

        // ---------- Vigas angostas ----------
        Cubo("Plat_Viga1", new Vector3(0, -0.5f, 193), new Vector3(1.5f, 1, 14), mSalto, m);

        // ---------- Saltos en zigzag ----------
        Cubo("Plat_Salto7", new Vector3(2, -0.5f, 204), new Vector3(2.5f, 1, 2.5f), mSalto, m);
        Cubo("Plat_Salto8", new Vector3(-2, -0.5f, 209), new Vector3(2.5f, 1, 2.5f), mSalto, m);
        Cubo("Plat_Salto9", new Vector3(2, -0.5f, 214), new Vector3(2.5f, 1, 2.5f), mSalto, m);
        Cubo("Plat_Salto10", new Vector3(-2, -0.5f, 219), new Vector3(2.5f, 1, 2.5f), mSalto, m);

        // ---------- Tramo 7 + puente 2 ----------
        Cubo("Plat_Tramo7", new Vector3(0, -0.5f, 230), new Vector3(8, 1, 16), mPlat, m);
        GameObject puente2 = Cubo("Puente2", new Vector3(0, -0.5f, 243), new Vector3(3, 1, 10), mPuente, m);
        Cubo("Plat_Final2", new Vector3(0, -0.5f, 256), new Vector3(6, 1, 16), mPlat, m);
        GameObject puerta4 = Cubo("Puerta4", new Vector3(0, 2, 263.75f), new Vector3(6, 4, 0.5f), mPuerta, m);
        Cubo("Plat_Meta2", new Vector3(0, -0.5f, 270.5f), new Vector3(6, 1, 13), mPlat, m);

        // ---------- Interruptores nuevos ----------
        // 4: se mueve de lado a lado (hay que acertarle en movimiento)
        Interruptor("Interruptor4", new Vector3(0, 0.6f, 159), mInt, InterruptorPuerta.TipoAccion.AbrirPuerta, puerta3, true, 2.2f, 2f, 0f);
        // 5: quieto, pero la barra giratoria le tapa el rayo
        Interruptor("Interruptor5", new Vector3(3, 0.6f, 236), mInt, InterruptorPuerta.TipoAccion.ActivarPuente, puente2, false, 0f, 0f, 0f);
        // 6: se mueve rápido y está detrás de un obstáculo
        Interruptor("Interruptor6", new Vector3(0, 0.6f, 259), mInt, InterruptorPuerta.TipoAccion.AbrirPuerta, puerta4, true, 2.4f, 3f, 1f);

        // ---------- Obstáculos nuevos ----------
        Obstaculo("Obstaculo9", new Vector3(0, 0.5f, 168), new Vector3(2.5f, 1, 0.6f), mObst, ObstaculoMovil.Tipo.Deslizar, 0f, 3.5f, 0f);
        Obstaculo("Obstaculo10", new Vector3(0, 0.5f, 172), new Vector3(2.5f, 1, 0.6f), mObst, ObstaculoMovil.Tipo.Deslizar, 2f, 3.5f, 0f);
        Obstaculo("BarraGiratoria4", new Vector3(0, 0.6f, 179), new Vector3(5, 0.5f, 0.4f), mObst, ObstaculoMovil.Tipo.Girar, 0f, 0f, 180f);
        Obstaculo("BarraGiratoria5", new Vector3(0, 0.6f, 193), new Vector3(3.5f, 0.5f, 0.4f), mObst, ObstaculoMovil.Tipo.Girar, 0f, 0f, -140f);
        Obstaculo("BarraGiratoria6", new Vector3(0, 0.6f, 233), new Vector3(7, 0.5f, 0.4f), mObst, ObstaculoMovil.Tipo.Girar, 0f, 0f, 100f);
        Obstaculo("Obstaculo11", new Vector3(0, 0.5f, 225), new Vector3(3, 1, 0.6f), mObst, ObstaculoMovil.Tipo.Deslizar, 0f, 3f, 0f);
        Obstaculo("Obstaculo12", new Vector3(0, 0.5f, 252), new Vector3(2.5f, 1, 0.6f), mObst, ObstaculoMovil.Tipo.Deslizar, 0.5f, 3.5f, 0f);
        Obstaculo("Obstaculo13", new Vector3(0, 0.5f, 267), new Vector3(2.5f, 1, 0.6f), mObst, ObstaculoMovil.Tipo.Deslizar, 0f, 3.8f, 0f);
        Obstaculo("BarraGiratoria7", new Vector3(0, 0.6f, 272), new Vector3(5, 0.5f, 0.4f), mObst, ObstaculoMovil.Tipo.Girar, 0f, 0f, 200f);

        // ---------- Zona de caída más grande ----------
        GameObject zona = GameObject.Find("ZonaCaida");
        if (zona != null)
        {
            zona.transform.position = new Vector3(0, -12, 130);
            zona.GetComponent<BoxCollider>().size = new Vector3(100, 2, 420);
        }

        // ---------- Meta al nuevo final ----------
        GameObject meta = GameObject.Find("Meta");
        if (meta != null) meta.transform.position = new Vector3(0, 1.5f, 275);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Pista alargada 2 y escena guardada");
    }

    static Material Cargar(string nombre)
    {
        return AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/" + nombre + ".mat");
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

    static void Interruptor(string nombre, Vector3 pos, Material mat, InterruptorPuerta.TipoAccion accion, GameObject objetivo,
                            bool seMueve, float distancia, float velocidad, float fase)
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

        if (seMueve)
        {
            // Reutiliza ObstaculoMovil, pero sin tag "Obstaculo": se mueve y no mata
            ObstaculoMovil om = g.AddComponent<ObstaculoMovil>();
            om.tipo = ObstaculoMovil.Tipo.Deslizar;
            om.distancia = distancia;
            om.velocidad = velocidad;
            om.fase = fase;
            Rigidbody rb = g.GetComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    static void Obstaculo(string nombre, Vector3 pos, Vector3 esc, Material mat, ObstaculoMovil.Tipo tipo,
                          float fase, float velocidad, float velocidadGiro)
    {
        GameObject g = Cubo(nombre, pos, esc, mat, null);
        g.tag = "Obstaculo";
        ObstaculoMovil om = g.AddComponent<ObstaculoMovil>();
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
