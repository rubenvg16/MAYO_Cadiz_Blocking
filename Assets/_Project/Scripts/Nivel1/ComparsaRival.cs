using UnityEngine;

public class ComparsaRival : MonoBehaviour
{
    public Corriente corriente;
    public Sprite[] avanzando;
    public Sprite[] parada;
    public float velocidad = .6f;
    public float xInicio = 66, xFinal = 74;

    SpriteRenderer dibujo;

    void Awake()
    {
        dibujo = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!corriente.Activa)
        {
            dibujo.sprite = parada[(int)(Time.time * 3) % parada.Length];
            return;
        }

        dibujo.sprite = avanzando[(int)(Time.time * 9) % avanzando.Length];

        transform.position += Vector3.left * velocidad * Time.deltaTime;
        if (transform.position.x < xInicio)
            transform.position = new Vector3(xFinal, transform.position.y, transform.position.z);
    }
}
