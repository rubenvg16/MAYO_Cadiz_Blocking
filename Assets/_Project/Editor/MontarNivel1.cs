using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

static class MontarNivel1
{
    const string Escena = "Assets/_Project/Scenes/Nivel_1.unity";
    const string Arte = "Assets/_Project/Art/Sprites/N1/";
    const string Avisos = "Assets/_Project/UI/MapaDeBits/07_Avisos_V08/Sprites/";
    const string Comparsa = "Assets/_Project/Art/Sprites/ComparsaRival/";
    const string Fuente = "Assets/_Project/UI/MapaDeBits/01_Pantallas/Fuentes/Bangers.ttf";

    const int OrdenEstructura = 1, OrdenObjeto = 3, OrdenPublico = 5, OrdenEncima = 12;

    [MenuItem("MAPA DE BITS/Montar objetos del nivel 1")]
    static void Montar()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Sal del modo Play antes de montar el nivel 1.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var escena = EditorSceneManager.OpenScene(Escena);

        var nivel = Object.FindAnyObjectByType<PopuloLevel>();
        var e = nivel.layout.elements;

        Borrar(GameObject.Find("Decorado nivel 1"));
        Borrar(GameObject.Find("Canvas Cartel"));
        var decorado = new GameObject("Decorado nivel 1").transform;

        DibujoSobreBloque(e[1], "07_Objetos/CAD-N1-02", OrdenEstructura);
        DibujoSobreBloque(e[3], "07_Objetos/CAD-N1-04", OrdenEstructura);
        DibujoSobreBloque(e[4], "06_Estructuras/CAD-N1-05", OrdenEstructura);
        DibujoSobreBloque(e[5], "06_Estructuras/CAD-N1-06", OrdenEstructura);
        DibujoSobreBloque(e[6], "06_Estructuras/CAD-N1-07", OrdenEstructura);
        DibujoSobreBloque(e[9], "06_Estructuras/CAD-N1-05", OrdenEstructura);
        DibujoSobreBloque(e[12], "06_Estructuras/CAD-N1-13", OrdenEstructura);
        DibujoSobreBloque(GameObject.Find("Balcón (1)").transform, "06_Estructuras/CAD-N1-06", OrdenEstructura);
        DibujoSobreBloque(GameObject.Find("Cierros sobre la corriente (1)").transform, "06_Estructuras/CAD-N1-07", OrdenEstructura);
        DibujoSobreBloque(GameObject.Find("Cierros del callejón (2)").transform, "06_Estructuras/CAD-N1-13", OrdenEstructura);

        DibujoCentrado(e[0], "07_Objetos/CAD-N1-01", OrdenObjeto);
        DibujoCentrado(e[10], "07_Objetos/CAD-N1-11", OrdenObjeto);
        EsconderBloque(e[13]);
        Dibujo("07_Objetos/CAD-N1-14", new Vector2(77.92f, .42f), e[13], OrdenObjeto);
        Dibujo("06_Estructuras/CAD-N1-14_apoyo", new Vector2(77.57f, 0), decorado, OrdenEstructura);
        Dibujo("06_Estructuras/CAD-N1-10_Baul", new Vector2(45.745f, 0), decorado, OrdenEstructura)
            .gameObject.AddComponent<BoxCollider2D>();

        MontarCorriente(e[8], 1.1f, 1, 5);
        MontarCorriente(e[11], -.85f, 0, -1);
        MontarComparsa(e[11]);

