namespace SeguroCotizador.Domain.Interfaces;

public interface IDiscountStrategy
{
    decimal CalculateDiscount(decimal grossAmount);
}
