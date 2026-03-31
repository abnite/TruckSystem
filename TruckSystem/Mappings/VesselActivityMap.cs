using CsvHelper.Configuration;
using TruckSystem.ApplicationClass;
using TruckSystem.Models.MPS;

namespace TruckSystem.Mappings
{
    public sealed class VesselActivityMap:ClassMap<VesselActivityReport>
    {
        public VesselActivityMap()
        {
            Map(m => m.IBCarrierName).Name("I/B Carrier Name");
            Map(m => m.IBVoyage).Name("IB Voyage");
            Map(m => m.OBCarrierName).Name("O/B Carrier Name");
            Map(m => m.OBVoyage).Name("OB Voyage");
            Map(m => m.Unit);
            Map(m => m.Line);
            Map(m => m.Category);
            Map(m => m.ISOCode).Name("ISO Code");
            Map(m => m.FreightKind);
            Map(m => m.IsOOG).Name("Is OOG").TypeConverter<YesNoBooleanConverter>();
            Map(m => m.IsHazardous).Name("Is Hazardous").TypeConverter<YesNoBooleanConverter>();
            Map(m => m.IMONumber).Name("IMO Number");
            Map(m => m.IsReefer).Name("Is Reefer").TypeConverter<YesNoBooleanConverter>();
            Map(m => m.TempInC).Name("Temp in C");
            Map(m => m.GrossWeight).Name("Gross Weight");
            Map(m => m.POL);
            Map(m => m.POD);
            Map(m => m.DischargeTime).Name("Discharge Time") .TypeConverter<NullableDateTimeConverter>();;
            Map(m => m.LoadedTime).Name("Loaded Time") .TypeConverter<NullableDateTimeConverter>();;
          //  Map(m => m.FileName);
           // Map(m => m.DateImported);
        }
    }
}