using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MapaDeBits.UI
{
    internal static class ImportadorHudCanvas
    {
        private const string Menu = "Assets/MAPA DE BITS/Generar HUD Canvas";
        private const string MenuResultados = "Assets/MAPA DE BITS/Generar Victoria y Derrota";
        private const string MenuPrincipal = "Assets/MAPA DE BITS/Generar Menú Principal";
        private const string Destino = "Assets/MapaDeBitsPrefabsGenerados";
        private const string CarpetaLateral = "15_HUD_Emblemas_V16";
        private const string CarpetaCenital = "17_HUD_Cenital_Emblemas_V18";

        [Serializable]
        private sealed class Montaje
        {
            public int[] resolucion;
            public Proyecto[] proyectos;
            public string version;
            public string minijuego;
            public string modo;
            public Pieza[] elementos;
        }

        [Serializable]
        private sealed class Proyecto
        {
            public string id;
            public string juego;
            public Pantalla[] pantallas;
        }

        [Serializable]
        private sealed class Pantalla
        {
            public string pantalla;
            public string revision;
            public string fondo;
            public Pieza[] elementos;
        }

        [Serializable]
        private sealed class Estados
        {
            public string normal;
            public string seleccionado;
            public string pulsado;
            public string desactivado;
        }

        [Serializable]
        private sealed class Pieza
        {
            public string id;
            public string archivo;
            public int[] rect;
            public string texto;
            public int[] punto;
            public string alineacion;
            public string fuente;
            public int tamano;
            public string color;
            public string dato;
            public string grupo;
            public string accion;
            public string tipoImage;
            public float fillAmount;
            public string alerta;
            public Estados estados;
            public string[] variantes_estado;
            public string[] variantes_grado;
            public string foto_pendiente;
            public string foto_recogida;
            public bool preserveAspect;
            public string estado_ejemplo;
            public string etiqueta;
            public string fuente_etiqueta;
            public int[] punto_etiqueta;
            public int tamano_etiqueta;
            public string condicion;
            public bool opcional;
            public string nombre_accesible;
        }

        [Serializable]
        private sealed class MontajeControles
        {
            public HudTactil hud_tactil;
        }

        [Serializable]
        private sealed class HudTactil
        {
            public Objetivo[] objetivos_de_pulsacion;
        }

        [Serializable]
        private sealed class Objetivo
        {
            public string id;
            public int[] rect;
            public Estados estados;
            public int[] punto_etiqueta;
            public int tamano_etiqueta;
        }

        [MenuItem(Menu, true)]
        private static bool PuedeGenerar()
        {
            string ruta = AssetDatabase.GetAssetPath(Selection.activeObject);
            return !string.IsNullOrEmpty(ruta) && ruta.StartsWith("Assets/", StringComparison.Ordinal) &&
                   ruta.EndsWith("/Montaje_Canvas.json", StringComparison.OrdinalIgnoreCase) &&
                   (Directorio(ruta).EndsWith("/01_Pantallas", StringComparison.OrdinalIgnoreCase) ||
                    VersionEmblemas(Directorio(ruta)) != null);
        }

        [MenuItem(Menu)]
        private static void Generar()
        {
            EditorGUIUtility.PingObject(GenerarPrefab(AssetDatabase.GetAssetPath(Selection.activeObject)));
        }

        [MenuItem(MenuResultados, true)]
        private static bool PuedeGenerarResultados()
        {
            string ruta = AssetDatabase.GetAssetPath(Selection.activeObject);
            return !string.IsNullOrEmpty(ruta) && ruta.StartsWith("Assets/", StringComparison.Ordinal) &&
                   ruta.EndsWith("/01_Pantallas/Montaje_Canvas.json", StringComparison.OrdinalIgnoreCase);
        }

        [MenuItem(MenuResultados)]
        private static void GenerarResultados()
        {
            GameObject[] prefabs = GenerarPrefabsResultados(AssetDatabase.GetAssetPath(Selection.activeObject));
            Selection.objects = prefabs;
            EditorGUIUtility.PingObject(prefabs[0]);
        }

        [MenuItem(MenuPrincipal, true)]
        private static bool PuedeGenerarMenuPrincipal() => PuedeGenerarResultados();

        [MenuItem(MenuPrincipal)]
        private static void GenerarMenuPrincipal()
        {
            var prefab = GenerarPrefabMenuPrincipal(AssetDatabase.GetAssetPath(Selection.activeObject));
            Selection.activeObject = prefab;
            EditorGUIUtility.PingObject(prefab);
        }

        internal static GameObject GenerarPrefabMenuPrincipal(string ruta)
        {
            string carpeta = Directorio(ruta);
            var proyecto = LeerMontaje(ruta).proyectos.Single();
            var menu = proyecto.pantallas.Single(pantalla => pantalla.pantalla == "Menu");
            if (!menu.elementos.Any(pieza => pieza.accion == "mapa" && !string.IsNullOrEmpty(pieza.nombre_accesible)))
                throw new InvalidOperationException("Selecciona el montaje actualizado con el icono del mapa.");

            return CrearPrefab($"Menu_{proyecto.id}", proyecto.juego, carpeta, menu.elementos, false, false, false,
                carpeta, new Dictionary<string, Objetivo>(), new BibliotecaSprites(), new Dictionary<string, Font>(),
                menu.fondo, Navigation.Mode.Vertical);
        }

        internal static GameObject[] GenerarPrefabsResultados(string ruta)
        {
            string carpeta = Directorio(ruta);
            var montaje = LeerMontaje(ruta);
            var proyecto = montaje.proyectos.Single();
            var victoria = proyecto.pantallas.Single(pantalla => pantalla.pantalla == "Victoria");
            var derrota = proyecto.pantallas.Single(pantalla => pantalla.pantalla == "Perdida");
            if (victoria.revision != "V20" || derrota.revision != "V20")
                throw new InvalidOperationException("Selecciona el montaje de las pantallas con reparto V20.");

            var sprites = new BibliotecaSprites();
            var fuentes = new Dictionary<string, Font>();
            var resultados = new[] { victoria, derrota };
            foreach (Pantalla pantalla in resultados)
            {
                sprites.Cargar(carpeta, pantalla.fondo);
                foreach (Pieza pieza in pantalla.elementos)
                {
                    if (!string.IsNullOrEmpty(pieza.estados?.normal))
                        sprites.CargarVarios(carpeta, new[] { pieza.estados.normal, pieza.estados.seleccionado,
                            pieza.estados.pulsado, pieza.estados.desactivado });
                    else if (!string.IsNullOrEmpty(pieza.archivo))
                        sprites.Cargar(carpeta, pieza.archivo);
                    if (!string.IsNullOrEmpty(pieza.fuente))
                        CargarFuente(pieza.fuente, carpeta, fuentes);
                }
            }

            return resultados.Select(pantalla =>
            {
                string nombre = $"{(pantalla == victoria ? "Victoria" : "Derrota")}_{proyecto.id}_V20";
                return CrearPrefab(nombre, proyecto.juego, carpeta, pantalla.elementos, false, false, false,
                    carpeta, new Dictionary<string, Objetivo>(), sprites, fuentes, pantalla.fondo);
            }).ToArray();
        }

        internal static GameObject GenerarPrefab(string ruta)
        {
            string carpeta = Directorio(ruta);
            var montaje = LeerMontaje(ruta);
            string version = VersionEmblemas(carpeta);
            bool emblemas = version != null;
            bool cenital = version == "V18";
            if (emblemas && (montaje.version != version || montaje.elementos == null || montaje.elementos.Length == 0 ||
                (cenital && montaje.modo != "cenital")))
                throw new InvalidOperationException($"El archivo seleccionado debe contener el montaje de HUD {version}.");
            string carpetaProyecto = Directorio(carpeta);
            var proyecto = emblemas ? null : montaje.proyectos.Single();
            Pieza[] piezas = emblemas ? montaje.elementos :
                proyecto.pantallas.Single(pantalla => pantalla.pantalla == "HUD").elementos;
            string juego = emblemas ? montaje.minijuego : proyecto.juego;
            string carpetaControles = $"{carpetaProyecto}/12_Controles_V13";
            string archivoControles = $"{carpetaControles}/Montaje_Canvas.json";
            var objetivos = !emblemas && File.Exists(archivoControles)
                ? Leer<MontajeControles>(archivoControles).hud_tactil.objetivos_de_pulsacion.ToDictionary(item => item.id)
                : new Dictionary<string, Objetivo>();
            string nombre = emblemas
                ? $"HUD_{Path.GetFileName(carpetaProyecto)}_{(cenital ? "Cenital_" : "")}{version}"
                : $"HUD_{proyecto.id}";
            return CrearPrefab(nombre, juego, carpeta, piezas, emblemas, !cenital, !emblemas, carpetaControles,
                objetivos, new BibliotecaSprites(), new Dictionary<string, Font>());
        }

        private static GameObject CrearPrefab(string nombre, string juego, string carpeta, Pieza[] piezas,
            bool emblemas, bool controles, bool controlesVisibles, string carpetaControles,
            Dictionary<string, Objetivo> objetivos, BibliotecaSprites sprites, Dictionary<string, Font> fuentes,
            string fondo = null, Navigation.Mode navegacion = Navigation.Mode.Horizontal)
        {
            bool pantallaCompleta = fondo != null;
            bool menuPrincipal = pantallaCompleta && navegacion == Navigation.Mode.Vertical;
            var raiz = CrearRect(nombre, null);
            raiz.anchorMin = Vector2.zero;
            raiz.anchorMax = Vector2.one;
            raiz.offsetMin = Vector2.zero;
            raiz.offsetMax = Vector2.zero;
            var referencias = new List<MapaDeBitsHudCanvas.Elemento>(piezas.Length);
            try
            {
                RectTransform espacio = pantallaCompleta ? CrearEspacioResultado(raiz, carpeta, fondo, sprites) : raiz;
                RectTransform grupo = null;
                if (controles)
                {
                    grupo = CrearRect("Controles táctiles", raiz);
                    grupo.anchorMin = Vector2.zero;
                    grupo.anchorMax = Vector2.one;
                    grupo.offsetMin = Vector2.zero;
                    grupo.offsetMax = Vector2.zero;
                    grupo.gameObject.SetActive(controlesVisibles);
                }
                foreach (Pieza pieza in piezas)
                {
                    RectTransform padre = pieza.grupo == "tactil" && grupo != null ? grupo : espacio;
                    var rect = CrearRect(pieza.id, padre);
                    var referencia = new MapaDeBitsHudCanvas.Elemento
                    {
                        id = pieza.id, dato = pieza.dato, accion = pieza.accion, nombreAccesible = pieza.nombre_accesible,
                    };
                    objetivos.TryGetValue(pieza.id, out Objetivo objetivo);
                    if (!string.IsNullOrEmpty(pieza.fuente))
                    {
                        objetivos.TryGetValue(EtiquetaDe(pieza.id), out Objetivo etiqueta);
                        referencia.texto = CrearTexto(rect, pieza, etiqueta, carpeta, fuentes, emblemas);
                    }
                    else
                    {
                        DefinirRect(rect, objetivo?.rect ?? pieza.rect, emblemas);
                        referencia.imagen = CrearImagen(rect, pieza, carpeta, sprites);
                        if (!string.IsNullOrEmpty(objetivo?.estados?.normal ?? pieza.estados?.normal))
                        {
                            referencia.boton = CrearBoton(referencia.imagen, pieza, objetivo, carpeta, carpetaControles,
                                sprites, pantallaCompleta ? navegacion : Navigation.Mode.None);
                            if (emblemas && !string.IsNullOrEmpty(pieza.etiqueta))
                                CrearEtiquetaBoton(rect, pieza, carpeta, fuentes);
                        }
                        string[] variantes = string.IsNullOrEmpty(pieza.foto_pendiente)
                            ? pieza.variantes_estado : new[] { pieza.foto_pendiente, pieza.foto_recogida };
                        referencia.variantes = sprites.CargarVarios(carpeta, variantes);
                        referencia.grados = sprites.CargarVarios(carpeta, pieza.variantes_grado);
                        if (!string.IsNullOrEmpty(pieza.alerta))
                            referencia.alerta = sprites.Cargar(carpeta, pieza.alerta);
                    }
                    if (referencia.boton == null &&
                        ((pantallaCompleta && pieza.condicion == "coleccion_completa") ||
                         (menuPrincipal && (pieza.opcional || pieza.condicion == "logro_desbloqueado"))))
                        rect.gameObject.SetActive(false);
                    referencias.Add(referencia);
                }

                raiz.gameObject.AddComponent<MapaDeBitsHudCanvas>().Configurar(grupo?.gameObject, referencias.ToArray(),
                    pantallaCompleta ? espacio : null);
                if (!AssetDatabase.IsValidFolder(Destino))
                    AssetDatabase.CreateFolder("Assets", "MapaDeBitsPrefabsGenerados");
                string destino = AssetDatabase.GenerateUniqueAssetPath($"{Destino}/{nombre}.prefab");
                GameObject prefab = PrefabUtility.SaveAsPrefabAsset(raiz.gameObject, destino, out bool guardado);
                if (!guardado)
                    throw new InvalidOperationException($"No se pudo guardar {destino}.");
                Debug.Log($"Prefab generado para {juego} en {destino}.", prefab);
                return prefab;
            }
            finally
            {
                Object.DestroyImmediate(raiz.gameObject);
            }
        }

        private static RectTransform CrearEspacioResultado(RectTransform raiz, string carpeta, string fondo,
            BibliotecaSprites sprites)
        {
            var borde = raiz.gameObject.AddComponent<Image>();
            borde.color = Color.black;
            borde.raycastTarget = true;
            var espacio = CrearRect("Composición 1920 × 1080", raiz);
            espacio.anchorMin = espacio.anchorMax = espacio.pivot = new Vector2(.5f, .5f);
            espacio.anchoredPosition = Vector2.zero;
            espacio.sizeDelta = new Vector2(1920, 1080);
            var rectFondo = CrearRect("Fondo", espacio);
            var pieza = new Pieza { archivo = fondo, rect = new[] { 0, 0, 1920, 1080 } };
            DefinirRect(rectFondo, pieza.rect, false);
            CrearImagen(rectFondo, pieza, carpeta, sprites);
            return espacio;
        }

        private static Montaje LeerMontaje(string ruta)
        {
            var montaje = Leer<Montaje>(ruta);
            if (montaje.resolucion == null || !montaje.resolucion.SequenceEqual(new[] { 1920, 1080 }))
                throw new InvalidOperationException("El montaje debe tener una referencia de 1920 × 1080.");
            return montaje;
        }

        private static string VersionEmblemas(string carpeta)
        {
            if (carpeta.EndsWith($"/{CarpetaLateral}", StringComparison.OrdinalIgnoreCase))
                return "V16";
            if (carpeta.EndsWith($"/{CarpetaCenital}", StringComparison.OrdinalIgnoreCase))
                return "V18";
            return null;
        }

        private static string EtiquetaDe(string id) =>
            id.EndsWith("_texto", StringComparison.Ordinal) ? id.Substring(0, id.Length - "_texto".Length) : id;

        private static T Leer<T>(string ruta)
        {
            return JsonUtility.FromJson<T>(File.ReadAllText(ruta));
        }

        private static string Directorio(string ruta) => Path.GetDirectoryName(ruta).Replace('\\', '/');

        private static RectTransform CrearRect(string nombre, RectTransform padre)
        {
            var rect = (RectTransform)new GameObject(nombre, typeof(RectTransform)).transform;
            if (padre != null)
                rect.SetParent(padre, false);
            rect.anchorMin = rect.anchorMax = Vector2.up;
            rect.pivot = Vector2.up;
            return rect;
        }

        private static void DefinirRect(RectTransform rect, int[] valores, bool emblemas)
        {
            if (valores == null || valores.Length != 4)
                throw new InvalidOperationException($"Falta el rectángulo de {rect.name}.");
            int x = valores[0];
            int y = valores[1];
            if (emblemas)
            {
                bool derecha = x >= 800;
                bool abajo = y >= 800;
                rect.anchorMin = rect.anchorMax = new Vector2(derecha ? 1f : 0f, abajo ? 0f : 1f);
                x -= derecha ? 1920 : 0;
                y -= abajo ? 1080 : 0;
            }
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(valores[2], valores[3]);
        }

        private static Text CrearTexto(RectTransform rect, Pieza pieza, Objetivo objetivo, string carpeta,
            Dictionary<string, Font> fuentes, bool emblemas)
        {
            var texto = CrearRotulo(rect, pieza.texto, pieza.fuente, objetivo?.tamano_etiqueta ?? pieza.tamano,
                pieza.color, carpeta, fuentes);
            if (emblemas)
            {
                DefinirRect(rect, pieza.rect, true);
                texto.alignment = TextAnchor.UpperLeft;
                return texto;
            }
            bool centrado = pieza.alineacion == "mm";
            bool medioIzquierda = pieza.alineacion == "lm";
            texto.alignment = centrado ? TextAnchor.MiddleCenter
                : medioIzquierda ? TextAnchor.MiddleLeft : TextAnchor.UpperLeft;
            rect.pivot = centrado ? new Vector2(.5f, .5f)
                : medioIzquierda ? new Vector2(0f, .5f) : Vector2.up;
            int[] punto = objetivo?.punto_etiqueta ?? pieza.punto;
            rect.anchoredPosition = new Vector2(punto[0], -punto[1]);
            rect.sizeDelta = new Vector2(centrado ? 144 : 420, texto.fontSize * 1.55f);
            return texto;
        }

        private static void CrearEtiquetaBoton(RectTransform padre, Pieza pieza, string carpeta, Dictionary<string, Font> fuentes)
        {
            var rect = CrearRect("Etiqueta", padre);
            rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = new Vector2(pieza.punto_etiqueta[0] - pieza.rect[0],
                pieza.rect[1] - pieza.punto_etiqueta[1]);
            rect.sizeDelta = new Vector2(pieza.rect[2], pieza.rect[3]);
            bool usaFuenteAnterior = string.IsNullOrEmpty(pieza.fuente_etiqueta);
            var texto = CrearRotulo(rect, usaFuenteAnterior ? pieza.etiqueta.ToUpperInvariant() : pieza.etiqueta,
                usaFuenteAnterior ? "Bangers.ttf" : pieza.fuente_etiqueta,
                pieza.tamano_etiqueta, "#281d1a", carpeta, fuentes);
            texto.alignment = TextAnchor.MiddleCenter;
        }

        private static Font CargarFuente(string archivo, string carpeta, Dictionary<string, Font> fuentes)
        {
            if (!fuentes.TryGetValue(archivo, out Font fuente))
            {
                fuente = AssetDatabase.LoadAssetAtPath<Font>($"{carpeta}/Fuentes/{archivo}");
                if (fuente == null)
                    throw new FileNotFoundException($"Falta la fuente {archivo}.");
                fuentes.Add(archivo, fuente);
            }
            return fuente;
        }

        private static Text CrearRotulo(RectTransform rect, string valor, string archivo, int tamano, string tono,
            string carpeta, Dictionary<string, Font> fuentes)
        {
            var texto = rect.gameObject.AddComponent<Text>();
            texto.font = CargarFuente(archivo, carpeta, fuentes);
            texto.text = valor;
            texto.fontSize = tamano;
            texto.horizontalOverflow = HorizontalWrapMode.Overflow;
            texto.verticalOverflow = VerticalWrapMode.Overflow;
            texto.raycastTarget = false;
            texto.color = ColorUtility.TryParseHtmlString(tono, out Color color) ? color : Color.white;
            return texto;
        }

        private static Image CrearImagen(RectTransform rect, Pieza pieza, string carpeta, BibliotecaSprites sprites)
        {
            var imagen = rect.gameObject.AddComponent<Image>();
            imagen.sprite = sprites.Cargar(carpeta, pieza.archivo);
            imagen.raycastTarget = false;
            imagen.preserveAspect = pieza.preserveAspect;
            if (pieza.tipoImage == "Filled/Horizontal")
            {
                imagen.type = Image.Type.Filled;
                imagen.fillMethod = Image.FillMethod.Horizontal;
                imagen.fillAmount = pieza.fillAmount;
            }
            return imagen;
        }

        private static Button CrearBoton(Image imagen, Pieza pieza, Objetivo objetivo, string carpeta,
            string carpetaControles, BibliotecaSprites sprites, Navigation.Mode navegacion)
        {
            string ruta = objetivo == null ? carpeta : carpetaControles;
            Estados estados = objetivo?.estados ?? pieza.estados;
            bool desactivado = pieza.estado_ejemplo == "desactivado" || pieza.archivo == pieza.estados?.desactivado ||
                              (navegacion != Navigation.Mode.None && pieza.condicion == "coleccion_completa") ||
                              (navegacion == Navigation.Mode.Vertical && pieza.condicion == "partida_para_continuar");
            imagen.raycastTarget = true;
            imagen.sprite = sprites.Cargar(ruta, estados.normal);

            var boton = imagen.gameObject.AddComponent<Button>();
            boton.targetGraphic = imagen;
            boton.interactable = !desactivado;
            boton.transition = Selectable.Transition.SpriteSwap;
            boton.spriteState = new SpriteState
            {
                highlightedSprite = sprites.Cargar(ruta, estados.seleccionado),
                selectedSprite = sprites.Cargar(ruta, estados.seleccionado),
                pressedSprite = sprites.Cargar(ruta, estados.pulsado),
                disabledSprite = sprites.Cargar(ruta, estados.desactivado),
            };
            boton.navigation = new Navigation { mode = navegacion };
            return boton;
        }

        private sealed class BibliotecaSprites
        {
            private readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

            public Sprite[] CargarVarios(string carpeta, string[] rutas)
            {
                return rutas == null ? Array.Empty<Sprite>() : rutas.Select(ruta => Cargar(carpeta, ruta)).ToArray();
            }

            public Sprite Cargar(string carpeta, string relativo)
            {
                if (string.IsNullOrEmpty(relativo) || (!relativo.StartsWith("Sprites/", StringComparison.Ordinal) &&
                    !relativo.StartsWith("Fondos/", StringComparison.Ordinal)) ||
                    relativo.Split('/').Contains("..") || relativo.Contains('\\'))
                    throw new InvalidOperationException($"Ruta de sprite inválida: {relativo}");

                string ruta = $"{carpeta}/{relativo}";
                if (cache.TryGetValue(ruta, out Sprite sprite))
                    return sprite;

                var importador = AssetImporter.GetAtPath(ruta) as TextureImporter;
                if (importador == null)
                    throw new FileNotFoundException($"Falta el sprite {ruta}.");

                var ajustes = new TextureImporterSettings();
                importador.ReadTextureSettings(ajustes);
                if (importador.textureType != TextureImporterType.Sprite ||
                    importador.spriteImportMode != SpriteImportMode.Single || ajustes.spriteMeshType != SpriteMeshType.FullRect)
                {
                    importador.textureType = TextureImporterType.Sprite;
                    importador.spriteImportMode = SpriteImportMode.Single;
                    importador.ReadTextureSettings(ajustes);
                    ajustes.spriteMeshType = SpriteMeshType.FullRect;
                    importador.SetTextureSettings(ajustes);
                    importador.SaveAndReimport();
                }
                sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
                if (sprite == null)
                    throw new FileNotFoundException($"Unity no pudo cargar como sprite {ruta}.");
                cache.Add(ruta, sprite);
                return sprite;
            }
        }
    }
}
