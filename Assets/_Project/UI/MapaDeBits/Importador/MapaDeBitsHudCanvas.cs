using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MapaDeBits.UI
{
    [DisallowMultipleComponent]
    public sealed class MapaDeBitsHudCanvas : MonoBehaviour
    {
        [Serializable]
        public sealed class Elemento
        {
            public string id;
            public string dato;
            public string accion;
            public string nombreAccesible;
            public Text texto;
            public Image imagen;
            public Button boton;
            public Sprite[] variantes;
            public Sprite[] grados;
            public Sprite alerta;
        }

        [SerializeField] private GameObject controlesTactiles;
        [SerializeField] private Elemento[] elementos = Array.Empty<Elemento>();
        [SerializeField] private RectTransform composicionResultado;
        private readonly Dictionary<string, Elemento> porId = new Dictionary<string, Elemento>();
        private readonly Dictionary<string, Button> porAccion = new Dictionary<string, Button>();

        private void Awake() => Indexar();

        private void OnEnable() => AjustarResultado();

        private void OnRectTransformDimensionsChange() => AjustarResultado();

        public void Configurar(GameObject grupoTactil, Elemento[] referencias, RectTransform composicion = null)
        {
            controlesTactiles = grupoTactil;
            elementos = referencias;
            composicionResultado = composicion;
            Indexar();
            AjustarResultado();
        }

        private void AjustarResultado()
        {
            if (composicionResultado == null)
                return;
            Vector2 espacio = ((RectTransform)transform).rect.size;
            Vector2 referencia = composicionResultado.rect.size;
            if (espacio.x <= 0 || espacio.y <= 0 || referencia.x <= 0 || referencia.y <= 0)
                return;
            float escala = Mathf.Min(espacio.x / referencia.x, espacio.y / referencia.y);
            composicionResultado.localScale = new Vector3(escala, escala, 1f);
        }

        private void Indexar()
        {
            porId.Clear();
            porAccion.Clear();
            foreach (Elemento elemento in elementos)
            {
                porId.Add(elemento.id, elemento);
                if (elemento.boton != null && !string.IsNullOrEmpty(elemento.accion))
                    porAccion.TryAdd(elemento.accion, elemento.boton);
            }
        }

        public Button Boton(string accion) =>
            porAccion.TryGetValue(accion, out Button boton) ? boton : null;

        public string NombreAccesible(string id) =>
            porId.TryGetValue(id, out Elemento elemento) ? elemento.nombreAccesible : null;

        public void ConfigurarMenu(bool hayPartida, bool cenitalDesbloqueado, bool logroConseguido)
        {
            Button continuar = Boton("continuar_nivel");
            if (continuar != null)
                continuar.interactable = hayPartida;
            Button cenital = Boton("cenital");
            if (cenital != null)
                cenital.interactable = cenitalDesbloqueado;
            MostrarElemento("cerradura_cenital", !cenitalDesbloqueado);
            MostrarElemento("logro", logroConseguido);
            MostrarElemento("insignia", logroConseguido);
        }

        public void MostrarControlesTactiles(bool mostrar)
        {
            if (controlesTactiles != null)
                controlesTactiles.SetActive(mostrar);
        }

        public bool CambiarTexto(string id, string texto)
        {
            if (!porId.TryGetValue(id, out Elemento elemento) || elemento.texto == null)
                return false;

            elemento.texto.text = texto;
            return true;
        }

        public bool MostrarElemento(string id, bool visible)
        {
            if (!porId.TryGetValue(id, out Elemento elemento))
                return false;
            Component grafico = elemento.imagen != null ? (Component)elemento.imagen : elemento.texto;
            if (grafico == null)
                return false;
            grafico.gameObject.SetActive(visible);
            return true;
        }

        public bool CambiarRelleno(string id, float valor, bool alerta = false)
        {
            if (!porId.TryGetValue(id, out Elemento elemento) || elemento.imagen == null ||
                elemento.imagen.type != Image.Type.Filled)
                return false;

            elemento.imagen.fillAmount = Mathf.Clamp01(valor);
            if (elemento.alerta != null)
                elemento.imagen.overrideSprite = alerta ? elemento.alerta : null;
            return true;
        }

        public bool CambiarVariante(string id, int indice)
        {
            if (!porId.TryGetValue(id, out Elemento elemento) || elemento.imagen == null ||
                elemento.variantes == null || indice < 0 || indice >= elemento.variantes.Length)
                return false;

            elemento.imagen.sprite = elemento.variantes[indice];
            return true;
        }

        public void CambiarGradoContaminacion(int grado)
        {
            foreach (Elemento elemento in elementos)
            {
                if (elemento.imagen != null && elemento.grados != null && grado >= 0 && grado < elemento.grados.Length)
                    elemento.imagen.sprite = elemento.grados[grado];
            }
        }
    }
}
