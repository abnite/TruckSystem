using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace TruckSystem.Models
{
    public class ClaimPermission
    {
        public static List<Claim> AllClaims = new List<Claim>()
        {
            new Claim("Add Truck","Add Truck"),
            new Claim("Edit Truck","Edit Truck"),
            new Claim("Delete Truck","Delete Truck"),
            new Claim("Add Container","Add Container"),
            new Claim("Edit Container","Edit Container"),
            new Claim("Delete Container","Delete Container"),
            new Claim("Add Waiver","Add Waiver"),
            new Claim("Edit Waiver","Edit Waiver"),
            new Claim("Delete Waiver","Delete Waiver"),
            new Claim("Create Role","Create Role"),
            new Claim("Edit Role","Edit Role"),
            new Claim("Delete Role","Delete Role"),
            new Claim("Exit Truck","Exit Truck"),
            new Claim("Add Interchange","Add Interchange"),
            new Claim("Add Truck Registration","Add Truck Registration"),
            new Claim("Delete Truck Registration","Delete Truck Registration"),
            new Claim("Delete Interchange","Delete Interchange"),
            new Claim("Edit Interchange","Edit Interchange"),
            
            // TMS Activities
            new Claim("Add TMSTruck_Driver", "Add TMSTruck_Driver"),
            new Claim("Edit TMSTruck_Driver", "Edit TMSTruck_Driver"),
            new Claim("Delete TMSTruck_Driver", "Delete TMSTruck_Driver"),
            new Claim("Add TMSAssign Truck Terminal", "Add TMSAssign Truck Terminal"),
            new Claim("Edit TMSAssign Truck Terminal", "Edit TMSAssign Truck Terminal"),
            new Claim("Delete TMSAssign Truck Terminal", "Delete TMSAssign Truck Terminal"),
            new Claim("Add TMSTruck_Gatein", "Add TMSTruck_Gatein"),
            new Claim("Edit TMSTruck_Gatein", "Edit TMSTruck_Gatein"),
            new Claim("Delete TMSTruck_Gatein", "Delete TMSTruck_Gatein"),
            new Claim("Add TMSTruck_GateOut", "Add TMSTruck_GateOut"),
            new Claim("Edit TMSTruck_GateOut", "Edit TMSTruck_GateOut"),
            new Claim("Delete TMSTruck_GateOut", "Delete TMSTruck_GateOut"),
            new Claim("Add TMSLoadContainer", "Add TMSLoadContainer"),
            new Claim("Edit TMSLoad Container", "Edit TMSLoad Container"),
            new Claim("Delete TMSLoad Container", "Delete TMSLoad Container"),
            new Claim("Receive Truck", "Receive Truck"),

            
        };
    }
}
