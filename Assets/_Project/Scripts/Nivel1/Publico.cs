using UnityEngine;

public class Publico : MonoBehaviour
{
    public Corriente corriente;
    public Sprite normal, gesto;

    SpriteRenderer dibujo;

    void Awake()
    {
        dibujo = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!corriente.Activa)
        {
            dibujo.sprite = gesto;
            return;
        }

        int fotograma = (int)(Time.time * 2.5f + transform.position.x);
        dibujo.sprite = fotograma % 2 == 0 ? normal : gesto;
    }
}
