using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace SchoolApi.dbModels.infrustructure.extentions
{
    public static class ExtentionFunc
    {

        public static string ToJson(this object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }
        public static string ToJson<T>(this T obj) where T : new()
        {
            return JsonConvert.SerializeObject(obj);
        }
        public static T? ToModelFromJson<T>(this string obj) where T : class
        {
            return JsonConvert.DeserializeObject<T>(obj);
        }
        public static string toPersianDatetime(this DateTime? date)
        {
            if (date != null)
            {
                var datetime = (DateTime)date;
                if (datetime.Year > 1000)
                {
                    var pc = new PersianCalendar();
                    var dt = $"{pc.GetYear(datetime)}/{pc.GetMonth(datetime)}/{pc.GetDayOfMonth(datetime)} {pc.GetHour(datetime)}:{pc.GetMinute(datetime)}:{pc.GetSecond(datetime)}";
                    return dt;
                }
                return "";
            }
            else
                return "";
        }

        public static string toPersianDatetime(this DateTime date)
        {
            if (date != null && date.Year > 1000)
            {
                var datetime = (DateTime)date;
                var pc = new PersianCalendar();
                var mount = pc.GetMonth(datetime);
                var day = pc.GetDayOfMonth(datetime);
                var dt = $"{pc.GetYear(datetime)}/{(mount < 10 ? $"0{mount}" : $"{mount}")}/{(day < 10 ? $"0{day}" : $"{day}")}";
                return dt;
            }
            else
                return "";
        }


        public static string toPersianDate(this DateTime? date)
        {
            if (date != null)
            {
                var datetime = (DateTime)date;
                if (datetime.Year > 1000)
                {
                    var pc = new PersianCalendar();
                    var mount = pc.GetMonth(datetime);
                    var day = pc.GetDayOfMonth(datetime);
                    var dt = $"{pc.GetYear(datetime)}/{(mount < 10 ? $"0{mount}" : $"{mount}")}/{(day < 10 ? $"0{day}" : $"{day}")}";
                    return dt;
                }
                return "";
            }
            else
                return "";
        }

        public static DateTime ConvertPersianToGorgian(this string datetime)
        {
            var dt = DateTime.Now;
            var datetimes = datetime.Split(' ').ToList();
            datetimes = datetimes.Where(w => !string.IsNullOrEmpty(w)).ToList();
            var spliter = '-';
            if (datetimes.Count == 2)
            {
                if (datetimes[0].Contains('-'))
                    spliter = '-';
                else if (datetimes[0].Contains('/'))
                    spliter = '/';

                var dates = datetimes[0].Split(spliter);
                var times = datetimes[1];
                var year = Convert.ToInt32(dates[0]);
                if (year > 1300 && year < 1500)
                {
                    var pc = new PersianCalendar();
                    var tempDate = new DateTime(Convert.ToInt32(dates[0]), Convert.ToInt32(dates[1]), Convert.ToInt32(dates[2]), pc);
                    dt = DateTime.Parse(tempDate.ToString("yyyy-MM-dd ") + times);
                }
                else
                {
                    DateTime.TryParse(datetime, out dt);
                }
            }
            else if (datetimes.Count == 1)
            {
                if (datetimes[0].Contains('-'))
                    spliter = '-';
                else if (datetimes[0].Contains('/'))
                    spliter = '/';

                var dates = datetimes[0].Split(spliter);
                var year = Convert.ToInt32(dates[0]);
                if (year > 1300 && year < 1500)
                {
                    var pc = new PersianCalendar();
                    var tempDate = new DateTime(Convert.ToInt32(dates[0]), Convert.ToInt32(dates[1]), Convert.ToInt32(dates[2]), pc);
                    dt = tempDate;
                }
                else
                {
                    DateTime.TryParse(datetime, out dt);
                }
            }
            return dt;
        }

        public static string toPersianDate(this DateTime date)
        {
            if (date != null && date.Year > 1000)
            {
                var datetime = (DateTime)date;
                var pc = new PersianCalendar();
                var dt = $"{pc.GetYear(datetime)}/{pc.GetMonth(datetime)}/{pc.GetDayOfMonth(datetime)}";
                return dt;
            }
            else
                return "";
        }

        public static DateTime toExactTime(this DateTime date, int hour , int minute)
        {
            if (date.Year > 1000)
            {
                var datetime = (DateTime)date;
                var dt = new DateTime(date.Year, date.Month, date.Day, hour, minute, 0);
                return dt;
            }
            else
                return date;
        }

        //public static string toCurrencyFormat(this double numb

        public static string toCurrencyFormat(this double number)
        {
            string formattedNumber = string.Format("{0:N2}", number);
            formattedNumber = Regex.Replace(formattedNumber, @"(\d{3})", "$1,");
            formattedNumber = formattedNumber.TrimEnd(',');
            return formattedNumber;
        }    

        public static string toCurrencyFormat(this double? number)
        {
            if(number ==null){
                return "0";
            }
            string formattedNumber = string.Format("{0:N2}", number);
            formattedNumber = Regex.Replace(formattedNumber, @"(\d{3})", "$1,");
            formattedNumber = formattedNumber.TrimEnd(',');
            return formattedNumber;
        }    
        public static int toPersianDateYear(this DateTime date)
        {
            if (date != null && date.Year > 1000)
            {
                var datetime = (DateTime)date;
                var pc = new PersianCalendar();
                return pc.GetYear(datetime);
            }
            else
                return 1401;
        }

        public static double ToNumberPercision(this double obj, int PercisionCount)
        {
            var num = Math.Pow(10 , PercisionCount);
            return ((int)(obj *  num)) / num;
        }
        
        public static double? ToNumberPercision(this double? obj, int PercisionCount)
        {
            if(obj is not null){
                var num = Math.Pow(10 , PercisionCount);
                return ((int)(obj *  num)) / num;
            }
            return obj;
        }

        public static string ToText(this bool obj)
        {
            if (obj)
            {
                return "بلی";
            }
            else
            {
                return "خیر";
            }
        }
    }
}
