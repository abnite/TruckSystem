using System;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace TruckSystem.ApplicationClass
{
    public class NullableDateTimeConverter:DefaultTypeConverter
    {
        public override object ConvertFromString(string text, IReaderRow row, MemberMapData memberMapData)
        {
            if (string.IsNullOrWhiteSpace(text) || text.Trim().ToLower() == "null")
                return null;

            if (DateTime.TryParse(text, out DateTime date))
                return date;

            return base.ConvertFromString(text, row, memberMapData); // or throw
        }
    }
}