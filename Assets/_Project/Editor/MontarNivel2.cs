using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

static class MontarNivel2
{
    const string Escena = "Assets/_Project/Scenes/Nivel_2.unity";
    const string Arte = "Assets/_Project/Art/Sprites/N2/";
    const string Sprites = "Assets/_Project/Art/Sprites/";

    const int OrdenEstructura = 1, OrdenObjeto = 3, OrdenVista = 4, OrdenPublico = 5, OrdenMunicipal = 7;

    static PopuloLevel nivel;
    static Transform montaje;

    [MenuItem("MAPA DE BITS/Montar objetos del nivel 2")]
    static void Montar()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Sal del modo Play antes de montar el nivel 2.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var escena = EditorSceneManager.OpenScene(Escena);
        nivel = Object.FindAnyObjectByType<PopuloLevel>();

        MontarNivel1.Borrar(GameObject.Find("Blocking · Geometría (1)"));
        MontarNivel1.Borrar(GameObject.Find("Montaje nivel 2"));
        MontarNivel1.Borrar(GameObject.Find("Componente 4"));
        montaje = new GameObject("Montaje nivel 2").transform;

        var corro1 = MontarCorro("Corro parado", 5.33f, 7.34f, "08_Figuras_y_publico/CAD-N2-01_Corro_cerrado", true);
        var corroLiado = MontarCorro("Corro de otra agrupación", 50.44f, 4.56f, "08_Figuras_y_publico/CAD-N2-07_Pose", false);
        var corroQueTapa = MontarCorro("Corro que tapa", 70.33f, 7.34f, "08_Figuras_y_publico/CAD-N2-13_Corro_cerrado", true);

        Vestir("Banco de piedra", "07_Objetos/CAD-N2-02_Banco", 15, 0, OrdenEstructura);
        Vestir("Puesto de caramelos", "07_Objetos/CAD-N2-03_Caramelos", 23, 0, OrdenEstructura);
        Vestir("Puesto de pescaíto", "07_Objetos/CAD-N2-06_Freiduria", 37, 0, OrdenEstructura);
        Vestir("Puesto alto de juguetes", "07_Objetos/CAD-N2-10_Juguetes", 64.5f, 0, OrdenEstructura);
        var cacharros = Vestir("Puesto de cacharros", "07_Objetos/CAD-N2-15_Cacharros", 86, 0, OrdenEstructura);

        Dibujo("07_Objetos/Apoyo_caramelos", 21.52f, 0, montaje, OrdenEstructura);
        Dibujo("07_Objetos/Apoyo_freiduria", 35.3f, 0, montaje, OrdenEstructura);
        Dibujo("07_Objetos/CAD-N2-06_Vapor", 37.9f, 2, montaje, OrdenObjeto);
        Dibujo("07_Objetos/Apoyo_juguetes", 66.47f, 0, montaje, OrdenEstructura);
        Dibujo("07_Objetos/CAD-N2-16_Banco", 93.5f, 0, montaje, OrdenEstructura).gameObject.AddComponent<BoxCollider2D>();

        MontarQuiosco();

        MontarRecogible("Caramelos", "07_Objetos/CAD-N2-04_Bolsa", 23.955f, 2.2f, false);
        MontarRecogible("Hoja del cuplé 2", "07_Objetos/CAD-N2-11_Cuple", 60.76f, 4.8f, true);

        var componente3 = Bloque("Componente 3");
        componente3.position = new Vector3(54.3f, componente3.position.y, 0);
        MontarNivel1.Componente<Componente>(componente3.gameObject).nivel = nivel;
        componente3.GetComponent<Componente>().corro = corroLiado;
        MontarComponente4(componente3);

