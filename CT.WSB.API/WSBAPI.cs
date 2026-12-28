using CT.WSB.API;
using CT.WSB.API.Config;
using CT.WSB.API.Models;
using CT.WSB.API.Models.Requests;
using CT.WSB.API.Models.Responses;
using Microsoft.Extensions.DependencyInjection;
using Soneta.BI.Extensions;
using Soneta.Business;
using Soneta.Core;
using Soneta.CRM;
using Soneta.EwidencjaVat;
using Soneta.Handel;
using Soneta.Handel.RelacjeDokumentow.Api;
using Soneta.Kasa;
using Soneta.Ksiega;
using Soneta.Towary;
using Soneta.Types;
using Soneta.Types.DynamicApi;
using Soneta.Waluty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

[assembly: Service(typeof(IWSBAPI), typeof(WSBAPI), ServiceScope.Session, Published = false, MinIntervalRequest = 0, Priority = 1000)]
[assembly: DynamicApiController(typeof(IWSBAPI), typeof(WSBAPI))]

namespace CT.WSB.API
{
    public class WSBAPI : IWSBAPI
    {
        public AnswerStatusModelResponse<DokumentSprzedazyResponse> PostFaktura(DokumentSprzedazyRequest request)
        {
            return ExecuteSafely(() => WSBAPIImpl.PostFaktura(request));
        }
        public AnswerStatusModelResponse<DokumentSprzedazyTerminowaResponse> PostFakturaTerminowa(DokumentSprzedazyTerminowaRequest request)
        {
            return ExecuteSafely(() => WSBAPIImpl.PostFakturaTerminowa(request));
        }
        public AnswerStatusModelResponse<KorektaSprzedazyResponse> PostKorekta(KorektaSprzedazyRequest request)
        {
            return ExecuteSafely(() => WSBAPIImpl.PostKorekta(request));
        }
        
        public AnswerStatusModelResponse<object> GetFVByFromTo(FromToRequest okres)
        {
            return ExecuteSafely(() => WSBAPIImpl.GetFVByFromTo(okres));
        }

        public AnswerStatusModelResponse<object> PostDokument(DokInfoRequest request)
        {
            return ExecuteSafely(() => WSBAPIImpl.PostDokument(request));
        }

        protected readonly WSBAPIImpl WSBAPIImpl;
        public WSBAPI(Session session)
        {
            WSBAPIImpl = new WSBAPIImpl(session);
        }
        public AnswerStatusModelResponse<T> WrapException<T>(Exception ex)
        {
            var response = new AnswerStatusModelResponse<T>();
            response.Status = "Error";
            response.StatusCode = 500;
            response.Message = "Błąd API: " + ex.Message;

            return response;
        }

        public AnswerStatusModelResponse<T> WrapResult<T>(T result, string message)
        {
            var response = new AnswerStatusModelResponse<T>();
            response.Status = "OK";
            response.StatusCode = 200;

            response.Object = result;
            response.Message = message;

            return response;
        }

        public AnswerStatusModelResponse<T> WrapResult<T>(T result)
        {
            return WrapResult<T>(result, null);
        }

        public AnswerStatusModelResponse<TResult> ExecuteSafely<TResult>(Func<TResult> action, Func<TResult, string> successMessageHandler)
        {
            try
            {
                TResult result = action();
                return WrapResult(result, successMessageHandler(result));
            }
            catch (Exception ex)
            {
                return WrapException<TResult>(ex);
            }
        }

        public AnswerStatusModelResponse<TResult> ExecuteSafely<TResult>(Func<TResult> action)
        {
            return ExecuteSafely(action, (TResult response) => null);
        }
    }
    public class WSBAPIImpl
    {
        private readonly Session session;

        public WSBAPIImpl(Session session)
        {
            this.session = session;
        }
        
