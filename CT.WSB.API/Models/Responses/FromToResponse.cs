using Microsoft.Extensions.DependencyInjection;
using Soneta.Business.UI;
using Soneta.Core;
using Soneta.EwidencjaVat;
using Soneta.Types;
using System;
using System.IO;
using System.Linq;
using System.Text;

namespace CT.WSB.API.Models.Responses
{
    public class FromToResponse
    {
        public int Id { get; set; }
        public string NrDokumentu { get; set; }
        public Date Data { get; set; }
        public string Kontrahent { get; set; }
        public AttachmentResponse Pdf { get; set; }

        public FromToResponse(DokEwidencji dokument)
        {
            Id = dokument.ID;
            NrDokumentu = dokument.Numer.NumerPelny;
            Data = dokument.DataEwidencji;
            if (dokument.Podmiot != null)
                Kontrahent = dokument.Podmiot.Nazwa;

            if (dokument is ZakupEwidencja)
            {
                if (dokument.KSeFKomunikat != null)
                {
                    //var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(KSeFPlik.HtmlVisualizationForXml(dokument.Session, (dokument as ZakupEwidencja).ImportExportKSeF.Xml.ToString())));
                    var base64 = GetPDFBase64(dokument as ZakupEwidencja);
                    Pdf = new AttachmentResponse()
                    {
                        Base64 = base64
                    };
                }
            }
        }

        public static string GetPDFBase64(ZakupEwidencja dokument)
        {
            var pliki = dokument.Session.GetCore().KSeFPliki.WgDokument.Where(p => p.NumerDokumentu == dokument.NumerDokumentu);

            if (!pliki.Any())
                return "";

            var plik = pliki.First();

            var context = dokument.Session.GetEmptyContext();
            context.Set(plik);

            var reportResult = new ReportResult
            {
                Context = context,
                DataType = typeof(KSeFPlik),
                OutputFormat = ReportFormats.PDF,
                TemplateFileName = "core/ksefpliki/ksefplikwizualizacja.repx",
                ParametersHandler = (type, context) =>
                {
                    dynamic pars = Activator.CreateInstance(type, context)!;
                    pars.DrukujKodQR = true;
                    context.Set(pars);
                }
            };

            var rs = dokument.Session.GetRequiredService<IReportService>();

            var stream = rs.GenerateReport(reportResult);

            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            string base64Pdf = Convert.ToBase64String(ms.ToArray());

            return base64Pdf;
        }
    }
}