        MontarCorriente();
        MontarCharanga();
        MontarMunicipal(montaje, nivel, "Municipal · ronda 72–91 m", 82, 78.2f, 91,
            new[] { corroQueTapa.GetComponent<Collider2D>(), cacharros.GetComponent<Collider2D>() });
        MontarPuntosDeControlYSalida();

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("Nivel 2 montado.");
    }

    static CorroParado MontarCorro(string nombre, float izquierda, float ancho, string archivo, bool conDibujoAbierto)
    {
        var bloque = Bloque(nombre);
        EsconderBloque(bloque);
        bloque.position = new Vector3(izquierda + ancho / 2, 2.5f, 0);
        bloque.localScale = new Vector3(ancho, 5, 1);

        var dibujo = Dibujo(archivo, izquierda, 0, bloque, OrdenPublico);
        var corro = MontarNivel1.Componente<CorroParado>(bloque.gameObject);
        corro.dibujo = dibujo;
        corro.cerrado = dibujo.sprite;
        corro.abierto = conDibujoAbierto
            ? MontarNivel1.CargarSprite(Arte + "08_Figuras_y_publico/CAD-N2-01_Corro_abierto.png")
            : null;
        return corro;
    }

    static void MontarQuiosco()
    {
        var suelo = Bloque("Quiosco de la música");
        EsconderBloque(suelo);
        suelo.position = new Vector3(61.5f, .4f, 0);
        suelo.localScale = new Vector3(4.7f, .8f, 1);
        Dibujo("07_Objetos/CAD-N2-09_Quiosco", 59, 0, suelo, OrdenEstructura);

        EsconderBloque(Bloque("Tejado del quiosco"));
        Bloque("Quiosco · apoyo izquierdo").gameObject.SetActive(false);
        Bloque("Quiosco · apoyo derecho").gameObject.SetActive(false);
    }

    static void MontarRecogible(string nombre, string archivo, float x, float y, bool esHoja)
    {
        var bloque = Bloque(nombre);
        EsconderBloque(bloque);
        Dibujo(archivo, x, y, bloque, OrdenObjeto);
        var zona = MontarNivel1.Componente<BoxCollider2D>(bloque.gameObject);
        zona.isTrigger = true;
        var recogible = MontarNivel1.Componente<Recogible>(bloque.gameObject);
        recogible.nivel = nivel;
        recogible.esHoja = esHoja;
    }

    static void MontarComponente4(Transform componente3)
    {
        var copia = Object.Instantiate(componente3.gameObject, componente3.parent);
        copia.name = "Componente 4";
        copia.transform.position = new Vector3(94.4f, componente3.position.y + .31f, 0);
        copia.GetComponent<Componente>().corro = null;
        var animador = copia.GetComponent<ComponenteAnimado>().animator;
        animador.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
            "Assets/_Project/Animations/Componentes/Azul/Componente_azul.controller");
    }

    static void MontarCorriente()
    {
        var zona = Bloque("Corriente hacia la muralla");
        EsconderBloque(zona);
        MontarNivel1.Componente<BoxCollider2D>(zona.gameObject).isTrigger = true;
        var corriente = MontarNivel1.Componente<Corriente>(zona.gameObject);
        corriente.empuje = 1.1f;

        float[] x = { 78, 81, 84, 87 };
        for (int i = 0; i < 4; i++)
        {
            var dibujo = Dibujo("08_Figuras_y_publico/CAD-N2-14_G" + (i + 1), x[i], 0, zona, OrdenPublico);
            dibujo.name = "Público " + (i + 1);
            var publico = dibujo.gameObject.AddComponent<Publico>();
            publico.corriente = corriente;
            publico.normal = publico.gesto = dibujo.sprite;
        }
    }

    static void MontarCharanga()
    {
        Bloque("Bombo de la charanga").gameObject.SetActive(false);
        var fotogramas = MontarNivel1.CortarHoja(Sprites + "Charanga/charanga_bombo.png", 3, 448, 480, 3, new Vector2(.5f, .029f));
        var dibujo = new GameObject("Charanga").AddComponent<SpriteRenderer>();
        dibujo.sprite = fotogramas[0];
        dibujo.sortingOrder = OrdenPublico;
        dibujo.transform.SetParent(montaje);
        dibujo.transform.position = new Vector3(31, 0, 0);
        dibujo.gameObject.AddComponent<Charanga>().fotogramas = fotogramas;
    }

    internal static Municipal MontarMunicipal(Transform padre, PopuloLevel nivel, string bloqueGris,
        float x, float xMinimo, float xMaximo, Collider2D[] tapan)
    {
        Bloque(bloqueGris).gameObject.SetActive(false);

        var dibujo = new GameObject("Municipal").AddComponent<SpriteRenderer>();
        dibujo.sortingOrder = OrdenMunicipal;
        dibujo.transform.SetParent(padre);
        dibujo.transform.position = new Vector3(x, 0, 0);

        var vista = new GameObject("Zona de vista del municipal").AddComponent<SpriteRenderer>();
        vista.sprite = MontarNivel1.CargarSprite(Sprites + "bloque_mayo.png");
        vista.sortingOrder = OrdenVista;
        vista.transform.SetParent(padre);

        var municipal = dibujo.gameObject.AddComponent<Municipal>();
        municipal.nivel = nivel;
        municipal.zonaDeVista = vista;
        municipal.tapan = tapan;
        municipal.xMinimo = xMinimo;
        municipal.xMaximo = xMaximo;
        municipal.alcance = 4;
        municipal.segundosHastaDevolver = 2.5f;
        municipal.rondaDer = HojaMunicipal("ronda_der", 8);
        municipal.rondaIzq = HojaMunicipal("ronda_izq", 8);
        municipal.mirandoDer = HojaMunicipal("mirando_der", 4);
        municipal.mirandoIzq = HojaMunicipal("mirando_izq", 4);
        municipal.pitidoDer = HojaMunicipal("pitido_der", 4);
        municipal.pitidoIzq = HojaMunicipal("pitido_izq", 4);
        dibujo.sprite = municipal.rondaIzq[0];
        return municipal;
    }

    static Sprite[] HojaMunicipal(string estado, int fotogramas) =>
        MontarNivel1.CortarHoja(Sprites + "Municipal/municipal_" + estado + ".png", fotogramas, 336, 400, 6, new Vector2(.5f, 0));

    static void MontarPuntosDeControlYSalida()
    {
        float[] x = { 1, 21, 45, 69 };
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

        nivel.layout.floor = Bloque("Suelo continuo");
        nivel.layout.checkpoints = puntos;
        nivel.layout.exit = salida;
        EditorUtility.SetDirty(nivel.layout);
    }

    internal static Transform Bloque(string nombre)
    {
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == nombre) return t;
        throw new System.Exception("No encuentro «" + nombre + "» en la escena.");
    }

    static Transform Vestir(string nombre, string archivo, float x, float y, int orden)
    {
        var bloque = Bloque(nombre);
        EsconderBloque(bloque);
        Dibujo(archivo, x, y, bloque, orden);
        return bloque;
    }

    static SpriteRenderer Dibujo(string archivo, float x, float y, Transform padre, int orden)
    {
        var dibujo = new GameObject("Arte").AddComponent<SpriteRenderer>();
        dibujo.sprite = MontarNivel1.CargarSprite(Arte + archivo + ".png");
        dibujo.sortingOrder = orden;
        dibujo.transform.position = new Vector3(x, y, 0);
        dibujo.transform.SetParent(padre, true);
        return dibujo;
    }

    internal static void EsconderBloque(Transform bloque)
    {
        var gris = bloque.GetComponent<SpriteRenderer>();
        if (gris != null) gris.enabled = false;
        for (int i = bloque.childCount - 1; i >= 0; i--)
        {
            var hijo = bloque.GetChild(i).gameObject;
            if (hijo.name == "Arte" || hijo.name.StartsWith("Público "))
                Object.DestroyImmediate(hijo);
        }
    }
}