        public object GetFVByFromTo(FromToRequest okres)
        {
            try
            {
                var lambda = (DokEwidencji dh) => { return true; };

                if (!string.IsNullOrWhiteSpace(okres.Definicja))
                {
                    var def = session.GetCore().DefDokumentow.WgSymbolu[okres.Definicja];

                    if(def == null)
                        throw new InvalidOperationException($"Nie znaleziono definicji dokumentu ewidencji o symbolu '{okres.Definicja}'.");

                    lambda = (DokEwidencji dh) => { return dh.Definicja == def; };
                }

                FromTo fromTo = new FromTo(okres.From, okres.To);
                /*
                List<FromToResponse> fromToResp = new List<FromToResponse>();
                foreach (DokEwidencji dh in session.GetCore().DokEwidencja.WgData.Where(d => fromTo.Contains(d.DataWplywu)
                                                                                      && d.Definicja.Typ == TypDokumentu.ZakupEwidencja
                                                                                      && lambda(d)))
                {
                    fromToResp.Add(new FromToResponse(dh));
                }

                return fromToResp;
                */
                // WL

                var query = session.GetCore().DokEwidencja.WgData
    .Where(d => fromTo.Contains(d.DataWplywu)
             && d.Definicja.Typ == TypDokumentu.ZakupEwidencja);

                if (lambda != null)
                    query = query.Where(lambda);

                List<FromToResponse> fromToResp = new List<FromToResponse>();

                foreach (DokEwidencji dh in query)
                {
                    fromToResp.Add(new FromToResponse(dh));
                }

                return fromToResp;



            }
            catch (Exception ex)
            {
                Logger.Error(
                    $"[GetFVByFromTo] Wystąpił błąd: {ex.Message}\nStackTrace: {ex.StackTrace}");
                throw new InvalidOperationException($"Wystąpił błąd podczas pobierania faktur: {ex.Message}"
                    , ex.InnerException);
            }
        }

        public object PostDokument(DokInfoRequest request)
        {
            try
            {
                using (Session editSession = session.Login.CreateSession(false, false))
                {
                    var dokument = editSession.GetCore().DokEwidencja[request.Id];
                    using (ITransaction transaction = editSession.Logout(true))
                    {


                        if (dokument == null)
                            throw new InvalidOperationException($"Nie znaleziono dokumentu o ID {request.Id}");

                        if (!string.IsNullOrWhiteSpace(request.Note))
                            dokument.Note = request.Note;

                        dokument.Features["Opisany"] = request.Opisany;
                        dokument.Features["Status"] = request.Status;

                        transaction.Commit();
                    }
                    editSession.Save();

                    return new DokInfoResponse
                    {
                        Id = dokument.ID,
                        Opisany = (bool)dokument.Features["Opisany"],
                        Status = (string)dokument.Features["Status"],
                        Note = dokument.Note
                    };
                }
            }
            catch (Exception ex)
            {
                Logger.Error(
                    $"[PostDokument] Wystąpił błąd: {ex.Message}\nStackTrace: {ex.StackTrace}");

                throw new InvalidOperationException(
                    $"Wystąpił błąd podczas zapisu dokumentu: {ex.Message}",
                    ex.InnerException);
            }
        }

