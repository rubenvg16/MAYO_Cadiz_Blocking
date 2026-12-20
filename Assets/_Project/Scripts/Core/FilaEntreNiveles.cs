using System.Collections.Generic;
using UnityEngine;

public static class FilaEntreNiveles
{
    static readonly List<Rigidbody2D> componentes = new();

    public static List<Rigidbody2D> Componentes
    {
        get
        {
            componentes.RemoveAll(c => c == null);
            return componentes;
        }
    }

    public static int Extra { get; private set; }

    public static void Guardar(List<Rigidbody2D> fila, int extra)
    {
        componentes.Clear();
        foreach (var componente in fila)
        {
            componente.transform.SetParent(null);
            Object.DontDestroyOnLoad(componente.gameObject);
            componentes.Add(componente);
        }
        Extra = extra;
    }

    public static void Vaciar()
    {
        foreach (var componente in componentes)
            if (componente != null) Object.Destroy(componente.gameObject);
        componentes.Clear();
        Extra = 0;
    }
}
