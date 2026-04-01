using Microsoft.EntityFrameworkCore;

namespace TruckSystem.Infrastructure.Persistence.Conbis;

public class ConbisDbContext : DbContext
{
    public ConbisDbContext(DbContextOptions<ConbisDbContext> options) : base(options) { }

    public DbSet<TmsInvoice> TmsInvoices => Set<TmsInvoice>();
    public DbSet<TmsInvoicePayment> TmsInvoicePayments => Set<TmsInvoicePayment>();
    public DbSet<TmsDeliveryOrder> TmsDeliveryOrders => Set<TmsDeliveryOrder>();
    public DbSet<TmsClearingAgent> TmsClearingAgents => Set<TmsClearingAgent>();
    public DbSet<TFrtdlv> TFrtdlv => Set<TFrtdlv>();
    public DbSet<TmsContainerSchedule> TmsContainerSchedule => Set<TmsContainerSchedule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // TFrtdlv uses a string PK — configure it explicitly
        modelBuilder.Entity<TFrtdlv>(e =>
        {
            e.HasKey(x => x.DlvOrderNo);
            e.Property(x => x.DlvOrderNo).HasMaxLength(50);
        });
    }
}
