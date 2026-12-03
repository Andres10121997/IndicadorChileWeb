using IndicadorChileWeb.App;
using IndicadorChileWeb.App.DTO.Currency;
using IndicadorChileWeb.Models;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace IndicadorChileWeb.Context
{
    public abstract class ContextBase
    {
        #region Objects
        private readonly HttpClient client;
        #endregion



        #region Constructor Method
        public ContextBase(HttpClient Client)
            : base()
        {
            this.client = Client;
        }
        #endregion



        #region Destroyer method
        ~ContextBase()
        {
            this.Client.Dispose();
        }
        #endregion



        #region Field
        protected HttpClient Client
        {
            get => this.client;
        }
        #endregion



        public abstract Task<Result<CurrencyHeaderDTO<float>, Exception>> GetCurrencyList(SearchFilterModel SearchFilter);
    }
}