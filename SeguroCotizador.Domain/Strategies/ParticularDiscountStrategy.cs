using SeguroCotizador.Domain.Interfaces;
namespace SeguroCotizador.Domain.Strategies;
public sealed class ParticularDiscountStrategy : IDiscountStrategy { public decimal CalculateDiscount(decimal grossAmount) => 0m; }
