using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

// Route interactions belong to El Pópulo, not to the shared movement controller.
[DefaultExecutionOrder(-50)]
public sealed class PopuloLevel : MonoBehaviour
{
    public PopuloLayout layout;
    public Rigidbody2D player;
    public InputActionAsset controls;
    public UIDocument document;
    public StyleSheet style;
    public SpriteRenderer confetti;
    public int Members => line.Count;
    public int Voice { get; private set; } = 3;
    public bool HasPage { get; private set; }
    public int Checkpoint { get; private set; }

    readonly List<Rigidbody2D> line = new();
    InputActionMap actions;
    InputAction pause;
    SideScrollerMotor motor;
    Vector2 spawn;
    Collider2D body;
    Label counter, hint;
    VisualElement root, menu;
    float cycle;
    bool leaving, hit;

    void Start()
    {
        body = player.GetComponent<Collider2D>();
        spawn = player.position;
        actions = controls.FindActionMap("Player", true).Clone();
        motor = new SideScrollerMotor(this, player, actions);
        pause = actions.FindAction("Pause", true);
        actions.Enable();
        root = document.rootVisualElement;
        root.Clear();
        root.styleSheets.Add(style);
        var bar = new VisualElement();
        bar.AddToClassList("hud");
        root.Add(bar);
        var title = new Label(gameObject.scene.name.Replace('_', ' ') + " · " + layout.Data.titulo);
        title.AddToClassList("nivel-actual");
        bar.Add(title);
        counter = new Label();
        if (layout.IsPopulo) bar.Add(counter);
        bar.Add(new Button(TogglePause) { text = "Ⅱ" });
        hint = new Label();
        hint.AddToClassList("ayuda");
        root.Add(hint);
        if (layout.IsPopulo) Respawn();
    }

    void OnDisable()
    {
        actions?.Disable();
        if (menu != null) Time.timeScale = 1;
    }

    void TogglePause()
    {
        if (leaving) return;
        if (menu != null)
        {
            menu.RemoveFromHierarchy();
            menu = null;
            Time.timeScale = 1;
            return;
        }
        Time.timeScale = 0;
        menu = new VisualElement();
        menu.AddToClassList("panel");
        root.Add(menu);
        menu.Add(new Label("Pausa") { name = "titulo" });
        menu.Add(new Button(TogglePause) { text = "Continuar" });
        menu.Add(new Button(Respawn) { text = "Volver al punto de control" });
        menu.Add(new Button(() => SceneManager.LoadScene(gameObject.scene.name)) { text = "Reiniciar nivel" });
        var volume = new Slider("Volumen general", 0, 1) { value = AudioListener.volume };
        volume.RegisterValueChangedCallback(e => AudioListener.volume = e.newValue);
        menu.Add(volume);
        var full = new Toggle("Pantalla completa") { value = Screen.fullScreen };
        full.RegisterValueChangedCallback(e => Screen.fullScreen = e.newValue);
        menu.Add(full);
        menu.Add(new Button(() => SceneManager.LoadScene("Menu")) { text = "Menú" });
    }

    void Respawn()
    {
        if (menu != null) TogglePause();
        motor.Respawn(layout.IsPopulo
            ? new Vector2(layout.checkpoints[Checkpoint].position.x, .04f)
            : spawn);
        for (int i = 0; i < line.Count; i++)
        {
            line[i].position = player.position + new Vector2(-.8f * (i + 1), .8f);
            line[i].linearVelocity = Vector2.zero;
        }
    }

    void Update()
    {
        if (leaving) return;
        if (pause.WasPressedThisFrame()) TogglePause();
        if (menu != null) return;
        motor.ReadInput();
        if (!layout.IsPopulo) return;
        counter.text = $"Fila {Members}/3    Voz {Voice}/3    Hoja {(HasPage ? 1 : 0)}/5";
        hint.text = Touching(0) ? "Concurso del Falla · Pase en 15 minutos · Se necesitan 3 componentes"
            : player.position.x >= layout.Data.transicion ? "Bajo el arco · Sigue hasta la plaza"
            : "A/D o ←/→ · Mayús para correr · Espacio para saltar · ↓ para bajar";
    }

