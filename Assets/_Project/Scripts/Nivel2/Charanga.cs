using UnityEngine;

public class Charanga : MonoBehaviour
{
    public Sprite[] fotogramas;

    SpriteRenderer dibujo;
    float tiempo;

    void Awake()
    {
        dibujo = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        tiempo = (tiempo + Time.deltaTime) % 3f;

        if (tiempo < 2.3f) dibujo.sprite = fotogramas[0];
        else if (tiempo < 2.9f) dibujo.sprite = fotogramas[1];
        else dibujo.sprite = fotogramas[2];
    }
}
