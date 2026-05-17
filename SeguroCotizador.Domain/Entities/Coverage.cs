namespace SeguroCotizador.Domain.Entities;

public sealed class Coverage : CoverageComponent
{
    public decimal BasePrice { get; }
    public Coverage(string name, decimal basePrice) : base(name) => BasePrice = basePrice;
    public override decimal CalculatePrice() => BasePrice;
    public override IReadOnlyCollection<string> FlattenCoverageNames() => new[] { Name };
}
