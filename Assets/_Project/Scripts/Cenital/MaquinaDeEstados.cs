using System.Collections.Generic;

public class MaquinaDeEstados
{
    readonly Dictionary<EstadoMunicipal, STATE> estados = new();

    public EstadoMunicipal EstadoActual { get; private set; }
    public STATE Actual { get; private set; }

    public void Agregar(EstadoMunicipal id, STATE estado)
    {
        estados[id] = estado;
    }

    public void CambiarA(EstadoMunicipal id)
    {
        Actual?.Salir();
        EstadoActual = id;
        Actual = estados[id];
        Actual.Entrar();
    }

    public void Actualizar()
    {
        Actual?.Actualizar();
    }
}
