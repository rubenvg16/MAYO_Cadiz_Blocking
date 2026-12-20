using MapaDeBits.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

static class MontarMenu
{
    const string Montaje = "Assets/_Project/UI/MapaDeBits/01_Pantallas/Montaje_Canvas.json";
    const string Prefab = "Assets/MapaDeBitsPrefabsGenerados/Menu_02_cadiz.prefab";
    const string Escena = "Assets/_Project/Scenes/Menu.unity";

    [MenuItem("MAPA DE BITS/Montar escena Menu")]
    static void Montar()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Sal del Play Mode antes de montar el menú.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        AssetDatabase.DeleteAsset(Prefab);
        GameObject prefab = ImportadorHudCanvas.GenerarPrefabMenuPrincipal(Montaje);

        var escena = EditorSceneManager.OpenScene(Escena);
        foreach (var nombre in new[] { "Canvas Menu", "EventSystem" })
        {
            var viejo = GameObject.Find(nombre);
            if (viejo) Object.DestroyImmediate(viejo);
        }

        var canvasGO = new GameObject("Canvas Menu", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var escalador = canvasGO.GetComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920, 1080);
        escalador.matchWidthOrHeight = 0;

        var menu = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvasGO.transform);

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        var script = canvasGO.AddComponent<MenuPrincipal>();
        var so = new SerializedObject(script);
        so.FindProperty("menu").objectReferenceValue = menu.GetComponent<MapaDeBitsHudCanvas>();
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("Menú montado en " + Escena);
    }
}
