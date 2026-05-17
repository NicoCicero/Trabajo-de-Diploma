using SeguroCotizador.Domain.Enums;
using SeguroCotizador.Domain.Interfaces;

namespace SeguroCotizador.Domain.Entities;

public sealed class Quote
{
    public string CustomerName { get; }
    public CustomerType CustomerType { get; }
    public DateTime Date { get; }
    public decimal GrossAmount { get; }
    public decimal DiscountApplied { get; }
    public decimal FinalAmount => GrossAmount - DiscountApplied;
    public IReadOnlyCollection<string> SelectedCoverages { get; }

    public Quote(string customerName, CustomerType customerType, IEnumerable<CoverageComponent> components, IDiscountStrategy discountStrategy)
    {
        CustomerName = customerName;
        CustomerType = customerType;
        Date = DateTime.UtcNow;
        GrossAmount = components.Sum(x => x.CalculatePrice());
        DiscountApplied = discountStrategy.CalculateDiscount(GrossAmount);
        SelectedCoverages = components.SelectMany(x => x.FlattenCoverageNames()).Distinct().ToList();
    }
}
