using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;

namespace TruckSystem.ViewModels
{
	public class TruckInterchange
	{
        public string InterchangeNo { get; set; }
        public string InterchangeToken { get; set; }
        public int TruckEntryId { get; set; }
        public string ReleaseInstruction { get; set; }
        public string ContainerCondition { get; set; }
        public ApplicationUser IntechangeAddedBy { get; set; }
        public string TruckBackNo { get; set; }
        public string DriversPhoneNo { get; set; }
        public string AgentName { get; set; }
        public string AgentPhoneNo { get; set; }
        public string AgentIDNo { get; set; }
        public DateTime ExitingDate { get; set; }
        public string BL { get; set; }
        public string DO { get; set; }
        public string GoodsDescription { get; set; }
        public string Agency { get; set; }

        public string WayBillNo { get; set; }
        public string Destination { get; set; }
        public string SealNo { get; set; }
        public string ShippingLineReferenceNo { get; set; }
        public TruckInterchange()
		{
			
		}
	}
}

