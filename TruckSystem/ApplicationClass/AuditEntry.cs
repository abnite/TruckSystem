using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;
using TruckSystem.Models;

namespace TruckSystem.ApplicationClass
{
    public class AuditEntry
    {
        public IHttpContextAccessor accessor;
        public UserManager<ApplicationUser> userManager;
        public SignInManager<ApplicationUser> SignInManager;

        public AuditEntry(EntityEntry entry)
        {
            Entry = entry;
        }

        public EntityEntry Entry { get; }
        public string TableName { get; set; }
        public string TrailActivity { get; set; }
        public string ChangedBy { get; set; }
        public string Ipaddress { get; set; }
        public Dictionary<string, object> KeyValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> OldValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> NewValues { get; } = new Dictionary<string, object>();
        //  public
        public List<PropertyEntry> TemporaryProperties { get; } = new List<PropertyEntry>();

        public bool HasTemporaryProperties => TemporaryProperties.Any();

        public string UserIP()
        {
            var GetUserIP = accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            return GetUserIP;
        }



        public AuditTrail ToAudit()
        {
            var audit = new AuditTrail();
            audit.TableName = TableName;
            audit.Ipaddress = Ipaddress;
            audit.TrailActivity = TrailActivity;
            audit.ChangedDate = DateTime.UtcNow;
            audit.ChangedBy = ChangedBy;
            audit.KeyValues = JsonConvert.SerializeObject(KeyValues);
            audit.OldValues = OldValues.Count == 0 ? null : JsonConvert.SerializeObject(OldValues);
            audit.NewValues = NewValues.Count == 0 ? null : JsonConvert.SerializeObject(NewValues);
            return audit;
        }
    }
}
