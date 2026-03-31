using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsCustomerNotes
    {
        public uint NoteId { get; set; }
        public uint? CustomerId { get; set; }
        public DateTime? NoteDate { get; set; }
        public string NoteText { get; set; }
        public uint? NoteAuthorId { get; set; }
        public int? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
