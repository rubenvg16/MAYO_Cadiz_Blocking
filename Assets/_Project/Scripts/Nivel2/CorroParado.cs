using UnityEngine;

public class CorroParado : MonoBehaviour
{
    public SpriteRenderer dibujo;
    public Sprite cerrado;
    [Tooltip("Dibujo del corro abierto. Si no hay, el corro se vuelve medio transparente.")]
    public Sprite abierto;

    float abiertoHasta;
    Collider2D muro;

    public bool Abierto => Time.time < abiertoHasta;

    void Awake()
    {
        muro = GetComponent<Collider2D>();
    }

    public void Abrir(float segundos)
    {
        abiertoHasta = Time.time + segundos;
    }

    void Update()
    {
        muro.enabled = !Abierto;

        if (abierto != null)
            dibujo.sprite = Abierto ? abierto : cerrado;
        else
            dibujo.color = Abierto ? new Color(1, 1, 1, .5f) : Color.white;
    }
}
