namespace SeguroCotizador.Domain.Entities;

public sealed class CoveragePackage : CoverageComponent
{
    private readonly List<CoverageComponent> _items = new();
    public CoveragePackage(string name) : base(name) { }
    public void Add(CoverageComponent component) => _items.Add(component);
    public override decimal CalculatePrice() => _items.Sum(x => x.CalculatePrice());
    public override IReadOnlyCollection<string> FlattenCoverageNames() => _items.SelectMany(x => x.FlattenCoverageNames()).Distinct().ToList();
}
