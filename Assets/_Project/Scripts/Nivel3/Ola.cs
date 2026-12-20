using UnityEngine;

public class Ola : MonoBehaviour
{
    public SpriteRenderer dibujo;
    public Sprite[] fotogramas;
    public float periodo = 6;
    [Tooltip("Retraso del ciclo, para que dos olas no rompan a la vez.")]
    public float desfase = 0;
    [Tooltip("Velocidad que suma a Manolo mientras golpea. Negativo = hacia atrás (izquierda).")]
    public float empuje = -7;

    const float PorFotograma = .25f;

    public bool Golpeando { get; private set; }

    void Update()
    {
        float t = Mathf.Repeat(Time.time - desfase, periodo);
        int fotograma = (int)(t / PorFotograma);

        bool visible = fotograma < fotogramas.Length;
        dibujo.enabled = visible;
        if (visible) dibujo.sprite = fotogramas[fotograma];

        Golpeando = fotograma == 1 || fotograma == 2;
    }
}
