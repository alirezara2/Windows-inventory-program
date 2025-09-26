using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utility.Convertor
{
   public static class DateConvertor
    {
        //برای تبدیل به میلادی به شمسی
        public static string ToShamsi(this DateTime value)
        {
            PersianCalendar pc = new PersianCalendar();
            return $"{pc.GetYear(value)}/{pc.GetMonth(value):00}/{pc.GetDayOfMonth(value):00}";
        }

        // برای تبدیل شمسی به میلادی

        public static DateTime ToMiladi(string shamsiDate)
        {
            try
            {
                // حذف فاصله و کاراکترهای اضافی
                shamsiDate = shamsiDate.Trim().Replace("_", "").Replace(" ", "");

                // تقسیم به بخش‌های تاریخ
                string[] parts = shamsiDate.Split('/');

                if (parts.Length != 3)
                    throw new ArgumentException("فرمت تاریخ باید به صورت YYYY/MM/DD باشد");

                int year = int.Parse(parts[0]);
                int month = int.Parse(parts[1]);
                int day = int.Parse(parts[2]);

                PersianCalendar pc = new PersianCalendar();

                // بررسی معتبر بودن تاریخ
                if (year < 1300 || year > 1500 ||
                    month < 1 || month > 12 ||
                    day < 1 || day > 31)
                {
                    throw new ArgumentException("مقادیر تاریخ خارج از محدوده مجاز هستند");
                }

                // تبدیل به میلادی
                return pc.ToDateTime(year, month, day, 0, 0, 0, 0);
            }
            catch (FormatException)
            {
                throw new ArgumentException("مقادیر تاریخ باید عددی باشند");
            }
            catch (ArgumentOutOfRangeException)
            {
                throw new ArgumentException("تاریخ شمسی معتبر نیست");
            }
        }

        public static DateTime ToMiladi(DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, new System.Globalization.PersianCalendar());
        }

    }

}

