using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

static class MontarMusica
{
    const string Escenas = "Assets/_Project/Scenes/";
    const string Musica = "Assets/_Project/Audio/Music/";
    const string Populo = Musica + "Cadiz_Juego_Los_duros_del_Populo.mp3";
    const string Carnaval = Musica + "Cadiz_Menu_La_orden_del_Carnaval.mp3";

    [MenuItem("MAPA DE BITS/Poner música en los niveles")]
    static void Montar()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Sal del modo Play antes de poner la música.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        PonerMusica("Menu", Carnaval);
        PonerMusica("Nivel_1", Populo);
        PonerMusica("Nivel_3", Populo);
        PonerMusica("Nivel_2", Carnaval);
        PonerMusica("Cenital", Carnaval);

        Debug.Log("Música puesta en los niveles.");
    }

    static void PonerMusica(string nombreEscena, string cancion)
    {
        var escena = EditorSceneManager.OpenScene(Escenas + nombreEscena + ".unity");

        MontarNivel1.Borrar(GameObject.Find("Música"));
        var fuente = new GameObject("Música").AddComponent<AudioSource>();
        fuente.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(cancion);
        fuente.loop = true;
        fuente.playOnAwake = true;
        fuente.volume = .5f;

        var camara = Object.FindAnyObjectByType<Camera>();
        if (camara.GetComponent<AudioListener>() == null)
            camara.gameObject.AddComponent<AudioListener>();

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
    }
}