        public DokumentSprzedazyResponse PostFaktura(DokumentSprzedazyRequest dokumentPost)
        {
            ConfigWSB config = new ConfigWSB() { Session = session };
            string definition = config.DefinicjaFaktury;
            string magazyn = config.Magazyn;
            return AddNewDocument<DokumentSprzedazyResponse>(dokumentPost, definition, magazyn);
        }
        public DokumentSprzedazyTerminowaResponse PostFakturaTerminowa(DokumentSprzedazyTerminowaRequest request)
        {
            if (request == null || request.DataPlatnosci.IsNull)
                throw new InvalidOperationException("Data płatności jest wymagana.");

            ConfigWSB config = new ConfigWSB() { Session = session };
            if (string.IsNullOrWhiteSpace(config.DefinicjaFakturyTerminowej))
                throw new InvalidOperationException("Uzupełnij definicję faktury terminowej w konfiguracji WSBAPI.");

            if (string.IsNullOrWhiteSpace(config.RachunekTerminowy))
                throw new InvalidOperationException("Uzupełnij rachunek terminowy w konfiguracji WSBAPI.");

            return AddNewDocument<DokumentSprzedazyTerminowaResponse>(request, config.DefinicjaFakturyTerminowej, config.Magazyn, request.DataPlatnosci);
        }
        public KorektaSprzedazyResponse PostKorekta(KorektaSprzedazyRequest korektaPost)
        {
            ConfigWSB config = new ConfigWSB() { Session = session };
            string definition = config.DefinicjaFaktury;
            string magazyn = config.Magazyn;
            if (korektaPost.Pozycje == null || korektaPost.Pozycje.Count == 0)
            {
                throw new Exception("Brak pozycji w korekcie. W przypadku konieczności usunięcia pozycji, należy wysłać je z ilością 0");
            }

            if (korektaPost.Pozycje.Any(p => p.OpisyAnalityczne == null || p.OpisyAnalityczne.Count == 0))
            {
                throw new Exception("Brak opisów analitycznych w pozycjach korekty. Każda pozycja musi posiadać opisy analityczne.");
            }

            return AddKorekta(korektaPost, definition, magazyn);
        }

