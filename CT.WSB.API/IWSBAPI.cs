using Soneta.Types.DynamicApi;
using CT.WSB.API.Models.Requests;
using CT.WSB.API.Models;
using CT.WSB.API.Models.Responses;

namespace CT.WSB.API
{
    public interface IWSBAPI
    {

        [DynamicApiMethod(HttpMethods.POST, nameof(PostFaktura))]
        AnswerStatusModelResponse<DokumentSprzedazyResponse> PostFaktura(DokumentSprzedazyRequest request);
        
        [DynamicApiMethod(HttpMethods.POST, nameof(PostFakturaTerminowa))]
        AnswerStatusModelResponse<DokumentSprzedazyTerminowaResponse> PostFakturaTerminowa(DokumentSprzedazyTerminowaRequest request);

        [DynamicApiMethod(HttpMethods.POST, nameof(PostKorekta))]
        AnswerStatusModelResponse<KorektaSprzedazyResponse> PostKorekta(KorektaSprzedazyRequest request);

        [DynamicApiMethod(HttpMethods.POST, nameof(GetFVByFromTo))]
        AnswerStatusModelResponse<object> GetFVByFromTo(FromToRequest okres);

        [DynamicApiMethod(HttpMethods.POST, nameof(PostDokument))]
        AnswerStatusModelResponse<object> PostDokument(DokInfoRequest request);
    }
}
