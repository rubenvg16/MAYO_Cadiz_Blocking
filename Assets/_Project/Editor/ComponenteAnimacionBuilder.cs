// Anima a los componentes de la chirigota con las hojas de Elenco_compartido/CHIRIGOTA/Componentes:
//  · Nivel 1: «Componente 1» → azul, «Componente 2» → verde. Nivel 2: «Componente 3» → rojo.
//  · Corta las hojas en celdas de 336 × 400 px a 200 PPU, pivote (0,5; 0,0275) en los pies, como animaciones.json.
//  · Clips andar_der/izq (9 fotogramas, 12 fps) y reposo_der/izq (6 fotogramas, 8 fps), en bucle.
//  · Un Animator por componente con los cuatro estados; ComponenteAnimado elige el estado según se mueva.
//  · En la escena, el cubo de blocking pasa a escala 1 (el colisionador conserva 0,55 × 1,65 m) y el dibujo
//    va en un hijo «Dibujo» con los pies en la base del colisionador.
// Menú: Tools > Cadiz > Animar componentes. Se puede repetir.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class ComponenteAnimacionBuilder
{
    const string Sprites_ = "Assets/_Project/Art/Sprites/Componentes";
    const string Animaciones = "Assets/_Project/Animations/Componentes";
    const string Escenas = "Assets/_Project/Scenes/";
    const int Ancho = 336, Alto = 400;
    const float Ppu = 200;
    static readonly Vector2 Pivote = new Vector2(.5f, .0275f);

    // escena, objeto, carpeta de las hojas, prefijo de las hojas, nombre del Animator
    static readonly (string escena, string objeto, string carpeta, string prefijo, string controlador)[] Componentes =
    {
        ("Nivel_1", "Componente 1", "Azul", "componente_azul", "Componente_azul"),
        ("Nivel_1", "Componente 2", "Verde", "componente_verde", "Componente_verde"),
        ("Nivel_2", "Componente 3", "Rojo", "componente_rojo", "Componente_rojo"),
    };

    // Tamaño del bloque de blocking de un componente (el de Componente 1 y 2 en el Nivel 1).
    static readonly Vector2 Medida = new Vector2(.55f, 1.65f);

    [MenuItem("Tools/Cadiz/Animar componentes")]
    public static void Montar()
    {
        var controladores = Componentes.Select(c => Controlador(c.carpeta, c.prefijo, c.controlador)).ToArray();
        AssetDatabase.SaveAssets();

        foreach (var nombreEscena in Componentes.Select(c => c.escena).Distinct())
        {
            var escena = EditorSceneManager.OpenScene(Escenas + nombreEscena + ".unity", OpenSceneMode.Single);
            var todos = escena.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToList();
            for (int i = 0; i < Componentes.Length; i++)
            {
                var c = Componentes[i];
                if (c.escena != nombreEscena) continue;
                var objeto = todos.FirstOrDefault(t => t.name == c.objeto)
                    ?? throw new Exception($"No encuentro «{c.objeto}» en {nombreEscena}");
                Colocar(objeto, controladores[i], Sprites(c.carpeta, c.prefijo + "_reposo_izq")[0]);
            }
            EditorSceneManager.MarkSceneDirty(escena);
            EditorSceneManager.SaveScene(escena);
        }
        Debug.Log("COMPONENTE: " + Componentes.Length + " componentes animados");
    }

    public static void Batch()
    {
        try { Montar(); EditorApplication.Exit(0); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    static AnimatorController Controlador(string carpeta, string prefijo, string nombre)
    {
        string destino = Animaciones + "/" + carpeta;
        Directory.CreateDirectory(destino);
        AssetDatabase.Refresh();
        var clips = new[]
        {
            Clip(destino, ComponenteAnimado.AndarDer, carpeta, prefijo + "_andar_der", 9, 12),
            Clip(destino, ComponenteAnimado.AndarIzq, carpeta, prefijo + "_andar_izq", 9, 12),
            Clip(destino, ComponenteAnimado.ReposoDer, carpeta, prefijo + "_reposo_der", 6, 8),
            Clip(destino, ComponenteAnimado.ReposoIzq, carpeta, prefijo + "_reposo_izq", 6, 8),
        };
        string ruta = destino + "/" + nombre + ".controller";
        AssetDatabase.DeleteAsset(ruta);
        var controlador = AnimatorController.CreateAnimatorControllerAtPath(ruta);
        var maquina = controlador.layers[0].stateMachine;
        foreach (var clip in clips)
        {
            var estado = maquina.AddState(clip.name);
            estado.motion = clip;
            if (clip.name == ComponenteAnimado.ReposoIzq) maquina.defaultState = estado;
        }
        return controlador;
    }

    static void Colocar(Transform componente, AnimatorController controlador, Sprite primero)
    {
        // Medidas del bloque de blocking: se conservan en el colisionador.
        var caja = componente.GetComponent<BoxCollider2D>();
        Vector2 medida = caja ? Vector2.Scale(caja.size, componente.localScale) : Medida;
        // Marcador 3D del prefab «Componente Blocking» (una cápsula): se desempaqueta y se cambia por un trigger 2D,
        // igual que Componente 1 y 2 (un colisionador 3D impide añadir uno 2D en el mismo objeto).
        if (componente.GetComponent<MeshRenderer>() || componente.GetComponent<Collider>())
        {
            if (PrefabUtility.IsPartOfPrefabInstance(componente))
                PrefabUtility.UnpackPrefabInstance(PrefabUtility.GetOutermostPrefabInstanceRoot(componente),
                    PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            foreach (var c in componente.GetComponents<Collider>()) UnityEngine.Object.DestroyImmediate(c);
            if (componente.TryGetComponent<MeshRenderer>(out var malla)) UnityEngine.Object.DestroyImmediate(malla);
            if (componente.TryGetComponent<MeshFilter>(out var forma)) UnityEngine.Object.DestroyImmediate(forma);
        }
        if (!caja)
        {
            caja = componente.gameObject.AddComponent<BoxCollider2D>();
            caja.isTrigger = true;
        }
        componente.localScale = Vector3.one;
        caja.size = medida;
        caja.offset = Vector2.zero;
        var viejo = componente.GetComponent<SpriteRenderer>();
        var dibujo = componente.Find("Dibujo");
        var sr = dibujo ? dibujo.GetComponent<SpriteRenderer>() : null;
        // Sin dibujo previo: delante de la geometría de blocking, que va en el orden 1.
        int capa = viejo ? viejo.sortingLayerID : sr ? sr.sortingLayerID : 0;
        int orden = viejo ? viejo.sortingOrder : sr ? sr.sortingOrder : 2;
        if (viejo) UnityEngine.Object.DestroyImmediate(viejo);

        if (!dibujo)
        {
            dibujo = new GameObject("Dibujo").transform;
            dibujo.SetParent(componente, false);
        }
        dibujo.localPosition = new Vector3(0, -medida.y / 2, 0);
        dibujo.localRotation = Quaternion.identity;
        dibujo.localScale = Vector3.one;
        if (!sr) sr = dibujo.gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = primero;
        sr.sortingLayerID = capa;
        sr.sortingOrder = orden;
        var animator = dibujo.GetComponent<Animator>();
        if (!animator) animator = dibujo.gameObject.AddComponent<Animator>();
        animator.runtimeAnimatorController = controlador;

        var anima = componente.GetComponent<ComponenteAnimado>();
        if (!anima) anima = componente.gameObject.AddComponent<ComponenteAnimado>();
        anima.animator = animator;
        anima.mirarDerecha = false;   // Espera a Manolo, que llega por la izquierda.
        EditorUtility.SetDirty(anima);
    }

    static AnimationClip Clip(string destino, string nombre, string carpeta, string hoja, int fotogramas, int fps)
    {
        var sprites = Cortar(carpeta, hoja, fotogramas);
        string ruta = destino + "/" + nombre + ".anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(ruta);
        if (!clip) { clip = new AnimationClip { name = nombre }; AssetDatabase.CreateAsset(clip, ruta); }
        clip.frameRate = fps;
        var claves = new ObjectReferenceKeyframe[fotogramas + 1];
        for (int i = 0; i < fotogramas; i++) claves[i] = new ObjectReferenceKeyframe { time = i / (float)fps, value = sprites[i] };
        claves[fotogramas] = new ObjectReferenceKeyframe { time = fotogramas / (float)fps, value = sprites[0] };
        AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), claves);
        var ajustes = AnimationUtility.GetAnimationClipSettings(clip);
        ajustes.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, ajustes);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    // Celdas en orden de lectura: de izquierda a derecha y de arriba abajo.
    static Sprite[] Cortar(string carpeta, string hoja, int fotogramas)
    {
        string ruta = Sprites_ + "/" + carpeta + "/" + hoja + ".png";
        var importador = AssetImporter.GetAtPath(ruta) as TextureImporter ?? throw new Exception("Falta " + ruta);
        importador.GetSourceTextureWidthAndHeight(out int w, out int h);
        importador.textureType = TextureImporterType.Sprite;
        importador.spriteImportMode = SpriteImportMode.Multiple;
        importador.spritePixelsPerUnit = Ppu;
        importador.alphaIsTransparency = true;
        importador.mipmapEnabled = false;
        importador.npotScale = TextureImporterNPOTScale.None;
        importador.filterMode = FilterMode.Bilinear;
        importador.textureCompression = TextureImporterCompression.Uncompressed;
        importador.maxTextureSize = 4096;
        importador.SaveAndReimport();

        int columnas = w / Ancho;
        var fabrica = new SpriteDataProviderFactories();
        fabrica.Init();
        var proveedor = fabrica.GetSpriteEditorDataProviderFromObject(importador);
        proveedor.InitSpriteEditorDataProvider();
        var anteriores = proveedor.GetSpriteRects().ToDictionary(r => r.name, r => r.spriteID);
        var rects = new SpriteRect[fotogramas];
        for (int i = 0; i < fotogramas; i++)
        {
            int col = i % columnas, fila = i / columnas;
            string nombre = $"{hoja}_{i + 1:00}";
            rects[i] = new SpriteRect
            {
                name = nombre,
                rect = new Rect(col * Ancho, h - (fila + 1) * Alto, Ancho, Alto),
                alignment = SpriteAlignment.Custom,
                pivot = Pivote,
                spriteID = anteriores.TryGetValue(nombre, out var id) ? id : GUID.Generate(),
            };
        }
        proveedor.SetSpriteRects(rects);
        var nombres = proveedor.GetDataProvider<ISpriteNameFileIdDataProvider>();
        nombres?.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
        proveedor.Apply();
        importador.SaveAndReimport();
        return Sprites(carpeta, hoja);
    }

    static Sprite[] Sprites(string carpeta, string hoja)
    {
        var sprites = AssetDatabase.LoadAllAssetsAtPath(Sprites_ + "/" + carpeta + "/" + hoja + ".png").OfType<Sprite>()
            .OrderBy(s => s.name, StringComparer.Ordinal).ToArray();
        if (sprites.Length == 0) throw new Exception("La hoja " + hoja + " no tiene sprites");
        return sprites;
    }
}
