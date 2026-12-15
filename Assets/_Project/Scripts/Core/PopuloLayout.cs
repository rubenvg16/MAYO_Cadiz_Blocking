using System;
using UnityEngine;

// The street artwork uses top-left pivots; its pavement starts at pixel 900.
[DefaultExecutionOrder(-100)]
public sealed class PopuloLayout : MonoBehaviour
{
    [Serializable]
    public class Element
    {
        public string id;
        public float x, y, ancho;
    }

    [Serializable]
    public class LevelData
    {
        public string titulo;
        public float longitud, alto, salida, transicion, parallaxZona;
        public float[] puntosControl;
        public Element[] elementos;
    }

    public TextAsset json;
    public Camera view;
    public ParallaxSequence street;
    public Transform floor, pavement, rightWall, exit, transition;
    public Transform[] elements;
    public Transform[] checkpoints;
    public LevelData Data { get; private set; }

    const float Aspect = 16f / 9f;
    const float StreetHeight = 9f;
    int width, height;

    void Awake()
    {
        Apply();
        FitScreen();
    }

    [ContextMenu("Aplicar datos del Pópulo")]
    public void Apply()
    {
        Data = JsonUtility.FromJson<LevelData>(json.text);
        if (Data.elementos.Length != elements.Length || Data.puntosControl.Length != checkpoints.Length)
            throw new InvalidOperationException("El montaje del Pópulo no coincide con nivel_1.json.");

        foreach (var item in Data.elementos)
        {
            // CAD-N1-01 maps to slot zero, independently of JSON row order.
            int index = int.Parse(item.id.Substring("CAD-N1-".Length)) - 1;
            var target = elements[index];
            target.position = new Vector3(item.x, item.y, 0);
            if (item.ancho > 0) target.localScale = new Vector3(item.ancho, target.localScale.y, 1);
        }

        for (int i = 0; i < checkpoints.Length; i++)
            checkpoints[i].position = Vector3.right * Data.puntosControl[i];
        SetX(rightWall, Data.longitud + .25f);
        SetX(exit, Data.salida);
        SetX(transition, Data.transicion);
        SetX(floor, Data.longitud / 2);
        floor.localScale = new Vector3(Data.longitud, floor.localScale.y, 1);
        SetX(pavement, Data.longitud / 2);
        foreach (var strip in pavement.GetComponentsInChildren<SpriteRenderer>())
            strip.size = new Vector2(Data.longitud, strip.size.y);

        view.orthographicSize = Data.alto / 2;
        float half = view.orthographicSize * Aspect;
        view.transform.position = new Vector3(half, StreetHeight - view.orthographicSize, -10);
        street.transform.position = Vector3.up * StreetHeight;
        street.cam = view;
        street.camaraInicioX = half;
        // ParallaxSequence stores the fraction that scrolls past the camera.
        street.parallax = 1 - Data.parallaxZona;
        street.Colocar();
    }

    static void SetX(Transform target, float x)
    {
        var p = target.position;
        target.position = new Vector3(x, p.y, p.z);
    }

    void FitScreen()
    {
        width = Screen.width;
        height = Screen.height;
        float ratio = width / (float)Mathf.Max(1, height);
        float w = Mathf.Min(1, Aspect / ratio);
        float h = Mathf.Min(1, ratio / Aspect);
        view.rect = new Rect((1 - w) / 2, (1 - h) / 2, w, h);
        view.aspect = Aspect;
    }

    public void Follow(float x)
    {
        if (width != Screen.width || height != Screen.height) FitScreen();
        float half = street.camaraInicioX;
        SetX(view.transform, Mathf.Clamp(x, half, Data.longitud - half));
    }
}

