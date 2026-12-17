// Anima al protagonista cenital siguiendo el paso a paso «Animación del personaje en 8 direcciones» (UT2, parte 3).
// Menú: Tools > Cenital > Animar protagonista
//
// Hojas (se buscan por cómo terminan, en Art/Sprites):
//   <personaje>_cenital_walk*.png   4 columnas × 8 filas (andar)
//   <personaje>_cenital_idle*.png   2 columnas × 8 filas (reposo). Si aún no existe, el reposo usa el
//                                   fotograma _1 de cada fila de andar (pies juntos) hasta que llegue la hoja.
// Orden de las filas: arriba, arriba_der, der, abajo_der, abajo, abajo_izq, izq, arriba_izq.
// La rejilla sale del tamaño de la hoja: con celdas de 384 px es la de la guía; con 768 px (HD), el doble.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class CenitalAnimatorBuilder
{
    const string Personaje = "manolo";
    const string Nombre = "Manolo";
    const string Hojas = "Assets/_Project/Art/Sprites";
    const string Escena = "Assets/_Project/Scenes/Cenital.unity";
    const string Carpeta = "Assets/_Project/Animations/Cenital/" + Nombre;
    const int CeldaGuia = 384;          // la guía: celdas de 384 px a escala 1,5
    const float EscalaGuia = 1.5f;
    const float RadioMundo = .3f;       // círculo de 30 cm (paso a paso de tiles, 2.10)

    public static readonly (string nombre, Vector2 pos)[] Direcciones =
    {
        ("arriba", new Vector2(0, 1)), ("arriba_der", new Vector2(1, 1)), ("der", new Vector2(1, 0)),
        ("abajo_der", new Vector2(1, -1)), ("abajo", new Vector2(0, -1)), ("abajo_izq", new Vector2(-1, -1)),
        ("izq", new Vector2(-1, 0)), ("arriba_izq", new Vector2(-1, 1)),
    };

    [MenuItem("Tools/Cenital/Animar protagonista")]
    public static void Animar()
    {
        string walk = Hoja("walk") ?? throw new Exception($"No encuentro {Personaje}_cenital_walk*.png en {Hojas}");
        string idle = Hoja("idle");

        // 3.1 y 3.2 Ajustes de importación y corte por rejilla.
        var andar = Cortar(walk, 4, 8, out int celda);
        var reposo = idle != null ? Cortar(idle, 2, 8, out _) : null;

        // 3.4 Dieciséis clips.
        CrearCarpeta(Carpeta);
        var clipsAndar = new Motion[8];
        var clipsReposo = new Motion[8];
        for (int d = 0; d < 8; d++)
        {
            clipsAndar[d] = Clip("walk_" + Direcciones[d].nombre, 8, andar.Skip(d * 4).Take(4).ToArray());
            var quieto = reposo != null ? reposo.Skip(d * 2).Take(2).ToArray() : new[] { andar[d * 4 + 1], andar[d * 4 + 1] };
            clipsReposo[d] = Clip("idle_" + Direcciones[d].nombre, 2, quieto);
        }

        // 3.5 El Animator con dos Blend Trees.
        var controller = Controller(clipsReposo, clipsAndar);

        // 3.3 El objeto del protagonista.
        var escena = EditorSceneManager.OpenScene(Escena, OpenSceneMode.Single);
        var go = GameObject.Find(Nombre) ?? throw new Exception("La escena no tiene a " + Nombre);
        float escala = EscalaGuia * CeldaGuia / celda;
        go.transform.localScale = new Vector3(escala, escala, 1);
        var sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = andar[4 * 4];                 // walk_16: mirando abajo
        sr.sortingLayerName = "Personajes";
        var rb = go.GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.freezeRotation = true;
        var col = go.GetComponent<CircleCollider2D>();
        if (!col) col = go.AddComponent<CircleCollider2D>();
        col.radius = RadioMundo / escala;
        col.offset = Vector2.zero;
        go.GetComponent<Animator>().runtimeAnimatorController = controller;
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();
        Debug.Log($"CENITAL: {Nombre} animado con celdas de {celda} px, escala {escala}, reposo {(reposo != null ? "de su hoja" : "provisional")}");
    }

    public static void Batch()
    {
        try { Animar(); EditorApplication.Exit(0); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    static string Hoja(string anim)
    {
        var re = new Regex($"(?:^|_){Personaje}_cenital_{anim}(?:_\\w+)?$", RegexOptions.IgnoreCase);
        return AssetDatabase.FindAssets("t:Texture2D", new[] { Hojas }).Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault(p => re.IsMatch(Path.GetFileNameWithoutExtension(p)));
    }

    // Sprite (2D and UI), Multiple, PPU 200, sin mipmaps, Bilinear, Max Size 4096, High Quality,
    // y Slice > Grid By Cell Size con pivote en el centro. Conserva el ID de los sprites que ya existían.
    static Sprite[] Cortar(string path, int columnas, int filas, out int celda)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Multiple;
        imp.spritePixelsPerUnit = 200;
        imp.mipmapEnabled = false;
        imp.filterMode = FilterMode.Bilinear;
        imp.maxTextureSize = 4096;
        imp.textureCompression = TextureImporterCompression.CompressedHQ;
        imp.GetSourceTextureWidthAndHeight(out int w, out int h);
        celda = w / columnas;
        if (h / filas != celda) throw new Exception($"{path}: las celdas no son cuadradas ({w}×{h}, {columnas}×{filas})");

        var fabrica = new SpriteDataProviderFactories();
        fabrica.Init();
        var datos = fabrica.GetSpriteEditorDataProviderFromObject(imp);
        datos.InitSpriteEditorDataProvider();
        var viejos = datos.GetSpriteRects().GroupBy(r => r.name).ToDictionary(g => g.Key, g => g.First());
        string baseNombre = Path.GetFileNameWithoutExtension(path);
        var rects = new List<SpriteRect>();
        for (int i = 0; i < columnas * filas; i++)
        {
            string nombre = baseNombre + "_" + i;
            if (!viejos.TryGetValue(nombre, out var r)) r = new SpriteRect { name = nombre, spriteID = GUID.Generate() };
            int c = i % columnas, f = i / columnas;   // la fila 0 es la de arriba de la imagen
            r.rect = new Rect(c * celda, h - (f + 1) * celda, celda, celda);
            r.alignment = SpriteAlignment.Center;
            r.pivot = new Vector2(.5f, .5f);
            r.border = Vector4.zero;
            rects.Add(r);
        }
        datos.SetSpriteRects(rects.ToArray());
        datos.GetDataProvider<ISpriteNameFileIdDataProvider>()
            ?.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
        datos.Apply();
        imp.SaveAndReimport();

        var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToDictionary(s => s.name);
        return Enumerable.Range(0, columnas * filas).Select(i => sprites[baseNombre + "_" + i]).ToArray();
    }

    // Un clip por dirección: Samples = fps, un fotograma por casilla y el final una casilla después
    // de la última clave (4 en andar, 2 en reposo), con Loop Time marcado.
    static AnimationClip Clip(string nombre, int fps, Sprite[] fotogramas)
    {
        string path = $"{Carpeta}/{nombre}.anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (!clip)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }
        clip.ClearCurves();
        clip.frameRate = fps;
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        var claves = fotogramas.Select((s, i) => new ObjectReferenceKeyframe { time = (float)i / fps, value = s })
            .Append(new ObjectReferenceKeyframe { time = (float)fotogramas.Length / fps, value = fotogramas[fotogramas.Length - 1] })
            .ToArray();
        AnimationUtility.SetObjectReferenceCurve(clip, binding, claves);
        var ajustes = AnimationUtility.GetAnimationClipSettings(clip);
        ajustes.loopTime = true;
        ajustes.stopTime = (float)fotogramas.Length / fps;
        AnimationUtility.SetAnimationClipSettings(clip, ajustes);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    static AnimatorController Controller(Motion[] reposo, Motion[] andar)
    {
        string path = $"{Carpeta}/{Nombre}_cenital.controller";
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(path)) AssetDatabase.DeleteAsset(path);
        var c = AnimatorController.CreateAnimatorControllerAtPath(path);
        c.AddParameter("Horizontal", AnimatorControllerParameterType.Float);
        c.AddParameter("Vertical", AnimatorControllerParameterType.Float);
        c.AddParameter("Speed", AnimatorControllerParameterType.Float);
        var maquina = c.layers[0].stateMachine;

        AnimatorState Arbol(string nombre, Motion[] clips, Vector3 pos)
        {
            var estado = c.CreateBlendTreeInController(nombre, out BlendTree arbol, 0);
            arbol.name = nombre;
            arbol.blendType = BlendTreeType.SimpleDirectional2D;
            arbol.blendParameter = "Horizontal";
            arbol.blendParameterY = "Vertical";
            for (int d = 0; d < 8; d++) arbol.AddChild(clips[d], Direcciones[d].pos);
            var fila = maquina.states.First(s => s.state == estado);
            fila.position = pos;
            return estado;
        }

        var estadoReposo = Arbol("Reposo", reposo, new Vector3(300, 100));
        var estadoAndar = Arbol("Andar", andar, new Vector3(300, 220));
        maquina.defaultState = estadoReposo;                       // Set as Layer Default State
        Transicion(estadoReposo, estadoAndar, AnimatorConditionMode.Greater);
        Transicion(estadoAndar, estadoReposo, AnimatorConditionMode.Less);
        EditorUtility.SetDirty(c);
        return c;
    }

    // Sin Has Exit Time, Transition Duration = 0 y la condición sobre Speed con 0.001.
    static void Transicion(AnimatorState de, AnimatorState a, AnimatorConditionMode modo)
    {
        var t = de.AddTransition(a);
        t.hasExitTime = false;
        t.duration = 0;
        t.AddCondition(modo, .001f, "Speed");
    }

    static void CrearCarpeta(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string padre = Path.GetDirectoryName(path).Replace('\\', '/');
        CrearCarpeta(padre);
        AssetDatabase.CreateFolder(padre, Path.GetFileName(path));
    }
}
