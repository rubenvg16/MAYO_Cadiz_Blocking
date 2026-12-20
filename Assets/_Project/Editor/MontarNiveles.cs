using MapaDeBits.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

static class MontarNiveles
{
    const string Raiz = "Assets/_Project/UI/MapaDeBits/";
    const string Destino = "Assets/MapaDeBitsPrefabsGenerados/";
    const string Fuentes = Raiz + "01_Pantallas/Fuentes/";

    [MenuItem("MAPA DE BITS/Montar interfaces de niveles")]
    static void Montar()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Sal del Play Mode antes de montar las interfaces.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        AssetDatabase.DeleteAsset(Destino + "HUD_MapaDeBits_V16.prefab");
        AssetDatabase.DeleteAsset(Destino + "HUD_MapaDeBits_Cenital_V18.prefab");
        AssetDatabase.DeleteAsset(Destino + "Pausa_02_cadiz.prefab");

        GameObject hudLateral = ImportadorHudCanvas.GenerarPrefab(Raiz + "15_HUD_Emblemas_V16/Montaje_Canvas.json");
        GameObject hudCenital = ImportadorHudCanvas.GenerarPrefab(Raiz + "17_HUD_Cenital_Emblemas_V18/Montaje_Canvas.json");
        GameObject pausa = CrearPausa();

        for (int i = 1; i <= 5; i++) MontarEscena("Nivel_" + i, hudLateral, pausa, i);
        MontarEscena("Cenital", hudCenital, pausa, 0);
        Debug.Log("Interfaces montadas en Nivel_1…Nivel_5 y Cenital.");
    }

    static void MontarEscena(string nombre, GameObject hudPrefab, GameObject pausaPrefab, int etapa)
    {
        var escena = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{nombre}.unity");
        foreach (var viejo in new[] { "Canvas Interfaz", "EventSystem" })
        {
            var go = GameObject.Find(viejo);
            if (go) Object.DestroyImmediate(go);
        }

        var canvasGO = new GameObject("Canvas Interfaz", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        var escalador = canvasGO.GetComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920, 1080);
        escalador.matchWidthOrHeight = 0;

        var hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab, canvasGO.transform);
        var pausa = (GameObject)PrefabUtility.InstantiatePrefab(pausaPrefab, canvasGO.transform);
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        var script = canvasGO.AddComponent<InterfazNivel>();
        var so = new SerializedObject(script);
        so.FindProperty("hud").objectReferenceValue = hud.GetComponent<MapaDeBitsHudCanvas>();
        so.FindProperty("pausa").objectReferenceValue = pausa;
        so.FindProperty("continuar").objectReferenceValue = BotonDe(pausa, "continuar");
        so.FindProperty("reiniciar").objectReferenceValue = BotonDe(pausa, "reiniciar_nivel");
        so.FindProperty("opciones").objectReferenceValue = BotonDe(pausa, "opciones");
        so.FindProperty("volverAlMapa").objectReferenceValue = BotonDe(pausa, "volver_al_mapa");
        so.FindProperty("etapa").intValue = etapa;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
    }

    static Button BotonDe(GameObject pausa, string id) =>
        pausa.transform.Find("Composición/" + id).GetComponent<Button>();

    static GameObject CrearPausa()
    {
        var raiz = new GameObject("Pausa", typeof(RectTransform));
        var rt = (RectTransform)raiz.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        var velo = raiz.AddComponent<Image>();
        velo.sprite = CargarSprite("Sprites/Comun/velo_pausa.png");

        var comp = new GameObject("Composición", typeof(RectTransform)).GetComponent<RectTransform>();
        comp.SetParent(rt, false);
        comp.sizeDelta = new Vector2(1920, 1080);

        Imagen(comp, "panel", "Sprites/02_cadiz/panel_pausa.png", 700, 162, 520, 756);
        Texto(CrearRect(comp, "nombre_juego", 754, 218, 325, 36), "CHIRIGOTA", "SourceSansPro-Regular.ttf", 27, "#83d1e5", TextAnchor.MiddleLeft);
        Texto(CrearRect(comp, "titulo", 752, 251, 325, 80), "PAUSA", "Bangers.ttf", 65, "#fff0ce", TextAnchor.MiddleLeft);

        var botones = new[]
        {
            Boton(comp, "continuar", "Continuar", 365, 416, "ancho"),
            Boton(comp, "reiniciar_nivel", "Reiniciar nivel", 485, 536, "ancho"),
            Boton(comp, "opciones", "Opciones", 605, 653, "ancho"),
            Boton(comp, "volver_al_mapa", "Volver al mapa", 725, 772, "mapa"),
        };
        foreach (var b in botones) b.navigation = new Navigation { mode = Navigation.Mode.Vertical };

        var prefab = PrefabUtility.SaveAsPrefabAsset(raiz, Destino + "Pausa_02_cadiz.prefab");
        Object.DestroyImmediate(raiz);
        return prefab;
    }

    static Button Boton(RectTransform padre, string id, string texto, int y, int yEtiqueta, string sprite)
    {
        string carpeta = "Sprites/02_cadiz/Botones/" + sprite;
        var imagen = Imagen(padre, id, carpeta + "_normal.png", 758, y, 404, 106);
        imagen.raycastTarget = true;
        var boton = imagen.gameObject.AddComponent<Button>();
        boton.transition = Selectable.Transition.SpriteSwap;
        boton.spriteState = new SpriteState
        {
            highlightedSprite = CargarSprite(carpeta + "_seleccionado.png"),
            selectedSprite = CargarSprite(carpeta + "_seleccionado.png"),
            pressedSprite = CargarSprite(carpeta + "_pulsado.png"),
            disabledSprite = CargarSprite(carpeta + "_desactivado.png"),
        };
        var etiqueta = CrearRect((RectTransform)imagen.transform, "Etiqueta", 106, yEtiqueta - y - 30, 404 - 106 - 10, 60);
        Texto(etiqueta, texto, "SourceSansPro-Bold.ttf", 36, "#281d1a", TextAnchor.MiddleCenter);
        return boton;
    }

    static Image Imagen(RectTransform padre, string nombre, string sprite, int x, int y, int w, int h)
    {
        var imagen = CrearRect(padre, nombre, x, y, w, h).gameObject.AddComponent<Image>();
        imagen.sprite = CargarSprite(sprite);
        imagen.raycastTarget = false;
        return imagen;
    }

    static void Texto(RectTransform rect, string valor, string fuente, int tamano, string color, TextAnchor alineacion)
    {
        var texto = rect.gameObject.AddComponent<Text>();
        texto.font = AssetDatabase.LoadAssetAtPath<Font>(Fuentes + fuente);
        texto.text = valor;
        texto.fontSize = tamano;
        texto.alignment = alineacion;
        texto.horizontalOverflow = HorizontalWrapMode.Overflow;
        texto.verticalOverflow = VerticalWrapMode.Overflow;
        texto.raycastTarget = false;
        ColorUtility.TryParseHtmlString(color, out Color c);
        texto.color = c;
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

    static Sprite CargarSprite(string relativo)
    {
        string ruta = Raiz + "02_Pausa/" + relativo;
        var importador = (TextureImporter)AssetImporter.GetAtPath(ruta);
        if (importador.textureType != TextureImporterType.Sprite)
        {
            importador.textureType = TextureImporterType.Sprite;
            importador.spriteImportMode = SpriteImportMode.Single;
            importador.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
    }
}
