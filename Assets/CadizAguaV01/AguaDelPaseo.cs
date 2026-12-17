using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cadiz
{
    [DisallowMultipleComponent]
    public sealed class AguaDelPaseo : MonoBehaviour
    {
        const int Ppu = 100;
        const int Ancho = 1500;
        const int Alto = 250;
        const int Filas = 12;
        const int Fases = 24;
        const int Fps = 10;
        const float Cota = .18f;

        [SerializeField] Texture2D[] paseo = new Texture2D[2];
        [SerializeField] Texture2D[] marejada = new Texture2D[2];
        [SerializeField] float comienzoX;
        [SerializeField] int anchoVisible = 10385;
        [SerializeField] int desplazamiento = 740;
        [SerializeField] string capa = "Default";
        [SerializeField] int orden = -5;
        [Range(0, 1)] [SerializeField] float intensidad;
        [Min(0)] [SerializeField] float segundosDeTransicion = 1.4f;

        sealed class Pieza
        {
            public SpriteRenderer paseo;
            public SpriteRenderer marejada;
            public readonly Sprite[] fasesPaseo = new Sprite[Fases];
            public readonly Sprite[] fasesMarejada = new Sprite[Fases];
        }

        readonly List<Pieza> piezas = new List<Pieza>();
        float intensidadActual;
        int faseAnterior = -1;

        public float Intensidad
        {
            get => intensidad;
            set => intensidad = Mathf.Clamp01(value);
        }

        void Awake()
        {
            Preparar();
        }

        void Update()
        {
            ActualizarAgua(Time.timeAsDouble, Time.deltaTime);
        }

        public void Preparar()
        {
            if (piezas.Count > 0) return;
            if (anchoVisible <= 0 || desplazamiento < 0 || desplazamiento >= Ancho)
                throw new InvalidOperationException("Revisa el ancho y el recorte de entrada del agua.");
            Validar(paseo);
            Validar(marejada);
            int avance = 0;
            int corte = desplazamiento;
            while (avance < anchoVisible)
            {
                int anchoPieza = Mathf.Min(Ancho - corte, anchoVisible - avance);
                float x = comienzoX + avance / (float)Ppu;
                var pieza = new Pieza
                {
                    paseo = CrearRenderer("Paseo", x, orden),
                    marejada = CrearRenderer("Marejada", x, orden + 1)
                };
                for (int fase = 0; fase < Fases; fase++)
                {
                    var rect = new Rect(corte, Alto * (Filas - 1 - fase % Filas), anchoPieza, Alto);
                    var pagina = fase / Filas;
                    pieza.fasesPaseo[fase] = CrearSprite(paseo[pagina], rect);
                    pieza.fasesMarejada[fase] = CrearSprite(marejada[pagina], rect);
                }
                piezas.Add(pieza);
                avance += anchoPieza;
                corte = 0;
            }
            intensidadActual = intensidad;
            ActualizarAgua(0, 0);
        }

        public void ActualizarAgua(double segundos, float delta)
        {
            int fase = (int)(Math.Floor(segundos * Fps) % Fases);
            intensidadActual = segundosDeTransicion > 0
                ? Mathf.MoveTowards(intensidadActual, intensidad, delta / segundosDeTransicion)
                : intensidad;
            foreach (var pieza in piezas)
            {
                if (fase != faseAnterior)
                {
                    pieza.paseo.sprite = pieza.fasesPaseo[fase];
                    pieza.marejada.sprite = pieza.fasesMarejada[fase];
                }
                pieza.marejada.enabled = intensidadActual > 0;
                pieza.paseo.enabled = intensidadActual < 1;
                pieza.marejada.color = new Color(1, 1, 1, intensidadActual);
            }
            faseAnterior = fase;
        }

        void OnDestroy()
        {
            foreach (var pieza in piezas)
            for (int fase = 0; fase < Fases; fase++)
            {
                Liberar(pieza.fasesPaseo[fase]);
                Liberar(pieza.fasesMarejada[fase]);
            }
        }

        static void Validar(Texture2D[] atlas)
        {
            if (atlas.Length != 2) throw new InvalidOperationException("Usa los dos atlas de cada estado.");
            foreach (var pagina in atlas)
                if (pagina == null || pagina.width != Ancho || pagina.height != Alto * Filas)
                    throw new InvalidOperationException("Cada atlas debe conservar 1.500 × 3.000 px.");
        }

        static Sprite CrearSprite(Texture2D atlas, Rect rect) =>
            Sprite.Create(atlas, rect, Vector2.zero, Ppu, 0, SpriteMeshType.FullRect);

        SpriteRenderer CrearRenderer(string estado, float x, int ordenDeDibujo)
        {
            var pieza = new GameObject(estado);
            pieza.transform.SetParent(transform, false);
            pieza.transform.localPosition = new Vector3(x, Cota, 0);
            var renderer = pieza.AddComponent<SpriteRenderer>();
            renderer.sortingLayerName = capa;
            renderer.sortingOrder = ordenDeDibujo;
            return renderer;
        }

        static void Liberar(Sprite sprite)
        {
            if (Application.isPlaying) Destroy(sprite);
            else DestroyImmediate(sprite);
        }
    }
}
