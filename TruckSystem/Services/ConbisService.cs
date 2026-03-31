using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TruckSystem.Conbis;
using TruckSystem.Data;
using TruckSystem.Interfaces;
using TruckSystem.Models;

namespace TruckSystem.Services
{
    public class ConbisService : IConbisService
    {
        private readonly ILogger<ConbisService> _logger;

        private readonly TruckDbContext _truckDbContext;
        private readonly ConbisproContext _conbisproContext;

        public ConbisService(TruckDbContext truckDbContext, ILogger<ConbisService> logger,
            ConbisproContext conbisproContext)
        {
            _truckDbContext = truckDbContext;

            _logger = logger;
            _conbisproContext = conbisproContext;
        }


        public async Task<InvoiceDetails> GetInvoiceDetailsAsync(string invoiceNumber)
        {
            try
            {
                var invoiceDetails = await GetInvoiceHeader(invoiceNumber);
                if (invoiceDetails == null) return null;

                invoiceDetails.Containers = await ContainerInfoDetail(invoiceDetails.InvoiceId);

                return invoiceDetails;

            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error fetching invoice details for {InvoiceNumber}", invoiceNumber);
                throw;
            }
        }


        /*  private async Task<InvoiceDetails> GetInvoiceHeader(string invoiceNumber)
          {
              return await (
                  from inv in _conbisproContext.TmsInvoices
                  where inv.InvoiceNumber == invoiceNumber

                  join pay in _conbisproContext.TmsInvoicePayments
                      on inv.InvoiceId equals (uint)pay.InvoiceId.Value into payments
                  from pay in payments.DefaultIfEmpty()

                  join deo in _conbisproContext.TmsDeliveryOrders
                      on inv.DeliveryOrderId equals deo.DeliveryOrderId into deliveryOrders
                  from deo in deliveryOrders.DefaultIfEmpty()

                  join ag in _conbisproContext.TmsClearingAgents
                      on (uint)deo.ClearingAgentId equals ag.ClearingAgentId into agents
                  from ag in agents.DefaultIfEmpty()

                  join mainDo in _conbisproContext.TFrtdlv on deo.DeliveryOrderNumber equals mainDo.DlvOrderNo into
                      mainDos
                  from mainDo in mainDos.DefaultIfEmpty()

                  select new InvoiceDetails
                  {
                      // InvoiceId = inv.InvoiceId,
                      InvoiceNumber = inv.InvoiceNumber,
                      CustomerName = ag != null ? ag.ClearingAgentName : $"Customer#{inv.CustomerId}",
                      //  InvoiceDate = inv.InvoiceDate ?? DateTime.MinValue,
                      PaymentStatus = Convert.ToBoolean(pay.PaymentStatus ?? 0),
                      //  PaymentDate = pay.PaymentDate.HasValue ? pay.PaymentDate.Value : DateTime.MinValue,
                      TotalAmount = pay.PaymentAmount ?? 0m,
                      DeliveryOrderNumber = deo.DeliveryOrderNumber,
                      DeliveryTerminal = mainDo.DlvGdsLocCode, // Assuming vessel name represents terminal
                      BLNo = deo.BlNumber,
                      Containers = new List<ContainerInfo>() // Will be populated later
                  }
              ).FirstOrDefaultAsync();
          }

          */

        private async Task<InvoiceDetails> GetInvoiceHeader(string invoiceNumber)
        {
            // Base query with joins
            var baseQuery =
                from inv in _conbisproContext.TmsInvoices
                where inv.InvoiceNumber == invoiceNumber

                join pay in _conbisproContext.TmsInvoicePayments
                    on inv.InvoiceId equals (uint?)pay.InvoiceId into payments // Fixed: use uint? for null safety
                from pay in payments.DefaultIfEmpty()

                join deo in _conbisproContext.TmsDeliveryOrders
                    on inv.DeliveryOrderId equals deo.DeliveryOrderId into deliveryOrders
                from deo in deliveryOrders.DefaultIfEmpty()

                join ag in _conbisproContext.TmsClearingAgents
                    on (uint?)deo.ClearingAgentId equals ag.ClearingAgentId into
                    agents // Fixed: use uint? for null safety
                from ag in agents.DefaultIfEmpty()

                join mainDo in _conbisproContext.TFrtdlv
                    on deo.DeliveryOrderNumber equals mainDo.DlvOrderNo into mainDos
                from mainDo in mainDos.DefaultIfEmpty()
                
                join invCont in _conbisproContext.TmsContainerSchedule
                    on inv.InvoiceNumber equals invCont.InvoiceNumber into InvoiceContainer
                from invCont in InvoiceContainer.DefaultIfEmpty()
                select new { inv, pay, deo, ag, mainDo, invCont };

            // Projection to InvoiceDetails
            var result = await baseQuery
                .Select(x => new InvoiceDetails
                {
                    InvoiceId = x.inv.InvoiceId,
                    InvoiceNumber = Convert.ToString(x.inv.InvoiceNumber),
                    CustomerName = x.ag != null
                        ? x.ag.ClearingAgentName
                        : "N/A",
                    PaymentStatus = x.pay.PaymentStatus.Value,
                    TotalAmount = x.pay.PaymentAmount ?? 0m,
                    DeliveryOrderNumber = x.deo.DeliveryOrderNumber,
                    DeliveryTerminal = x.mainDo.DlvGdsLocCode,
                    BLNo = x.deo.BlNumber,
                    ScheduleDate = x.invCont.ScheduleDate.Value.ToString("dd MMMM yyyy"),
                    // Containers =   ContainerInfoDetail(x.inv.InvoiceId),
                })
                .FirstOrDefaultAsync();

            return result;
        }

        private async Task<List<ContainerInfo>> ContainerInfoDetail(uint invoiceId)
        {
            return await (
                from invCont in _conbisproContext.TmsContainerSchedule
                where invCont.InvoiceId == invoiceId

                select new ContainerInfo()
                {
                    ContainerNumber = invCont.ContainerNumber,
                    Size = invCont.ContainerSize,
                    IsScheduled = invCont.ScheduleStatus,
                    ScheduledDate = invCont.ScheduleDate
                }
            ).ToListAsync();
        }
    }
}