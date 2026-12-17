// Copy only into an isolated test project with a separate PlayerSettings.productName.
using System.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

public class CenitalProbe : MonoBehaviour
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/Cenital.unity");
        EditorApplication.EnterPlaymode();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() => new GameObject("Probe").AddComponent<CenitalProbe>();

    Keyboard keyboard;
    Rigidbody2D body;
    Animator anim;
    int failures;

    void Check(bool ok, string description)
    {
        if (ok) return;
        failures++;
        Debug.LogError("PROBE FAIL: " + description);
    }

    IEnumerator Press(params Key[] keys)
    {
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        yield return null;
        yield return null;
        for (int i = 0; i < 5; i++) yield return new WaitForFixedUpdate();
        yield return null;
    }

    IEnumerator Start()
    {
        yield return null;
        // In batch mode the editor has no focus: let the fake keyboard reach the game anyway.
        var settings = ScriptableObject.Instantiate(InputSystem.settings);
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings = settings;
        keyboard = InputSystem.AddDevice<Keyboard>();
        body = GameObject.Find("Manolo").GetComponent<Rigidbody2D>();
        anim = body.GetComponent<Animator>();
        var ui = Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
        var start = body.position;
        var links = Object.FindObjectsByType<DistanceJoint2D>(FindObjectsSortMode.None);
        Check(links.Length == 5, "Start with five links");
        Check(GameObject.Find("Perchero") && GameObject.Find("Municipal de oído"), "Map and guards");
        var walls = GameObject.Find("Muros");
        Check(walls && walls.GetComponent<CompositeCollider2D>() && walls.GetComponent<UnityEngine.Tilemaps.Tilemap>().GetUsedTilesCount() > 0, "Painted walls with composite");
        Check(Physics2D.OverlapPoint(new Vector2(10, 3.5f), 1) && !Physics2D.OverlapPoint(new Vector2(19.5f, 3.5f), 1), "Corridor wall with door");
        var dirs = new[] {Vector2.right, new Vector2(1,1), Vector2.up, new Vector2(-1,1),
            Vector2.left, new Vector2(-1,-1), Vector2.down, new Vector2(1,-1)};
        var clips = new[] {"Right","UpRight","Up","UpLeft","Left","DownLeft","Down","RigtDown"};
        foreach (bool arrows in new[] {false,true})
        {
            for (int i = 0; i < dirs.Length; i++)
            {
                var d = dirs[i];
                body.position = new Vector2(18, 5.5f);
                var keys = new System.Collections.Generic.List<Key>();
                if (d.x > 0) keys.Add(arrows ? Key.RightArrow : Key.D);
                if (d.x < 0) keys.Add(arrows ? Key.LeftArrow : Key.A);
                if (d.y > 0) keys.Add(arrows ? Key.UpArrow : Key.W);
                if (d.y < 0) keys.Add(arrows ? Key.DownArrow : Key.S);
                yield return Press(keys.ToArray());
                bool matched = false;
                string current = "";
                foreach (var clip in anim.GetCurrentAnimatorClipInfo(0))
                {
                    current += clip.clip.name + ":" + clip.weight;
                    if (clip.clip.name == "manolo" + clips[i] && clip.weight > .95f) matched = true;
                }
                Check(matched && anim.speed > 0, "Direction " + d + " got " + current);
                Check(Vector2.Distance(body.linearVelocity,d.normalized * 4) < .05f, "Velocity " + d + " got " + body.linearVelocity);
                yield return Press();
                Check(body.linearVelocity.sqrMagnitude < .01f && anim.speed == 0 &&
                    anim.GetFloat("MoveX") == d.x && anim.GetFloat("MoveY") == d.y, "Rest " + d);
            }
        }
        Debug.Log("PROBE: directional checks finished");
        body.position = start;
        yield return Press();
        yield return Press(Key.E);
        yield return Press();
        Check(System.Array.FindAll(links, l => l.enabled).Length == 4, "Drop one member in corridor");
        var waiting = System.Array.Find(links, l => !l.enabled);
        if (waiting)
        {
            body.position = waiting.transform.position;
            yield return Press();
            Check(waiting.enabled, "Recover by contact");
        }
        body.position = new Vector2(2.35f, 10);
        yield return Press(Key.E, Key.D);
        yield return Press();
        Check(System.Array.TrueForAll(links, l => l.enabled), "Cannot drop outside corridor");
        Check(body.position.x < 2.6f, "Blocked by rack");
        Check(Physics2D.Raycast(new Vector2(2, 10), Vector2.right, 4, 1).collider, "Rack blocks sight");
        body.position = new Vector2(18,12);
        yield return new WaitForSecondsRealtime(2.8f);
        Check(Vector2.Distance(body.position,start) < .25f, "Listener returns player to door");
        var final = GameObject.Find("Papel 5");
        body.position = final.transform.position;
        yield return Press();
        Check(final.activeSelf && Time.timeScale > 0, "Last sheet locked");
        for (int i = 1; i <= 5; i++)
        {
            var paper = GameObject.Find("Papel " + i);
            body.position = paper.transform.position;
            yield return null;
            yield return null;
            yield return null;
            Check(!paper.activeSelf, "Collect paper " + i);
        }
        Check(PlayerPrefs.GetInt("Cadiz.CupleCompleto") == 1 && ui.Q<Label>("titulo")?.text == "Cuplé completo", "Badge");
        Debug.Log("PROBE END: failures=" + failures);
        EditorApplication.Exit(failures == 0 ? 0 : 5);
    }
}
