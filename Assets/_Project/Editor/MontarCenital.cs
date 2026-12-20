using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

static class MontarCenital
{
    const string Escena = "Assets/_Project/Scenes/Cenital.unity";
    const string MaterialLineas = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";
    const string MaterialPersonajes = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat";
    const string CarpetaMunicipal = "Assets/_Project/Art/Sprites/MunicipalCenital/";
    const float AlturaMunicipal = 1.6f;

    [MenuItem("MAPA DE BITS/Montar municipales del cenital")]
    static void Montar()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Sal del modo Play antes de montar el cenital.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var escena = EditorSceneManager.OpenScene(Escena);

        MontarNivel1.Borrar(GameObject.Find("Municipales"));
        var raiz = new GameObject("Municipales").transform;

        var manolo = GameObject.Find("Manolo").transform;
        var puerta = new GameObject("Puerta (vuelta de Manolo)").transform;
        puerta.SetParent(raiz);
        puerta.position = manolo.position;

        Vector2[] puntos =
        {
            new(12.4f, 9.5f), new(12.4f, 17.2f), new(18.4f, 17.2f),
            new(18.4f, 9.5f), new(18.4f, 17.2f), new(12.4f, 17.2f)
        };
        var rutaRaiz = new GameObject("Ruta del municipal de patrulla").transform;
        rutaRaiz.SetParent(raiz);
        var ruta = new Transform[puntos.Length];
        for (int i = 0; i < puntos.Length; i++)
        {
            ruta[i] = new GameObject("Punto " + (i + 1)).transform;
            ruta[i].SetParent(rutaRaiz);
            ruta[i].position = puntos[i];
        }

        int capa = manolo.GetComponent<SpriteRenderer>().sortingLayerID;

        var patrulla = CrearMunicipal("Municipal de patrulla", puntos[0], new Color(.15f, .35f, 1f), raiz, capa);
        patrulla.esDeOido = false;
        patrulla.ruta = ruta;
        patrulla.manolo = manolo;
        patrulla.puerta = puerta;
        PonerDibujos(patrulla, "municipal_patrulla_");

        var oido = CrearMunicipal("Municipal de oído", new Vector2(29.5f, 11), new Color(.75f, .75f, .8f), raiz, capa);
        oido.esDeOido = true;
        oido.ruta = new Transform[0];
        oido.manolo = manolo;
        oido.puerta = puerta;
        PonerDibujos(oido, "municipal_oido_");

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("Municipales del cenital montados.");
    }

    static MunicipalCenital CrearMunicipal(string nombre, Vector2 posicion, Color color, Transform padre, int capa)
    {
        var objeto = new GameObject(nombre);
        objeto.transform.SetParent(padre);
        objeto.transform.position = posicion;

        var cuerpo = objeto.AddComponent<SpriteRenderer>();
        cuerpo.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        objeto.transform.localScale = Vector3.one * (1.2f / cuerpo.sprite.bounds.size.x);
        cuerpo.color = color;
        cuerpo.sortingLayerID = capa;
        cuerpo.sortingOrder = 9;
        cuerpo.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(MaterialLineas);
        objeto.AddComponent<CircleCollider2D>();

        var lineas = new GameObject("Cono u oído").AddComponent<LineRenderer>();
        lineas.transform.SetParent(objeto.transform, false);
        lineas.useWorldSpace = true;
        lineas.widthMultiplier = .12f;
        lineas.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(MaterialLineas);
        lineas.sortingLayerID = capa;
        lineas.sortingOrder = 12;

        var municipal = objeto.AddComponent<MunicipalCenital>();
        municipal.cuerpo = cuerpo;
        municipal.dibujoSentido = lineas;
        return municipal;
    }

    static void PonerDibujos(MunicipalCenital municipal, string prefijo)
    {
        string[] direcciones =
        {
            "derecha", "arriba_derecha", "arriba", "arriba_izquierda",
            "izquierda", "abajo_izquierda", "abajo", "abajo_derecha"
        };
        var dibujos = new Sprite[direcciones.Length];
        for (int i = 0; i < direcciones.Length; i++)
            dibujos[i] = CargarDibujo(CarpetaMunicipal + prefijo + direcciones[i] + ".png");

        municipal.dibujosPorDireccion = dibujos;
        municipal.cuerpo.sprite = dibujos[6];
        municipal.cuerpo.color = Color.white;
        municipal.cuerpo.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(MaterialPersonajes);
        municipal.transform.localScale = Vector3.one;

        var pies = municipal.GetComponent<CircleCollider2D>();
        pies.radius = .45f;
        pies.offset = new Vector2(0, .45f);
    }

    static Sprite CargarDibujo(string ruta)
    {
        var importador = (TextureImporter)AssetImporter.GetAtPath(ruta);
        importador.GetSourceTextureWidthAndHeight(out _, out int alto);
        importador.textureType = TextureImporterType.Sprite;
        importador.spriteImportMode = SpriteImportMode.Single;
        importador.alphaIsTransparency = true;

        var ajustes = new TextureImporterSettings();
        importador.ReadTextureSettings(ajustes);
        ajustes.spriteAlignment = (int)SpriteAlignment.BottomCenter;
        importador.SetTextureSettings(ajustes);
        importador.spritePixelsPerUnit = alto / AlturaMunicipal;

        importador.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
    }
}
