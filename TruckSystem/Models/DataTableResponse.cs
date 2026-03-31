namespace TruckSystem.Models
{
    public class DataTableResponse
    {
        public int Draw { get; set; }
        public int RecordsTotal { get; set; }
        public int RecordsFiltered { get; set; }
        public dynamic Data { get; set; }
        public string Error { get; set; }
    }
}