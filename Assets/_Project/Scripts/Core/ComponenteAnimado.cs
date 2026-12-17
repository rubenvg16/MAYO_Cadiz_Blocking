using UnityEngine;

// Anima a un componente de la chirigota en vista lateral: reposo o andar, mirando a la derecha o a la izquierda.
// Va en el objeto que se mueve (el que recibe el Rigidbody2D al unirse a la fila); el dibujo es un hijo con
// SpriteRenderer y Animator. Mide la velocidad por el cambio de posición, así funciona antes y después de unirse.
[DisallowMultipleComponent]
public sealed class ComponenteAnimado : MonoBehaviour
{
    public Animator animator;

    [Tooltip("Velocidad horizontal (m/s) a partir de la cual anda.")]
    public float umbralAndar = .4f;

    [Tooltip("Hacia dónde mira antes de moverse.")]
    public bool mirarDerecha;

    public const string ReposoDer = "reposo_der", ReposoIzq = "reposo_izq",
                        AndarDer = "andar_der", AndarIzq = "andar_izq";

    Vector3 anterior;
    float velocidad;
    string actual;

    public bool Anda => actual == AndarDer || actual == AndarIzq;
    public bool MiraDerecha => mirarDerecha;

    void OnEnable()
    {
        anterior = transform.position;
        actual = null;
        Elegir(0);
    }

    void LateUpdate()
    {
        if (Time.deltaTime <= 0) return;
        float vx = (transform.position.x - anterior.x) / Time.deltaTime;
        anterior = transform.position;
        // Suaviza: el DistanceJoint2D da tirones de un fotograma.
        velocidad = Mathf.Lerp(velocidad, vx, 1 - Mathf.Exp(-12 * Time.deltaTime));
        Elegir(velocidad);
    }

    void Elegir(float vx)
    {
        bool anda = Mathf.Abs(vx) > umbralAndar;
        if (anda) mirarDerecha = vx > 0;
        string estado = anda ? (mirarDerecha ? AndarDer : AndarIzq) : (mirarDerecha ? ReposoDer : ReposoIzq);
        if (estado == actual || !animator || !animator.runtimeAnimatorController) return;
        // Al girar andando conserva el paso; al cambiar entre reposo y andar empieza el ciclo.
        float t = anda && Anda ? animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1 : 0;
        animator.Play(estado, 0, t);
        actual = estado;
    }
}