        private KorektaSprzedazyResponse AddKorekta(KorektaSprzedazyRequest korektaPost, string definition, string magazyn)
        {
            Guid guid = Guid.Empty;
            HandelModule hm = session.GetHandel();
            using (Session session = hm.Session.Login.CreateSession(false, false, "WSBAPI"))
            {
                ConfigWSB config = new ConfigWSB() { Session = session };
                using (ITransaction transaction = session.Logout(true))
                {
                    var ham = session.GetHandel();
                    var dokumentKorygowany = ham.DokHandlowe.ObcyWgNumer[korektaPost.NrObcy].FirstOrDefault();
                    if (dokumentKorygowany == null)
                    {
                        throw new Exception($"Nie znaleziono dokumentu o numerze obcym {korektaPost.NrObcy}");
                    }

                    if (dokumentKorygowany.Magazyn.Symbol != magazyn)
                    {
                        throw new Exception($"Dokument korygowany nie należy do magazynu {magazyn}");
                    }
                    IRelacjeService relacjeService = session.GetRequiredService<IRelacjeService>();
                    HandlerSet handlerSet = new HandlerSet
                    {
                        WybierzMagazynCallback = (definicja) =>
                        {
                            var magazyn = session.GetHandel().Magazyny.Magazyny.WgNazwa[config.Magazyn];
                            return magazyn;
                        }
                    };

                    var korekta = relacjeService.NowaKorekta(new[] { dokumentKorygowany }, null, null, handlerSet).FirstOrDefault();
                    if (korekta == null)
                        throw new Exception("Nie udało się utworzyć korekty dokumentu.");

                    KorygujPozycje(korektaPost.Pozycje, korekta.Pozycje, korekta, session, config);

                    decimal sumyOA = 0;

                    foreach (PozycjaDokHandlowego pdh in korekta.Pozycje)
                        foreach (ElementOpisuZrodla eo in pdh.OpisAnalityczny)
                            sumyOA += eo.Kwota.Value;

                    if (sumyOA != korekta.Suma.Netto)
                    {
                        PozycjaDokHandlowego pierwszaPozycjaZOA = (PozycjaDokHandlowego)korekta.Pozycje.CreateView().FirstOrDefault(p => ((PozycjaDokHandlowego)p).OpisAnalityczny.Any);
                        if (pierwszaPozycjaZOA != null)
                            (pierwszaPozycjaZOA.OpisAnalityczny.GetFirst() as ElementOpisuZrodla).Kwota += korekta.Suma.Netto - sumyOA;

                        korekta.Note += "<p>" + "Poprawiono pozycję opisu o " + (korekta.Suma.Netto - sumyOA).ToString();
                    }

                    transaction.CommitUI();

                    korekta.Stan = StanDokumentuHandlowego.Zatwierdzony;

                    transaction.Commit();

                    guid = korekta.Guid;
                }
                session.Save();
            }
            var savedDokument = hm.DokHandlowe[guid];

            return new KorektaSprzedazyResponse
            {
                ID = savedDokument.ID,
                NumerDokumentu = savedDokument.NumerPelnyZapisany,
                Pozycje = savedDokument.Pozycje.Select(p => new PozycjaResponse
                {
                    Lp = p.Lp,
                    ID = p.ID,
                    KodTowaru = p.Towar?.Kod,
                    NazwaTowaru = p.PełnaNazwa,
                    Ilosc = (decimal)p.Ilosc.Value,
                    CenaBrutto = p.Cena.Value,
                    KodStawkiVAT = p.DefinicjaStawki.Kod,
                    SumaVAT = p.Suma.VAT,
                    SumaNetto = p.Suma.Netto,
                    OpisyAnalityczne = p.OpisAnalityczny.Cast<ElementOpisuZrodla>().Select(oa => new OpisAnalitycznyResponse
                    {
                        ID = oa.ID,
                        Wymiar = oa.Wymiar,
                        Symbol = oa.Symbol,
                        Kwota = oa.Kwota.Value,
                        KwotaDodatkowa = oa.KwotaDodatkowa.Value,
                        Opis = oa.Opis,
                        Data = oa.Data
                    }).ToList()
                }).ToList()
            };
        }
        private void KorygujPozycje(List<PozycjaRequest> pozycje, LpSubTable<PozycjaDokHandlowego> orygPozycje, DokumentHandlowy dokument, Session session, ConfigWSB config)
        {
            foreach (var poz in pozycje)
            {
                var definicjaStawki = session.GetCore().DefStawekVat.WgKodu[poz.KodStawkiVAT];
                if (definicjaStawki == null)
                    throw new InvalidOperationException(
                        $"Nie znaleziono definicji stawki VAT o kodzie '{poz.KodStawkiVAT}'.");

                PozycjaDokHandlowego pozycjaKorekty = null;
                if (poz.Lp.HasValue)
                {
                    pozycjaKorekty = orygPozycje.FirstOrDefault(p => p.Lp == poz.Lp.Value);
                }

                if (pozycjaKorekty == null)
                {
                    AddPozycje(dokument, new List<PozycjaRequest> { poz }, session, config);
                    continue;
                }

                pozycjaKorekty.Ilosc = new Quantity((double)poz.Ilosc, pozycjaKorekty.Ilosc.Symbol);
                pozycjaKorekty.Cena = new Currency(poz.CenaBrutto, pozycjaKorekty.Cena.Symbol);

                if (dokument.Definicja.EdycjaStawkiVAT)
                {
                    pozycjaKorekty.DefinicjaStawki = definicjaStawki;
                }

                if (pozycjaKorekty.OpisAnalityczny != null && pozycjaKorekty.OpisAnalityczny.Any)
                    foreach (ElementOpisuZrodla eoa in pozycjaKorekty.OpisAnalityczny)
                    {
                        eoa.Delete();
                    }

                decimal kwotyOA = 0;
                if (poz.OpisyAnalityczne != null && poz.OpisyAnalityczne.Count > 0)
                    foreach (OpisAnalitycznyRequest oa in poz.OpisyAnalityczne)
                    {
                        ElementOpisuZrodla eoa = new ElementOpisuZrodla(pozycjaKorekty);
                        session.GetKsiega().OpisAnalityczny.AddRow(eoa);
                        eoa.Wymiar = oa.Wymiar;
                        eoa.Symbol = oa.Symbol;
                        eoa.Kwota = pozycjaKorekty.ZmianaNetto;
                        eoa.KwotaDodatkowa = oa.Kwota;
                        eoa.Opis = oa.Opis;
                        eoa.Data = oa.Data;
                        kwotyOA += oa.Kwota;

                    }
            }
        }

