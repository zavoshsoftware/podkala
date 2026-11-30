using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.Helpers
{
    public static class DateConvertor
    {
        static readonly PersianCalendar persianCalendar = new PersianCalendar();
        public static string ToPersianDate(DateTime gregorianDate)
        {
            int year = persianCalendar.GetYear(gregorianDate);
            int month = persianCalendar.GetMonth(gregorianDate);
            int day = persianCalendar.GetDayOfMonth(gregorianDate);

            return $"{year}/{month:00}/{day:00}";
        }

        // Convert Persian to Gregorian
        public static DateTime ToGregorianDate(int persianYear, int persianMonth, int persianDay)
        {
            return persianCalendar.ToDateTime(persianYear, persianMonth, persianDay, 0, 0, 0, 0);
        }

        // Overload for converting Persian date string to Gregorian
        public static DateTime ToGregorianDate(string persianDate)
        {
            if (string.IsNullOrWhiteSpace(persianDate))
                throw new ArgumentException("Invalid date string", nameof(persianDate));

            var parts = persianDate.Split('/');
            if (parts.Length != 3)
                throw new ArgumentException("Date string must be in the format 'yyyy/MM/dd'", nameof(persianDate));

            if (!int.TryParse(parts[0], out int persianYear) ||
                !int.TryParse(parts[1], out int persianMonth) ||
                !int.TryParse(parts[2], out int persianDay))
            {
                throw new ArgumentException("Invalid date components", nameof(persianDate));
            }

            return ToGregorianDate(persianYear, persianMonth, persianDay);
        }
        public static string ToPersianYear(DateTime gregorianDate)
        {
            int year = persianCalendar.GetYear(gregorianDate);

            return $"{year}";
        }
        public static string ToPersianMonth(DateTime gregorianDate)
        {
            int month = persianCalendar.GetMonth(gregorianDate);

            return $"{month}";
        }
        public static string ToPersianDay(DateTime gregorianDate)
        {
            int day = persianCalendar.GetDayOfMonth(gregorianDate);

            return $"{day}";
        }
    }
}