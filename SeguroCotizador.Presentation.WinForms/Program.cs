using SeguroCotizador.Application.DTOs;
using SeguroCotizador.Application.Services;
using SeguroCotizador.Domain.Entities;
using SeguroCotizador.Domain.Enums;
using SeguroCotizador.Infrastructure.Repositories;

namespace SeguroCotizador.Presentation.WinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        System.Windows.Forms.ApplicationConfiguration.Initialize();

        var repo = new QuoteRepository("Server=.;Database=SegurosDB;Trusted_Connection=True;TrustServerCertificate=True;");
        var service = new QuoteService(repo);

        var form = new Form { Text = "Cotizador de Seguros (demo)", Width = 850, Height = 500 };
        var button = new Button { Left = 20, Top = 20, Width = 220, Text = "Generar cotización demo" };
        var output = new TextBox { Left = 20, Top = 60, Width = 780, Height = 360, Multiline = true, ScrollBars = ScrollBars.Vertical };

        button.Click += (_, _) =>
        {
            var basico = new CoveragePackage("Paquete Básico");
            basico.Add(new Coverage("Robo", 10000));
            basico.Add(new Coverage("Incendio", 15000));

            var request = new QuoteRequestDto
            {
                CustomerName = "ACME S.A.",
                CustomerType = CustomerType.Empresa,
                Coverages = new List<CoverageComponent>
                {
                    basico,
                    new Coverage("Responsabilidad civil", 12000)
                }
            };

            try
            {
                var quote = service.GenerateAndSaveQuote(request);
                output.Text = $"Cliente: {quote.CustomerName}\r\nTipo: {quote.CustomerType}\r\n" +
                              $"Coberturas: {string.Join(", ", quote.SelectedCoverages)}\r\n" +
                              $"Bruto: {quote.GrossAmount:C}\r\nDescuento: {quote.DiscountApplied:C}\r\nFinal: {quote.FinalAmount:C}";
            }
            catch (Exception ex)
            {
                output.Text = "Error al guardar la cotización (verifique SQL Server y esquema): " + ex.Message;
            }
        };

        form.Controls.Add(button);
        form.Controls.Add(output);
        System.Windows.Forms.Application.Run(form);
    }
}
