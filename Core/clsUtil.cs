using System;

namespace BankSystemWinForms.Core
{
    public class clsUtil
    {
        public static string EncryptText(string text, short key = 2)
        {
            var chars = text.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
                chars[i] = (char)((int)chars[i] + key);
            return new string(chars);
        }

        public static string DecryptText(string text, short key = 2)
        {
            var chars = text.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
                chars[i] = (char)((int)chars[i] - key);
            return new string(chars);
        }

        public static string NumberToText(double number)
        {
            int n = (int)number;
            if (n == 0) return "";

            if (n >= 1 && n <= 19)
            {
                string[] arr = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven",
                    "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen",
                    "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
                return arr[n] + " ";
            }
            if (n >= 20 && n <= 99)
            {
                string[] arr = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
                return arr[n / 10] + " " + NumberToText(n % 10);
            }
            if (n >= 100 && n <= 999)
                return NumberToText(n / 100) + "Hundred " + NumberToText(n % 100);
            if (n >= 1000 && n <= 999999)
                return NumberToText(n / 1000) + "Thousand " + NumberToText(n % 1000);
            if (n >= 1000000 && n <= 999999999)
                return NumberToText(n / 1000000) + "Million " + NumberToText(n % 1000000);

            return NumberToText(n / 1000000000) + "Billion " + NumberToText(n % 1000000000);
        }
    }
}
