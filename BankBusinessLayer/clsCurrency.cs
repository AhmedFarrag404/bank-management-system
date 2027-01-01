using BankDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BankBusinessLayer
{
    public class CurrencyRatesResponse
    {
        [JsonPropertyName("date")]
        public string Date { get; set; }

        [JsonPropertyName("base")]
        public string Base { get; set; }

        [JsonPropertyName("rates")]
        public Dictionary<string, JsonElement> Rates { get; set; }
    }

    public class SupportedCurrenciesResponse
    {
        [JsonPropertyName("supportedCurrenciesMap")]
        public Dictionary<string, SupportedCurrency> Currencies { get; set; }
    }

    public class SupportedCurrency
    {
        [JsonPropertyName("currencyCode")]
        public string Code { get; set; }

        [JsonPropertyName("countryName")]
        public string Country { get; set; }

        [JsonPropertyName("currencyName")]
        public string Name { get; set; }
    }

    public class clsCurrency
    {
        public string Code { get; set; }
        public string Country { get; set; }
        public string Name { get; set; }
        public decimal RatePerUSD { get; set; }
        public DateTime LastUpdate { get; set; }
        public clsCurrency()
        {
            Code = "";
            Country = "";
            Name = "";
            RatePerUSD = 0;
        }

        private clsCurrency(string Code,string Country,string Name,decimal RatePerUSD)
        {
            this.Code = Code;
            this.Country = Country;
            this.Name = Name;
            this.RatePerUSD = RatePerUSD;
            this.LastUpdate = LastUpdate;
        }

        private static readonly HttpClient _httpClient = new HttpClient();

        public static DataTable GetAllCurrencies()
        {
            return CurrenciesData.GetAllCurrencies();
        }

        public static bool GetLastUpdate(out DateTime lastUpdate)
        {
            return CurrenciesData.GetLastUpdate(out lastUpdate);
        }
        public static clsCurrency Find(string Code)
        {
            string Country = "", Name = "";
            decimal RatePerUSD = 0;
            if (CurrenciesData.GetCurrencyByCode(Code, ref Country, ref Name, ref RatePerUSD))
            {
                return new clsCurrency(Code, Country, Name, RatePerUSD);
            }
            else
                return null;
        }

        private static async Task<CurrencyRatesResponse> GetRatesFromApi()
        {
            string json = await _httpClient.GetStringAsync(
                "https://open-rates.currencyfreaks.com/rates");

            return JsonSerializer.Deserialize<CurrencyRatesResponse>(json)
                ?? throw new Exception("The rates API returned an empty response.");
        }

        private static async Task<SupportedCurrenciesResponse> GetSupportedCurrenciesFromApi()
        {
            string json = await _httpClient.GetStringAsync(
                "https://api.currencyfreaks.com/v2.0/supported-currencies");

            return JsonSerializer.Deserialize<SupportedCurrenciesResponse>(json)
                ?? throw new Exception("The supported-currencies API returned an empty response.");
        }

        public static async Task<int> UpdateCurrenciesFromApi()
        {
            CurrencyRatesResponse ratesResponse = await GetRatesFromApi();

            if (ratesResponse.Rates == null || ratesResponse.Rates.Count == 0)
                throw new Exception("The rates API response contains no rates.");

            DateTime lastUpdate = DateTime.TryParse(
                ratesResponse.Date,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal,
                out DateTime apiDate)
                    ? apiDate
                    : DateTime.Now;

            DataTable currencies = CurrenciesData.GetAllCurrencies();
            int updatedCount = 0;

            foreach (DataRow row in currencies.Rows)
            {
                string code = row["Code"].ToString();

                if (!ratesResponse.Rates.TryGetValue(code, out JsonElement rateValue))
                    continue;

                decimal rate;

                if (rateValue.ValueKind == JsonValueKind.Number)
                {
                    if (!rateValue.TryGetDecimal(out rate))
                        continue;
                }
                else if (rateValue.ValueKind == JsonValueKind.String)
                {
                    if (!decimal.TryParse(
                            rateValue.GetString(),
                            NumberStyles.Any,
                            CultureInfo.InvariantCulture,
                            out rate))
                    {
                        continue;
                    }
                }
                else
                {
                    continue;
                }

                CurrenciesData.AddOrUpdateCurrency(
                    code,
                    row["Country"].ToString(),
                    row["Name"].ToString(),
                    rate,
                    lastUpdate);

                updatedCount++;
            }

            if (updatedCount == 0)
                throw new Exception("No existing currencies were updated.");

            return updatedCount;
        }
    }
}