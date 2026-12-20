using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

static class MontarFinalCenital
{
    const string Escena = "Assets/_Project/Scenes/Cenital.unity";
    const string Sprites = "Assets/_Project/UI/MapaDeBits/11_Final_Cenital_V12/Sprites/";
    const string Fuentes = "Assets/_Project/UI/MapaDeBits/01_Pantallas/Fuentes/";
    const string ColorClaro = "#fff0ce";
    const string ColorOscuro = "#281d1a";

    [MenuItem("MAPA DE BITS/Montar final del cenital")]
    static void Montar()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Sal del modo Play antes de montar el final del cenital.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var escena = EditorSceneManager.OpenScene(Escena);

        MontarNivel1.Borrar(GameObject.Find("Canvas Final"));
        var canvas = new GameObject("Canvas Final", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        var escalado = canvas.GetComponent<CanvasScaler>();
        escalado.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalado.referenceResolution = new Vector2(1920, 1080);
        escalado.matchWidthOrHeight = 0;

        var pantalla = CrearRect((RectTransform)canvas.transform, "Pantalla de victoria", 0, 0, 1920, 1080);
        Imagen(pantalla, "Velo", "velo.png", 0, 0, 1920, 1080).raycastTarget = true;
        Imagen(pantalla, "Marco del personaje", "marco_personaje.png", 169, 211, 674, 674);
        Imagen(pantalla, "Personaje", "personaje.png", 382, 288, 249, 550).preserveAspect = true;
        Imagen(pantalla, "Panel", "panel.png", 960, 194, 876, 698);
        Texto(pantalla, "MODO CENITAL", "Bangers.ttf", 28, ColorClaro, 1019, 241);
        Texto(pantalla, "CUPLÉ RECUPERADO", "Bangers.ttf", 74, ColorClaro, 1015, 293);
        Texto(pantalla, "Manolo reunió todos los papeles del cuplé.", "SourceSansPro-Regular.ttf", 32, ColorClaro, 1019, 392);
        Imagen(pantalla, "Insignia", "insignia.png", 1025, 460, 171, 171);
        Texto(pantalla, "LOGRO OBTENIDO", "Bangers.ttf", 26, ColorClaro, 1230, 484);
        Texto(pantalla, "CUPLÉ COMPLETO", "Bangers.ttf", 48, ColorClaro, 1228, 534);
        var boton = Boton(pantalla);

        var final = canvas.gameObject.AddComponent<FinalCenital>();
        final.pantallaVictoria = pantalla.gameObject;
        final.volverAlMenu = boton;
        pantalla.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("Final del cenital montado.");
    }

    static Button Boton(RectTransform padre)
    {
        var imagen = Imagen(padre, "Volver al menú", "menu_normal.png", 1351, 717, 429, 130);
        imagen.raycastTarget = true;
        var boton = imagen.gameObject.AddComponent<Button>();
        boton.targetGraphic = imagen;
        boton.transition = Selectable.Transition.SpriteSwap;
        boton.spriteState = new SpriteState
        {
            highlightedSprite = CargarSprite("menu_seleccionado.png"),
            selectedSprite = CargarSprite("menu_seleccionado.png"),
            pressedSprite = CargarSprite("menu_pulsado.png"),
            disabledSprite = CargarSprite("menu_desactivado.png")
        };

        var etiqueta = CrearRect(padre, "Texto del botón", 1621 - 200, 780 - 30, 400, 60);
        etiqueta.SetParent(imagen.transform, true);
        var texto = PonerTexto(etiqueta, "Volver al menú", "SourceSansPro-Bold.ttf", 36, ColorOscuro);
        texto.alignment = TextAnchor.MiddleCenter;
        return boton;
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

    static Image Imagen(RectTransform padre, string nombre, string sprite, int x, int y, int w, int h)
    {
        var imagen = CrearRect(padre, nombre, x, y, w, h).gameObject.AddComponent<Image>();
        imagen.sprite = CargarSprite(sprite);
        imagen.raycastTarget = false;
        return imagen;
    }

    static void Texto(RectTransform padre, string valor, string fuente, int tamano, string color, int x, int y)
    {
        var rect = CrearRect(padre, valor, x, y, 820, Mathf.RoundToInt(tamano * 1.6f));
        PonerTexto(rect, valor, fuente, tamano, color).alignment = TextAnchor.UpperLeft;
    }

    static Text PonerTexto(RectTransform rect, string valor, string fuente, int tamano, string color)
    {
        var texto = rect.gameObject.AddComponent<Text>();
        texto.font = AssetDatabase.LoadAssetAtPath<Font>(Fuentes + fuente);
        texto.text = valor;
        texto.fontSize = tamano;
        texto.horizontalOverflow = HorizontalWrapMode.Overflow;
        texto.verticalOverflow = VerticalWrapMode.Overflow;
        texto.raycastTarget = false;
        ColorUtility.TryParseHtmlString(color, out Color c);
        texto.color = c;
        return texto;
    }

    static Sprite CargarSprite(string archivo) => MontarNivel1.CargarSprite(Sprites + archivo);
}
