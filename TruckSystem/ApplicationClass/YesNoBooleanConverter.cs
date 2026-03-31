using System;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace TruckSystem.ApplicationClass
{
    public class YesNoBooleanConverter: DefaultTypeConverter
    {
        public override object ConvertFromString(string text, IReaderRow row, MemberMapData memberMapData)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            switch (text.Trim().ToLower())
            {
                case "y":
                case "yes":
                case "1":
                case "true":
                    return true;

                case "n":
                case "no":
                case "0":
                case "false":
                    return false;

                default:
                    throw new FormatException($"Invalid boolean value: '{text}'");
            }
        }
    }
}