        private void AddPozycje(DokumentHandlowy dokument, List<PozycjaRequest> pozycje, Session session, ConfigWSB config)
        {
            foreach (var poz in pozycje)
            {
                var pdh = new PozycjaDokHandlowego(dokument);
                session.GetHandel().PozycjeDokHan.AddRow(pdh);

                var towar = session.GetTowary().Towary.WgKodu[poz.KodTowaru];
                if (towar == null)
                    throw new Exception($"Nie znaleziono towaru {poz.KodTowaru}");

                pdh.Towar = towar;
                if (!string.IsNullOrEmpty(poz.NazwaTowaru))
                    pdh.PełnaNazwa = poz.NazwaTowaru;
                pdh.Ilosc = new Quantity((double)poz.Ilosc, towar.Jednostka.Kod);
                Waluta wal = dokument.Kontrahent.Waluta;
                pdh.Cena = new Currency(poz.CenaBrutto, wal != null ? wal.Symbol : "PLN");
                pdh.DefinicjaStawki = session.GetHandel().Core.DefStawekVat.WgKodu[poz.KodStawkiVAT];

                decimal kwotyOA = 0;

                if (poz.OpisyAnalityczne != null && poz.OpisyAnalityczne.Count > 0)
                {
                    foreach (OpisAnalitycznyRequest oa in poz.OpisyAnalityczne)
                    {
                        ElementOpisuZrodla eoa = new ElementOpisuZrodla(pdh);
                        session.GetKsiega().OpisAnalityczny.AddRow(eoa);
                        eoa.Wymiar = oa.Wymiar;
                        eoa.Symbol = oa.Symbol;
                        eoa.Kwota = oa.Kwota;
                        eoa.KwotaDodatkowa = oa.KwotaDodatkowa;
                        eoa.Opis = oa.Opis;
                        eoa.Data = oa.Data;
                        kwotyOA += oa.Kwota;
                    }
                }

                if (kwotyOA != pdh.ZmianaNetto)
                {
                    ElementOpisuZrodla eoa = (ElementOpisuZrodla)pdh.OpisAnalityczny.CreateView().FirstOrDefault();

                    if (eoa != null)
                        eoa.Kwota += pdh.Suma.Netto - kwotyOA;
                    else
                    {
                        eoa = new ElementOpisuZrodla(pdh);
                        session.GetKsiega().OpisAnalityczny.AddRow(eoa);
                        eoa.Kwota = pdh.Suma.Netto - kwotyOA;
                        eoa.Symbol = config.DomyslnySymbolOA;
                        eoa.Wymiar = config.DomyslnyWymiarOA;
                        eoa.Opis = "Dostosowanie kwoty OA do netto";
                    }
                }
            }
        }
        public static (string Seria , string Numer) Parse(string input)
        {
            var match = Regex.Match(input, @"\d+\/(?<seria>[^\/]+)\s*\/(?<nr>\d+)");

            if (!match.Success)
                return (null, null);

            return (
                match.Groups["seria"].Value.Trim(),
                match.Groups["nr"].Value.Trim()
            );
        }

