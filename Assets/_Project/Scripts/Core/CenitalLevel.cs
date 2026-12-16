using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public sealed class CenitalLevel : MonoBehaviour
{
    [SerializeField] TextAsset layout;
    [SerializeField] InputActionAsset controls;
    [SerializeField] UIDocument ui;
    [SerializeField] StyleSheet styleSheet;
    [SerializeField] Rigidbody2D player;
    [SerializeField] Camera view;
    [SerializeField] CenitalArt art;

    CenitalData data;
    CenitalRoom room;
    InputActionAsset actions;
    InputAction move, interact, pause;
    Animator animator;
    Vector2 direction;
    VisualElement root;
    Label hint, score;
    bool paused;

    void Awake()
    {
        data = JsonUtility.FromJson<CenitalData>(layout.text);
        room = new CenitalRoom(transform, art, data);
        player.position = data.entrance;
        animator = player.GetComponent<Animator>();
        animator.speed = 0;
        view.orthographicSize = data.viewHeight / 2;
        FollowCamera();
        actions = Instantiate(controls);
        move = actions.FindAction("Player/Move", true);
        interact = actions.FindAction("Player/Interact", true);
        pause = actions.FindAction("Player/Pause", true);
    }

    void OnEnable() => move.actionMap.Enable();

    void Start()
    {
        root = ui.rootVisualElement;
        root.styleSheets.Add(styleSheet);
        ShowHud();
    }

    void OnDisable()
    {
        move.actionMap.Disable();
        if (paused) Time.timeScale = 1;
    }

    void OnDestroy()
    {
        Destroy(actions);
        room?.Dispose();
    }

    void ShowHud()
    {
        root.Clear();
        var bar = new VisualElement();
        bar.AddToClassList("hud");
        root.Add(bar);
        var title = new Label(data.title);
        title.AddToClassList("nivel-actual");
        bar.Add(title);
        score = new Label();
        bar.Add(score);
        bar.Add(new Button(TogglePause) {text = "Pausa"});
        hint = new Label("WASD o flechas para moverte");
        hint.AddToClassList("ayuda");
        root.Add(hint);
    }

    void TogglePause()
    {
        paused = !paused;
        Time.timeScale = paused ? 0 : 1;
        if (!paused) { ShowHud(); return; }
        ShowPanel("Pausa", true);
    }

    void ShowPanel(string title, bool resume)
    {
        root.Clear();
        var panel = new VisualElement();
        panel.AddToClassList("panel");
        root.Add(panel);
        panel.Add(new Label(title) {name = "titulo"});
        if (resume) panel.Add(new Button(TogglePause) {text = "Continuar"});
        panel.Add(new Button(() => SceneManager.LoadScene("Cenital")) {text = "Volver a empezar"});
        panel.Q<Button>().Focus();
    }

    void Update()
    {
        if (pause.WasPressedThisFrame()) TogglePause();
        if (paused) return;
        direction = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1);
    }

    void FixedUpdate()
    {
        player.linearVelocity = direction * data.speed;
        Animate(animator, direction);
    }

    public static void Animate(Animator target, Vector2 velocity)
    {
        // The diagonal clips sit at (+/-1, +/-1); preserve the last pose at rest.
        float axis = Mathf.Max(Mathf.Abs(velocity.x), Mathf.Abs(velocity.y));
        target.speed = axis > .001f ? 1 : 0;
        if (target.speed == 0) return;
        target.SetFloat("MoveX", velocity.x / axis);
        target.SetFloat("MoveY", velocity.y / axis);
    }

    void LateUpdate() => FollowCamera();

    void FollowCamera()
    {
        float halfY = view.orthographicSize;
        float halfX = Mathf.Min(data.size.x / 2, halfY * view.aspect);
        var p = player.transform.position;
        view.transform.position = new Vector3(Mathf.Clamp(p.x, halfX, data.size.x - halfX),
            Mathf.Clamp(p.y, halfY, data.size.y - halfY), -10);
    }
}
