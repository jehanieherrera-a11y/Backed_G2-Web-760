using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.Services;

public class CertificateService : ICertificateService
{
    static CertificateService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }
    
    public byte[] Generate(Internship internship, AppUser student)
    {
        var culture = new CultureInfo("es");
        const string dateFormat = "d 'de' MMMM 'de' yyyy";

        var start = internship.StartDate.ToString(dateFormat, culture);
        var end = (internship.EndDate ?? DateTime.UtcNow).ToString(dateFormat, culture);
        var issued = DateTime.UtcNow.ToString(dateFormat, culture);
        var primary = Colors.Blue.Darken3;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.Letter.Landscape());
                page.Margin(36);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(14));
                page.Content()
                    .Border(3).BorderColor(primary)
                    .Padding(36)
                    .Column(col =>
                    {
                        col.Spacing(16);

                        col.Item().Text(t =>
                        {
                            t.AlignCenter();
                            t.Span("CONSTANCIA DE FINALIZACIÓN DE PRÁCTICA PROFESIONAL")
                                .FontSize(22).Bold().FontColor(primary);
                        });
                        
                        col.Item().Text(t =>
                        {
                            t.AlignCenter();
                            t.Span("Coordinación de Prácticas Profesionales").FontSize(14);
                        });

                        col.Item().PaddingTop(18).Text(t =>
                        {
                            t.AlignCenter();
                            t.Span("Se hace constar que");
                        });

                        col.Item().Text(t =>
                        {
                            t.AlignCenter();
                            t.Span(student.FullName).FontSize(28).Bold();
                        });
                        col.Item().Text(t =>
                        {
                            t.AlignCenter();
                            t.Span($"con número de cuenta {student.AccountNumber}, estudiante de la carrera de {internship.Career}, " +
                                   $"completó satisfactoriamente su práctica profesional en {internship.CompanyName}, " +
                                   $"en el puesto de {internship.PositionTitle}, cumpliendo " +
                                   $"{internship.ValidatedHours.ToString("0.##", culture)} horas validadas " +
                                   $"de las {internship.RequiredHours} horas requeridas, " +
                                   $"del {start} al {end}.");
                        });

                        col.Item().PaddingTop(24).Text(t =>
                        {
                            t.AlignCenter();
                            t.Span($"Emitida el {issued}").FontSize(12);
                        });
                        col.Item().Text(t =>
                        {
                            t.AlignCenter();
                            t.Span($"Folio: {internship.Id}").FontSize(10).FontColor(Colors.Grey.Darken1);
                        });
                    });
            });
        }).GeneratePdf();
    }
}