        MontarNino(e[7], nivel);
        MontarCartel(e[0], nivel);

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("Nivel 1 montado.");
    }

    static readonly float[] XPublico = { 0, 43.1f, 48.55f, 51.15f, 53.74f, 56.34f, 65.1f, 67.76f, 70.72f, 73.75f };

    static void MontarCorriente(Transform zona, float empuje, int primero, int ultimo)
    {
        EsconderBloque(zona);
        var corriente = Componente<Corriente>(zona.gameObject);
        corriente.empuje = empuje;

        for (int i = primero; i <= ultimo; i++)
        {
            string grupo = "CAD-PUB-G0" + i;
            var dibujo = Dibujo("08_Figuras_y_publico/" + grupo + "_00", new Vector2(XPublico[i], -.08f), zona, OrdenPublico);
            dibujo.name = "Público " + i;
            var publico = dibujo.gameObject.AddComponent<Publico>();
            publico.corriente = corriente;
            publico.normal = dibujo.sprite;
            publico.gesto = CargarSprite(Arte + "Gestos/" + grupo + "_01.png");
        }
    }

    static void MontarNino(Transform bloque, PopuloLevel nivel)
    {
        EsconderBloque(bloque);
        var dibujo = Dibujo("08_Figuras_y_publico/CAD-N1-08_Nino", new Vector2(33.7f, 5.29f), bloque, OrdenObjeto);

        var icono = new GameObject("Aviso").AddComponent<SpriteRenderer>();
        icono.sprite = CargarSprite(Avisos + "aviso_enemigo.png");
        icono.sortingOrder = OrdenEncima;
        icono.transform.position = new Vector3(bloque.position.x - 1.2f, 6.1f, 0);
        icono.transform.localScale = Vector3.one * .6f;
        icono.transform.SetParent(bloque, true);

        var nino = Componente<NinoConfeti>(bloque.gameObject);
        var confeti = bloque.parent.Find("Confeti").gameObject;
        CrearPapelitos(confeti);

        nino.nivel = nivel;
        nino.dibujo = dibujo;
        nino.normal = dibujo.sprite;
        nino.aviso = CargarSprite(Arte + "Gestos/Confeti1.png");
        nino.lanzando = CargarSprite(Arte + "Gestos/Confeti2.png");
        nino.confeti = confeti;
        confeti.SetActive(false);
        nino.iconoAviso = icono.gameObject;
    }

    static void CrearPapelitos(GameObject confeti)
    {
        var bloque = confeti.GetComponent<SpriteRenderer>();
        if (bloque != null) Object.DestroyImmediate(bloque);
        for (int i = confeti.transform.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(confeti.transform.GetChild(i).gameObject);
        confeti.transform.localScale = Vector3.one;

        Color[] colores = { Color.red, Color.yellow, new Color(.2f, .8f, .3f), new Color(.2f, .5f, 1f), new Color(1f, .4f, .8f) };
        var cuadrado = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/Sprites/bloque_mayo.png");
        Random.InitState(7);
        for (int i = 0; i < 16; i++)
        {
            var papelito = new GameObject("Papelito " + i).AddComponent<SpriteRenderer>();
            papelito.sprite = cuadrado;
            papelito.color = colores[i % colores.Length];
            papelito.sortingOrder = OrdenEncima;
            papelito.transform.SetParent(confeti.transform, false);
            papelito.transform.localPosition = new Vector3(Random.Range(-.5f, .5f), Random.Range(-.25f, .25f), 0);
            papelito.transform.localRotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
            papelito.transform.localScale = new Vector3(.12f, .07f, 1);
        }
    }

    static void MontarComparsa(Transform zona)
    {
        var avanzando = CortarHoja(Comparsa + "comparsa_avanzando_izq.png", 6, 672, 400, 6, new Vector2(.5f, 0));
        var parada = CortarHoja(Comparsa + "comparsa_parada_izq.png", 2, 672, 400, 6, new Vector2(.5f, 0));

        var dibujo = new GameObject("Comparsa rival").AddComponent<SpriteRenderer>();
        dibujo.sprite = avanzando[0];
        dibujo.sortingOrder = OrdenPublico;
        dibujo.transform.position = new Vector3(70, -.08f, 0);
        dibujo.transform.SetParent(zona, true);

        var comparsa = dibujo.gameObject.AddComponent<ComparsaRival>();
        comparsa.corriente = zona.GetComponent<Corriente>();
        comparsa.avanzando = avanzando;
        comparsa.parada = parada;
    }

    internal static Sprite[] CortarHoja(string ruta, int fotogramas, int ancho, int alto, int columnas, Vector2 pivote)
    {
        var importador = (TextureImporter)AssetImporter.GetAtPath(ruta);
        importador.textureType = TextureImporterType.Sprite;
        importador.spriteImportMode = SpriteImportMode.Multiple;
        importador.spritePixelsPerUnit = 200;
        importador.maxTextureSize = 4096;
        importador.GetSourceTextureWidthAndHeight(out _, out int altoHoja);
        int filas = altoHoja / alto;

        var trozos = new SpriteMetaData[fotogramas];
        for (int i = 0; i < fotogramas; i++)
        {
            int columna = i % columnas, fila = i / columnas;
            trozos[i].name = System.IO.Path.GetFileNameWithoutExtension(ruta) + "_" + i;
            trozos[i].rect = new Rect(columna * ancho, (filas - 1 - fila) * alto, ancho, alto);
            trozos[i].alignment = (int)SpriteAlignment.Custom;
            trozos[i].pivot = pivote;
        }
#pragma warning disable CS0618
        importador.spritesheet = trozos;
#pragma warning restore CS0618
        importador.SaveAndReimport();
        return AssetDatabase.LoadAllAssetsAtPath(ruta).OfType<Sprite>()
            .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();
    }

    static void MontarCartel(Transform bloque, PopuloLevel nivel)
    {
        var canvas = new GameObject("Canvas Cartel", typeof(Canvas), typeof(CanvasScaler)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;
        var escalado = canvas.GetComponent<CanvasScaler>();
        escalado.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalado.referenceResolution = new Vector2(1920, 1080);
        escalado.matchWidthOrHeight = 0;

        var panel = CrearRect((RectTransform)canvas.transform, "Cartel del concurso", 0, 0, 1920, 1080);
        Imagen(panel, "Panel", "cartel_concurso/panel.png", 504, 345, 912, 390);
        Imagen(panel, "Emblema", "cartel_concurso/emblema.png", 1276, 387, 84, 84);
        Imagen(panel, "Plumero 1", "cartel_concurso/plumero_1.png", 922, 544, 61, 61);
        Imagen(panel, "Plumero 2", "cartel_concurso/plumero_2.png", 992, 544, 61, 61);
        Imagen(panel, "Plumero 3", "cartel_concurso/plumero_3.png", 1062, 544, 61, 61);
        Texto(panel, "CARTEL DEL CONCURSO", 557, 402, 58);
        Texto(panel, "HORA DEL PASE", 565, 497, 25);
        var hora = Texto(panel, "15:00", 563, 541, 74);
        Texto(panel, "COMPONENTES NECESARIOS", 924, 497, 25);
        Texto(panel, "3", 1154, 545, 61);

        var cartel = Componente<CartelConcurso>(bloque.gameObject);
        cartel.nivel = nivel;
        cartel.interfaz = Object.FindAnyObjectByType<InterfazNivel>();
        cartel.panel = panel.gameObject;
        cartel.hora = hora;
        panel.gameObject.SetActive(false);
    }

    static SpriteRenderer Dibujo(string archivo, Vector2 posicion, Transform padre, int orden)
    {
        var dibujo = new GameObject("Arte").AddComponent<SpriteRenderer>();
        dibujo.sprite = CargarSprite(Arte + archivo + ".png");
        dibujo.sortingOrder = orden;
        dibujo.transform.position = posicion;
        dibujo.transform.SetParent(padre, true);
        return dibujo;
    }

    static void DibujoSobreBloque(Transform bloque, string archivo, int orden)
    {
        EsconderBloque(bloque);
        var sprite = CargarSprite(Arte + archivo + ".png");
        float ancho = sprite.bounds.size.x;
        bloque.localScale = new Vector3(ancho, bloque.localScale.y, 1);

        float baseDelBloque = bloque.position.y - bloque.localScale.y / 2;
        float x = bloque.position.x - sprite.bounds.center.x;
        float y = baseDelBloque - sprite.bounds.min.y;
        Dibujo(archivo, new Vector2(x, y), bloque, orden);
    }

    static void DibujoCentrado(Transform bloque, string archivo, int orden)
    {
        EsconderBloque(bloque);
        var sprite = CargarSprite(Arte + archivo + ".png");
        Dibujo(archivo, (Vector2)bloque.position - (Vector2)sprite.bounds.center, bloque, orden);
    }

    static void EsconderBloque(Transform bloque)
    {
        bloque.GetComponent<SpriteRenderer>().enabled = false;
        for (int i = bloque.childCount - 1; i >= 0; i--)
        {
            var hijo = bloque.GetChild(i).gameObject;
            if (hijo.name == "Arte" || hijo.name == "Aviso" || hijo.name == "Comparsa rival" || hijo.name.StartsWith("Público "))
                Object.DestroyImmediate(hijo);
        }
    }

    internal static T Componente<T>(GameObject objeto) where T : Component
    {
        var componente = objeto.GetComponent<T>();
        return componente != null ? componente : objeto.AddComponent<T>();
    }

    internal static void Borrar(GameObject objeto)
    {
        if (objeto != null) Object.DestroyImmediate(objeto);
    }

    internal static Sprite CargarSprite(string ruta)
    {
        var importador = (TextureImporter)AssetImporter.GetAtPath(ruta);
        if (importador.textureType != TextureImporterType.Sprite)
        {
            importador.textureType = TextureImporterType.Sprite;
            importador.spriteImportMode = SpriteImportMode.Single;
            importador.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
    }

    static RectTransform CrearRect(RectTransform padre, string nombre, int x, int y, int w, int h)
    {
        var rect = new GameObject(nombre, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(padre, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(w, h);
        return rect;
    }

    static void Imagen(RectTransform padre, string nombre, string sprite, int x, int y, int w, int h)
    {
        var imagen = CrearRect(padre, nombre, x, y, w, h).gameObject.AddComponent<Image>();
        imagen.sprite = CargarSprite(Avisos + sprite);
        imagen.raycastTarget = false;
    }

    static Text Texto(RectTransform padre, string valor, int x, int y, int tamano)
    {
        var texto = CrearRect(padre, valor, x, y, 700, tamano * 2).gameObject.AddComponent<Text>();
        texto.font = AssetDatabase.LoadAssetAtPath<Font>(Fuente);
        texto.text = valor;
        texto.fontSize = tamano;
        texto.alignment = TextAnchor.UpperLeft;
        texto.horizontalOverflow = HorizontalWrapMode.Overflow;
        texto.raycastTarget = false;
        texto.color = new Color32(0x28, 0x1d, 0x1a, 255);
        return texto;
    }
}
