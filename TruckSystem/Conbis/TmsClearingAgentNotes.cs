using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsClearingAgentNotes
    {
        public uint NoteId { get; set; }
        public uint? ClearingAgentId { get; set; }
        public DateTime? NoteDate { get; set; }
        public string NoteText { get; set; }
        public uint? NoteAuthorId { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
