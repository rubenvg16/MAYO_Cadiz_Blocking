using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

static class MontarNivel3
{
    const string Escena = "Assets/_Project/Scenes/Nivel_3.unity";
    const string Arte = "Assets/_Project/Art/Sprites/N3/";

    const int OrdenEstructura = 1, OrdenObjeto = 3, OrdenComponente = 6, OrdenOla = 9;

    static PopuloLevel nivel;
    static Transform montaje;

    [MenuItem("MAPA DE BITS/Montar objetos del nivel 3")]
    static void Montar()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Sal del modo Play antes de montar el nivel 3.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var escena = EditorSceneManager.OpenScene(Escena);
        nivel = Object.FindAnyObjectByType<PopuloLevel>();

        MontarNivel1.Borrar(GameObject.Find("Montaje nivel 3"));
        montaje = new GameObject("Montaje nivel 3").transform;

        var banco = Bloque("Banco del paseo");
        EsconderBloque(banco);
        banco.position = new Vector3(8, .25f, 0);
        banco.localScale = new Vector3(2.1f, .5f, 1);
        Dibujo("07_Objetos/CAD-N3-01", 6.95f, -.33f, banco, OrdenEstructura);

        var garita = Bloque("Garita");
        EsconderBloque(garita);
        Dibujo("Variantes_v43/CAD-N3-03_Garita_refugio_V43", 31.12f, -.2f, garita, OrdenEstructura);

        MontarOla("Golpe de ola 1", "CAD-N3-02_Ola_Baja", 0);
        MontarOla("Ola junto a la garita", "CAD-N3-02_Ola_Baja", 3);
        MontarOla("Ola alta sobre el adarve", "CAD-N3-08_Ola_Alta", 3);

        MontarRecogible("Caramelos", "07_Objetos/CAD-N3-04", 42.295f, .175f, false);
        Dibujo("07_Objetos/CAD-N3-01", 41.45f, -.33f, montaje, OrdenEstructura);

        for (int i = 1; i <= 4; i++) EsconderBloque(Bloque("Escalera al adarve · " + i));
        Dibujo("07_Objetos/CAD-N3-05_Escalera", 45, 0, montaje, OrdenEstructura);

        var adarve = Bloque("Adarve sobre el hueco de mar");
        EsconderBloque(adarve);
        adarve.position = new Vector3(58, 1.5f, 0);
        adarve.localScale = new Vector3(20, 3, 1);
        Dibujo("07_Objetos/CAD-N3-06_Adarve", 48, 0, adarve, OrdenEstructura);
        foreach (float x in new[] { 49.3f, 52.3f, 55.25f, 57.4f, 60.9f, 64.4f, 67.1f })
            Dibujo("07_Objetos/CAD-N3-06_Almena", x, 2.98f, montaje, OrdenEstructura);

        MontarRecogible("Hoja del cuplé 3", "07_Objetos/CAD-N3-09", 66.5f, 3, true);

        MontarBaluarte();
        MontarGuitarrista();

        var farola = Bloque("Farola");
        EsconderBloque(farola);
        Dibujo("07_Objetos/CAD-N3-15", 89.3f, 2.045f, farola, OrdenEstructura);

        MontarNivel2.MontarMunicipal(montaje, nivel, "Municipal · ronda 88–95 m", 91, 88, 95,
            new[] { farola.GetComponent<Collider2D>() });

