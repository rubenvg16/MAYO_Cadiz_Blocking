// Coloca el agua del paseo como dice Agua_V01/00_Montar_agua.md:
//  · Agua_N2_P06 en Nivel_2 y Agua_N3 en Nivel_3, como hijos del origen de los fondos de cada nivel
//    (el objeto que contiene CAD2_P01… / CAD3_P01…), con posición local (0, 0, 0) y escala (1, 1, 1).
//  · En Nivel_3, «Mar del nivel» cambia de Paseo a Marejada en los tramos de las olas y el adarve.
// Menú: Tools > Cadiz > Colocar agua del paseo. Se puede repetir: no duplica nada.
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AguaDelPaseoMontaje
{
    [MenuItem("Tools/Cadiz/Colocar agua del paseo")]
    public static void Colocar()
    {
        Montar("Assets/_Project/Scenes/Nivel_2.unity", "Agua_N2_P06", "CAD2_P01", null);
        Montar("Assets/_Project/Scenes/Nivel_3.unity", "Agua_N3", "CAD3_P01", new[]
        {
            // Especificación 4.7: B · Las olas (20-44) y C · El adarve, con el mar rompiendo (44-70).
            new MarDelNivel.Tramo { nombre = "Las olas", desdeX = 20, hastaX = 44, intensidad = 1 },
            new MarDelNivel.Tramo { nombre = "El adarve", desdeX = 44, hastaX = 70, intensidad = 1 },
        });
        Debug.Log("AGUA: colocada en Nivel_2 y Nivel_3");
    }

    public static void Batch()
    {
        try { Colocar(); EditorApplication.Exit(0); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    static void Montar(string escena, string nombrePrefab, string primerFondo, MarDelNivel.Tramo[] tramos)
    {
        var prefab = AssetDatabase.FindAssets(nombrePrefab + " t:Prefab").Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<GameObject>).FirstOrDefault(p => p && p.name == nombrePrefab)
            ?? throw new Exception("No encuentro el prefab " + nombrePrefab + ". Importa Cadiz_Agua_Tileable_V01.unitypackage");
        var s = EditorSceneManager.OpenScene(escena, OpenSceneMode.Single);
        var todos = s.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToList();
        var fondo = todos.FirstOrDefault(t => t.name == primerFondo)
            ?? throw new Exception($"{escena}: no encuentro {primerFondo} para saber dónde está el origen del nivel");
        var origen = fondo.parent;

        // Una sola instancia del prefab, hija del origen y en (0, 0, 0).
        var copias = todos.Where(t => PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject) &&
            PrefabUtility.GetCorrespondingObjectFromSource(t.gameObject) == prefab).Select(t => t.gameObject).ToList();
        var agua = copias.FirstOrDefault() ?? (GameObject)PrefabUtility.InstantiatePrefab(prefab, s);
        foreach (var sobra in copias.Skip(1)) UnityEngine.Object.DestroyImmediate(sobra);
        agua.transform.SetParent(origen, false);
        agua.transform.localPosition = Vector3.zero;
        agua.transform.localRotation = Quaternion.identity;
        agua.transform.localScale = Vector3.one;
        agua.transform.SetAsFirstSibling();

        if (tramos != null)
        {
            var mar = UnityEngine.Object.FindAnyObjectByType<MarDelNivel>();
            if (!mar) mar = new GameObject("Mar del nivel").AddComponent<MarDelNivel>();
            mar.tramos = tramos;
            mar.intensidadFuera = 0;
            EditorUtility.SetDirty(mar);
        }
        EditorSceneManager.MarkSceneDirty(s);
        EditorSceneManager.SaveScene(s);
    }
}
