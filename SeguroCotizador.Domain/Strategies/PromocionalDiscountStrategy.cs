using SeguroCotizador.Domain.Interfaces;
namespace SeguroCotizador.Domain.Strategies;
public sealed class PromocionalDiscountStrategy(decimal percent) : IDiscountStrategy
{
    private readonly decimal _percent = percent;
    public decimal CalculateDiscount(decimal grossAmount) => grossAmount * (_percent / 100m);
}