        MontarPuntosDeControlYSalida();

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("Nivel 3 montado.");
    }

    static void MontarOla(string nombre, string archivo, float desfase)
    {
        var zona = Bloque(nombre);
        EsconderBloque(zona);
        MontarNivel1.Componente<BoxCollider2D>(zona.gameObject).isTrigger = true;

        var fotogramas = new Sprite[4];
        for (int i = 0; i < 4; i++)
            fotogramas[i] = MontarNivel1.CargarSprite(Arte + "Olas_jugables/" + archivo + "_F0" + (i + 1) + ".png");

        var dibujo = new GameObject("Arte").AddComponent<SpriteRenderer>();
        dibujo.sprite = fotogramas[0];
        dibujo.sortingOrder = OrdenOla;
        dibujo.transform.position = zona.position;
        dibujo.transform.SetParent(zona, true);

        var ola = MontarNivel1.Componente<Ola>(zona.gameObject);
        ola.dibujo = dibujo;
        ola.fotogramas = fotogramas;
        ola.periodo = 6;
        ola.desfase = desfase;
        ola.empuje = -7;
    }

    static void MontarBaluarte()
    {
        var baluarte = Bloque("Baluarte");
        EsconderBloque(baluarte);
        baluarte.position = new Vector3(80.065f, 2.6f, 0);
        baluarte.localScale = new Vector3(8.2f, 5.2f, 1);
        Dibujo("07_Objetos/CAD-N3-11_Baluarte_inferior", 75.965f, 0, baluarte, OrdenEstructura);
        Dibujo("07_Objetos/CAD-N3-11_Baluarte_superior", 75.965f, 3, baluarte, OrdenEstructura);
        Dibujo("07_Objetos/CAD-N3-11_Garita_de_vigia", 76.2f, 5.2f, montaje, OrdenEstructura);

        Bloque("Apoyo del baluarte").gameObject.SetActive(false);
        Bloque("Rampa al baluarte").gameObject.SetActive(false);
        Dibujo("07_Objetos/CAD-N3-10_Rampa", 72, 0, montaje, OrdenEstructura);
        for (int i = 0; i < 4; i++)
        {
            float alto = 1.3f * (i + 1);
            var escalon = new GameObject("Escalón del baluarte " + (i + 1)).AddComponent<BoxCollider2D>();
            escalon.transform.SetParent(montaje);
            escalon.transform.position = new Vector3(72.5f + i, alto / 2, 0);
            escalon.transform.localScale = new Vector3(1, alto, 1);
        }

        EsconderBloque(Bloque("Escalón de bajada"));
        EsconderBloque(Bloque("Segundo escalón"));
        Dibujo("07_Objetos/CAD-N3-13_Escalon", 84.2f, 0, montaje, OrdenEstructura);
    }

    static void MontarGuitarrista()
    {
        var dibujo = Dibujo("07_Objetos/CAD-N3-12", 81, 5.2f, montaje, OrdenComponente);
        dibujo.name = "El de la otra guitarra";
        dibujo.gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
        var componente = dibujo.gameObject.AddComponent<Componente>();
        componente.nivel = nivel;
        componente.valePor = 2;
    }

    static void MontarRecogible(string nombre, string archivo, float x, float y, bool esHoja)
    {
        var bloque = Bloque(nombre);
        EsconderBloque(bloque);
        Dibujo(archivo, x, y, bloque, OrdenObjeto);
        MontarNivel1.Componente<BoxCollider2D>(bloque.gameObject).isTrigger = true;
        var recogible = MontarNivel1.Componente<Recogible>(bloque.gameObject);
        recogible.nivel = nivel;
        recogible.esHoja = esHoja;
    }

    static void MontarPuntosDeControlYSalida()
    {
        float[] x = { 1, 21, 45, 71 };
        var puntos = new Transform[x.Length];
        for (int i = 0; i < x.Length; i++)
        {
            puntos[i] = new GameObject("Punto de control " + (i + 1)).transform;
            puntos[i].SetParent(montaje);
            puntos[i].position = new Vector3(x[i], 0, 0);
        }

        var salida = Bloque("Salida · Nivel siguiente");
        var zona = MontarNivel1.Componente<BoxCollider2D>(salida.gameObject);
        zona.isTrigger = true;
        zona.size = new Vector2(1.5f, 4);

        nivel.layout.checkpoints = puntos;
        nivel.layout.exit = salida;
        EditorUtility.SetDirty(nivel.layout);
    }

    static Transform Bloque(string nombre) => MontarNivel2.Bloque(nombre);

    static void EsconderBloque(Transform bloque) => MontarNivel2.EsconderBloque(bloque);

    static SpriteRenderer Dibujo(string archivo, float x, float y, Transform padre, int orden)
    {
        var dibujo = new GameObject("Arte").AddComponent<SpriteRenderer>();
        dibujo.sprite = MontarNivel1.CargarSprite(Arte + archivo + ".png");
        dibujo.sortingOrder = orden;
        dibujo.transform.position = new Vector3(x, y, 0);
        dibujo.transform.SetParent(padre, true);
        return dibujo;
    }
}
