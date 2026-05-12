using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities
{
	public static class DateConvertor
	{
		public static string ToShamsi(DateTime date)
		{
			PersianCalendar pc = new PersianCalendar();
			return pc.GetYear(date) + "/" + pc.GetMonth(date).ToString("00") + "/" + pc.GetDayOfMonth(date).ToString("00");
		}
        public static DateTime ToShamsiDate(DateTime date)
        {
            PersianCalendar pc = new PersianCalendar();
			DateTime dateTime =  new DateTime(pc.GetYear(date), pc.GetMonth(date), pc.GetDayOfMonth(date));

            return dateTime.Date;
        }

        public static string ToShamsi(DateTime? date)
        {
			if (date == null)
			{
				return "";
			}
			else
			{
				DateTime time = Convert.ToDateTime(date);
				return ToShamsi(time);
            }
        }

		public static DateTime ToMiladi(DateTime date)
		{
			return new DateTime(date.Year,date.Month,date.Day, new PersianCalendar());
		}
        public static DateTime ToMiladi(string date)
        {
			DateTime dateTime = Convert.ToDateTime(date);
            return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, new PersianCalendar());
        }
    }
}
