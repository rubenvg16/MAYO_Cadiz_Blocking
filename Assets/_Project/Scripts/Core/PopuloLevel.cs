using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

// Only attached to Nivel_1. Follow the player before the existing parallax scripts run.
[DefaultExecutionOrder(-50)]
public sealed class PopuloLevel : MonoBehaviour
{
    // The highest step from street level is 2.99 m; the widest gap is 5.23 m.
    const float WalkSpeed = 4.5f;
    const float RunSpeed = 7.6f;
    const float Acceleration = 36f;
    const float JumpSpeed = 13.05f;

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
    readonly ContactPoint2D[] contacts = new ContactPoint2D[12];
    readonly ContactFilter2D ground = new()
        { useTriggers = false, useNormalAngle = true, minNormalAngle = 45, maxNormalAngle = 135 };
    InputActionMap actions;
    InputAction move, jump, sprint, pause;
    Animator animator;
    Collider2D body;
    Label counter, hint;
    VisualElement root, menu;
    float jumpUntil = -1, groundedUntil = -1, cycle;
    bool right = true, leaving, hit, rising;
    string animationName;

    void Start()
    {
        body = player.GetComponent<Collider2D>();
        animator = player.GetComponentInChildren<Animator>();
        actions = controls.FindActionMap("Player", true).Clone();
        move = actions.FindAction("Move", true);
        jump = actions.FindAction("Jump", true);
        sprint = actions.FindAction("Sprint", true);
        pause = actions.FindAction("Pause", true);
        actions.Enable();
        root = document.rootVisualElement;
        root.Clear();
        root.styleSheets.Add(style);
        var bar = new VisualElement();
        bar.AddToClassList("hud");
        root.Add(bar);
        var title = new Label("Nivel 1 · " + layout.Data.titulo);
        title.AddToClassList("nivel-actual");
        bar.Add(title);
        counter = new Label();
        bar.Add(counter);
        bar.Add(new Button(TogglePause) { text = "Ⅱ" });
        hint = new Label();
        hint.AddToClassList("ayuda");
        root.Add(hint);
        Respawn();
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
        menu.Add(new Button(() => SceneManager.LoadScene("Nivel_1")) { text = "Reiniciar nivel" });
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
        player.position = new Vector2(layout.checkpoints[Checkpoint].position.x, .04f);
        player.linearVelocity = Vector2.zero;
        groundedUntil = jumpUntil = -1;
        rising = false;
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
        if (jump.WasPressedThisFrame()) jumpUntil = Time.time + .12f;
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
        var input = move.ReadValue<Vector2>();
        var velocity = player.linearVelocity;
        int count = body.GetContacts(ground, contacts);
        bool supported = count > 0 && velocity.y <= .1f;
        if (supported && input.y < -.5f)
        {
            for (int i = 0; i < count; i++)
            {
                var platform = contacts[i].collider;
                if (!platform.usedByEffector) continue;
                StartCoroutine(Drop(platform));
                groundedUntil = jumpUntil = -1;
                supported = false;
                velocity.y = -2;
            }
        }

        if (supported) groundedUntil = Time.time + .1f;
        float speed = (sprint.IsPressed() ? RunSpeed : WalkSpeed) * (1 - .04f * Members);
        float flow = Touching(8) ? 1.1f : Touching(11) ? -.85f : 0;
        velocity.x = Mathf.MoveTowards(velocity.x, input.x * speed + flow, Acceleration * Time.fixedDeltaTime);
        if (jumpUntil >= Time.time && groundedUntil >= Time.time)
        {
            jumpUntil = groundedUntil = -1;
            velocity.y = JumpSpeed;
            rising = true;
        }
        if (rising && !jump.IsPressed()) velocity.y = Mathf.Min(velocity.y, 6.5f);
        if (velocity.y <= 0) rising = false;
        player.gravityScale = velocity.y < 0 ? 4.5f : 2.5f;
        player.linearVelocity = velocity;
        // Keep the chain from shortening Manolo's jump when a link goes taut.
        foreach (var member in line)
        {
            float heightError = player.position.y + .8f - member.position.y;
            member.linearVelocity = new Vector2(member.linearVelocity.x, velocity.y + heightError * 10);
        }
        Animate(velocity);
        CheckRoute();
    }

    IEnumerator Drop(Collider2D platform)
    {
        Physics2D.IgnoreCollision(body, platform);
        yield return new WaitForSeconds(.3f);
        if (body && platform) Physics2D.IgnoreCollision(body, platform, false);
    }

    void Animate(Vector2 velocity)
    {
        if (!animator) return;
        if (Mathf.Abs(velocity.x) > .05f) right = velocity.x > 0;
        string state = (Mathf.Abs(velocity.y) > .2f ? "jump_" :
            Mathf.Abs(velocity.x) > .05f ? "walk_" : "idle_") + (right ? "right" : "left");
        if (animationName == state) return;
        if (animator.HasState(0, Animator.StringToHash(state))) animator.Play(state);
        animationName = state;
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
