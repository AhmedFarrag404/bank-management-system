using System;

namespace BankSystemWinForms.Core
{
    public class clsDate
    {
        private short _day = 1;
        private short _month = 1;
        private short _year = 1900;

        public clsDate()
        {
            DateTime now = DateTime.Now;
            _day = (short)now.Day;
            _month = (short)now.Month;
            _year = (short)now.Year;
        }

        public clsDate(string date)
        {
            var v = clsString.Split(date, "/");
            if (v.Count != 3) { _day = 31; _month = 2; _year = 2454; return; }
            try
            {
                _day = short.Parse(v[0]);
                _month = short.Parse(v[1]);
                _year = short.Parse(v[2]);
            }
            catch { _day = 31; _month = 2; _year = 2454; }
        }

        public clsDate(short day, short month, short year)
        {
            _day = day; _month = month; _year = year;
        }

        public void setDay(short day) { _day = day; }
        public short getDay() => _day;
        public void setmonth(short month) { _month = month; }
        public short getmonth() => _month;
        public void setyear(short year) { _year = year; }
        public short getyear() => _year;

        public static clsDate GetSystemDate()
        {
            DateTime now = DateTime.Now;
            return new clsDate((short)now.Day, (short)now.Month, (short)now.Year);
        }

        public static string GetSystemDateTimeString()
        {
            DateTime now = DateTime.Now;
            return $"{now.Day}/{now.Month}/{now.Year} - {now.Hour}:{now.Minute}:{now.Second}";
        }

        public static bool IsValidDate(clsDate date) =>
            NumberofDaysInaMonth(date.getyear(), date.getmonth()) >= date.getDay()
            && date.getDay() > 0 && date.getmonth() > 0 && date.getmonth() <= 12;

        public bool IsValid() => IsValidDate(this);

        public static string DateToString(clsDate date) => $"{date.getDay():00}/{date.getmonth():00}/{date.getyear()}";
        public string DateToString() => DateToString(this);

        public DateTime ToDateTime()
        {
            try { return new DateTime(_year, _month, _day); }
            catch { return DateTime.MinValue; }
        }

        public static clsDate FromDateTime(DateTime dt) => new clsDate((short)dt.Day, (short)dt.Month, (short)dt.Year);

        public static bool IsLeapYear(int year) => (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);

        public static short NumberofDaysInaMonth(short year, short month)
        {
            if (month == 2) return (short)(IsLeapYear(year) ? 29 : 28);
            short[] monthsWith30 = { 4, 6, 9, 11 };
            foreach (short m in monthsWith30)
                if (m == month) return 30;
            return 31;
        }

        public static bool ISDate1BeforeDate2(clsDate d1, clsDate d2) =>
            (d1.getyear() < d2.getyear()) ? true :
            ((d1.getyear() == d2.getyear()) ?
                (d1.getmonth() < d2.getmonth() ? true :
                    (d1.getmonth() == d2.getmonth() ? d1.getDay() < d2.getDay() : false))
                : false);

        public static bool ISDate1EqualDate2(clsDate d1, clsDate d2) =>
            d1.getyear() == d2.getyear() && d1.getmonth() == d2.getmonth() && d1.getDay() == d2.getDay();

        public static bool IsDate1AfterDate2(clsDate d1, clsDate d2) =>
            !ISDate1BeforeDate2(d1, d2) && !ISDate1EqualDate2(d1, d2);

        public static bool IsDateBetweenDates(clsDate check, clsDate from, clsDate to)
        {
            if (ISDate1BeforeDate2(to, from))
            {
                var t = from; from = to; to = t;
            }
            return ISDate1EqualDate2(check, from) || ISDate1EqualDate2(check, to)
                || (IsDate1AfterDate2(check, from) && ISDate1BeforeDate2(check, to));
        }
    }
}