    void LateUpdate() => layout.Follow(player.position.x);

    void FixedUpdate()
    {
        if (leaving) return;
        if (player.position.y < -3) Respawn();
        if (!layout.IsPopulo)
        {
            motor.Step();
            return;
        }

        float flow = Touching(8) ? 1.1f : Touching(11) ? -.85f : 0;
        motor.Step(1 - .04f * Members, flow);

        // Keep the chain from shortening Manolo's jump when a link goes taut.
        foreach (var member in line)
        {
            float heightError = player.position.y + .8f - member.position.y;
            member.linearVelocity = new Vector2(member.linearVelocity.x, player.linearVelocity.y + heightError * 10);
        }
        CheckRoute();
    }

    bool Touching(int index)
    {
        var item = layout.elements[index];
        return item.gameObject.activeSelf && body.IsTouching(item.GetComponent<Collider2D>());
    }

    void CheckRoute()
    {
        if (Checkpoint + 1 < layout.checkpoints.Length &&
            player.position.x >= layout.checkpoints[Checkpoint + 1].position.x) Checkpoint++;
        if (Touching(2) && !layout.elements[2].TryGetComponent<Rigidbody2D>(out _)) Recruit(layout.elements[2]);
        if (Touching(14) && !layout.elements[14].TryGetComponent<Rigidbody2D>(out _)) Recruit(layout.elements[14]);
        if (Touching(10))
        {
            HasPage = true;
            layout.elements[10].gameObject.SetActive(false);
        }
        if (Voice < 3 && Touching(13))
        {
            Voice++;
            layout.elements[13].gameObject.SetActive(false);
        }
        UpdateConfetti();
        if (body.IsTouching(layout.exit.GetComponent<Collider2D>())) StartCoroutine(Leave());
    }

    void Recruit(Transform member)
    {
        var leader = line.Count == 0 ? player : line[line.Count - 1];
        var follower = member.gameObject.AddComponent<Rigidbody2D>();
        follower.freezeRotation = true;
        follower.mass = player.mass * .6f;
        follower.gravityScale = 0;
        follower.linearDamping = 3;
        follower.position = leader.position + new Vector2(-.8f, line.Count == 0 ? .8f : 0);
        var link = member.gameObject.AddComponent<DistanceJoint2D>();
        link.connectedBody = leader;
        link.autoConfigureConnectedAnchor = false;
        link.connectedAnchor = line.Count == 0 ? Vector2.up * .8f : Vector2.zero;
        link.autoConfigureDistance = false;
        link.distance = .9f;
        link.maxDistanceOnly = true;
        line.Add(follower);
    }

    void UpdateConfetti()
    {
        cycle += Time.fixedDeltaTime;
        if (cycle >= 3) { cycle = 0; hit = false; }
        var child = layout.elements[7];
        child.GetComponent<SpriteRenderer>().color = cycle >= 1.4f && cycle < 2 ? Color.yellow : Color.red;
        confetti.enabled = cycle >= 2 && cycle < 2.8f;
        confetti.transform.position = child.position + Vector3.down * Mathf.Max(0, (cycle - 2) * 7);
        if (!hit && confetti.enabled && confetti.bounds.Contains(new Vector3(player.position.x, player.position.y + 1.3f, confetti.transform.position.z)))
        {
            hit = true;
            if (--Voice == 0) { Voice = 3; Respawn(); }
        }
    }

    IEnumerator Leave()
    {
        leaving = true;
        player.linearVelocity = Vector2.zero;
        var fade = new VisualElement();
        fade.AddToClassList("fundido");
        root.Add(fade);
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime * 3.5f)
        {
            fade.style.opacity = t;
            yield return null;
        }
        SceneManager.LoadScene("Nivel_2");
    }
}
