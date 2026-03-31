using CsvHelper.Configuration;
using TruckSystem.ApplicationClass;
using TruckSystem.Models.MPS;

namespace TruckSystem.Mappings
{
    public sealed class TruckVisitDetailMap:ClassMap<TruckVisitDetail>
    {
        public TruckVisitDetailMap()
        {
            Map(m => m.Unit);
            Map(m => m.Category);
            Map(m => m.ISOCode).Name("ISO Code");
            Map(m => m.FreightKind);
            Map(m => m.GroupCode);
            Map(m => m.VesselRotation);
            Map(m => m.VesselName);
            Map(m => m.VoyageNbr);
            Map(m => m.CallNbr);
            Map(m => m.DeliveryOrderNbr);
            Map(m => m.TruckVisitNumber).Name("Truck Visit Number");
            Map(m => m.ScanTime).TypeConverter<NullableDateTimeConverter>();;
            Map(m => m.TerminalGateIn) .TypeConverter<NullableDateTimeConverter>();;
            Map(m => m.TerminalGateOut) .TypeConverter<NullableDateTimeConverter>();;
            Map(m => m.PortGateIn) .TypeConverter<NullableDateTimeConverter>();;
            Map(m => m.PortGateOut) .TypeConverter<NullableDateTimeConverter>();;
            Map(m => m.TruckLicense);
            Map(m => m.DriverName);
            Map(m => m.DriverLiense);
        //    Map(m => m.FileName);
           // Map(m => m.DateImported);
        }
    }
}