public abstract class STATE
{
    protected readonly MunicipalCenital municipal;

    protected STATE(MunicipalCenital municipal)
    {
        this.municipal = municipal;
    }

    public virtual void Entrar() { }

    public virtual void Actualizar() { }

    public virtual void Salir() { }
}
