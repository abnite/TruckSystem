using System.Collections.Generic;

namespace TruckSystem.Models
{
    public class DataTableRequest
    {
        public int Draw { get; set; }
        public int Start { get; set; }
        public int Length { get; set; }
        public List<DataTableColumn> Columns { get; set; } = new List<DataTableColumn>();
        public List<DataTableOrder> Order { get; set; } = new List<DataTableOrder>();
        public DataTableSearch Search { get; set; } = new DataTableSearch();
        public string StartDate { get; set; } // Custom parameter for date filtering
        public string EndDate { get; set; } // Custom parameter for date filtering
    }

    public class DataTableColumn
    {
        public string Data { get; set; }
        public string Name { get; set; }
        public bool Searchable { get; set; }
        public bool Orderable { get; set; }
        public DataTableSearch Search { get; set; } = new DataTableSearch();
    }

    public class DataTableOrder
    {
        public int Column { get; set; }
        public string Dir { get; set; } // Direction: "asc" or "desc"
    }

    public class DataTableSearch
    {
        public string Value { get; set; }
        public bool Regex { get; set; }
    }

}