        private TResponse AddNewDocument<TResponse>(DokumentSprzedazyRequest dokumentPost, string definition, string magazyn, Date? paymentDueDate = null) where TResponse : DokumentSprzedazyResponse, new()
        {
            Guid guid = Guid.Empty; 
            HandelModule hm = session.GetHandel();
            using (Session session = hm.Session.Login.CreateSession(false, false, "WSBAPI"))
            {
                ConfigWSB config = new ConfigWSB() { Session = session };
                using (ITransaction transaction = session.Logout(true))
                {
                    DokumentHandlowy dokument = new DokumentHandlowy();
                    session.GetHandel().DokHandlowe.AddRow(dokument);
                    dokument.Definicja = session.GetHandel().DefDokHandlowych.WgSymbolu[definition];
                    dokument.Magazyn = session.GetHandel().Magazyny.Magazyny.WgSymbol[magazyn];
                    dokument.Data = dokumentPost.Data;
                    dokument.DataOperacji = dokumentPost.DataSprzedazy;
                    dokument.Obcy.Numer = dokumentPost.NrObcy;
                    if (paymentDueDate.HasValue)
                    {
                        var match = Regex.Match(dokumentPost.NrObcy ?? "", @"^[^/\s]+/(?<seria>[^/\s]+)/[0-9]{4}/(?<numer>[0-9]+)$");
                        if (!match.Success || !int.TryParse(match.Groups["numer"].Value, out int number))
                            throw new InvalidOperationException("Numer obcy musi mieć format prefiks/seria/rok/numer, np. CA/T/2026/123456.");

                        dokument.Seria = match.Groups["seria"].Value;
                        dokument.Numer.Numer = number;
                    }
                    else
                    {
                        var result = Parse(dokumentPost.NrObcy);
                        dokument.Seria = result.Seria;
                        dokument.Numer.Numer = int.Parse(result.Numer);
                    }


                    var contractors = session.GetCRM().Kontrahenci;
                    Kontrahent contractor = null;
                    if (paymentDueDate.HasValue && !string.IsNullOrWhiteSpace(dokumentPost.NIPKontrahenta))
                        contractor = contractors.WgNIP[dokumentPost.NIPKontrahenta.Trim()].FirstOrDefault(k => !k.Blokada);

                    dokument.Kontrahent = contractor ?? contractors.WgKodu[config.KodKontrahenta];
                  
                    dokument.Opis = dokumentPost.Opis;

                    dokument.DaneKontrahenta.NIP = dokumentPost.NIPKontrahenta;
                    dokument.DaneKontrahenta.NazwaFormatowana = dokumentPost.NazwaKontrahenta;
                    dokument.DaneKontrahenta.Adres.Miejscowosc = dokumentPost.Miejscowosc;
                    dokument.DaneKontrahenta.Adres.Ulica = dokumentPost.Ulica;
                    dokument.DaneKontrahenta.Adres.NrDomu = dokumentPost.NrDomu;
                    dokument.DaneKontrahenta.Adres.NrLokalu = dokumentPost.Lokal;
                    dokument.DaneKontrahenta.Adres.KodKraju = dokumentPost.KodKraju;
                    dokument.DaneKontrahenta.Adres.KodPocztowyS = dokumentPost.KodPocztowy;

                    if (!string.IsNullOrWhiteSpace(dokumentPost.email))
                        dokument.Kontrahent.Kontakt.EMAIL = dokumentPost.email;

                    dokument.DaneKontrahenta.StatusPodmiotu = Soneta.Core.StatusPodmiotu.Finalny;
                    if (dokument.DaneKontrahenta.NIP != null)
                        dokument.DaneKontrahenta.StatusPodmiotu = Soneta.Core.StatusPodmiotu.PodmiotGospodarczy;



                    dokument.DaneKontrahenta.Adres.NietypowaLokalizacja = dokumentPost.NietypowaLokalizacja;

                    if (dokumentPost.AdresOdbiorcy == null)

                        dokument.Odbiorca = null;

                    if (dokumentPost.AdresOdbiorcy != null)
                    {
                            dokument.Odbiorca = session.GetCRM().Kontrahenci.WgKodu[config.KodOdbiorcy];
                           
                        dokument.DaneOdbiorcy.NazwaFormatowana = dokumentPost.AdresOdbiorcy.NazwaOdbiorcy;
                        dokument.DaneOdbiorcy.Adres.Miejscowosc = dokumentPost.AdresOdbiorcy.Miejscowosc;
                        dokument.DaneOdbiorcy.Adres.Ulica = dokumentPost.AdresOdbiorcy.Ulica;
                        dokument.DaneOdbiorcy.Adres.NrDomu = dokumentPost.AdresOdbiorcy.NrDomu;
                        dokument.DaneOdbiorcy.Adres.NrLokalu = dokumentPost.AdresOdbiorcy.Lokal;
                        dokument.DaneOdbiorcy.Adres.KodKraju = dokumentPost.AdresOdbiorcy.KodKraju;
                        dokument.DaneOdbiorcy.Adres.KodPocztowyS = dokumentPost.AdresOdbiorcy.KodPocztowy;
                        dokument.DaneOdbiorcy.Adres.NietypowaLokalizacja = dokumentPost.AdresOdbiorcy.NietypowaLokalizacja;
                        dokument.DaneOdbiorcy.NIP = dokumentPost.AdresOdbiorcy.NIPOdbiorcy;
                        dokument.Odbiorca.NIP= dokumentPost.AdresOdbiorcy.NIPOdbiorcy;
                      
                        dokument.ZastosujRoleOdbiorcyPodmiotu3KSeF = true;
                        KSeFPodmiot3 rola = dokument.RolaOdbiorcyPodmiotu3KSeF;
                        if (rola != null)
                        {
                            rola.IdentWew = dokumentPost.AdresOdbiorcy.IdWewnKSEF;
                            rola.Rola = dokumentPost.AdresOdbiorcy.TypOdbiorcyKSEF;
                            
                        }
                    }
                        dokument.Note = dokumentPost.ToJson();

                    AddPozycje(dokument, dokumentPost.Pozycje, session, config);

                    if (definition == config.DefinicjaParagonu)
                        dokument.SymbolKasy = config.SymbolDrukarkiFiskalnej;

                    decimal sumyOA = 0;

                    foreach (PozycjaDokHandlowego pdh in dokument.Pozycje)
                        foreach (ElementOpisuZrodla eo in pdh.OpisAnalityczny)
                            sumyOA += eo.Kwota.Value;

                    if (sumyOA != dokument.Suma.Netto)
                    {
                        (dokument.Pozycje.GetFirst().OpisAnalityczny.GetFirst() as ElementOpisuZrodla).Kwota += dokument.Suma.Netto - sumyOA;
                        dokument.Note += "<p>" + "Poprawiono pozycję opisu o " + (dokument.Suma.Netto - sumyOA).ToString();
                    }

                    if (paymentDueDate.HasValue)
                    {
                        var register = session.GetKasa().EwidencjeSP.WgNazwy[config.RachunekTerminowy];
                        if (register == null)
                            throw new InvalidOperationException($"Nie znaleziono ewidencji środków pieniężnych '{config.RachunekTerminowy}'.");

                        Platnosc.Przelicz(dokument);
                        if (!dokument.Platnosci.Any())
                            throw new InvalidOperationException("Nie utworzono płatności podczas wstępnego przeliczenia faktury.");
                        foreach (Platnosc payment in dokument.Platnosci)
                            payment.EwidencjaSP = register;
                    }
                    transaction.CommitUI();

                    if (paymentDueDate.HasValue && !dokument.Platnosci.Any())
                        throw new InvalidOperationException("Nie utworzono płatności dla faktury.");

                    var scheduledRegister = paymentDueDate.HasValue
                        ? session.GetKasa().EwidencjeSP.WgNazwy[config.RachunekTerminowy]
                        : null;
                    if (paymentDueDate.HasValue && scheduledRegister == null)
                        throw new InvalidOperationException($"Nie znaleziono ewidencji środków pieniężnych '{config.RachunekTerminowy}'.");

                    foreach (Platnosc p in dokument.Platnosci)
                    {
                        p.SposobZaplaty = hm.Kasa.SposobyZaplaty.WgNazwy[dokumentPost.SposobZaplaty];
                        p.EwidencjaSP = paymentDueDate.HasValue ? scheduledRegister : session.GetKasa().EwidencjeSP.WgNazwy[config.Ewidencja];
                        if (paymentDueDate.HasValue)
                            p.Termin = paymentDueDate.Value;
                    }

                    dokument.Stan = StanDokumentuHandlowego.Zatwierdzony;
                    if (dokument.Odbiorca!=null ) 
                    dokument.Odbiorca.NIP = "";
                    transaction.Commit();
                  
                    guid = dokument.Guid;
                }

                session.Save();
            }

            var savedDokument = hm.DokHandlowe[guid];

            var response = new TResponse
            {
                ID = savedDokument.ID,
                NumerDokumentu = savedDokument.NumerPelnyZapisany,
                NIPKontrahenta = savedDokument.Kontrahent?.NIP,
                NazwaKontrahenta = savedDokument.Kontrahent?.NazwaFormatowana,
                Miejscowosc = savedDokument.DaneKontrahenta.Adres?.Miejscowosc,
                Ulica = savedDokument.DaneKontrahenta.Adres?.Ulica,
                NrDomu = savedDokument.DaneKontrahenta.Adres?.NrDomu,
                Lokal = savedDokument.DaneKontrahenta.Adres?.NrLokalu,
                KodKraju = savedDokument.DaneKontrahenta.Adres?.KodKraju,
                KodPocztowy = savedDokument.DaneKontrahenta.Adres?.KodPocztowyS,
                NietypowaLokalizacja = savedDokument.DaneKontrahenta.Adres?.NietypowaLokalizacja,
                SposobZaplaty = savedDokument.Platnosci.FirstOrDefault()?.SposobZaplaty?.Nazwa,
                Data = savedDokument.Data,
                NrObcy = savedDokument.Obcy.Numer,
                Opis = savedDokument.Opis,
                email = savedDokument.Kontrahent.Kontakt.EMAIL,

                Pozycje = savedDokument.Pozycje.Select(p => new PozycjaResponse
                {
                    Lp = p.Lp,
                    ID = p.ID,
                    KodTowaru = p.Towar?.Kod,
                    NazwaTowaru = p.PełnaNazwa,
                    Ilosc = (decimal)p.Ilosc.Value,
                    CenaBrutto = p.Cena.Value,
                    KodStawkiVAT = p.DefinicjaStawki.Kod,
                    SumaVAT = p.Suma.VAT,
                    SumaNetto = p.Suma.Netto,
                    OpisyAnalityczne = p.OpisAnalityczny.Cast<ElementOpisuZrodla>().Select(oa => new OpisAnalitycznyResponse
                    {
                        ID = oa.ID,
                        Wymiar = oa.Wymiar,
                        Symbol = oa.Symbol,
                        Kwota = oa.Kwota.Value,
                        KwotaDodatkowa = oa.KwotaDodatkowa.Value,
                        Opis = oa.Opis,
                        Data = oa.Data
                    }).ToList()
                }).ToList(),
                AdresOdbiorcy = savedDokument.DaneOdbiorcy != null ? new AdresOdbiorcyRequest
                {
                    NazwaOdbiorcy = savedDokument.DaneOdbiorcy.NazwaFormatowana,
                    NIPOdbiorcy = savedDokument.DaneOdbiorcy.NIP,
                    Miejscowosc = savedDokument.DaneOdbiorcy.Adres?.Miejscowosc,
                    Ulica = savedDokument.DaneOdbiorcy.Adres?.Ulica,
                    NrDomu = savedDokument.DaneOdbiorcy.Adres?.NrDomu,
                    Lokal = savedDokument.DaneOdbiorcy.Adres?.NrLokalu,
                    KodPocztowy = savedDokument.DaneOdbiorcy.Adres?.KodPocztowyS,
                    KodKraju = savedDokument.DaneOdbiorcy.Adres?.KodKraju,
                    NietypowaLokalizacja = savedDokument.DaneOdbiorcy.Adres?.NietypowaLokalizacja,
                  //  TypOdbiorcyKSEF = savedDokument.RolaOdbiorcyPodmiotu3KSeF.Rola,
                   // IdWewnKSEF = savedDokument.RolaOdbiorcyPodmiotu3KSeF?.IdentWew,
                } : null
            };

            if (response is DokumentSprzedazyTerminowaResponse scheduledResponse)
                scheduledResponse.TerminyPlatnosci = savedDokument.Platnosci.Select(p => p.Termin).ToList();

            return response;
        }
    }
}