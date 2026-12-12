using System.Collections.Generic;
using System.Text;

namespace BankSystemWinForms.Core
{
    public class clsString
    {
        public static short Length(string S1) => (short)S1.Length;

        public static string UpperFirstLetterOfEachWord(string S1)
        {
            var chars = S1.ToCharArray();
            bool isFirstLetter = true;
            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] != ' ' && isFirstLetter)
                    chars[i] = char.ToUpper(chars[i]);
                isFirstLetter = (chars[i] == ' ');
            }
            return new string(chars);
        }

        public static string UpperAllString(string S1) => S1.ToUpper();
        public static string LowerAllString(string S1) => S1.ToLower();

        public static List<string> Split(string S1, string Delim)
        {
            var vString = new List<string>();
            int pos;
            while ((pos = S1.IndexOf(Delim)) != -1)
            {
                vString.Add(S1.Substring(0, pos));
                S1 = S1.Remove(0, pos + Delim.Length);
            }
            vString.Add(S1);
            return vString;
        }

        public static string TrimLeft(string S1)
        {
            for (int i = 0; i < S1.Length; i++)
                if (S1[i] != ' ') return S1.Substring(i, S1.Length - i);
            return "";
        }

        public static string TrimRight(string S1)
        {
            for (int i = S1.Length - 1; i >= 0; i--)
                if (S1[i] != ' ') return S1.Substring(0, i + 1);
            return "";
        }

        public static string Trim(string S1) => TrimRight(TrimLeft(S1));

        public static string JoinString(List<string> vString, string Delim)
        {
            var sb = new StringBuilder();
            foreach (var word in vString)
                sb.Append(word).Append(Delim);
            string result = sb.ToString();
            return result.Length > 0 ? result.Substring(0, result.Length - Delim.Length) : result;
        }
    }
}
