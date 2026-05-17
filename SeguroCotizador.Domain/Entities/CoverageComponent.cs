namespace SeguroCotizador.Domain.Entities;

public abstract class CoverageComponent
{
    public string Name { get; protected set; }
    protected CoverageComponent(string name) => Name = name;
    public abstract decimal CalculatePrice();
    public abstract IReadOnlyCollection<string> FlattenCoverageNames();
}
