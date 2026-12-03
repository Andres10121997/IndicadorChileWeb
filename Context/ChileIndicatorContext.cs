using IndicadorChileWeb.App;
using IndicadorChileWeb.App.DTO.Currency;
using IndicadorChileWeb.Models;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace IndicadorChileWeb.Context
{
    public class ChileIndicatorContext : ContextBase
    {
        public ChileIndicatorContext(HttpClient Client)
            : base(Client: Client)
        {
            
        }



        public override async Task<Result<CurrencyHeaderDTO<float>, Exception>> GetCurrencyList(SearchFilterModel SearchFilter)
        {
            try
            {
                using (HttpResponseMessage response = await this.Client.GetAsync(requestUri: "/api/SII/GetCurrencyList"))
                {
                    #region Objects
                    CurrencyHeaderDTO<float> responseContent;
                    #endregion

                    response.EnsureSuccessStatusCode();

                    responseContent = await response.Content.ReadFromJsonAsync<CurrencyHeaderDTO<float>>()
                                      ??
                                      throw new ArgumentNullException(
                                          paramName: nameof(response)
                                      );

                    return Result<CurrencyHeaderDTO<float>, Exception>.Success(responseContent);
                }
            }
            catch (InvalidOperationException ioe)
            {
                return Result<CurrencyHeaderDTO<float>, Exception>.Failure(Error: ioe);
            }
            catch (HttpRequestException hre)
            {
                return Result<CurrencyHeaderDTO<float>, Exception>.Failure(Error: hre);
            }
            catch (OperationCanceledException oce)
            {
                return Result<CurrencyHeaderDTO<float>, Exception>.Failure(Error: oce);
            }
            catch (UriFormatException ufe)
            {
                return Result<CurrencyHeaderDTO<float>, Exception>.Failure(Error: ufe);
            }
        }
    }
}