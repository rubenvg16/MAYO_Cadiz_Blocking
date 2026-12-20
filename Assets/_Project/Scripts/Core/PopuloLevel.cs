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
    public int Members => line.Count + extra;
    public int Voice { get; private set; } = 3;
    public bool HasPage { get; private set; }
    public int Checkpoint { get; private set; }

    readonly List<Rigidbody2D> line = new();
    InputActionMap actions;
    InputAction cantar;
    SideScrollerMotor motor;
    Vector2 spawn;
    Collider2D body;
    Label hint;
    VisualElement root;
    Corriente[] corrientes;
    CorroParado[] corros;
    Ola[] olas;
    int extra;
    float cantandoHasta;
    bool leaving;

    void Start()
    {
        PlayerPrefs.SetString(MenuPrincipal.ClaveUltimoNivel, gameObject.scene.name);
        body = player.GetComponent<Collider2D>();
        spawn = player.position;
        actions = controls.FindActionMap("Player", true).Clone();
        motor = new SideScrollerMotor(this, player, actions);
        actions.Enable();

        cantar = new InputAction("Cantar");
        cantar.AddBinding("<Keyboard>/c");
        cantar.AddBinding("<Gamepad>/buttonNorth");
        cantar.Enable();
        corrientes = FindObjectsByType<Corriente>(FindObjectsSortMode.None);
        corros = FindObjectsByType<CorroParado>(FindObjectsSortMode.None);
        olas = FindObjectsByType<Ola>(FindObjectsSortMode.None);

        root = document.rootVisualElement;
        root.Clear();
        root.styleSheets.Add(style);
        hint = new Label();
        hint.AddToClassList("ayuda");
        root.Add(hint);

        foreach (var componente in FilaEntreNiveles.Componentes) Enganchar(componente);
        extra = FilaEntreNiveles.Extra;
        Respawn();
    }

    void OnDisable()
    {
        actions?.Disable();
        cantar?.Disable();
    }

    public bool TocaA(Collider2D otro) => body.IsTouching(otro);

    public void Reclutar(Transform componente, int valePor = 1)
    {
        Recruit(componente);
        extra += valePor - 1;
    }

    public void CogerHoja() => HasPage = true;

    public void RecuperarVoz() => Voice = Mathf.Min(3, Voice + 1);

    public void VolverAlPuntoDeControl() => Respawn();

    bool HayPuntosDeControl => layout.checkpoints.Length > 0 && layout.checkpoints[0] != null;

    public void PerderVoz()
    {
        Voice--;
        if (Voice <= 0)
        {
            Voice = 3;
            Respawn();
        }
    }

    void Cantar()
    {
        if (Voice <= 1) return;
        Voice--;
        cantandoHasta = Time.time + .6f;
        foreach (var corriente in corrientes)
        {
            var zona = corriente.GetComponent<Collider2D>();
            float distancia = Vector2.Distance(zona.ClosestPoint(player.position), player.position);
            if (distancia <= 4) corriente.Apagar(4);
        }
        foreach (var corro in corros)
        {
            var zona = corro.GetComponent<Collider2D>();
            float distancia = Vector2.Distance(zona.ClosestPoint(player.position), player.position);
            if (distancia <= 4) corro.Abrir(4);
        }
    }

    void Respawn()
    {
        motor.Respawn(HayPuntosDeControl
            ? new Vector2(layout.checkpoints[Checkpoint].position.x, .04f)
            : spawn);
        for (int i = 0; i < line.Count; i++)
            Teletransportar(line[i], player.position + new Vector2(-.8f * (i + 1), .8f));
    }

    static void Teletransportar(Rigidbody2D componente, Vector2 posicion)
    {
        componente.transform.position = posicion;
        componente.position = posicion;
        componente.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        if (leaving) return;
        if (Time.timeScale == 0) return;
        motor.ReadInput();
        if (cantar.WasPressedThisFrame()) Cantar();
        if (Time.time < cantandoHasta) hint.text = "♪ ¡Manolo canta la copla! ♪";
        else if (layout.IsPopulo && player.position.x >= layout.Data.transicion) hint.text = "Bajo el arco · Sigue hasta la plaza";
        else hint.text = "A/D o ←/→ · Mayús para correr · Espacio para saltar · ↓ para bajar · C para cantar";
    }

    void LateUpdate() => layout.Follow(player.position.x);

    void FixedUpdate()
    {
        if (leaving) return;
        if (player.position.y < -3) Respawn();

        float flow = 0;
        foreach (var corriente in corrientes)
            if (corriente.Activa && TocaA(corriente.GetComponent<Collider2D>())) flow += corriente.empuje;
        foreach (var ola in olas)
            if (ola.Golpeando && TocaA(ola.GetComponent<Collider2D>())) flow += ola.empuje;

        float speed = Time.time < cantandoHasta ? 0 : 1 - .04f * Members;
        motor.Step(speed, flow);

        // Keep the chain from shortening Manolo's jump when a link goes taut.
        foreach (var member in line)
        {
            float heightError = player.position.y + .8f - member.position.y;
            member.linearVelocity = new Vector2(member.linearVelocity.x, player.linearVelocity.y + heightError * 10);
        }

        if (HayPuntosDeControl && Checkpoint + 1 < layout.checkpoints.Length &&
            player.position.x >= layout.checkpoints[Checkpoint + 1].position.x) Checkpoint++;

        if (layout.exit != null && layout.exit.TryGetComponent(out Collider2D salida) && TocaA(salida))
            StartCoroutine(Leave());

        if (layout.IsPopulo) CheckRoute();
    }

    bool Touching(int index)
    {
        var item = layout.elements[index];
        return item.gameObject.activeSelf && TocaA(item.GetComponent<Collider2D>());
    }

    void CheckRoute()
    {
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
    }

    void Recruit(Transform member)
    {
        var follower = member.gameObject.AddComponent<Rigidbody2D>();
        follower.freezeRotation = true;
        follower.mass = player.mass * .6f;
        follower.gravityScale = 0;
        follower.linearDamping = 3;
        Enganchar(follower);
    }

    void Enganchar(Rigidbody2D follower)
    {
        var leader = line.Count == 0 ? player : line[line.Count - 1];
        Teletransportar(follower, leader.position + new Vector2(-.8f, line.Count == 0 ? .8f : 0));
        if (!follower.TryGetComponent(out DistanceJoint2D link))
            link = follower.gameObject.AddComponent<DistanceJoint2D>();
        link.connectedBody = leader;
        link.autoConfigureConnectedAnchor = false;
        link.connectedAnchor = line.Count == 0 ? Vector2.up * .8f : Vector2.zero;
        link.autoConfigureDistance = false;
        link.distance = .9f;
        link.maxDistanceOnly = true;
        line.Add(follower);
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
        if (gameObject.scene.name == "Nivel_3") FilaEntreNiveles.Vaciar();
        else FilaEntreNiveles.Guardar(line, extra);

        SceneManager.LoadScene(gameObject.scene.buildIndex + 1);
    }
}
