using SeguroCotizador.Application.Interfaces;
using SeguroCotizador.Domain.Entities;
using SeguroCotizador.Infrastructure.Persistence;
using System.Data.SqlClient;

namespace SeguroCotizador.Infrastructure.Repositories;

public sealed class QuoteRepository(string connectionString) : IQuoteRepository
{
    private readonly SqlServerConnectionManager _manager = SqlServerConnectionManager.GetInstance(connectionString);

    public void Save(Quote quote)
    {
        using var connection = _manager.CreateOpenConnection();
        using var transaction = _manager.BeginSerializableTransaction(connection);
        try
        {
            var quoteId = InsertQuote(connection, transaction, quote);
            InsertQuoteCoverages(connection, transaction, quoteId, quote.SelectedCoverages);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static int InsertQuote(SqlConnection connection, SqlTransaction tx, Quote quote)
    {
        const string sql = @"INSERT INTO Cotizacion (Cliente, Fecha, TipoCliente, ImporteBruto, DescuentoAplicado, ImporteFinal)
                             OUTPUT INSERTED.Id
                             VALUES (@Cliente, @Fecha, @TipoCliente, @Bruto, @Descuento, @Final);";
        using var cmd = new SqlCommand(sql, connection, tx);
        cmd.Parameters.AddWithValue("@Cliente", quote.CustomerName);
        cmd.Parameters.AddWithValue("@Fecha", quote.Date);
        cmd.Parameters.AddWithValue("@TipoCliente", quote.CustomerType.ToString());
        cmd.Parameters.AddWithValue("@Bruto", quote.GrossAmount);
        cmd.Parameters.AddWithValue("@Descuento", quote.DiscountApplied);
        cmd.Parameters.AddWithValue("@Final", quote.FinalAmount);
        return (int)cmd.ExecuteScalar()!;
    }

    private static void InsertQuoteCoverages(SqlConnection connection, SqlTransaction tx, int quoteId, IEnumerable<string> coverages)
    {
        const string sql = "INSERT INTO CotizacionCobertura (CotizacionId, CoberturaNombre) VALUES (@CotizacionId, @CoberturaNombre);";
        foreach (var coverage in coverages)
        {
            using var cmd = new SqlCommand(sql, connection, tx);
            cmd.Parameters.AddWithValue("@CotizacionId", quoteId);
            cmd.Parameters.AddWithValue("@CoberturaNombre", coverage);
            cmd.ExecuteNonQuery();
        }
    }
}
