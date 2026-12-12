using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace BankSystemWinForms.Core
{
    public class clsCurrency
    {
        private enum enMode { EmptyMode = 0, UpdateMode = 1 }
        private enMode _Mode;
        private string _Country;
        private string _CurrencyCode;
        private string _CurrencyName;
        private float _Rate;

        private const string CurrenciesFile = "Currencies.txt";
        private const string Sep = "#//#";

        public clsCurrency(string country, string currencyCode, string currencyName, float rate)
            : this(enMode.UpdateMode, country, currencyCode, currencyName, rate) { }

        private clsCurrency(enMode mode, string country, string currencyCode, string currencyName, float rate)
        {
            _Mode = mode; _Country = country; _CurrencyCode = currencyCode; _CurrencyName = currencyName; _Rate = rate;
        }

        public bool IsEmpty() => _Mode == enMode.EmptyMode;
        public string Country() => _Country;
        public string CurrencyCode() => _CurrencyCode;
        public string CurrencyName() => _CurrencyName;
        public float Rate() => _Rate;

        private static clsCurrency _ConvertLinetoCurrencyObject(string line)
        {
            var v = clsString.Split(line, Sep);
            return new clsCurrency(enMode.UpdateMode, v[0], v[1], v[2], float.Parse(v[3], CultureInfo.InvariantCulture));
        }

        private static string _ConvertCurrencyObjectToLine(clsCurrency c) =>
            c.Country() + Sep + c.CurrencyCode() + Sep + c.CurrencyName() + Sep + c.Rate().ToString(CultureInfo.InvariantCulture);

        private static List<clsCurrency> _LoadCurrenciesDataFromFile()
        {
            var list = new List<clsCurrency>();
            if (File.Exists(CurrenciesFile))
                foreach (var line in File.ReadAllLines(CurrenciesFile))
                    if (!string.IsNullOrEmpty(line)) list.Add(_ConvertLinetoCurrencyObject(line));
            return list;
        }

        private static void _SaveCurrencyDataToFile(List<clsCurrency> currencies)
        {
            using var f = new StreamWriter(CurrenciesFile, false);
            foreach (var c in currencies) f.WriteLine(_ConvertCurrencyObjectToLine(c));
        }

        private void _Update()
        {
            var currencies = _LoadCurrenciesDataFromFile();
            for (int i = 0; i < currencies.Count; i++)
                if (currencies[i].CurrencyCode() == CurrencyCode()) { currencies[i] = this; break; }
            _SaveCurrencyDataToFile(currencies);
        }

        public void UpdateRate(float newRate) { _Rate = newRate; _Update(); }

        private static clsCurrency _GetEmptyCurrencyObject() => new clsCurrency(enMode.EmptyMode, "", "", "", 0);

        public static clsCurrency FindByCode(string currencyCode)
        {
            currencyCode = clsString.UpperAllString(currencyCode);
            if (File.Exists(CurrenciesFile))
                foreach (var line in File.ReadAllLines(CurrenciesFile))
                {
                    if (string.IsNullOrEmpty(line)) continue;
                    var c = _ConvertLinetoCurrencyObject(line);
                    if (c.CurrencyCode() == currencyCode) return c;
                }
            return _GetEmptyCurrencyObject();
        }

        public static bool IsCurrencyExist(string currencyCode) => !FindByCode(currencyCode).IsEmpty();

        public static List<clsCurrency> GetCurrenciesList() => _LoadCurrenciesDataFromFile();

        public float ConvertToUSD(float amount) => amount / Rate();

        public float ConvertToOtherCurrency(float amount, clsCurrency currency2)
        {
            float amountInUsd = ConvertToUSD(amount);
            if (currency2.CurrencyCode() == "USD") return amountInUsd;
            return amountInUsd * currency2.Rate();
        }
    }
}
