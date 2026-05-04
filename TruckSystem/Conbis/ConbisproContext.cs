using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace TruckSystem.Conbis
{
    public partial class ConbisproContext : DbContext
    {
        public ConbisproContext()
        {
        }

        public ConbisproContext(DbContextOptions<ConbisproContext> options)
            : base(options)
        {
        }

        public virtual DbSet<CoreActions> CoreActions { get; set; }
        public virtual DbSet<CoreAuditTrail> CoreAuditTrail { get; set; }
        public virtual DbSet<CoreAuditTrailCopy> CoreAuditTrailCopy { get; set; }
        public virtual DbSet<CoreCompany> CoreCompany { get; set; }
        public virtual DbSet<CoreEmployees> CoreEmployees { get; set; }
        public virtual DbSet<CoreFeatures> CoreFeatures { get; set; }
        public virtual DbSet<CoreFilters> CoreFilters { get; set; }
        public virtual DbSet<CoreLoginTimes> CoreLoginTimes { get; set; }
        public virtual DbSet<CoreModules> CoreModules { get; set; }
        public virtual DbSet<CorePermissionsAuditTrail> CorePermissionsAuditTrail { get; set; }
        public virtual DbSet<CorePickListData> CorePickListData { get; set; }
        public virtual DbSet<CorePickLists> CorePickLists { get; set; }
        public virtual DbSet<CoreProfiles> CoreProfiles { get; set; }
        public virtual DbSet<CoreProfilesPermissions> CoreProfilesPermissions { get; set; }
        public virtual DbSet<CoreSecurityParameters> CoreSecurityParameters { get; set; }
        public virtual DbSet<CoreSessions> CoreSessions { get; set; }
        public virtual DbSet<CoreUsers> CoreUsers { get; set; }
        public virtual DbSet<CoreUsersPermissions> CoreUsersPermissions { get; set; }
        public virtual DbSet<CoreWorkstations> CoreWorkstations { get; set; }
        public virtual DbSet<EdiMessaging> EdiMessaging { get; set; }
        public virtual DbSet<EdiMessagingResponse> EdiMessagingResponse { get; set; }
        public virtual DbSet<EdiMessagingVrs1001> EdiMessagingVrs1001 { get; set; }
        public virtual DbSet<EdiMessagingVrs1002> EdiMessagingVrs1002 { get; set; }
        public virtual DbSet<EdiTmsDepotTransfer> EdiTmsDepotTransfer { get; set; }
        public virtual DbSet<EdiTUserAccessLevel> EdiTUserAccessLevel { get; set; }
        public virtual DbSet<EdiTUserLevel> EdiTUserLevel { get; set; }
        public virtual DbSet<EdiTUserlog> EdiTUserlog { get; set; }
        public virtual DbSet<EdiTUsers> EdiTUsers { get; set; }
        public virtual DbSet<ReferenceCodeListData> ReferenceCodeListData { get; set; }
        public virtual DbSet<ReferenceCodeLists> ReferenceCodeLists { get; set; }
        public virtual DbSet<TCntisoc> TCntisoc { get; set; }
        public virtual DbSet<TFrtcnt> TFrtcnt { get; set; }
        public virtual DbSet<TFrtdlv> TFrtdlv { get; set; }
        public virtual DbSet<TGdsloc> TGdsloc { get; set; }
        public virtual DbSet<TMmcnt> TMmcnt { get; set; }
        public virtual DbSet<TMmcntDuplicate> TMmcntDuplicate { get; set; }
        public virtual DbSet<TMmvsl> TMmvsl { get; set; }
        public virtual DbSet<TMmvslDuplicate> TMmvslDuplicate { get; set; }
        public virtual DbSet<TmsAuditTrail> TmsAuditTrail { get; set; }
        public virtual DbSet<TmsAuditTrailB4151020211345> TmsAuditTrailB4151020211345 { get; set; }
        public virtual DbSet<TmsBillingWaybillBls> TmsBillingWaybillBls { get; set; }
        public virtual DbSet<TmsBillingWaybillNumbers> TmsBillingWaybillNumbers { get; set; }
        public virtual DbSet<TmsBillingWaybills> TmsBillingWaybills { get; set; }
        public virtual DbSet<TmsCarparkHistory> TmsCarparkHistory { get; set; }
        public virtual DbSet<TmsCarparkKeyNumbers> TmsCarparkKeyNumbers { get; set; }
        public virtual DbSet<TmsCarparkLocationCells> TmsCarparkLocationCells { get; set; }
        public virtual DbSet<TmsCarparkLocations> TmsCarparkLocations { get; set; }
        public virtual DbSet<TmsCarparkOrders> TmsCarparkOrders { get; set; }
        public virtual DbSet<TmsCarparkVcr> TmsCarparkVcr { get; set; }
        public virtual DbSet<TmsCarparkVcrAccessories> TmsCarparkVcrAccessories { get; set; }
        public virtual DbSet<TmsCarparkVcrInventory> TmsCarparkVcrInventory { get; set; }
        public virtual DbSet<TmsCarparkVehicles> TmsCarparkVehicles { get; set; }
        public virtual DbSet<TmsCfsTruckload> TmsCfsTruckload { get; set; }
        public virtual DbSet<TmsCharges> TmsCharges { get; set; }
        public virtual DbSet<TmsChargesCopy> TmsChargesCopy { get; set; }
        public virtual DbSet<TmsChargesDefinition> TmsChargesDefinition { get; set; }
        public virtual DbSet<TmsChargesElectricity> TmsChargesElectricity { get; set; }
        public virtual DbSet<TmsChargesHaulage> TmsChargesHaulage { get; set; }
        public virtual DbSet<TmsChargesOther> TmsChargesOther { get; set; }
        public virtual DbSet<TmsChargesRent> TmsChargesRent { get; set; }
        public virtual DbSet<TmsChargesSheets> TmsChargesSheets { get; set; }
        public virtual DbSet<TmsChargesWarehouse> TmsChargesWarehouse { get; set; }
        public virtual DbSet<TmsClearingAgentContacts> TmsClearingAgentContacts { get; set; }
        public virtual DbSet<TmsClearingAgentNotes> TmsClearingAgentNotes { get; set; }
        public virtual DbSet<TmsClearingAgents> TmsClearingAgents { get; set; }
        public virtual DbSet<TmsContainerHistory> TmsContainerHistory { get; set; }
        public virtual DbSet<TmsContainerReposition> TmsContainerReposition { get; set; }
        public virtual DbSet<TmsContainers> TmsContainers { get; set; }
        public virtual DbSet<TmsContainerSchedule> TmsContainerSchedule { get; set; }
        public virtual DbSet<TmsContainerScheduleHistory> TmsContainerScheduleHistory { get; set; }
        public virtual DbSet<TmsCustomerContacts> TmsCustomerContacts { get; set; }
        public virtual DbSet<TmsCustomerNotes> TmsCustomerNotes { get; set; }
        public virtual DbSet<TmsCustomers> TmsCustomers { get; set; }
        public virtual DbSet<TmsDeliveryOrderNumbers> TmsDeliveryOrderNumbers { get; set; }
        public virtual DbSet<TmsDeliveryOrders> TmsDeliveryOrders { get; set; }
        public virtual DbSet<TmsDepotExtraActivity> TmsDepotExtraActivity { get; set; }
        public virtual DbSet<TmsDepotGates> TmsDepotGates { get; set; }
        public virtual DbSet<TmsDepots> TmsDepots { get; set; }
        public virtual DbSet<TmsDepotStackCells> TmsDepotStackCells { get; set; }
        public virtual DbSet<TmsDepotStackColumns> TmsDepotStackColumns { get; set; }
        public virtual DbSet<TmsDepotStacks> TmsDepotStacks { get; set; }
        public virtual DbSet<TmsDepotStock> TmsDepotStock { get; set; }
        public virtual DbSet<TmsDepotStockHistory> TmsDepotStockHistory { get; set; }
        public virtual DbSet<TmsDepotTruckload> TmsDepotTruckload { get; set; }
        public virtual DbSet<TmsDepotUclStock> TmsDepotUclStock { get; set; }
        public virtual DbSet<TmsDevanStackCells> TmsDevanStackCells { get; set; }
        public virtual DbSet<TmsDevanStacks> TmsDevanStacks { get; set; }
        public virtual DbSet<TmsDoInService> TmsDoInService { get; set; }
        public virtual DbSet<TmsDynamicsHeader> TmsDynamicsHeader { get; set; }
        public virtual DbSet<TmsExchangeRate> TmsExchangeRate { get; set; }
        public virtual DbSet<TmsExportAgents> TmsExportAgents { get; set; }
        public virtual DbSet<TmsExportLoadContainers> TmsExportLoadContainers { get; set; }
        public virtual DbSet<TmsExportReleaseOrder> TmsExportReleaseOrder { get; set; }
        public virtual DbSet<TmsExtraRentFreeCustomers> TmsExtraRentFreeCustomers { get; set; }
        public virtual DbSet<TmsGaterecord> TmsGaterecord { get; set; }
        public virtual DbSet<TmsGaterecordArchive> TmsGaterecordArchive { get; set; }
        public virtual DbSet<TmsGaterecordContainerCondition> TmsGaterecordContainerCondition { get; set; }
        public virtual DbSet<TmsGaterecordContainerConditionDetail> TmsGaterecordContainerConditionDetail { get; set; }
        public virtual DbSet<TmsHolidays> TmsHolidays { get; set; }
        public virtual DbSet<TmsIcds> TmsIcds { get; set; }
        public virtual DbSet<TmsImages> TmsImages { get; set; }
        public virtual DbSet<TmsImdgCodes> TmsImdgCodes { get; set; }
        public virtual DbSet<TmsInterchangeWaybill> TmsInterchangeWaybill { get; set; }
        public virtual DbSet<TmsInvoiceCarparkVehicles> TmsInvoiceCarparkVehicles { get; set; }
        public virtual DbSet<TmsInvoiceContainers> TmsInvoiceContainers { get; set; }
        public virtual DbSet<TmsInvoiceContainersSplit> TmsInvoiceContainersSplit { get; set; }
        public virtual DbSet<TmsInvoiceDetails> TmsInvoiceDetails { get; set; }
        public virtual DbSet<TmsInvoiceNumbers> TmsInvoiceNumbers { get; set; }
        public virtual DbSet<TmsInvoicePaycheques> TmsInvoicePaycheques { get; set; }
        public virtual DbSet<TmsInvoicePayments> TmsInvoicePayments { get; set; }
        public virtual DbSet<TmsInvoices> TmsInvoices { get; set; }
        public virtual DbSet<TmsInvoicesCopy> TmsInvoicesCopy { get; set; }
        public virtual DbSet<TmsInvoiceSummary> TmsInvoiceSummary { get; set; }
        public virtual DbSet<TmsInvoiceTruckTrips> TmsInvoiceTruckTrips { get; set; }
        public virtual DbSet<TmsInvoiceWaivers> TmsInvoiceWaivers { get; set; }
        public virtual DbSet<TmsInvoiceWarehouseOrders> TmsInvoiceWarehouseOrders { get; set; }
        public virtual DbSet<TmsIsoContainerSizeCodes> TmsIsoContainerSizeCodes { get; set; }
        public virtual DbSet<TmsIsoContainerTypeCodes> TmsIsoContainerTypeCodes { get; set; }
        public virtual DbSet<TmsIsoCountryCodes> TmsIsoCountryCodes { get; set; }
        public virtual DbSet<TmsLogisticsClients> TmsLogisticsClients { get; set; }
        public virtual DbSet<TmsLogisticsJobOrders> TmsLogisticsJobOrders { get; set; }
        public virtual DbSet<TmsLogisticsTruckBreakdowns> TmsLogisticsTruckBreakdowns { get; set; }
        public virtual DbSet<TmsLogisticsTrucks> TmsLogisticsTrucks { get; set; }
        public virtual DbSet<TmsLogisticsTruckTrips> TmsLogisticsTruckTrips { get; set; }
        public virtual DbSet<TmsMessaging> TmsMessaging { get; set; }
        public virtual DbSet<TmsPaymentAddonInfo> TmsPaymentAddonInfo { get; set; }
        public virtual DbSet<TmsPorts> TmsPorts { get; set; }
        public virtual DbSet<TmsReceiptNumbers> TmsReceiptNumbers { get; set; }
        public virtual DbSet<TmsServiceRequests> TmsServiceRequests { get; set; }
        public virtual DbSet<TmsSessionContainers> TmsSessionContainers { get; set; }
        public virtual DbSet<TmsShipAgents> TmsShipAgents { get; set; }
        public virtual DbSet<TmsShippingLines> TmsShippingLines { get; set; }
        public virtual DbSet<TmsSpecificLineCharge> TmsSpecificLineCharge { get; set; }
        public virtual DbSet<TmsTCodes> TmsTCodes { get; set; }
        public virtual DbSet<TmsTerminalOperator> TmsTerminalOperator { get; set; }
        public virtual DbSet<TmsTradeTypes> TmsTradeTypes { get; set; }
        public virtual DbSet<TmsTruckGates> TmsTruckGates { get; set; }
        public virtual DbSet<TmsVatCodes> TmsVatCodes { get; set; }
        public virtual DbSet<TmsVehicleDrivers> TmsVehicleDrivers { get; set; }
        public virtual DbSet<TmsVehicles> TmsVehicles { get; set; }
        public virtual DbSet<TmsVessels> TmsVessels { get; set; }
        public virtual DbSet<TmsVesselsNameChange> TmsVesselsNameChange { get; set; }
        public virtual DbSet<TmsVoyageCoLoaders> TmsVoyageCoLoaders { get; set; }
        public virtual DbSet<TmsVoyageExcelContainers> TmsVoyageExcelContainers { get; set; }
        public virtual DbSet<TmsVoyageExcelImports> TmsVoyageExcelImports { get; set; }
        public virtual DbSet<TmsVoyageLoadList> TmsVoyageLoadList { get; set; }
        public virtual DbSet<TmsVoyages> TmsVoyages { get; set; }
        public virtual DbSet<TmsWarehouseHistory> TmsWarehouseHistory { get; set; }
        public virtual DbSet<TmsWarehouseItemRelocation> TmsWarehouseItemRelocation { get; set; }
        public virtual DbSet<TmsWarehousingBays> TmsWarehousingBays { get; set; }
        public virtual DbSet<TmsWarehousingOrders> TmsWarehousingOrders { get; set; }
        public virtual DbSet<TPiClientDeposits> TPiClientDeposits { get; set; }
        public virtual DbSet<TPiClients> TPiClients { get; set; }
        public virtual DbSet<TPiMessages> TPiMessages { get; set; }
        public virtual DbSet<TPiMsgChargeRate> TPiMsgChargeRate { get; set; }
        public virtual DbSet<TPiSalesTransaction> TPiSalesTransaction { get; set; }
        public virtual DbSet<TReceipientsVrs1001> TReceipientsVrs1001 { get; set; }
        public virtual DbSet<TRecipients> TRecipients { get; set; }
        public virtual DbSet<TRecipientsEmail> TRecipientsEmail { get; set; }
        public virtual DbSet<TRecipientsEmailVrs1001> TRecipientsEmailVrs1001 { get; set; }
        public virtual DbSet<TRecipientsEmailVrs1002> TRecipientsEmailVrs1002 { get; set; }
        public virtual DbSet<TRecipientsLines> TRecipientsLines { get; set; }
        public virtual DbSet<TRecipientsVrs1002> TRecipientsVrs1002 { get; set; }
        public virtual DbSet<TSenders> TSenders { get; set; }
        public virtual DbSet<TSendersVrs1001> TSendersVrs1001 { get; set; }
        public virtual DbSet<TSendersVrs1002> TSendersVrs1002 { get; set; }
        public virtual DbSet<TSetting> TSetting { get; set; }
        public virtual DbSet<TTempPasswords> TTempPasswords { get; set; }

        // Unable to generate entity type for table 'edi_delivery_log'. Please see the warning messages.
        // Unable to generate entity type for table 'edi_message_response_code'. Please see the warning messages.
        // Unable to generate entity type for table 'edi_message_type'. Please see the warning messages.
        // Unable to generate entity type for table 'edi_messaging_index'. Please see the warning messages.
        // Unable to generate entity type for table 'edi_messaging_response_error'. Please see the warning messages.
        // Unable to generate entity type for table 'editemptbl_containers'. Please see the warning messages.
        // Unable to generate entity type for table 'editemptbl_depot_transfer'. Please see the warning messages.
        // Unable to generate entity type for table 'editemptbl_gaterecord'. Please see the warning messages.
        // Unable to generate entity type for table 'editemptbl_gaterecord_condition'. Please see the warning messages.
        // Unable to generate entity type for table 'editemptbl_interchange_waybill'. Please see the warning messages.
        // Unable to generate entity type for table 'editemptbl_messaging'. Please see the warning messages.
        // Unable to generate entity type for table 'editemptbl_resend'. Please see the warning messages.
        // Unable to generate entity type for table 'editemptbl_session_containers'. Please see the warning messages.
        // Unable to generate entity type for table 'editemptbl_vessel_voyages'. Please see the warning messages.
        // Unable to generate entity type for table 'tms_dynamics_service_cache'. Please see the warning messages.

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseMySql("Server=172.16.0.115;Port=3306;User=analyst;Password=GPhAC0nB15An@ly515;Database=Conbispro;persistsecurityinfo=True",
                    ServerVersion.AutoDetect("Server=172.16.0.115;Port=3306;User=analyst;Password=GPhAC0nB15An@ly515;Database=Conbispro;persistsecurityinfo=True"));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CoreActions>(entity =>
            {
                entity.HasKey(e => e.ActionId);

                entity.ToTable("core_actions");

                entity.HasIndex(e => e.ActionId)
                    .HasName("ACTION_ID");

                entity.HasIndex(e => e.FeatureId)
                    .HasName("FEATURE_ID");

                entity.Property(e => e.ActionId).HasColumnName("ACTION_ID");

                entity.Property(e => e.ActionName)
                    .HasColumnName("ACTION_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.ActionOrder).HasColumnName("ACTION_ORDER");

                entity.Property(e => e.ActionStatus).HasColumnName("ACTION_STATUS");

                entity.Property(e => e.FeatureId).HasColumnName("FEATURE_ID");
            });

            modelBuilder.Entity<CoreAuditTrail>(entity =>
            {
                entity.HasKey(e => e.AuditId);

                entity.ToTable("core_audit_trail");

                entity.HasIndex(e => e.ObjectId)
                    .HasName("OBJECT_ID");

                entity.HasIndex(e => e.ObjectType)
                    .HasName("OBJECT_TYPE");

                entity.HasIndex(e => e.SessionId)
                    .HasName("SESSION_ID");

                entity.HasIndex(e => e.UpdateType)
                    .HasName("UPDATE_TYPE");

                entity.Property(e => e.AuditId).HasColumnName("AUDIT_ID");

                entity.Property(e => e.AuditDate)
                    .HasColumnName("AUDIT_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ObjectDataAfter)
                    .HasColumnName("OBJECT_DATA_AFTER")
                    .HasColumnType("text");

                entity.Property(e => e.ObjectDataBefore)
                    .HasColumnName("OBJECT_DATA_BEFORE")
                    .HasColumnType("text");

                entity.Property(e => e.ObjectId).HasColumnName("OBJECT_ID");

                entity.Property(e => e.ObjectType)
                    .HasColumnName("OBJECT_TYPE")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.SessionId).HasColumnName("SESSION_ID");

                entity.Property(e => e.UpdateType)
                    .HasColumnName("UPDATE_TYPE")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<CoreAuditTrailCopy>(entity =>
            {
                entity.HasKey(e => e.AuditId);

                entity.ToTable("core_audit_trail_copy");

                entity.HasIndex(e => e.ObjectId)
                    .HasName("OBJECT_ID");

                entity.HasIndex(e => e.ObjectType)
                    .HasName("OBJECT_TYPE");

                entity.HasIndex(e => e.SessionId)
                    .HasName("SESSION_ID");

                entity.HasIndex(e => e.UpdateType)
                    .HasName("UPDATE_TYPE");

                entity.Property(e => e.AuditId).HasColumnName("AUDIT_ID");

                entity.Property(e => e.AuditDate)
                    .HasColumnName("AUDIT_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ObjectDataAfter)
                    .HasColumnName("OBJECT_DATA_AFTER")
                    .HasColumnType("text");

                entity.Property(e => e.ObjectDataBefore)
                    .HasColumnName("OBJECT_DATA_BEFORE")
                    .HasColumnType("text");

                entity.Property(e => e.ObjectId).HasColumnName("OBJECT_ID");

                entity.Property(e => e.ObjectType)
                    .HasColumnName("OBJECT_TYPE")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.SessionId).HasColumnName("SESSION_ID");

                entity.Property(e => e.UpdateType)
                    .HasColumnName("UPDATE_TYPE")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<CoreCompany>(entity =>
            {
                entity.HasKey(e => e.CompanyId);

                entity.ToTable("core_company");

                entity.Property(e => e.CompanyId).HasColumnName("COMPANY_ID");

                entity.Property(e => e.CompanyName)
                    .HasColumnName("COMPANY_NAME")
                    .HasColumnType("varchar(200)");

                entity.Property(e => e.CompanyRegistrationNumber)
                    .HasColumnName("COMPANY_REGISTRATION_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.EmailAddress)
                    .HasColumnName("EMAIL_ADDRESS")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.OfficeAddress)
                    .HasColumnName("OFFICE_ADDRESS")
                    .HasColumnType("text");

                entity.Property(e => e.PostalAddress)
                    .HasColumnName("POSTAL_ADDRESS")
                    .HasColumnType("text");

                entity.Property(e => e.TaxIdentificationNumber)
                    .HasColumnName("TAX_IDENTIFICATION_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.TelephoneNumber)
                    .HasColumnName("TELEPHONE_NUMBER")
                    .HasColumnType("text");
            });

            modelBuilder.Entity<CoreEmployees>(entity =>
            {
                entity.HasKey(e => e.EmployeeId);

                entity.ToTable("core_employees");

                entity.HasIndex(e => e.EmployeeNumber)
                    .HasName("EMPLOYEE_NUMBER")
                    .IsUnique();

                entity.HasIndex(e => e.Surname)
                    .HasName("SURNAME");

                entity.Property(e => e.EmployeeId).HasColumnName("EMPLOYEE_ID");

                entity.Property(e => e.BuiltIn)
                    .HasColumnName("BUILT_IN")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.EmployeeNumber)
                    .HasColumnName("EMPLOYEE_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.EmployeeStatus)
                    .HasColumnName("EMPLOYEE_STATUS")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.Firstname)
                    .HasColumnName("FIRSTNAME")
                    .HasColumnType("varchar(50)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Othernames)
                    .HasColumnName("OTHERNAMES")
                    .HasColumnType("varchar(50)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.Surname)
                    .HasColumnName("SURNAME")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<CoreFeatures>(entity =>
            {
                entity.HasKey(e => e.FeatureId);

                entity.ToTable("core_features");

                entity.HasIndex(e => e.FeatureName)
                    .HasName("FEATURE_NAME");

                entity.HasIndex(e => e.ModuleId)
                    .HasName("MODULE_ID");

                entity.Property(e => e.FeatureId).HasColumnName("FEATURE_ID");

                entity.Property(e => e.Admin)
                    .HasColumnName("ADMIN")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.FeatureApplication)
                    .HasColumnName("FEATURE_APPLICATION")
                    .HasColumnType("varchar(2)");

                entity.Property(e => e.FeatureName)
                    .HasColumnName("FEATURE_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.FeatureObjectAssembly)
                    .HasColumnName("FEATURE_OBJECT_ASSEMBLY")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.FeatureObjectName)
                    .HasColumnName("FEATURE_OBJECT_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.FeatureOrder).HasColumnName("FEATURE_ORDER");

                entity.Property(e => e.FeatureStatus)
                    .HasColumnName("FEATURE_STATUS")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.ModuleId).HasColumnName("MODULE_ID");
            });

            modelBuilder.Entity<CoreFilters>(entity =>
            {
                entity.HasKey(e => e.FilterId);

                entity.ToTable("core_filters");

                entity.Property(e => e.FilterId).HasColumnName("FILTER_ID");

                entity.Property(e => e.DateFilterField)
                    .HasColumnName("DATE_FILTER_FIELD")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.DefaultSortField)
                    .HasColumnName("DEFAULT_SORT_FIELD")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.DefaultSortOrder)
                    .HasColumnName("DEFAULT_SORT_ORDER")
                    .HasColumnType("varchar(4)");

                entity.Property(e => e.ObjectName)
                    .HasColumnName("OBJECT_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.SourceView)
                    .HasColumnName("SOURCE_VIEW")
                    .HasColumnType("varchar(100)");
            });

            modelBuilder.Entity<CoreLoginTimes>(entity =>
            {
                entity.HasKey(e => new { e.ProfileId, e.DayId });

                entity.ToTable("core_login_times");

                entity.Property(e => e.ProfileId).HasColumnName("PROFILE_ID");

                entity.Property(e => e.DayId).HasColumnName("DAY_ID");

                entity.Property(e => e.DayStatus)
                    .HasColumnName("DAY_STATUS")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.EndTime)
                    .HasColumnName("END_TIME")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.StartTime)
                    .HasColumnName("START_TIME")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<CoreModules>(entity =>
            {
                entity.HasKey(e => e.ModuleId);

                entity.ToTable("core_modules");

                entity.HasIndex(e => e.ModuleName)
                    .HasName("MODULE_NAME");

                entity.Property(e => e.ModuleId).HasColumnName("MODULE_ID");

                entity.Property(e => e.ModuleApplication)
                    .HasColumnName("MODULE_APPLICATION")
                    .HasColumnType("varchar(2)");

                entity.Property(e => e.ModuleName)
                    .HasColumnName("MODULE_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.ModuleOrder).HasColumnName("MODULE_ORDER");

                entity.Property(e => e.ModuleStatus)
                    .HasColumnName("MODULE_STATUS")
                    .HasColumnType("bit(1)");
            });

            modelBuilder.Entity<CorePermissionsAuditTrail>(entity =>
            {
                entity.HasKey(e => e.AuditId);

                entity.ToTable("core_permissions_audit_trail");

                entity.HasIndex(e => e.AuditDate)
                    .HasName("AUDIT_DATE");

                entity.HasIndex(e => e.AuditUser)
                    .HasName("AUDIT_USER");

                entity.HasIndex(e => e.FeatureId)
                    .HasName("FEATURE_ID");

                entity.HasIndex(e => e.UserId)
                    .HasName("USER_ID");

                entity.Property(e => e.AuditId).HasColumnName("AUDIT_ID");

                entity.Property(e => e.AuditDate)
                    .HasColumnName("AUDIT_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.AuditUser).HasColumnName("AUDIT_USER");

                entity.Property(e => e.FeatureId).HasColumnName("FEATURE_ID");

                entity.Property(e => e.FeatureTypeId).HasColumnName("FEATURE_TYPE_ID");

                entity.Property(e => e.UpdateType)
                    .HasColumnName("UPDATE_TYPE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.UserId).HasColumnName("USER_ID");
            });

            modelBuilder.Entity<CorePickListData>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("core_pick_list_data");

                entity.HasIndex(e => e.DataCode)
                    .HasName("DATA_CODE");

                entity.HasIndex(e => e.DataDescription)
                    .HasName("DATA_DESCRIPTION");

                entity.HasIndex(e => e.ListId)
                    .HasName("LIST_ID");

                entity.Property(e => e.DataId).HasColumnName("DATA_ID");

                entity.Property(e => e.DataCode)
                    .HasColumnName("DATA_CODE")
                    .HasColumnType("varchar(6)");

                entity.Property(e => e.DataDescription)
                    .HasColumnName("DATA_DESCRIPTION")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.DataStatus)
                    .HasColumnName("DATA_STATUS")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ListId).HasColumnName("LIST_ID");
            });

            modelBuilder.Entity<CorePickLists>(entity =>
            {
                entity.HasKey(e => e.ListId);

                entity.ToTable("core_pick_lists");

                entity.HasIndex(e => e.ListName)
                    .HasName("LIST_NAME")
                    .IsUnique();

                entity.Property(e => e.ListId).HasColumnName("LIST_ID");

                entity.Property(e => e.Editable)
                    .HasColumnName("EDITABLE")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.ListName)
                    .HasColumnName("LIST_NAME")
                    .HasColumnType("varchar(100)");
            });

            modelBuilder.Entity<CoreProfiles>(entity =>
            {
                entity.HasKey(e => e.ProfileId);

                entity.ToTable("core_profiles");

                entity.Property(e => e.ProfileId).HasColumnName("PROFILE_ID");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ProfileName)
                    .HasColumnName("PROFILE_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.ProfileStatus)
                    .HasColumnName("PROFILE_STATUS")
                    .HasColumnType("bit(1)");
            });

            modelBuilder.Entity<CoreProfilesPermissions>(entity =>
            {
                entity.HasKey(e => new { e.ProfileId, e.FeatureId, e.FeatureTypeId });

                entity.ToTable("core_profiles_permissions");

                entity.HasIndex(e => e.FeatureId)
                    .HasName("FEATURE_ID");

                entity.HasIndex(e => e.FeatureTypeId)
                    .HasName("FEATURE_TYPE_ID");

                entity.HasIndex(e => e.ProfileId)
                    .HasName("PROFILE_ID");

                entity.Property(e => e.ProfileId)
                    .HasColumnName("PROFILE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.FeatureId)
                    .HasColumnName("FEATURE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.FeatureTypeId)
                    .HasColumnName("FEATURE_TYPE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.PermissionStatus)
                    .HasColumnName("PERMISSION_STATUS")
                    .HasColumnType("bit(1)");
            });

            modelBuilder.Entity<CoreSecurityParameters>(entity =>
            {
                entity.HasKey(e => e.ProfileId);

                entity.ToTable("core_security_parameters");

                entity.Property(e => e.ProfileId)
                    .HasColumnName("PROFILE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.EnforceLoginTimes)
                    .HasColumnName("ENFORCE_LOGIN_TIMES")
                    .HasColumnType("bit(1)")
                    .HasDefaultValueSql("'b\\'0\\''");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LogonAttempts)
                    .HasColumnName("LOGON_ATTEMPTS")
                    .HasDefaultValueSql("'5'");

                entity.Property(e => e.MaxPasswordLength)
                    .HasColumnName("MAX_PASSWORD_LENGTH")
                    .HasDefaultValueSql("'16'");

                entity.Property(e => e.MinPasswordLength)
                    .HasColumnName("MIN_PASSWORD_LENGTH")
                    .HasDefaultValueSql("'5'");

                entity.Property(e => e.PasswordExpiry)
                    .HasColumnName("PASSWORD_EXPIRY")
                    .HasDefaultValueSql("'30'");

                entity.Property(e => e.SessionTimeout)
                    .HasColumnName("SESSION_TIMEOUT")
                    .HasDefaultValueSql("'15'");

                entity.Property(e => e.UseSessionTimeout)
                    .HasColumnName("USE_SESSION_TIMEOUT")
                    .HasColumnType("bit(1)")
                    .HasDefaultValueSql("'b\\'0\\''");

                entity.Property(e => e.UseWorkstationRestriction)
                    .HasColumnName("USE_WORKSTATION_RESTRICTION")
                    .HasColumnType("bit(1)")
                    .HasDefaultValueSql("'b\\'0\\''");
            });

            modelBuilder.Entity<CoreSessions>(entity =>
            {
                entity.HasKey(e => e.SessionId);

                entity.ToTable("core_sessions");

                entity.HasIndex(e => e.SessionStatus)
                    .HasName("SESSION_STATUS");

                entity.HasIndex(e => e.UserId)
                    .HasName("USER_ID");

                entity.HasIndex(e => e.WorkstationId)
                    .HasName("WORKSTATION_ID");

                entity.HasIndex(e => e.WorkstationMac)
                    .HasName("WORKSTATION_MAC");

                entity.HasIndex(e => e.WorkstationName)
                    .HasName("WORKSTATION_NAME");

                entity.Property(e => e.SessionId).HasColumnName("SESSION_ID");

                entity.Property(e => e.SessionEnd)
                    .HasColumnName("SESSION_END")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionStart)
                    .HasColumnName("SESSION_START")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionStatus).HasColumnName("SESSION_STATUS");

                entity.Property(e => e.UserId).HasColumnName("USER_ID");

                entity.Property(e => e.WorkstationId).HasColumnName("WORKSTATION_ID");

                entity.Property(e => e.WorkstationMac)
                    .HasColumnName("WORKSTATION_MAC")
                    .HasColumnType("varchar(32)");

                entity.Property(e => e.WorkstationName)
                    .HasColumnName("WORKSTATION_NAME")
                    .HasColumnType("varchar(100)");
            });

            modelBuilder.Entity<CoreUsers>(entity =>
            {
                entity.HasKey(e => e.UserId);

                entity.ToTable("core_users");

                entity.HasIndex(e => e.EmployeeId)
                    .HasName("EMPLOYEE_ID");

                entity.HasIndex(e => e.ProfileId)
                    .HasName("PROFILE_ID");

                entity.HasIndex(e => e.Username)
                    .HasName("USERNAME")
                    .IsUnique();

                entity.Property(e => e.UserId).HasColumnName("USER_ID");

                entity.Property(e => e.BuiltIn)
                    .HasColumnName("BUILT_IN")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.EmployeeId).HasColumnName("EMPLOYEE_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.PasswordExpiry)
                    .HasColumnName("PASSWORD_EXPIRY")
                    .HasColumnType("datetime");

                entity.Property(e => e.ProfileId).HasColumnName("PROFILE_ID");

                entity.Property(e => e.UserPassword)
                    .HasColumnName("USER_PASSWORD")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.UserStatus)
                    .HasColumnName("USER_STATUS")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.Username)
                    .HasColumnName("USERNAME")
                    .HasColumnType("varchar(20)");
            });

            modelBuilder.Entity<CoreUsersPermissions>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.FeatureId, e.FeatureTypeId });

                entity.ToTable("core_users_permissions");

                entity.HasIndex(e => e.FeatureId)
                    .HasName("FEATURE_ID");

                entity.HasIndex(e => e.FeatureTypeId)
                    .HasName("FEATURE_TYPE_ID");

                entity.HasIndex(e => e.UserId)
                    .HasName("USER_ID");

                entity.Property(e => e.UserId)
                    .HasColumnName("USER_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.FeatureId)
                    .HasColumnName("FEATURE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.FeatureTypeId)
                    .HasColumnName("FEATURE_TYPE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.PermissionStatus)
                    .HasColumnName("PERMISSION_STATUS")
                    .HasColumnType("bit(1)");
            });

            modelBuilder.Entity<CoreWorkstations>(entity =>
            {
                entity.HasKey(e => e.WorkstationId);

                entity.ToTable("core_workstations");

                entity.HasIndex(e => e.MacAddress)
                    .HasName("MAC_ADDRESS");

                entity.HasIndex(e => e.WorkstationName)
                    .HasName("WORKSTATION_NAME")
                    .IsUnique();

                entity.Property(e => e.WorkstationId).HasColumnName("WORKSTATION_ID");

                entity.Property(e => e.BuiltIn)
                    .HasColumnName("BUILT_IN")
                    .HasColumnType("bit(1)")
                    .HasDefaultValueSql("'b\\'0\\''");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.Description)
                    .HasColumnName("DESCRIPTION")
                    .HasColumnType("text");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.MacAddress)
                    .HasColumnName("MAC_ADDRESS")
                    .HasColumnType("varchar(50)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.WorkstationName)
                    .HasColumnName("WORKSTATION_NAME")
                    .HasColumnType("varchar(100)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.WorkstationStatus)
                    .HasColumnName("WORKSTATION_STATUS")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.WorkstationType).HasColumnName("WORKSTATION_TYPE");
            });

            modelBuilder.Entity<EdiMessaging>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("edi_messaging");

                entity.Property(e => e.DataId)
                    .HasColumnName("DATA_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.AgentId).HasColumnName("AGENT_ID");

                entity.Property(e => e.BlNumber)
                    .HasColumnName("BL_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.BookingNumber)
                    .HasColumnName("BOOKING_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ConditionStatus).HasColumnName("CONDITION_STATUS");

                entity.Property(e => e.ContainerId).HasColumnName("CONTAINER_ID");

                entity.Property(e => e.ContainerNumber)
                    .HasColumnName("CONTAINER_NUMBER")
                    .HasColumnType("varchar(11)");

                entity.Property(e => e.ControlReference)
                    .HasColumnName("CONTROL_REFERENCE")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DepotId)
                    .HasColumnName("DEPOT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.DriverId)
                    .HasColumnName("DRIVER_ID")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.DriverName)
                    .HasColumnName("DRIVER_NAME")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.ExcelContainerId).HasColumnName("EXCEL_CONTAINER_ID");

                entity.Property(e => e.FullStatus).HasColumnName("FULL_STATUS");

                entity.Property(e => e.GateRecordDate)
                    .HasColumnName("GATE_RECORD_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GateRecordId)
                    .HasColumnName("GATE_RECORD_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.GateRecordTypeId).HasColumnName("GATE_RECORD_TYPE_ID");

                entity.Property(e => e.ImoNumber)
                    .HasColumnName("IMO_NUMBER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.InterchangeWbNumber)
                    .HasColumnName("INTERCHANGE_WB_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.IsoCode)
                    .HasColumnName("ISO_CODE")
                    .HasColumnType("varchar(5)");

                entity.Property(e => e.LastPort)
                    .HasColumnName("LAST_PORT")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("'0000-00-00 00:00:00'");

                entity.Property(e => e.MessageId)
                    .HasColumnName("MESSAGE_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.MessageType)
                    .HasColumnName("MESSAGE_TYPE")
                    .HasColumnType("int(11)");

                entity.Property(e => e.NextPort)
                    .HasColumnName("NEXT_PORT")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.Pod)
                    .HasColumnName("POD")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.Pol)
                    .HasColumnName("POL")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.RecipientId)
                    .HasColumnName("RECIPIENT_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.SealNumber1)
                    .HasColumnName("SEAL_NUMBER_1")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.SealNumber2)
                    .HasColumnName("SEAL_NUMBER_2")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.SendDate)
                    .HasColumnName("SEND_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SendStatus)
                    .HasColumnName("SEND_STATUS")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.SessionContainerId)
                    .HasColumnName("SESSION_CONTAINER_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ShippingLineId).HasColumnName("SHIPPING_LINE_ID");

                entity.Property(e => e.SocStatus).HasColumnName("SOC_STATUS");

                entity.Property(e => e.TerminalId)
                    .HasColumnName("TERMINAL_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.TerminalOperatorId)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.TradeTypeId).HasColumnName("TRADE_TYPE_ID");

                entity.Property(e => e.TransferId)
                    .HasColumnName("TRANSFER_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.TruckingCompanyId)
                    .HasColumnName("TRUCKING_COMPANY_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.UnhReference)
                    .HasColumnName("UNH_REFERENCE")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.VehicleNumber)
                    .HasColumnName("VEHICLE_NUMBER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.VesselId)
                    .HasColumnName("VESSEL_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.VesselName)
                    .HasColumnName("VESSEL_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.Vgm)
                    .IsRequired()
                    .HasColumnName("VGM")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.VoyageId).HasColumnName("VOYAGE_ID");

                entity.Property(e => e.VoyageReference)
                    .HasColumnName("VOYAGE_REFERENCE")
                    .HasColumnType("varchar(20)");
            });

            modelBuilder.Entity<EdiMessagingResponse>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("edi_messaging_response");

                entity.Property(e => e.DataId)
                    .HasColumnName("DATA_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.InsertDate)
                    .HasColumnName("INSERT_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.MessageType)
                    .HasColumnName("MESSAGE_TYPE")
                    .HasColumnType("int(1)");

                entity.Property(e => e.ResponseCode)
                    .HasColumnName("RESPONSE_CODE")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.ResponseDate)
                    .HasColumnName("RESPONSE_DATE")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.ResponseRefNumber)
                    .HasColumnName("RESPONSE_REF_NUMBER")
                    .HasColumnType("varchar(50)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.ResponseRefQualifier)
                    .HasColumnName("RESPONSE_REF_QUALIFIER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.ResponseSender)
                    .HasColumnName("RESPONSE_SENDER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.ResponseStatus)
                    .HasColumnName("RESPONSE_STATUS")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'1'");
            });

            modelBuilder.Entity<EdiMessagingVrs1001>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("edi_messaging_vrs_1.0.0.1");

                entity.Property(e => e.DataId)
                    .HasColumnName("DATA_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.AgentId).HasColumnName("AGENT_ID");

                entity.Property(e => e.BlNumber)
                    .HasColumnName("BL_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.BookingNumber)
                    .HasColumnName("BOOKING_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ConditionStatus).HasColumnName("CONDITION_STATUS");

                entity.Property(e => e.ContainerId).HasColumnName("CONTAINER_ID");

                entity.Property(e => e.ContainerNumber)
                    .HasColumnName("CONTAINER_NUMBER")
                    .HasColumnType("varchar(11)");

                entity.Property(e => e.DriverId)
                    .HasColumnName("DRIVER_ID")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.DriverName)
                    .HasColumnName("DRIVER_NAME")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.ExcelContainerId).HasColumnName("EXCEL_CONTAINER_ID");

                entity.Property(e => e.FullStatus).HasColumnName("FULL_STATUS");

                entity.Property(e => e.GateRecordDate)
                    .HasColumnName("GATE_RECORD_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GateRecordId)
                    .HasColumnName("GATE_RECORD_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.GateRecordTypeId).HasColumnName("GATE_RECORD_TYPE_ID");

                entity.Property(e => e.ImoNumber)
                    .HasColumnName("IMO_NUMBER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.InterchangeWbNumber)
                    .HasColumnName("INTERCHANGE_WB_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.IsoCode)
                    .HasColumnName("ISO_CODE")
                    .HasColumnType("varchar(5)");

                entity.Property(e => e.LastPort)
                    .HasColumnName("LAST_PORT")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("'0000-00-00 00:00:00'");

                entity.Property(e => e.MessageId)
                    .HasColumnName("MESSAGE_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.MessageType)
                    .HasColumnName("MESSAGE_TYPE")
                    .HasColumnType("int(11)");

                entity.Property(e => e.MsgReference)
                    .HasColumnName("MSG_REFERENCE")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.NextPort)
                    .HasColumnName("NEXT_PORT")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.Pod)
                    .HasColumnName("POD")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.Pol)
                    .HasColumnName("POL")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.Reference)
                    .HasColumnName("REFERENCE")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.SealNumber1)
                    .HasColumnName("SEAL_NUMBER_1")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.SealNumber2)
                    .HasColumnName("SEAL_NUMBER_2")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.SendDate)
                    .HasColumnName("SEND_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SendStatus)
                    .HasColumnName("SEND_STATUS")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.SessionContainerId)
                    .HasColumnName("SESSION_CONTAINER_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ShippingLineId).HasColumnName("SHIPPING_LINE_ID");

                entity.Property(e => e.SocStatus).HasColumnName("SOC_STATUS");

                entity.Property(e => e.TerminalId)
                    .HasColumnName("TERMINAL_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.TerminalOperatorId)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.TradeTypeId).HasColumnName("TRADE_TYPE_ID");

                entity.Property(e => e.TruckingCompanyId)
                    .HasColumnName("TRUCKING_COMPANY_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.VehicleNumber)
                    .HasColumnName("VEHICLE_NUMBER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.VesselId)
                    .HasColumnName("VESSEL_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.VesselName)
                    .HasColumnName("VESSEL_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.Vgm)
                    .IsRequired()
                    .HasColumnName("VGM")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.VoyageId).HasColumnName("VOYAGE_ID");

                entity.Property(e => e.VoyageReference)
                    .HasColumnName("VOYAGE_REFERENCE")
                    .HasColumnType("varchar(20)");
            });

            modelBuilder.Entity<EdiMessagingVrs1002>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("edi_messaging_vrs_1.0.0.2");

                entity.Property(e => e.DataId)
                    .HasColumnName("DATA_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.AgentId).HasColumnName("AGENT_ID");

                entity.Property(e => e.BlNumber)
                    .HasColumnName("BL_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.BookingNumber)
                    .HasColumnName("BOOKING_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ConditionStatus).HasColumnName("CONDITION_STATUS");

                entity.Property(e => e.ContainerId).HasColumnName("CONTAINER_ID");

                entity.Property(e => e.ContainerNumber)
                    .HasColumnName("CONTAINER_NUMBER")
                    .HasColumnType("varchar(11)");

                entity.Property(e => e.ControlReference)
                    .HasColumnName("CONTROL_REFERENCE")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.DepotId)
                    .HasColumnName("DEPOT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.DriverId)
                    .HasColumnName("DRIVER_ID")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.DriverName)
                    .HasColumnName("DRIVER_NAME")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.ExcelContainerId).HasColumnName("EXCEL_CONTAINER_ID");

                entity.Property(e => e.FullStatus).HasColumnName("FULL_STATUS");

                entity.Property(e => e.GateRecordDate)
                    .HasColumnName("GATE_RECORD_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GateRecordId)
                    .HasColumnName("GATE_RECORD_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.GateRecordTypeId).HasColumnName("GATE_RECORD_TYPE_ID");

                entity.Property(e => e.ImoNumber)
                    .HasColumnName("IMO_NUMBER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.InterchangeWbNumber)
                    .HasColumnName("INTERCHANGE_WB_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.IsoCode)
                    .HasColumnName("ISO_CODE")
                    .HasColumnType("varchar(5)");

                entity.Property(e => e.LastPort)
                    .HasColumnName("LAST_PORT")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("'0000-00-00 00:00:00'");

                entity.Property(e => e.MessageId)
                    .HasColumnName("MESSAGE_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.MessageType)
                    .HasColumnName("MESSAGE_TYPE")
                    .HasColumnType("int(11)");

                entity.Property(e => e.NextPort)
                    .HasColumnName("NEXT_PORT")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.Pod)
                    .HasColumnName("POD")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.Pol)
                    .HasColumnName("POL")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.RecipientId)
                    .HasColumnName("RECIPIENT_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.SealNumber1)
                    .HasColumnName("SEAL_NUMBER_1")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.SealNumber2)
                    .HasColumnName("SEAL_NUMBER_2")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.SendDate)
                    .HasColumnName("SEND_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SendStatus)
                    .HasColumnName("SEND_STATUS")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.SessionContainerId)
                    .HasColumnName("SESSION_CONTAINER_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ShippingLineId).HasColumnName("SHIPPING_LINE_ID");

                entity.Property(e => e.SocStatus).HasColumnName("SOC_STATUS");

                entity.Property(e => e.TerminalId)
                    .HasColumnName("TERMINAL_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.TerminalOperatorId)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.TradeTypeId).HasColumnName("TRADE_TYPE_ID");

                entity.Property(e => e.TruckingCompanyId)
                    .HasColumnName("TRUCKING_COMPANY_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.UnhReference)
                    .HasColumnName("UNH_REFERENCE")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.VehicleNumber)
                    .HasColumnName("VEHICLE_NUMBER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.VesselId)
                    .HasColumnName("VESSEL_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.VesselName)
                    .HasColumnName("VESSEL_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.Vgm)
                    .IsRequired()
                    .HasColumnName("VGM")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.VoyageId).HasColumnName("VOYAGE_ID");

                entity.Property(e => e.VoyageReference)
                    .HasColumnName("VOYAGE_REFERENCE")
                    .HasColumnType("varchar(20)");
            });

            modelBuilder.Entity<EdiTmsDepotTransfer>(entity =>
            {
                entity.HasKey(e => e.TransferId);

                entity.ToTable("edi_tms_depot_transfer");

                entity.HasIndex(e => e.CellId)
                    .HasName("CELL_ID");

                entity.HasIndex(e => e.DepotId)
                    .HasName("DEPOT_ID");

                entity.Property(e => e.TransferId).HasColumnName("TRANSFER_ID");

                entity.Property(e => e.CellId)
                    .HasColumnName("CELL_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DepotId).HasColumnName("DEPOT_ID");

                entity.Property(e => e.DepotStatus).HasColumnName("DEPOT_STATUS");

                entity.Property(e => e.GateInRecordId)
                    .HasColumnName("GATE_IN_RECORD_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.GateOutRecordId)
                    .HasColumnName("GATE_OUT_RECORD_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.MessageReference)
                    .HasColumnName("MESSAGE_REFERENCE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.SendDate)
                    .HasColumnName("SEND_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SendStatus)
                    .HasColumnName("SEND_STATUS")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.SessionContainerId).HasColumnName("SESSION_CONTAINER_ID");

                entity.Property(e => e.TransferDate)
                    .HasColumnName("TRANSFER_DATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<EdiTUserAccessLevel>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("edi_t_user_access_level");

                entity.HasIndex(e => e.DataId)
                    .HasName("DataID")
                    .IsUnique();

                entity.Property(e => e.DataId)
                    .HasColumnName("DataID")
                    .HasColumnType("int(5)");

                entity.Property(e => e.HdrId)
                    .HasColumnName("HdrID")
                    .HasColumnType("int(5)");

                entity.Property(e => e.IActivate)
                    .HasColumnName("iActivate")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.IAdd)
                    .HasColumnName("iAdd")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.IDelete)
                    .HasColumnName("iDelete")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.IEdit)
                    .HasColumnName("iEdit")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ILoad)
                    .HasColumnName("iLoad")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.IPrint)
                    .HasColumnName("iPrint")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.IReset)
                    .HasColumnName("iReset")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ISavePermision)
                    .HasColumnName("iSavePermision")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ISend)
                    .HasColumnName("iSend")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.SDescription)
                    .HasColumnName("sDescription")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<EdiTUserLevel>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("edi_t_user_level");

                entity.Property(e => e.DataId).HasColumnName("DataID");

                entity.Property(e => e.IStatus)
                    .HasColumnName("iStatus")
                    .HasColumnType("int(1)");

                entity.Property(e => e.SHdrDesc)
                    .HasColumnName("sHdrDesc")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.SType)
                    .HasColumnName("sType")
                    .HasColumnType("varchar(5)");
            });

            modelBuilder.Entity<EdiTUserlog>(entity =>
            {
                entity.HasKey(e => e.LogId);

                entity.ToTable("edi_t_userlog");

                entity.Property(e => e.LogId)
                    .HasColumnName("LogID")
                    .HasColumnType("mediumint unsigned");

                entity.Property(e => e.CompName).HasColumnType("varchar(50)");

                entity.Property(e => e.Login).HasColumnType("datetime");

                entity.Property(e => e.Logout).HasColumnType("datetime");

                entity.Property(e => e.Userid).HasColumnType("mediumint unsigned");
            });

            modelBuilder.Entity<EdiTUsers>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("edi_t_users");

                entity.Property(e => e.DataId)
                    .HasColumnName("DATA_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.AccessLevel)
                    .HasColumnName("ACCESS_LEVEL")
                    .HasColumnType("varchar(2000)");

                entity.Property(e => e.AccountStatus)
                    .HasColumnName("ACCOUNT_STATUS")
                    .HasColumnType("int(1)");

                entity.Property(e => e.ComputerName)
                    .HasColumnName("COMPUTER_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.EmailAddress)
                    .HasColumnName("EMAIL_ADDRESS")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.FullName)
                    .HasColumnName("FULL_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.HighAccLevel)
                    .HasColumnName("HIGH_ACC_LEVEL")
                    .HasColumnType("varchar(500)");

                entity.Property(e => e.LoggedDate)
                    .HasColumnName("LOGGED_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LoggedIn)
                    .HasColumnName("LOGGED_IN")
                    .HasColumnType("int(1)");

                entity.Property(e => e.Password)
                    .HasColumnName("PASSWORD")
                    .HasColumnType("text");

                entity.Property(e => e.PhoneNo)
                    .HasColumnName("PHONE_NO")
                    .HasColumnType("varchar(15)");

                entity.Property(e => e.SubAccessLevel)
                    .HasColumnName("SUB_ACCESS_LEVEL")
                    .HasColumnType("varchar(2000)");

                entity.Property(e => e.UserName)
                    .HasColumnName("USER_NAME")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<ReferenceCodeListData>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("reference_code_list_data");

                entity.HasIndex(e => e.DataId)
                    .HasName("PK_UniPassReferenceCodes_NEW_DATA_ID")
                    .IsUnique();

                entity.Property(e => e.DataId)
                    .HasColumnName("DATA_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.DataDescription)
                    .HasColumnName("DATA_DESCRIPTION")
                    .HasColumnType("varchar(500)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.GcnetCode)
                    .HasColumnName("GCNET_CODE")
                    .HasColumnType("varchar(15)");

                entity.Property(e => e.ListId)
                    .HasColumnName("LIST_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.UnipassCode)
                    .HasColumnName("UNIPASS_CODE")
                    .HasColumnType("varchar(150)");
            });

            modelBuilder.Entity<ReferenceCodeLists>(entity =>
            {
                entity.HasKey(e => e.ListId);

                entity.ToTable("reference_code_lists");

                entity.Property(e => e.ListId)
                    .HasColumnName("LIST_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ListName)
                    .HasColumnName("LIST_NAME")
                    .HasColumnType("varchar(100)");
            });

            modelBuilder.Entity<TCntisoc>(entity =>
            {
                entity.HasKey(e => e.CntIsoCode);

                entity.ToTable("t_cntisoc");

                entity.Property(e => e.CntIsoCode)
                    .HasColumnName("CNT_ISO_CODE")
                    .HasColumnType("varchar(8)");

                entity.Property(e => e.CntIsoDesc)
                    .HasColumnName("CNT_ISO_DESC")
                    .HasColumnType("varchar(30)");

                entity.Property(e => e.CntMslCode)
                    .HasColumnName("CNT_MSL_CODE")
                    .HasColumnType("varchar(30)");
            });

            modelBuilder.Entity<TFrtcnt>(entity =>
            {
                entity.HasKey(e => e.Containerid);

                entity.ToTable("t_frtcnt");

                entity.HasIndex(e => new { e.Containerno, e.DlvOrderNo, e.Rotation, e.Blnumber })
                    .HasName("UX_REC")
                    .IsUnique();

                entity.Property(e => e.Containerid)
                    .HasColumnName("CONTAINERID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Blnumber)
                    .HasColumnName("BLNUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Containerno)
                    .HasColumnName("CONTAINERNO")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.DischargeDate)
                    .HasColumnName("DISCHARGE_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.DlvOrderNo)
                    .HasColumnName("DLV_ORDER_NO")
                    .HasColumnType("char(19)");

                entity.Property(e => e.Dlvstatus)
                    .IsRequired()
                    .HasColumnName("DLVSTATUS")
                    .HasColumnType("varchar(2)")
                    .HasDefaultValueSql("'N'");

                entity.Property(e => e.Filename)
                    .HasColumnName("FILENAME")
                    .HasColumnType("varchar(30)");

                entity.Property(e => e.FullStatus)
                    .HasColumnName("FULL_STATUS")
                    .HasColumnType("tinyint(1)");

                entity.Property(e => e.ImdgCode)
                    .HasColumnName("IMDG_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.Isocode)
                    .HasColumnName("ISOCODE")
                    .HasColumnType("varchar(4)");

                entity.Property(e => e.Jobno)
                    .IsRequired()
                    .HasColumnName("JOBNO")
                    .HasColumnType("varchar(19)");

                entity.Property(e => e.OogStatus)
                    .HasColumnName("OOG_STATUS")
                    .HasColumnType("tinyint(1)");

                entity.Property(e => e.Rotation)
                    .HasColumnName("ROTATION")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ShipmentType)
                    .HasColumnName("SHIPMENT_TYPE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.TradeType)
                    .HasColumnName("TRADE_TYPE")
                    .HasColumnType("varchar(4)");
            });

            modelBuilder.Entity<TFrtdlv>(entity =>
            {
                entity.HasKey(e => e.DlvOrderNo);

                entity.ToTable("t_frtdlv");

                entity.HasIndex(e => e.Blnumber)
                    .HasName("NX_BL_NUMBER");

                entity.HasIndex(e => e.DlvOrderNo)
                    .HasName("UX_DLV_ORDER_NO")
                    .IsUnique();

                entity.Property(e => e.DlvOrderNo)
                    .HasColumnName("DLV_ORDER_NO")
                    .HasColumnType("varchar(19)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.BlnoVersion)
                    .HasColumnName("BLNoVersion")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Blnumber)
                    .HasColumnName("BLNUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Bltype)
                    .HasColumnName("BLType")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Boeno)
                    .HasColumnName("BOENO")
                    .HasColumnType("varchar(11)");

                entity.Property(e => e.Boestatus)
                    .HasColumnName("BOEStatus")
                    .HasColumnType("varchar(4)");

                entity.Property(e => e.Boever)
                    .HasColumnName("BOEVER")
                    .HasColumnType("varchar(4)");

                entity.Property(e => e.Carriercode)
                    .HasColumnName("CARRIERCODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.Cneeadd)
                    .HasColumnName("CNEEAdd")
                    .HasColumnType("varchar(300)");

                entity.Property(e => e.Cneecode)
                    .HasColumnName("CNEECode")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Cneename)
                    .HasColumnName("CNEEName")
                    .HasColumnType("varchar(300)");

                entity.Property(e => e.DecAddress).HasColumnType("varchar(300)");

                entity.Property(e => e.DecCode).HasColumnType("varchar(50)");

                entity.Property(e => e.DecName).HasColumnType("varchar(300)");

                entity.Property(e => e.Decdt)
                    .HasColumnName("DECDT")
                    .HasColumnType("timestamp");

                entity.Property(e => e.DelVersion).HasColumnType("int(10)");

                entity.Property(e => e.DlvApprStatus)
                    .HasColumnName("DLV_APPR_STATUS")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.DlvCompStatus)
                    .HasColumnName("DLV_COMP_STATUS")
                    .HasColumnType("varchar(1)");

                entity.Property(e => e.DlvContRelno)
                    .HasColumnName("DLV_CONT_RELNO")
                    .HasColumnType("int(10)");

                entity.Property(e => e.DlvExpDate)
                    .HasColumnName("DLV_EXP_DATE")
                    .HasColumnType("timestamp");

                entity.Property(e => e.DlvGdsLocCode)
                    .HasColumnName("DLV_GDS_LOC_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.DlvOrderDate)
                    .HasColumnName("DLV_ORDER_DATE")
                    .HasColumnType("timestamp");

                entity.Property(e => e.DlvProdDate)
                    .HasColumnName("DLV_PROD_DATE")
                    .HasColumnType("timestamp");

                entity.Property(e => e.DlvReadStatus)
                    .HasColumnName("DLV_READ_STATUS")
                    .HasColumnType("varchar(4)");

                entity.Property(e => e.DlvRecvDate)
                    .HasColumnName("DLV_RECV_DATE")
                    .HasColumnType("timestamp");

                entity.Property(e => e.DlvReleaseType)
                    .HasColumnName("DLV_ReleaseType")
                    .HasColumnType("varchar(4)");

                entity.Property(e => e.DlvRmk1)
                    .HasColumnName("DLV_RMK1")
                    .HasColumnType("varchar(200)");

                entity.Property(e => e.DlvRmk2)
                    .HasColumnName("DLV_RMK2")
                    .HasColumnType("varchar(200)");

                entity.Property(e => e.DlvRmk3)
                    .HasColumnName("DLV_RMK3")
                    .HasColumnType("varchar(200)");

                entity.Property(e => e.DlvRmk4)
                    .HasColumnName("DLV_RMK4")
                    .HasColumnType("varchar(200)");

                entity.Property(e => e.DlvRmk5)
                    .HasColumnName("DLV_RMK5")
                    .HasColumnType("varchar(200)");

                entity.Property(e => e.DlvSentDate)
                    .HasColumnName("DLV_SENT_DATE")
                    .HasColumnType("timestamp");

                entity.Property(e => e.DlvShpDate)
                    .HasColumnName("DLV_SHP_DATE")
                    .HasColumnType("timestamp");

                entity.Property(e => e.DlvTyp)
                    .HasColumnName("DLV_TYP")
                    .HasColumnType("varchar(4)");

                entity.Property(e => e.DlvUserId)
                    .HasColumnName("DLV_USER_ID")
                    .HasColumnType("varchar(8)");

                entity.Property(e => e.Docode)
                    .HasColumnName("DOCODE")
                    .HasColumnType("varchar(5)");

                entity.Property(e => e.Dostatus)
                    .HasColumnName("DOSTATUS")
                    .HasColumnType("varchar(5)");

                entity.Property(e => e.ExamStatus)
                    .HasColumnName("EXAM_STATUS")
                    .HasColumnType("varchar(4)");

                entity.Property(e => e.ExamUpd)
                    .HasColumnName("EXAM_UPD")
                    .HasColumnType("varchar(200)");

                entity.Property(e => e.Filename)
                    .HasColumnName("FILENAME")
                    .HasColumnType("varchar(30)");

                entity.Property(e => e.GoodsDesc).HasColumnType("text");

                entity.Property(e => e.ImpAddress).HasColumnType("varchar(300)");

                entity.Property(e => e.ImpCode).HasColumnType("varchar(50)");

                entity.Property(e => e.ImpName).HasColumnType("varchar(300)");

                entity.Property(e => e.Intctrlref)
                    .HasColumnName("INTCTRLREF")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.Isactive)
                    .HasColumnName("ISACTIVE")
                    .HasColumnType("varchar(4)");

                entity.Property(e => e.Jobno)
                    .IsRequired()
                    .HasColumnName("JOBNO")
                    .HasColumnType("varchar(19)");

                entity.Property(e => e.ManifestedQty).HasColumnType("int(10)");

                entity.Property(e => e.ManifestedWt).HasColumnType("decimal(40,3)");

                entity.Property(e => e.Marks).HasColumnType("text");

                entity.Property(e => e.Msgrefno)
                    .HasColumnName("MSGREFNO")
                    .HasColumnType("varchar(4)");

                entity.Property(e => e.NotifyPty).HasColumnType("varchar(200)");

                entity.Property(e => e.Pod)
                    .HasColumnName("POD")
                    .HasColumnType("varchar(5)");

                entity.Property(e => e.Prodt)
                    .HasColumnName("PRODT")
                    .HasColumnType("timestamp");

                entity.Property(e => e.RcvnPty).HasColumnType("varchar(200)");

                entity.Property(e => e.Regime)
                    .HasColumnName("REGIME")
                    .HasColumnType("varchar(4)");

                entity.Property(e => e.RotVersion).HasColumnType("int(10)");

                entity.Property(e => e.Rotation)
                    .HasColumnName("ROTATION")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.RotationDate).HasColumnType("timestamp");

                entity.Property(e => e.Voyage).HasColumnType("varchar(10)");

                entity.Property(e => e.Vsl)
                    .HasColumnName("VSL")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TGdsloc>(entity =>
            {
                entity.HasKey(e => e.GdsLocCode);

                entity.ToTable("t_gdsloc");

                entity.Property(e => e.GdsLocCode)
                    .HasColumnName("GDS_LOC_CODE")
                    .HasColumnType("varchar(5)");

                entity.Property(e => e.GdsLocAddr1)
                    .HasColumnName("GDS_LOC_ADDR1")
                    .HasColumnType("varchar(30)");

                entity.Property(e => e.GdsLocAddr2)
                    .HasColumnName("GDS_LOC_ADDR2")
                    .HasColumnType("varchar(30)");

                entity.Property(e => e.GdsLocName)
                    .HasColumnName("GDS_LOC_NAME")
                    .HasColumnType("varchar(45)");
            });

            modelBuilder.Entity<TMmcnt>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("t_mmcnt");

                entity.HasIndex(e => e.Blnumber)
                    .HasName("FX_BLNumber");

                entity.HasIndex(e => e.ContainerNo)
                    .HasName("FX_ContainerNo");

                entity.HasIndex(e => e.DataId)
                    .HasName("DataID")
                    .IsUnique();

                entity.Property(e => e.DataId)
                    .HasColumnName("DataID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.BlgrossWeight)
                    .HasColumnName("BLGrossWeight")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Blnumber)
                    .HasColumnName("BLNumber")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.CommonRefNum).HasColumnType("varchar(20)");

                entity.Property(e => e.ConsigneeAddress).HasColumnType("mediumtext");

                entity.Property(e => e.ConsigneeName).HasColumnType("varchar(8000)");

                entity.Property(e => e.ContainerNo).HasColumnType("varchar(50)");

                entity.Property(e => e.Festatus)
                    .HasColumnName("FEStatus")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.GoodDescription).HasColumnType("mediumtext");

                entity.Property(e => e.GrossWeight).HasColumnType("varchar(50)");

                entity.Property(e => e.Imdgcode)
                    .HasColumnName("IMDGCode")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.IsoCode).HasColumnType("varchar(50)");

                entity.Property(e => e.MasterBlnumber)
                    .HasColumnName("MasterBLNumber")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.NoOfVehicles)
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Pod).HasColumnType("varchar(50)");

                entity.Property(e => e.Pol).HasColumnType("varchar(50)");

                entity.Property(e => e.SealNumber).HasColumnType("varchar(50)");

                entity.Property(e => e.ShipmentType).HasColumnType("varchar(255)");

                entity.Property(e => e.ShipperName).HasColumnType("varchar(8000)");

                entity.Property(e => e.TareWeight).HasColumnType("varchar(50)");

                entity.Property(e => e.TradeType).HasColumnType("varchar(50)");

                entity.Property(e => e.Volume).HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TMmcntDuplicate>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("t_mmcnt_duplicate");

                entity.HasIndex(e => e.Blnumber)
                    .HasName("FX_BLNumber");

                entity.HasIndex(e => e.ContainerNo)
                    .HasName("FX_ContainerNo");

                entity.HasIndex(e => e.DataId)
                    .HasName("DataID")
                    .IsUnique();

                entity.Property(e => e.DataId)
                    .HasColumnName("DataID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.BlgrossWeight)
                    .HasColumnName("BLGrossWeight")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Blnumber)
                    .HasColumnName("BLNumber")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.CommonRefNum).HasColumnType("varchar(20)");

                entity.Property(e => e.ConsigneeAddress).HasColumnType("mediumtext");

                entity.Property(e => e.ConsigneeName).HasColumnType("varchar(8000)");

                entity.Property(e => e.ContainerNo).HasColumnType("varchar(50)");

                entity.Property(e => e.Festatus)
                    .HasColumnName("FEStatus")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.GoodDescription).HasColumnType("mediumtext");

                entity.Property(e => e.GrossWeight).HasColumnType("varchar(50)");

                entity.Property(e => e.Imdgcode)
                    .HasColumnName("IMDGCode")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.IsoCode).HasColumnType("varchar(50)");

                entity.Property(e => e.MasterBlnumber)
                    .HasColumnName("MasterBLNumber")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.NoOfVehicles)
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Pod).HasColumnType("varchar(50)");

                entity.Property(e => e.Pol).HasColumnType("varchar(50)");

                entity.Property(e => e.SealNumber).HasColumnType("varchar(50)");

                entity.Property(e => e.ShipmentType).HasColumnType("varchar(255)");

                entity.Property(e => e.ShipperName).HasColumnType("varchar(8000)");

                entity.Property(e => e.TareWeight).HasColumnType("varchar(50)");

                entity.Property(e => e.TradeType).HasColumnType("varchar(50)");

                entity.Property(e => e.Volume).HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TMmvsl>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("t_mmvsl");

                entity.HasIndex(e => e.CommonRefNum)
                    .HasName("ComRefNo_UX")
                    .IsUnique();

                entity.HasIndex(e => e.DataId)
                    .HasName("DataID")
                    .IsUnique();

                entity.Property(e => e.DataId)
                    .HasColumnName("DataID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.AgentName).HasColumnType("varchar(100)");

                entity.Property(e => e.Ata)
                    .HasColumnName("ATA")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.BerthRequest).HasColumnType("varchar(50)");

                entity.Property(e => e.CarrierCode).HasColumnType("varchar(50)");

                entity.Property(e => e.Cdd)
                    .HasColumnName("CDD")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.CommonRefNum)
                    .IsRequired()
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.CustOffCode).HasColumnType("varchar(50)");

                entity.Property(e => e.DocumentNumber).HasColumnType("varchar(50)");

                entity.Property(e => e.DocumentType).HasColumnType("varchar(50)");

                entity.Property(e => e.Eta)
                    .HasColumnName("ETA")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Etd)
                    .HasColumnName("ETD")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.FinalPort).HasColumnType("varchar(100)");

                entity.Property(e => e.InOutBoud).HasColumnType("varchar(50)");

                entity.Property(e => e.IssuedDate).HasColumnType("varchar(50)");

                entity.Property(e => e.MessageType).HasColumnType("varchar(50)");

                entity.Property(e => e.NextPort).HasColumnType("varchar(100)");

                entity.Property(e => e.Pod).HasColumnType("varchar(50)");

                entity.Property(e => e.Pol).HasColumnType("varchar(50)");

                entity.Property(e => e.ReadDate).HasColumnType("datetime");

                entity.Property(e => e.ReadStatus).HasColumnType("int(2)");

                entity.Property(e => e.ReceipientId)
                    .HasColumnName("ReceipientID")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.ReceivedDate).HasColumnType("datetime");

                entity.Property(e => e.RotationDate).HasColumnType("varchar(50)");

                entity.Property(e => e.RotationNo).HasColumnType("varchar(50)");

                entity.Property(e => e.SenderId)
                    .HasColumnName("SenderID")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.VesselName).HasColumnType("varchar(100)");

                entity.Property(e => e.VoyageNo).HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TMmvslDuplicate>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("t_mmvsl_duplicate");

                entity.Property(e => e.DataId)
                    .HasColumnName("DataID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.AgentName).HasColumnType("varchar(100)");

                entity.Property(e => e.Ata)
                    .HasColumnName("ATA")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.BerthRequest).HasColumnType("varchar(50)");

                entity.Property(e => e.CarrierCode).HasColumnType("varchar(50)");

                entity.Property(e => e.Cdd)
                    .HasColumnName("CDD")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.CommonRefNum)
                    .IsRequired()
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.CustOffCode).HasColumnType("varchar(50)");

                entity.Property(e => e.DocumentNumber).HasColumnType("varchar(50)");

                entity.Property(e => e.DocumentType).HasColumnType("varchar(50)");

                entity.Property(e => e.Eta)
                    .HasColumnName("ETA")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Etd)
                    .HasColumnName("ETD")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.FinalPort).HasColumnType("varchar(100)");

                entity.Property(e => e.InOutBoud).HasColumnType("varchar(50)");

                entity.Property(e => e.IssuedDate).HasColumnType("varchar(50)");

                entity.Property(e => e.MessageType).HasColumnType("varchar(50)");

                entity.Property(e => e.NextPort).HasColumnType("varchar(100)");

                entity.Property(e => e.Pod).HasColumnType("varchar(50)");

                entity.Property(e => e.Pol).HasColumnType("varchar(50)");

                entity.Property(e => e.ReadDate).HasColumnType("datetime");

                entity.Property(e => e.ReadStatus).HasColumnType("int(2)");

                entity.Property(e => e.ReceipientId)
                    .HasColumnName("ReceipientID")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.ReceivedDate).HasColumnType("datetime");

                entity.Property(e => e.RotationDate).HasColumnType("varchar(50)");

                entity.Property(e => e.RotationNo).HasColumnType("varchar(50)");

                entity.Property(e => e.SenderId)
                    .HasColumnName("SenderID")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.VesselName).HasColumnType("varchar(100)");

                entity.Property(e => e.VoyageNo).HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsAuditTrail>(entity =>
            {
                entity.HasKey(e => e.AuditId);

                entity.ToTable("tms_audit_trail");

                entity.Property(e => e.AuditId).HasColumnName("AUDIT_ID");

                entity.Property(e => e.AuditDate)
                    .HasColumnName("AUDIT_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ObjectDataAfter)
                    .HasColumnName("OBJECT_DATA_AFTER")
                    .HasColumnType("text");

                entity.Property(e => e.ObjectDataBefore)
                    .HasColumnName("OBJECT_DATA_BEFORE")
                    .HasColumnType("text");

                entity.Property(e => e.ObjectId).HasColumnName("OBJECT_ID");

                entity.Property(e => e.ObjectType)
                    .HasColumnName("OBJECT_TYPE")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.SessionId).HasColumnName("SESSION_ID");

                entity.Property(e => e.UpdateType)
                    .HasColumnName("UPDATE_TYPE")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsAuditTrailB4151020211345>(entity =>
            {
                entity.HasKey(e => e.AuditId);

                entity.ToTable("tms_audit_trail_b4_15102021_1345");

                entity.Property(e => e.AuditId).HasColumnName("AUDIT_ID");

                entity.Property(e => e.AuditDate)
                    .HasColumnName("AUDIT_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ObjectDataAfter)
                    .HasColumnName("OBJECT_DATA_AFTER")
                    .HasColumnType("text");

                entity.Property(e => e.ObjectDataBefore)
                    .HasColumnName("OBJECT_DATA_BEFORE")
                    .HasColumnType("text");

                entity.Property(e => e.ObjectId).HasColumnName("OBJECT_ID");

                entity.Property(e => e.ObjectType)
                    .HasColumnName("OBJECT_TYPE")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.SessionId).HasColumnName("SESSION_ID");

                entity.Property(e => e.UpdateType)
                    .HasColumnName("UPDATE_TYPE")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsBillingWaybillBls>(entity =>
            {
                entity.HasKey(e => e.WaybillBlId);

                entity.ToTable("tms_billing_waybill_bls");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("INVOICE_ID");

                entity.Property(e => e.WaybillBlId)
                    .HasColumnName("WAYBILL_BL_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.BlNumber)
                    .HasColumnName("BL_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DoNumber)
                    .HasColumnName("DO_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.InvoiceId).HasColumnName("INVOICE_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.WaybillId)
                    .HasColumnName("WAYBILL_ID")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TmsBillingWaybillNumbers>(entity =>
            {
                entity.HasKey(e => e.WaybillGroupId);

                entity.ToTable("tms_billing_waybill_numbers");

                entity.HasIndex(e => e.LocationCode)
                    .HasName("LOCATION_CODE");

                entity.Property(e => e.WaybillGroupId).HasColumnName("WAYBILL_GROUP_ID");

                entity.Property(e => e.LocationCode)
                    .HasColumnName("LOCATION_CODE")
                    .HasColumnType("varchar(3)");

                entity.Property(e => e.WaybillCount).HasColumnName("WAYBILL_COUNT");

                entity.Property(e => e.WaybillMonth).HasColumnName("WAYBILL_MONTH");

                entity.Property(e => e.WaybillYear).HasColumnName("WAYBILL_YEAR");
            });

            modelBuilder.Entity<TmsBillingWaybills>(entity =>
            {
                entity.HasKey(e => e.WaybillId);

                entity.ToTable("tms_billing_waybills");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("INVOICE_ID");

                entity.HasIndex(e => e.PlaceOfLoadingId)
                    .HasName("PLACE_OF_LOADING_ID");

                entity.HasIndex(e => e.TallyClerkId)
                    .HasName("TALLY_CLERK_ID");

                entity.HasIndex(e => e.WaybillNumber)
                    .HasName("WAYBILL_NUMBER");

                entity.Property(e => e.WaybillId).HasColumnName("WAYBILL_ID");

                entity.Property(e => e.AgentOperativeIdNo)
                    .HasColumnName("AGENT_OPERATIVE_ID_NO")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.AgentOperativeName)
                    .HasColumnName("AGENT_OPERATIVE_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.CreatedBy).HasColumnName("CREATED_BY");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.DateLoadingCompleted)
                    .HasColumnName("DATE_LOADING_COMPLETED")
                    .HasColumnType("datetime");

                entity.Property(e => e.DateLoadingStarted)
                    .HasColumnName("DATE_LOADING_STARTED")
                    .HasColumnType("datetime");

                entity.Property(e => e.DateVehicleExit)
                    .HasColumnName("DATE_VEHICLE_EXIT")
                    .HasColumnType("datetime");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DriverLicenseNumber)
                    .HasColumnName("DRIVER_LICENSE_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.DriverName)
                    .HasColumnName("DRIVER_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.InvoiceId).HasColumnName("INVOICE_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.MainWaybillId)
                    .HasColumnName("MAIN_WAYBILL_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PlaceOfDischargeId)
                    .HasColumnName("PLACE_OF_DISCHARGE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.PlaceOfLoadingId).HasColumnName("PLACE_OF_LOADING_ID");

                entity.Property(e => e.PostedBy).HasColumnName("POSTED_BY");

                entity.Property(e => e.PostedOn)
                    .HasColumnName("POSTED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.Remarks)
                    .HasColumnName("REMARKS")
                    .HasColumnType("text");

                entity.Property(e => e.TallyClerkId).HasColumnName("TALLY_CLERK_ID");

                entity.Property(e => e.VehicleRegistration)
                    .HasColumnName("VEHICLE_REGISTRATION")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.WaybillDate)
                    .HasColumnName("WAYBILL_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.WaybillNumber)
                    .HasColumnName("WAYBILL_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.WaybillStatus)
                    .HasColumnName("WAYBILL_STATUS")
                    .HasColumnType("int(11)");
            });

            modelBuilder.Entity<TmsCarparkHistory>(entity =>
            {
                entity.HasKey(e => e.HistoryId);

                entity.ToTable("tms_carpark_history");

                entity.Property(e => e.HistoryId)
                    .HasColumnName("HISTORY_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Action)
                    .HasColumnName("ACTION")
                    .HasColumnType("varchar(510)");

                entity.Property(e => e.ActionBy)
                    .HasColumnName("ACTION_BY")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.ActionDate)
                    .HasColumnName("ACTION_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ActionType)
                    .HasColumnName("ACTION_TYPE")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.BlNumber)
                    .HasColumnName("BL_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.CarparkOrderId)
                    .HasColumnName("CARPARK_ORDER_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.CarparkVehicleId).HasColumnName("CARPARK_VEHICLE_ID");

                entity.Property(e => e.ChassisNumber)
                    .HasColumnName("CHASSIS_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.KeyNumber)
                    .HasColumnName("KEY_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.SessionId)
                    .HasColumnName("SESSION_ID")
                    .HasColumnType("int(11)");
            });

            modelBuilder.Entity<TmsCarparkKeyNumbers>(entity =>
            {
                entity.HasKey(e => e.KeyGroupId);

                entity.ToTable("tms_carpark_key_numbers");

                entity.Property(e => e.KeyGroupId).HasColumnName("KEY_GROUP_ID");

                entity.Property(e => e.KeyCount).HasColumnName("KEY_COUNT");

                entity.Property(e => e.KeyMonth).HasColumnName("KEY_MONTH");

                entity.Property(e => e.KeyYear).HasColumnName("KEY_YEAR");
            });

            modelBuilder.Entity<TmsCarparkLocationCells>(entity =>
            {
                entity.HasKey(e => e.CellId);

                entity.ToTable("tms_carpark_location_cells");

                entity.HasIndex(e => e.CellColumn)
                    .HasName("CELL_COLUMN");

                entity.HasIndex(e => e.CellRow)
                    .HasName("CELL_ROW");

                entity.HasIndex(e => e.LocationId)
                    .HasName("STACK_ID");

                entity.HasIndex(e => e.VehicleId)
                    .HasName("CELL_TIER");

                entity.Property(e => e.CellId).HasColumnName("CELL_ID");

                entity.Property(e => e.CellColumn)
                    .HasColumnName("CELL_COLUMN")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CellRow)
                    .HasColumnName("CELL_ROW")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CellStatus).HasColumnName("CELL_STATUS");

                entity.Property(e => e.LocationId)
                    .HasColumnName("LOCATION_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.VehicleId)
                    .HasColumnName("VEHICLE_ID")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TmsCarparkLocations>(entity =>
            {
                entity.HasKey(e => e.LocationId);

                entity.ToTable("tms_carpark_locations");

                entity.HasIndex(e => e.DepotId)
                    .HasName("DEPOT_ID");

                entity.HasIndex(e => e.LocationCode)
                    .HasName("STACK_CODE");

                entity.Property(e => e.LocationId).HasColumnName("LOCATION_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DepotId).HasColumnName("DEPOT_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LocationCode)
                    .HasColumnName("LOCATION_CODE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.LocationColumns).HasColumnName("LOCATION_COLUMNS");

                entity.Property(e => e.LocationRows)
                    .HasColumnName("LOCATION_ROWS")
                    .HasColumnType("int(10)");

                entity.Property(e => e.LocationStatus).HasColumnName("LOCATION_STATUS");
            });

            modelBuilder.Entity<TmsCarparkOrders>(entity =>
            {
                entity.HasKey(e => e.CarparkOrderId);

                entity.ToTable("tms_carpark_orders");

                entity.Property(e => e.CarparkOrderId).HasColumnName("CARPARK_ORDER_ID");

                entity.Property(e => e.ActualQty)
                    .HasColumnName("ACTUAL_QTY")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ActualWt)
                    .HasColumnName("ACTUAL_WT")
                    .HasColumnType("decimal(15,2)")
                    .HasDefaultValueSql("'0.00'");

                entity.Property(e => e.ArrivalDate)
                    .HasColumnName("ARRIVAL_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.BlNumber)
                    .HasColumnName("BL_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.BoeNumber)
                    .HasColumnName("BOE_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ClearingAgentId)
                    .HasColumnName("CLEARING_AGENT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Consignee)
                    .HasColumnName("CONSIGNEE")
                    .HasColumnType("text");

                entity.Property(e => e.ContainerNumber)
                    .HasColumnName("CONTAINER_NUMBER")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.CreatedBy)
                    .HasColumnName("CREATED_BY")
                    .HasColumnType("int(10)");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.Declarant)
                    .HasColumnName("DECLARANT")
                    .HasColumnType("text");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DeliveryOrderDate)
                    .HasColumnName("DELIVERY_ORDER_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.DeliveryOrderExpiry)
                    .HasColumnName("DELIVERY_ORDER_EXPIRY")
                    .HasColumnType("datetime");

                entity.Property(e => e.DeliveryOrderNumber)
                    .HasColumnName("DELIVERY_ORDER_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.DeliveryOrderType)
                    .HasColumnName("DELIVERY_ORDER_TYPE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.DepartureDate)
                    .HasColumnName("DEPARTURE_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GoodsDescription)
                    .HasColumnName("GOODS_DESCRIPTION")
                    .HasColumnType("text");

                entity.Property(e => e.Importer)
                    .HasColumnName("IMPORTER")
                    .HasColumnType("text");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ManifestedQty)
                    .HasColumnName("MANIFESTED_QTY")
                    .HasColumnType("int(10)");

                entity.Property(e => e.ManifestedWt)
                    .HasColumnName("MANIFESTED_WT")
                    .HasColumnType("decimal(15,2)");

                entity.Property(e => e.Marks)
                    .HasColumnName("MARKS")
                    .HasColumnType("text");

                entity.Property(e => e.OrderStatus)
                    .HasColumnName("ORDER_STATUS")
                    .HasColumnType("int(10)");

                entity.Property(e => e.ReleaseInstructionId)
                    .HasColumnName("RELEASE_INSTRUCTION_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.RotationNumber)
                    .HasColumnName("ROTATION_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.VesselName)
                    .HasColumnName("VESSEL_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.VoyageNumber)
                    .HasColumnName("VOYAGE_NUMBER")
                    .HasColumnType("varchar(20)");
            });

            modelBuilder.Entity<TmsCarparkVcr>(entity =>
            {
                entity.HasKey(e => e.VcrId);

                entity.ToTable("tms_carpark_vcr");

                entity.Property(e => e.VcrId)
                    .HasColumnName("VCR_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.CarparkVehicleId)
                    .HasColumnName("CARPARK_VEHICLE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.CreatedBy)
                    .HasColumnName("CREATED_BY")
                    .HasColumnType("int(10)");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Remarks)
                    .HasColumnName("REMARKS")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.VcrNumber)
                    .HasColumnName("VCR_NUMBER")
                    .HasColumnType("varchar(20)");
            });

            modelBuilder.Entity<TmsCarparkVcrAccessories>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("tms_carpark_vcr_accessories");

                entity.Property(e => e.DataId)
                    .HasColumnName("DATA_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.AccessoryId)
                    .HasColumnName("ACCESSORY_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.CarparkVehicleId)
                    .HasColumnName("CARPARK_VEHICLE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.DamageId)
                    .HasColumnName("DAMAGE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)");

                entity.Property(e => e.Quantity)
                    .HasColumnName("QUANTITY")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Remarks)
                    .HasColumnName("REMARKS")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.SeverityId)
                    .HasColumnName("SEVERITY_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.VcrId)
                    .HasColumnName("VCR_ID")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TmsCarparkVcrInventory>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("tms_carpark_vcr_inventory");

                entity.Property(e => e.DataId)
                    .HasColumnName("DATA_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.CarparkVehicleId)
                    .HasColumnName("CARPARK_VEHICLE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.DamageId)
                    .HasColumnName("DAMAGE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)");

                entity.Property(e => e.InventoryId)
                    .HasColumnName("INVENTORY_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Remarks)
                    .HasColumnName("REMARKS")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.SeverityId)
                    .HasColumnName("SEVERITY_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.VcrId)
                    .HasColumnName("VCR_ID")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TmsCarparkVehicles>(entity =>
            {
                entity.HasKey(e => e.CarparkVehicleId);

                entity.ToTable("tms_carpark_vehicles");

                entity.HasIndex(e => e.ChassisNumber)
                    .HasName("UNIQUE_CHASIS")
                    .IsUnique();

                entity.HasIndex(e => e.KeyNumber)
                    .HasName("UNIQUIE_KEY_NUMBER")
                    .IsUnique();

                entity.Property(e => e.CarparkVehicleId).HasColumnName("CARPARK_VEHICLE_ID");

                entity.Property(e => e.Accidented)
                    .HasColumnName("ACCIDENTED")
                    .HasColumnType("int(1)");

                entity.Property(e => e.CarparkOrderId)
                    .HasColumnName("CARPARK_ORDER_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.ChassisNumber)
                    .HasColumnName("CHASSIS_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.CreatedBy)
                    .HasColumnName("CREATED_BY")
                    .HasColumnType("int(10)");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.DateIn)
                    .HasColumnName("DATE_IN")
                    .HasColumnType("datetime");

                entity.Property(e => e.DateOut)
                    .HasColumnName("DATE_OUT")
                    .HasColumnType("datetime");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DeliveryTypeId)
                    .HasColumnName("DELIVERY_TYPE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Drivable)
                    .HasColumnName("DRIVABLE")
                    .HasColumnType("int(1)");

                entity.Property(e => e.KeyNumber)
                    .HasColumnName("KEY_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LocationId)
                    .HasColumnName("LOCATION_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.LocationName)
                    .HasColumnName("LOCATION_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.PeDescription)
                    .HasColumnName("PE_DESCRIPTION")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.PeQuantity)
                    .HasColumnName("PE_QUANTITY")
                    .HasColumnType("int(10)");

                entity.Property(e => e.PeWeight)
                    .HasColumnName("PE_WEIGHT")
                    .HasColumnType("int(10)");

                entity.Property(e => e.RightHandDrive)
                    .HasColumnName("RIGHT_HAND_DRIVE")
                    .HasColumnType("int(1)");

                entity.Property(e => e.VcrNumber)
                    .HasColumnName("VCR_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.VehicleColor)
                    .HasColumnName("VEHICLE_COLOR")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.VehicleMake)
                    .HasColumnName("VEHICLE_MAKE")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.VehicleModel)
                    .HasColumnName("VEHICLE_MODEL")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.VehicleStatus)
                    .HasColumnName("VEHICLE_STATUS")
                    .HasColumnType("int(2)");

                entity.Property(e => e.VehicleTypeId)
                    .HasColumnName("VEHICLE_TYPE_ID")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TmsCfsTruckload>(entity =>
            {
                entity.HasKey(e => e.TruckloadId);

                entity.ToTable("tms_cfs_truckload");

                entity.HasIndex(e => e.PlaceOfLoadingId)
                    .HasName("PLACE_OF_LOADING_ID");

                entity.HasIndex(e => e.TallyClerkId)
                    .HasName("TALLY_CLERK_ID");

                entity.HasIndex(e => e.WarehouseOrderId)
                    .HasName("INVOICE_ID");

                entity.Property(e => e.TruckloadId).HasColumnName("TRUCKLOAD_ID");

                entity.Property(e => e.AgentOperativeIdNo)
                    .HasColumnName("AGENT_OPERATIVE_ID_NO")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.AgentOperativeName)
                    .HasColumnName("AGENT_OPERATIVE_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.CreatedBy).HasColumnName("CREATED_BY");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.DateLoadingCompleted)
                    .HasColumnName("DATE_LOADING_COMPLETED")
                    .HasColumnType("datetime");

                entity.Property(e => e.DateLoadingStarted)
                    .HasColumnName("DATE_LOADING_STARTED")
                    .HasColumnType("datetime");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DriverLicenseNumber)
                    .HasColumnName("DRIVER_LICENSE_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.DriverName)
                    .HasColumnName("DRIVER_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.PlaceOfDischargeId)
                    .HasColumnName("PLACE_OF_DISCHARGE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.PlaceOfLoadingId).HasColumnName("PLACE_OF_LOADING_ID");

                entity.Property(e => e.Remarks)
                    .HasColumnName("REMARKS")
                    .HasColumnType("text");

                entity.Property(e => e.TallyClerkId).HasColumnName("TALLY_CLERK_ID");

                entity.Property(e => e.ToScan)
                    .HasColumnName("TO_SCAN")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.TruckloadStatus)
                    .HasColumnName("TRUCKLOAD_STATUS")
                    .HasColumnType("int(11)");

                entity.Property(e => e.VehicleRegistration)
                    .HasColumnName("VEHICLE_REGISTRATION")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.WarehouseOrderId).HasColumnName("WAREHOUSE_ORDER_ID");
            });

            modelBuilder.Entity<TmsCharges>(entity =>
            {
                entity.HasKey(e => e.ChargeId);

                entity.ToTable("tms_charges");

                entity.HasIndex(e => e.ChargeCode)
                    .HasName("CHARGE_CODE");

                entity.HasIndex(e => e.ChargesSheetId)
                    .HasName("CHARGES_SHEET_ID");

                entity.HasIndex(e => e.ContainerSizeId)
                    .HasName("CONTAINER_SIZE_ID");

                entity.HasIndex(e => e.ContainerTypeId)
                    .HasName("CONTAINER_TYPE_ID");

                entity.HasIndex(e => e.DeliveryModeId)
                    .HasName("DELIVERY_MODE_ID");

                entity.HasIndex(e => e.ImdgCodeId)
                    .HasName("IMDG_CODE_ID");

                entity.HasIndex(e => e.TradeTypeId)
                    .HasName("TRADE_TYPE_ID");

                entity.Property(e => e.ChargeId).HasColumnName("CHARGE_ID");

                entity.Property(e => e.ChargeCode)
                    .IsRequired()
                    .HasColumnName("CHARGE_CODE")
                    .HasColumnType("varchar(25)");

                entity.Property(e => e.ChargeRateContainer)
                    .HasColumnName("CHARGE_RATE_CONTAINER")
                    .HasColumnType("decimal(15,2)");

                entity.Property(e => e.ChargeRateTons)
                    .HasColumnName("CHARGE_RATE_TONS")
                    .HasColumnType("decimal(15,2)");

                entity.Property(e => e.ChargesDefinitionId)
                    .HasColumnName("CHARGES_DEFINITION_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ChargesSheetId).HasColumnName("CHARGES_SHEET_ID");

                entity.Property(e => e.ContainerSizeId)
                    .HasColumnName("CONTAINER_SIZE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ContainerTypeId)
                    .HasColumnName("CONTAINER_TYPE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CurrencyId)
                    .HasColumnName("CURRENCY_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DeliveryModeId)
                    .HasColumnName("DELIVERY_MODE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.FeStatus)
                    .HasColumnName("FE_STATUS")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ImdgCodeId)
                    .HasColumnName("IMDG_CODE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.OogStatus)
                    .HasColumnName("OOG_STATUS")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PercentageDone)
                    .HasColumnName("PERCENTAGE_DONE")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.SunAccountCode)
                    .IsRequired()
                    .HasColumnName("SUN_ACCOUNT_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.TradeTypeId)
                    .HasColumnName("TRADE_TYPE_ID")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TmsChargesCopy>(entity =>
            {
                entity.HasKey(e => e.ChargeId);

                entity.ToTable("tms_charges_copy");

                entity.HasIndex(e => e.ChargeCode)
                    .HasName("CHARGE_CODE");

                entity.HasIndex(e => e.ChargesSheetId)
                    .HasName("CHARGES_SHEET_ID");

                entity.HasIndex(e => e.ContainerSizeId)
                    .HasName("CONTAINER_SIZE_ID");

                entity.HasIndex(e => e.ContainerTypeId)
                    .HasName("CONTAINER_TYPE_ID");

                entity.HasIndex(e => e.DeliveryModeId)
                    .HasName("DELIVERY_MODE_ID");

                entity.HasIndex(e => e.ImdgCodeId)
                    .HasName("IMDG_CODE_ID");

                entity.HasIndex(e => e.TradeTypeId)
                    .HasName("TRADE_TYPE_ID");

                entity.Property(e => e.ChargeId).HasColumnName("CHARGE_ID");

                entity.Property(e => e.ChargeCode)
                    .IsRequired()
                    .HasColumnName("CHARGE_CODE")
                    .HasColumnType("varchar(25)");

                entity.Property(e => e.ChargeRateContainer)
                    .HasColumnName("CHARGE_RATE_CONTAINER")
                    .HasColumnType("decimal(15,2)");

                entity.Property(e => e.ChargeRateTons)
                    .HasColumnName("CHARGE_RATE_TONS")
                    .HasColumnType("decimal(15,2)");

                entity.Property(e => e.ChargesDefinitionId)
                    .HasColumnName("CHARGES_DEFINITION_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ChargesSheetId).HasColumnName("CHARGES_SHEET_ID");

                entity.Property(e => e.ContainerSizeId)
                    .HasColumnName("CONTAINER_SIZE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ContainerTypeId)
                    .HasColumnName("CONTAINER_TYPE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CurrencyId)
                    .HasColumnName("CURRENCY_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DeliveryModeId)
                    .HasColumnName("DELIVERY_MODE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.FeStatus)
                    .HasColumnName("FE_STATUS")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ImdgCodeId)
                    .HasColumnName("IMDG_CODE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.OogStatus)
                    .HasColumnName("OOG_STATUS")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PercentageDone)
                    .HasColumnName("PERCENTAGE_DONE")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.SunAccountCode)
                    .IsRequired()
                    .HasColumnName("SUN_ACCOUNT_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.TradeTypeId)
                    .HasColumnName("TRADE_TYPE_ID")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TmsChargesDefinition>(entity =>
            {
                entity.HasKey(e => e.ChargesDefinitionId);

                entity.ToTable("tms_charges_definition");

                entity.Property(e => e.ChargesDefinitionId)
                    .HasColumnName("CHARGES_DEFINITION_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ChargeType)
                    .IsRequired()
                    .HasColumnName("CHARGE_TYPE")
                    .HasColumnType("varchar(50)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ChargesDefinitionName)
                    .IsRequired()
                    .HasColumnName("CHARGES_DEFINITION_NAME")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.ChargesSheetId)
                    .HasColumnName("CHARGES_SHEET_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ContainerSize)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ContainerType)
                    .HasColumnName("CONTAINER_TYPE")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DeliveryType)
                    .HasColumnName("DELIVERY_TYPE")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.FeStatus)
                    .HasColumnName("FE_STATUS")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Imdg)
                    .HasColumnName("IMDG")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("timestamp")
                    .HasDefaultValueSql("'CURRENT_TIMESTAMP'");

                entity.Property(e => e.Oog)
                    .HasColumnName("OOG")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PercentageDone)
                    .HasColumnName("PERCENTAGE_DONE")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.TradeType)
                    .HasColumnName("TRADE_TYPE")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TmsChargesElectricity>(entity =>
            {
                entity.HasKey(e => e.ChargeId);

                entity.ToTable("tms_charges_electricity");

                entity.HasIndex(e => e.ChargeCode)
                    .HasName("CHARGE_CODE");

                entity.HasIndex(e => e.ChargesSheetId)
                    .HasName("CHARGES_SHEET_ID");

                entity.Property(e => e.ChargeId).HasColumnName("CHARGE_ID");

                entity.Property(e => e.ChargeCode)
                    .IsRequired()
                    .HasColumnName("CHARGE_CODE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ChargeRateContainer)
                    .HasColumnName("CHARGE_RATE_CONTAINER")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.ChargeRateTons)
                    .HasColumnName("CHARGE_RATE_TONS")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.ChargeUnit)
                    .IsRequired()
                    .HasColumnName("CHARGE_UNIT")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.ChargesSheetId).HasColumnName("CHARGES_SHEET_ID");

                entity.Property(e => e.ContainerSizeId)
                    .HasColumnName("CONTAINER_SIZE_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.CurrencyId)
                    .HasColumnName("CURRENCY_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SunAccountCode)
                    .IsRequired()
                    .HasColumnName("SUN_ACCOUNT_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.TradeTypeId)
                    .HasColumnName("TRADE_TYPE_ID")
                    .HasColumnType("int(11)");
            });

            modelBuilder.Entity<TmsChargesHaulage>(entity =>
            {
                entity.HasKey(e => e.ChargeId);

                entity.ToTable("tms_charges_haulage");

                entity.HasIndex(e => e.ChargeCode)
                    .HasName("CHARGE_CODE");

                entity.HasIndex(e => e.ChargeItem)
                    .HasName("CHARGE_DESCRIPTION");

                entity.HasIndex(e => e.ChargesSheetId)
                    .HasName("CHARGES_SHEET_ID");

                entity.Property(e => e.ChargeId).HasColumnName("CHARGE_ID");

                entity.Property(e => e.ChargeCode)
                    .IsRequired()
                    .HasColumnName("CHARGE_CODE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ChargeItem)
                    .IsRequired()
                    .HasColumnName("CHARGE_ITEM")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ChargeItemSize)
                    .IsRequired()
                    .HasColumnName("CHARGE_ITEM_SIZE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.ChargeRateContainer)
                    .HasColumnName("CHARGE_RATE_CONTAINER")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.ChargeRateTons)
                    .HasColumnName("CHARGE_RATE_TONS")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.ChargesSheetId).HasColumnName("CHARGES_SHEET_ID");

                entity.Property(e => e.ClientId)
                    .HasColumnName("CLIENT_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CurrencyId)
                    .HasColumnName("CURRENCY_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.PodId)
                    .HasColumnName("POD_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PolId)
                    .HasColumnName("POL_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.SunAccountCode)
                    .HasColumnName("SUN_ACCOUNT_CODE")
                    .HasColumnType("varchar(10)");
            });

            modelBuilder.Entity<TmsChargesOther>(entity =>
            {
                entity.HasKey(e => e.ChargeId);

                entity.ToTable("tms_charges_other");

                entity.HasIndex(e => e.ChargeCode)
                    .HasName("CHARGE_CODE");

                entity.HasIndex(e => e.ChargeDescription)
                    .HasName("CHARGE_DESCRIPTION");

                entity.HasIndex(e => e.ChargesSheetId)
                    .HasName("CHARGES_SHEET_ID");

                entity.Property(e => e.ChargeId).HasColumnName("CHARGE_ID");

                entity.Property(e => e.ChargeCode)
                    .IsRequired()
                    .HasColumnName("CHARGE_CODE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ChargeDescription)
                    .IsRequired()
                    .HasColumnName("CHARGE_DESCRIPTION")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.ChargeRateContainer)
                    .HasColumnName("CHARGE_RATE_CONTAINER")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.ChargeRateTons)
                    .HasColumnName("CHARGE_RATE_TONS")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.ChargeUnit)
                    .IsRequired()
                    .HasColumnName("CHARGE_UNIT")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.ChargesSheetId).HasColumnName("CHARGES_SHEET_ID");

                entity.Property(e => e.CurrencyId)
                    .HasColumnName("CURRENCY_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.IsDelay)
                    .HasColumnName("IS_DELAY")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SunAccountCode)
                    .IsRequired()
                    .HasColumnName("SUN_ACCOUNT_CODE")
                    .HasColumnType("varchar(10)");
            });

            modelBuilder.Entity<TmsChargesRent>(entity =>
            {
                entity.HasKey(e => e.ChargeId);

                entity.ToTable("tms_charges_rent");

                entity.HasIndex(e => e.ChargeCode)
                    .HasName("CHARGE_CODE");

                entity.HasIndex(e => e.ChargesSheetId)
                    .HasName("CHARGES_SHEET_ID");

                entity.HasIndex(e => e.ContainerSizeId)
                    .HasName("CONTAINER_SIZE_ID");

                entity.HasIndex(e => e.TradeTypeId)
                    .HasName("TRADE_TYPE_ID");

                entity.Property(e => e.ChargeId).HasColumnName("CHARGE_ID");

                entity.Property(e => e.ChargeCode)
                    .IsRequired()
                    .HasColumnName("CHARGE_CODE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ChargesSheetId).HasColumnName("CHARGES_SHEET_ID");

                entity.Property(e => e.ContainerSizeId).HasColumnName("CONTAINER_SIZE_ID");

                entity.Property(e => e.CurrencyId)
                    .HasColumnName("CURRENCY_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ImdgCodeId)
                    .HasColumnName("IMDG_CODE_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'85'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.RentDays1Container)
                    .HasColumnName("RENT_DAYS_1_CONTAINER")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.RentDays1Tons)
                    .HasColumnName("RENT_DAYS_1_TONS")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.RentDays2Container)
                    .HasColumnName("RENT_DAYS_2_CONTAINER")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.RentDays2Tons)
                    .HasColumnName("RENT_DAYS_2_TONS")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.RentDays3Container)
                    .HasColumnName("RENT_DAYS_3_CONTAINER")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.RentDays3Tons)
                    .HasColumnName("RENT_DAYS_3_TONS")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.RentFreeDays)
                    .HasColumnName("RENT_FREE_DAYS")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.SunAccountCode)
                    .IsRequired()
                    .HasColumnName("SUN_ACCOUNT_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.TradeTypeId).HasColumnName("TRADE_TYPE_ID");
            });

            modelBuilder.Entity<TmsChargesSheets>(entity =>
            {
                entity.HasKey(e => e.ChargesSheetId);

                entity.ToTable("tms_charges_sheets");

                entity.HasIndex(e => e.ChargesSheetName)
                    .HasName("CHARGES_SHEET_NAME");

                entity.Property(e => e.ChargesSheetId).HasColumnName("CHARGES_SHEET_ID");

                entity.Property(e => e.ChargesSheetName)
                    .IsRequired()
                    .HasColumnName("CHARGES_SHEET_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.SheetEndDate)
                    .HasColumnName("SHEET_END_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SheetStartDate)
                    .HasColumnName("SHEET_START_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SheetStatus).HasColumnName("SHEET_STATUS");
            });

            modelBuilder.Entity<TmsChargesWarehouse>(entity =>
            {
                entity.HasKey(e => e.ChargeId);

                entity.ToTable("tms_charges_warehouse");

                entity.HasIndex(e => e.CargoType)
                    .HasName("CONTAINER_SIZE_ID");

                entity.HasIndex(e => e.ChargeCode)
                    .HasName("CHARGE_CODE");

                entity.HasIndex(e => e.ChargesSheetId)
                    .HasName("CHARGES_SHEET_ID");

                entity.HasIndex(e => e.VehicleType)
                    .HasName("TRADE_TYPE_ID");

                entity.Property(e => e.ChargeId).HasColumnName("CHARGE_ID");

                entity.Property(e => e.CargoType)
                    .IsRequired()
                    .HasColumnName("CARGO_TYPE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.ChargeCode)
                    .IsRequired()
                    .HasColumnName("CHARGE_CODE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ChargesSheetId).HasColumnName("CHARGES_SHEET_ID");

                entity.Property(e => e.CurrencyId)
                    .HasColumnName("CURRENCY_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.RentDays1Tons)
                    .HasColumnName("RENT_DAYS_1_TONS")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.RentDays2Tons)
                    .HasColumnName("RENT_DAYS_2_TONS")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.RentDays3Tons)
                    .HasColumnName("RENT_DAYS_3_TONS")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.RentFreeDays)
                    .HasColumnName("RENT_FREE_DAYS")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.SunAccountCode)
                    .IsRequired()
                    .HasColumnName("SUN_ACCOUNT_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.TradeTypeId)
                    .HasColumnName("TRADE_TYPE_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.VehicleType)
                    .IsRequired()
                    .HasColumnName("VEHICLE_TYPE")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsClearingAgentContacts>(entity =>
            {
                entity.HasKey(e => e.ContactId);

                entity.ToTable("tms_clearing_agent_contacts");

                entity.HasIndex(e => e.ClearingAgentId)
                    .HasName("CLEARING_AGENT_ID");

                entity.Property(e => e.ContactId).HasColumnName("CONTACT_ID");

                entity.Property(e => e.ClearingAgentId).HasColumnName("CLEARING_AGENT_ID");

                entity.Property(e => e.ContactName)
                    .HasColumnName("CONTACT_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.Designation)
                    .HasColumnName("DESIGNATION")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Email)
                    .HasColumnName("EMAIL")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Extension)
                    .HasColumnName("EXTENSION")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Mobile)
                    .HasColumnName("MOBILE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Telephone)
                    .HasColumnName("TELEPHONE")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsClearingAgentNotes>(entity =>
            {
                entity.HasKey(e => e.NoteId);

                entity.ToTable("tms_clearing_agent_notes");

                entity.HasIndex(e => e.ClearingAgentId)
                    .HasName("CLEARING_AGENT_ID");

                entity.HasIndex(e => e.NoteAuthorId)
                    .HasName("NOTE_AUTHOR_ID");

                entity.Property(e => e.NoteId).HasColumnName("NOTE_ID");

                entity.Property(e => e.ClearingAgentId).HasColumnName("CLEARING_AGENT_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.NoteAuthorId).HasColumnName("NOTE_AUTHOR_ID");

                entity.Property(e => e.NoteDate)
                    .HasColumnName("NOTE_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.NoteText)
                    .HasColumnName("NOTE_TEXT")
                    .HasColumnType("text");
            });

            modelBuilder.Entity<TmsClearingAgents>(entity =>
            {
                entity.HasKey(e => e.ClearingAgentId);

                entity.ToTable("tms_clearing_agents");

                entity.HasIndex(e => e.ClearingAgentCode)
                    .HasName("CLEARING_AGENT_CODE")
                    .IsUnique();

                entity.HasIndex(e => e.ClearingAgentName)
                    .HasName("CLEARING_AGENT_NAME");

                entity.Property(e => e.ClearingAgentId).HasColumnName("CLEARING_AGENT_ID");

                entity.Property(e => e.AddressLine1)
                    .HasColumnName("ADDRESS_LINE_1")
                    .HasColumnType("varchar(250)");

                entity.Property(e => e.AddressLine2)
                    .HasColumnName("ADDRESS_LINE_2")
                    .HasColumnType("varchar(150)");

                entity.Property(e => e.AddressLine3)
                    .HasColumnName("ADDRESS_LINE_3")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.ClearingAgentCode)
                    .HasColumnName("CLEARING_AGENT_CODE")
                    .HasColumnType("varchar(15)");

                entity.Property(e => e.ClearingAgentName)
                    .HasColumnName("CLEARING_AGENT_NAME")
                    .HasColumnType("varchar(150)");

                entity.Property(e => e.ClearingAgentStatus).HasColumnName("CLEARING_AGENT_STATUS");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.Email)
                    .HasColumnName("EMAIL")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.Fax)
                    .HasColumnName("FAX")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Telephone)
                    .HasColumnName("TELEPHONE")
                    .HasColumnType("varchar(80)");
            });

            modelBuilder.Entity<TmsContainerHistory>(entity =>
            {
                entity.HasKey(e => e.HistoryId);

                entity.ToTable("tms_container_history");

                entity.HasIndex(e => e.ContainerNumber)
                    .HasName("FX_ContainerNo");

                entity.HasIndex(e => e.HistoryId)
                    .HasName("ux_history_id")
                    .IsUnique();

                entity.Property(e => e.HistoryId)
                    .HasColumnName("HISTORY_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Action)
                    .HasColumnName("ACTION")
                    .HasColumnType("varchar(510)");

                entity.Property(e => e.ActionBy)
                    .HasColumnName("ACTION_BY")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.ActionDate)
                    .HasColumnName("ACTION_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ActionType)
                    .HasColumnName("ACTION_TYPE")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.ContainerId)
                    .HasColumnName("CONTAINER_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ContainerNumber)
                    .HasColumnName("CONTAINER_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.SessionContainerId).HasColumnName("SESSION_CONTAINER_ID");

                entity.Property(e => e.SessionId)
                    .HasColumnName("SESSION_ID")
                    .HasColumnType("int(11)");
            });

            modelBuilder.Entity<TmsContainerReposition>(entity =>
            {
                entity.HasKey(e => e.RecordId);

                entity.ToTable("tms_container_reposition");

                entity.HasIndex(e => e.NewCellId)
                    .HasName("NEW_CELL_ID");

                entity.HasIndex(e => e.PreviousCellId)
                    .HasName("PREVIOUS_CELL_ID");

                entity.HasIndex(e => e.SessionContainerId)
                    .HasName("SESSION_CONTAINER_ID");

                entity.Property(e => e.RecordId).HasColumnName("RECORD_ID");

                entity.Property(e => e.ActivityDate)
                    .HasColumnName("ACTIVITY_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.NewCellId).HasColumnName("NEW_CELL_ID");

                entity.Property(e => e.PreviousCellId).HasColumnName("PREVIOUS_CELL_ID");

                entity.Property(e => e.RecordDate)
                    .HasColumnName("RECORD_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionContainerId).HasColumnName("SESSION_CONTAINER_ID");
            });

            modelBuilder.Entity<TmsContainers>(entity =>
            {
                entity.HasKey(e => e.ContainerId);

                entity.ToTable("tms_containers");

                entity.HasIndex(e => e.ContainerNumber)
                    .HasName("CONTAINER_NUMBER")
                    .IsUnique();

                entity.HasIndex(e => e.ContainerSizeId)
                    .HasName("CONTAINER_SIZE_ID");

                entity.HasIndex(e => e.ContainerTypeId)
                    .HasName("CONTAINER_TYPE_ID");

                entity.Property(e => e.ContainerId).HasColumnName("CONTAINER_ID");

                entity.Property(e => e.ContainerNumber)
                    .HasColumnName("CONTAINER_NUMBER")
                    .HasColumnType("varchar(11)");

                entity.Property(e => e.ContainerSizeId).HasColumnName("CONTAINER_SIZE_ID");

                entity.Property(e => e.ContainerTypeId).HasColumnName("CONTAINER_TYPE_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SocStatus).HasColumnName("SOC_STATUS");
            });

            modelBuilder.Entity<TmsContainerSchedule>(entity =>
            {
                entity.HasKey(e => e.ScheduleId);

                entity.ToTable("tms_container_schedule");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("UX_INVOICE_ID");

                entity.HasIndex(e => e.ScheduleDate)
                    .HasName("NX_SCHEDULE_DATE");

                entity.HasIndex(e => e.SessionContainerId)
                    .HasName("UX_SESSION_CONTAINER_ID")
                    .IsUnique();

                entity.Property(e => e.ScheduleId)
                    .HasColumnName("SCHEDULE_ID")
                    .HasColumnType("bigint(20)");

                entity.Property(e => e.BlNumber)
                    .HasColumnName("BL_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.BoeNumber)
                    .HasColumnName("BOE_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.ClearingAgent)
                    .HasColumnName("CLEARING_AGENT")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.ClearingAgentId)
                    .HasColumnName("CLEARING_AGENT_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ContainerNumber)
                    .HasColumnName("CONTAINER_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ContainerPosition)
                    .HasColumnName("CONTAINER_POSITION")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ContainerSize)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.FeStatus)
                    .HasColumnName("FE_STATUS")
                    .HasColumnType("int(1)");

                entity.Property(e => e.GdsLocation)
                    .HasColumnName("GDS_LOCATION")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.GoodsDescription)
                    .HasColumnName("GOODS_DESCRIPTION")
                    .HasColumnType("text");

                entity.Property(e => e.InvoiceId)
                    .HasColumnName("INVOICE_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.InvoiceNumber)
                    .HasColumnName("INVOICE_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.IsoCode)
                    .HasColumnName("ISO_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.PaymentDate)
                    .HasColumnName("PAYMENT_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ReleaseInstruction)
                    .HasColumnName("RELEASE_INSTRUCTION")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.RequestedDate)
                    .HasColumnName("REQUESTED_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.RiskLevel)
                    .HasColumnName("RISK_LEVEL")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ScheduleDate)
                    .HasColumnName("SCHEDULE_DATE")
                    .HasColumnType("date");

                entity.Property(e => e.ScheduleStatus)
                    .HasColumnName("SCHEDULE_STATUS")
                    .HasColumnType("int(1)");

                entity.Property(e => e.ScheduleTime)
                    .HasColumnName("SCHEDULE_TIME")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.SessionContainerId)
                    .HasColumnName("SESSION_CONTAINER_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ShipmentType)
                    .HasColumnName("SHIPMENT_TYPE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.StackingArea)
                    .HasColumnName("STACKING_AREA")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.TradeType)
                    .HasColumnName("TRADE_TYPE")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsContainerScheduleHistory>(entity =>
            {
                entity.HasKey(e => e.ScheduleId);

                entity.ToTable("tms_container_schedule_history");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("NX_INVOICE_ID");

                entity.HasIndex(e => e.ScheduleDate)
                    .HasName("NX_SECHDULDE_DATE");

                entity.HasIndex(e => e.SessionContainerId)
                    .HasName("UX_SESSION_CONTAINER_ID");

                entity.Property(e => e.ScheduleId)
                    .HasColumnName("SCHEDULE_ID")
                    .HasColumnType("bigint(20)");

                entity.Property(e => e.BlNumber)
                    .HasColumnName("BL_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.BoeNumber)
                    .HasColumnName("BOE_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.ClearingAgent)
                    .HasColumnName("CLEARING_AGENT")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.ClearingAgentId)
                    .HasColumnName("CLEARING_AGENT_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ContainerNumber)
                    .HasColumnName("CONTAINER_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ContainerPosition)
                    .HasColumnName("CONTAINER_POSITION")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ContainerSize)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.FeStatus)
                    .HasColumnName("FE_STATUS")
                    .HasColumnType("int(1)");

                entity.Property(e => e.GdsLocation)
                    .HasColumnName("GDS_LOCATION")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.GoodsDescription)
                    .HasColumnName("GOODS_DESCRIPTION")
                    .HasColumnType("text");

                entity.Property(e => e.InvoiceId)
                    .HasColumnName("INVOICE_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.InvoiceNumber)
                    .HasColumnName("INVOICE_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.IsoCode)
                    .HasColumnName("ISO_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.PaymentDate)
                    .HasColumnName("PAYMENT_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ReleaseInstruction)
                    .HasColumnName("RELEASE_INSTRUCTION")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.RequestedDate)
                    .HasColumnName("REQUESTED_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.RiskLevel)
                    .HasColumnName("RISK_LEVEL")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ScheduleDate)
                    .HasColumnName("SCHEDULE_DATE")
                    .HasColumnType("date");

                entity.Property(e => e.ScheduleStatus)
                    .HasColumnName("SCHEDULE_STATUS")
                    .HasColumnType("int(1)");

                entity.Property(e => e.ScheduleTime)
                    .HasColumnName("SCHEDULE_TIME")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.SessionContainerId)
                    .HasColumnName("SESSION_CONTAINER_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ShipmentType)
                    .HasColumnName("SHIPMENT_TYPE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.StackingArea)
                    .HasColumnName("STACKING_AREA")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.TradeType)
                    .HasColumnName("TRADE_TYPE")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsCustomerContacts>(entity =>
            {
                entity.HasKey(e => e.ContactId);

                entity.ToTable("tms_customer_contacts");

                entity.HasIndex(e => e.CustomerId)
                    .HasName("CUSTOMER_ID");

                entity.Property(e => e.ContactId).HasColumnName("CONTACT_ID");

                entity.Property(e => e.ContactName)
                    .HasColumnName("CONTACT_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.CustomerId).HasColumnName("CUSTOMER_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.Designation)
                    .HasColumnName("DESIGNATION")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Email)
                    .HasColumnName("EMAIL")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Extension)
                    .HasColumnName("EXTENSION")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Mobile)
                    .HasColumnName("MOBILE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Telephone)
                    .HasColumnName("TELEPHONE")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsCustomerNotes>(entity =>
            {
                entity.HasKey(e => e.NoteId);

                entity.ToTable("tms_customer_notes");

                entity.HasIndex(e => e.CustomerId)
                    .HasName("CUSTOMER_ID");

                entity.HasIndex(e => e.NoteAuthorId)
                    .HasName("NOTE_AUTHOR_ID");

                entity.Property(e => e.NoteId).HasColumnName("NOTE_ID");

                entity.Property(e => e.CustomerId).HasColumnName("CUSTOMER_ID");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(11)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.NoteAuthorId).HasColumnName("NOTE_AUTHOR_ID");

                entity.Property(e => e.NoteDate)
                    .HasColumnName("NOTE_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.NoteText)
                    .HasColumnName("NOTE_TEXT")
                    .HasColumnType("text");
            });

            modelBuilder.Entity<TmsCustomers>(entity =>
            {
                entity.HasKey(e => e.CustomerId);

                entity.ToTable("tms_customers");

                entity.HasIndex(e => e.CustomerCode)
                    .HasName("CUSTOMER_CODE");

                entity.HasIndex(e => e.CustomerName)
                    .HasName("CUSTOMER_NAME");

                entity.HasIndex(e => e.SunAccountCode)
                    .HasName("SUN_ACCOUNT_CODE");

                entity.Property(e => e.CustomerId).HasColumnName("CUSTOMER_ID");

                entity.Property(e => e.AddressLine1)
                    .HasColumnName("ADDRESS_LINE_1")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.AddressLine2)
                    .HasColumnName("ADDRESS_LINE_2")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.AddressLine3)
                    .HasColumnName("ADDRESS_LINE_3")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.CreditLimit)
                    .HasColumnName("CREDIT_LIMIT")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.CustomerCode)
                    .HasColumnName("CUSTOMER_CODE")
                    .HasColumnType("varchar(15)");

                entity.Property(e => e.CustomerName)
                    .HasColumnName("CUSTOMER_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.CustomerStatus).HasColumnName("CUSTOMER_STATUS");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.Email)
                    .HasColumnName("EMAIL")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Fax)
                    .HasColumnName("FAX")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SunAccountCode)
                    .HasColumnName("SUN_ACCOUNT_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.Telephone)
                    .HasColumnName("TELEPHONE")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsDeliveryOrderNumbers>(entity =>
            {
                entity.HasKey(e => e.DoGroupId);

                entity.ToTable("tms_delivery_order_numbers");

                entity.Property(e => e.DoGroupId).HasColumnName("DO_GROUP_ID");

                entity.Property(e => e.DoCount).HasColumnName("DO_COUNT");

                entity.Property(e => e.DoMonth).HasColumnName("DO_MONTH");

                entity.Property(e => e.DoYear).HasColumnName("DO_YEAR");
            });

            modelBuilder.Entity<TmsDeliveryOrders>(entity =>
            {
                entity.HasKey(e => e.DeliveryOrderId);

                entity.ToTable("tms_delivery_orders");

                entity.HasIndex(e => e.DeliveryOrderNumber)
                    .HasName("DELIVERY_ORDER_NUMBER");

                entity.Property(e => e.DeliveryOrderId).HasColumnName("DELIVERY_ORDER_ID");

                entity.Property(e => e.AgencyPersonName)
                    .HasColumnName("AGENCY_PERSON_NAME")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.ArrivalDate)
                    .HasColumnName("ARRIVAL_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.BlNumber)
                    .HasColumnName("BL_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.BoeNumber)
                    .HasColumnName("BOE_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ClearingAgentId)
                    .HasColumnName("CLEARING_AGENT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Consignee)
                    .HasColumnName("CONSIGNEE")
                    .HasColumnType("text");

                entity.Property(e => e.CreatedBy)
                    .HasColumnName("CREATED_BY")
                    .HasColumnType("int(10)");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.Declarant)
                    .HasColumnName("DECLARANT")
                    .HasColumnType("text");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DeliveryOrderDate)
                    .HasColumnName("DELIVERY_ORDER_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.DeliveryOrderExpiry)
                    .HasColumnName("DELIVERY_ORDER_EXPIRY")
                    .HasColumnType("datetime");

                entity.Property(e => e.DeliveryOrderNumber)
                    .HasColumnName("DELIVERY_ORDER_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.DeliveryOrderType)
                    .HasColumnName("DELIVERY_ORDER_TYPE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.DepartureDate)
                    .HasColumnName("DEPARTURE_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.FinalDonumbr)
                    .HasColumnName("FINAL_DONUMBR")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.GoodsDescription)
                    .HasColumnName("GOODS_DESCRIPTION")
                    .HasColumnType("text");

                entity.Property(e => e.Importer)
                    .HasColumnName("IMPORTER")
                    .HasColumnType("text");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Marks)
                    .HasColumnName("MARKS")
                    .HasColumnType("text");

                entity.Property(e => e.ReleaseInstructionId)
                    .HasColumnName("RELEASE_INSTRUCTION_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.RiskLevel)
                    .HasColumnName("RISK_LEVEL")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.RotationNumber)
                    .HasColumnName("ROTATION_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.VesselName)
                    .HasColumnName("VESSEL_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.VoyageNumber)
                    .HasColumnName("VOYAGE_NUMBER")
                    .HasColumnType("varchar(20)");
            });

            modelBuilder.Entity<TmsDepotExtraActivity>(entity =>
            {
                entity.HasKey(e => e.ActivityId);

                entity.ToTable("tms_depot_extra_activity");

                entity.HasIndex(e => e.ActivityDate)
                    .HasName("WAYBILL_DATE");

                entity.HasIndex(e => e.ActivityRemarks)
                    .HasName("WAYBILL_REFERENCE");

                entity.Property(e => e.ActivityId).HasColumnName("ACTIVITY_ID");

                entity.Property(e => e.ActivityDate)
                    .HasColumnName("ACTIVITY_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ActivityRemarks)
                    .HasColumnName("ACTIVITY_REMARKS")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.ActivityStatus)
                    .HasColumnName("ACTIVITY_STATUS")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ChargeFactor)
                    .HasColumnName("CHARGE_FACTOR")
                    .HasColumnType("decimal(4,2)")
                    .HasDefaultValueSql("'0.00'");

                entity.Property(e => e.ChargeId)
                    .HasColumnName("CHARGE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DepotStockId).HasColumnName("DEPOT_STOCK_ID");

                entity.Property(e => e.InvoiceId)
                    .HasColumnName("INVOICE_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionContainerId)
                    .HasColumnName("SESSION_CONTAINER_ID")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TmsDepotGates>(entity =>
            {
                entity.HasKey(e => e.GateId);

                entity.ToTable("tms_depot_gates");

                entity.HasIndex(e => e.DepotId)
                    .HasName("DEPOT_ID");

                entity.HasIndex(e => e.GateCode)
                    .HasName("GATE_CODE");

                entity.HasIndex(e => e.GateStatus)
                    .HasName("GATE_STATUS_ID");

                entity.Property(e => e.GateId).HasColumnName("GATE_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DepotId).HasColumnName("DEPOT_ID");

                entity.Property(e => e.GateCode)
                    .HasColumnName("GATE_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.GateName)
                    .HasColumnName("GATE_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.GateStatus).HasColumnName("GATE_STATUS");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsDepots>(entity =>
            {
                entity.HasKey(e => e.DepotId);

                entity.ToTable("tms_depots");

                entity.HasIndex(e => e.DepotCode)
                    .HasName("DEPOT_CODE");

                entity.HasIndex(e => e.DepotName)
                    .HasName("DEPOT_NAME");

                entity.Property(e => e.DepotId).HasColumnName("DEPOT_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DepotCode)
                    .HasColumnName("DEPOT_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.DepotName)
                    .HasColumnName("DEPOT_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.DepotStatus).HasColumnName("DEPOT_STATUS");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsDepotStackCells>(entity =>
            {
                entity.HasKey(e => e.CellId);

                entity.ToTable("tms_depot_stack_cells");

                entity.HasIndex(e => e.CellColumn)
                    .HasName("CELL_COLUMN");

                entity.HasIndex(e => e.CellRow)
                    .HasName("CELL_ROW");

                entity.HasIndex(e => e.CellTier)
                    .HasName("CELL_TIER");

                entity.HasIndex(e => e.StackId)
                    .HasName("STACK_ID");

                entity.Property(e => e.CellId).HasColumnName("CELL_ID");

                entity.Property(e => e.CellColumn)
                    .HasColumnName("CELL_COLUMN")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CellRow)
                    .HasColumnName("CELL_ROW")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CellStatus).HasColumnName("CELL_STATUS");

                entity.Property(e => e.CellTier)
                    .HasColumnName("CELL_TIER")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.StackId)
                    .HasColumnName("STACK_ID")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TmsDepotStackColumns>(entity =>
            {
                entity.HasKey(e => e.StackColumnId);

                entity.ToTable("tms_depot_stack_columns");

                entity.HasIndex(e => e.ColumnNo)
                    .HasName("COLUMN_NO");

                entity.HasIndex(e => e.StackId)
                    .HasName("STACK_ID");

                entity.HasIndex(e => new { e.StackId, e.ColumnNo })
                    .HasName("STACK_ID_2")
                    .IsUnique();

                entity.Property(e => e.StackColumnId).HasColumnName("STACK_COLUMN_ID");

                entity.Property(e => e.ColumnNo).HasColumnName("COLUMN_NO");

                entity.Property(e => e.ColumnSpan).HasColumnName("COLUMN_SPAN");

                entity.Property(e => e.RowOrientation).HasColumnName("ROW_ORIENTATION");

                entity.Property(e => e.StackId).HasColumnName("STACK_ID");
            });

            modelBuilder.Entity<TmsDepotStacks>(entity =>
            {
                entity.HasKey(e => e.StackId);

                entity.ToTable("tms_depot_stacks");

                entity.HasIndex(e => e.DepotId)
                    .HasName("DEPOT_ID");

                entity.HasIndex(e => e.StackCode)
                    .HasName("STACK_CODE");

                entity.Property(e => e.StackId).HasColumnName("STACK_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DepotId).HasColumnName("DEPOT_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.StackCode)
                    .HasColumnName("STACK_CODE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.StackColumns).HasColumnName("STACK_COLUMNS");

                entity.Property(e => e.StackRows)
                    .HasColumnName("STACK_ROWS")
                    .HasColumnType("int(10)");

                entity.Property(e => e.StackStatus).HasColumnName("STACK_STATUS");
            });

            modelBuilder.Entity<TmsDepotStock>(entity =>
            {
                entity.HasKey(e => e.StockId);

                entity.ToTable("tms_depot_stock");

                entity.HasIndex(e => e.CellId)
                    .HasName("CELL_ID");

                entity.HasIndex(e => e.DepotId)
                    .HasName("DEPOT_ID");

                entity.HasIndex(e => e.SessionContainerId)
                    .HasName("SESSION_CONTAINER_ID")
                    .IsUnique();

                entity.Property(e => e.StockId).HasColumnName("STOCK_ID");

                entity.Property(e => e.CellId)
                    .HasColumnName("CELL_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DepotId).HasColumnName("DEPOT_ID");

                entity.Property(e => e.DepotStatus).HasColumnName("DEPOT_STATUS");

                entity.Property(e => e.DevanEndDate)
                    .HasColumnName("DEVAN_END_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.DevanStartDate)
                    .HasColumnName("DEVAN_START_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GateInRecordId)
                    .HasColumnName("GATE_IN_RECORD_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.GateOutRecordId)
                    .HasColumnName("GATE_OUT_RECORD_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionContainerId).HasColumnName("SESSION_CONTAINER_ID");

                entity.Property(e => e.StackStatus).HasColumnName("STACK_STATUS");

                entity.Property(e => e.StockDate)
                    .HasColumnName("STOCK_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.StuffEndDate)
                    .HasColumnName("STUFF_END_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.StuffStartDate)
                    .HasColumnName("STUFF_START_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.VesselDepartureDate)
                    .HasColumnName("VESSEL_DEPARTURE_DATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsDepotStockHistory>(entity =>
            {
                entity.HasKey(e => e.StockId);

                entity.ToTable("tms_depot_stock_history");

                entity.HasIndex(e => e.CellId)
                    .HasName("CELL_ID");

                entity.HasIndex(e => e.DepotId)
                    .HasName("DEPOT_ID");

                entity.HasIndex(e => e.SessionContainerId)
                    .HasName("SESSION_CONTAINER_ID")
                    .IsUnique();

                entity.Property(e => e.StockId).HasColumnName("STOCK_ID");

                entity.Property(e => e.CellId)
                    .HasColumnName("CELL_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DepotId).HasColumnName("DEPOT_ID");

                entity.Property(e => e.DepotStatus).HasColumnName("DEPOT_STATUS");

                entity.Property(e => e.DevanEndDate)
                    .HasColumnName("DEVAN_END_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.DevanStartDate)
                    .HasColumnName("DEVAN_START_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GateInRecordId)
                    .HasColumnName("GATE_IN_RECORD_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.GateOutRecordId)
                    .HasColumnName("GATE_OUT_RECORD_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionContainerId).HasColumnName("SESSION_CONTAINER_ID");

                entity.Property(e => e.StackStatus).HasColumnName("STACK_STATUS");

                entity.Property(e => e.StockDate)
                    .HasColumnName("STOCK_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.StuffEndDate)
                    .HasColumnName("STUFF_END_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.StuffStartDate)
                    .HasColumnName("STUFF_START_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.VesselDepartureDate)
                    .HasColumnName("VESSEL_DEPARTURE_DATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsDepotTruckload>(entity =>
            {
                entity.HasKey(e => e.TruckloadId);

                entity.ToTable("tms_depot_truckload");

                entity.HasIndex(e => e.DepotStockId)
                    .HasName("INVOICE_ID");

                entity.HasIndex(e => e.PlaceOfLoadingId)
                    .HasName("PLACE_OF_LOADING_ID");

                entity.HasIndex(e => e.TallyClerkId)
                    .HasName("TALLY_CLERK_ID");

                entity.Property(e => e.TruckloadId).HasColumnName("TRUCKLOAD_ID");

                entity.Property(e => e.AgentOperativeIdNo)
                    .HasColumnName("AGENT_OPERATIVE_ID_NO")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.AgentOperativeName)
                    .HasColumnName("AGENT_OPERATIVE_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.CreatedBy).HasColumnName("CREATED_BY");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.DateLoadingCompleted)
                    .HasColumnName("DATE_LOADING_COMPLETED")
                    .HasColumnType("datetime");

                entity.Property(e => e.DateLoadingStarted)
                    .HasColumnName("DATE_LOADING_STARTED")
                    .HasColumnType("datetime");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DepotStockId).HasColumnName("DEPOT_STOCK_ID");

                entity.Property(e => e.DriverLicenseNumber)
                    .HasColumnName("DRIVER_LICENSE_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.DriverName)
                    .HasColumnName("DRIVER_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.GateinSessioncontainerId)
                    .HasColumnName("GATEIN_SESSIONCONTAINER_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.PlaceOfDischargeId)
                    .HasColumnName("PLACE_OF_DISCHARGE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.PlaceOfLoadingId).HasColumnName("PLACE_OF_LOADING_ID");

                entity.Property(e => e.Remarks)
                    .HasColumnName("REMARKS")
                    .HasColumnType("text");

                entity.Property(e => e.TallyClerkId).HasColumnName("TALLY_CLERK_ID");

                entity.Property(e => e.ToScan)
                    .HasColumnName("TO_SCAN")
                    .HasColumnType("bit(1)");

                entity.Property(e => e.TruckloadStatus)
                    .HasColumnName("TRUCKLOAD_STATUS")
                    .HasColumnType("int(11)");

                entity.Property(e => e.VehicleRegistration)
                    .HasColumnName("VEHICLE_REGISTRATION")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsDepotUclStock>(entity =>
            {
                entity.HasKey(e => e.StockId);

                entity.ToTable("tms_depot_ucl_stock");

                entity.Property(e => e.StockId).HasColumnName("STOCK_ID");

                entity.Property(e => e.CellId)
                    .HasColumnName("CELL_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DepotId).HasColumnName("DEPOT_ID");

                entity.Property(e => e.DepotStatus).HasColumnName("DEPOT_STATUS");

                entity.Property(e => e.DevanEndDate)
                    .HasColumnName("DEVAN_END_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.DevanStartDate)
                    .HasColumnName("DEVAN_START_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GateInRecordId)
                    .HasColumnName("GATE_IN_RECORD_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.GateOutRecordId)
                    .HasColumnName("GATE_OUT_RECORD_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionContainerId).HasColumnName("SESSION_CONTAINER_ID");

                entity.Property(e => e.StackStatus).HasColumnName("STACK_STATUS");

                entity.Property(e => e.StockDate)
                    .HasColumnName("STOCK_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.StuffEndDate)
                    .HasColumnName("STUFF_END_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.StuffStartDate)
                    .HasColumnName("STUFF_START_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.VesselDepartureDate)
                    .HasColumnName("VESSEL_DEPARTURE_DATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsDevanStackCells>(entity =>
            {
                entity.HasKey(e => e.CellId);

                entity.ToTable("tms_devan_stack_cells");

                entity.HasIndex(e => e.CellColumn)
                    .HasName("CELL_COLUMN");

                entity.HasIndex(e => e.CellRow)
                    .HasName("CELL_ROW");

                entity.HasIndex(e => e.SessionContainerId)
                    .HasName("CELL_TIER");

                entity.HasIndex(e => e.StackId)
                    .HasName("STACK_ID");

                entity.Property(e => e.CellId).HasColumnName("CELL_ID");

                entity.Property(e => e.CellColumn)
                    .HasColumnName("CELL_COLUMN")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CellRow)
                    .HasColumnName("CELL_ROW")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CellStatus).HasColumnName("CELL_STATUS");

                entity.Property(e => e.SessionContainerId)
                    .HasColumnName("SESSION_CONTAINER_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.StackId)
                    .HasColumnName("STACK_ID")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TmsDevanStacks>(entity =>
            {
                entity.HasKey(e => e.StackId);

                entity.ToTable("tms_devan_stacks");

                entity.HasIndex(e => e.DepotId)
                    .HasName("DEPOT_ID");

                entity.HasIndex(e => e.StackCode)
                    .HasName("STACK_CODE");

                entity.Property(e => e.StackId).HasColumnName("STACK_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DepotId).HasColumnName("DEPOT_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.StackCode)
                    .HasColumnName("STACK_CODE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.StackColumns).HasColumnName("STACK_COLUMNS");

                entity.Property(e => e.StackRows)
                    .HasColumnName("STACK_ROWS")
                    .HasColumnType("int(10)");

                entity.Property(e => e.StackStatus).HasColumnName("STACK_STATUS");
            });

            modelBuilder.Entity<TmsDoInService>(entity =>
            {
                entity.HasKey(e => e.DoNumber);

                entity.ToTable("tms_do_in_service");

                entity.Property(e => e.DoNumber)
                    .HasColumnName("DO_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsDynamicsHeader>(entity =>
            {
                entity.HasKey(e => e.HeaderId);

                entity.ToTable("tms_dynamics_header");

                entity.Property(e => e.HeaderId)
                    .HasColumnName("_HEADER_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Amount)
                    .HasColumnName("_AMOUNT")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.Date)
                    .HasColumnName("_DATE")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.Delete)
                    .HasColumnName("_DELETE")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Description)
                    .HasColumnName("_DESCRIPTION")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.Status)
                    .HasColumnName("_STATUS")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TmsExchangeRate>(entity =>
            {
                entity.HasKey(e => e.RateId);

                entity.ToTable("tms_exchange_rate");

                entity.Property(e => e.RateId).HasColumnName("RATE_ID");

                entity.Property(e => e.CurrencyId)
                    .HasColumnName("CURRENCY_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ExchangeRate)
                    .HasColumnName("EXCHANGE_RATE")
                    .HasColumnType("decimal(10,4)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.RateDate)
                    .HasColumnName("RATE_DATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsExportAgents>(entity =>
            {
                entity.HasKey(e => e.ExportAgentId);

                entity.ToTable("tms_export_agents");

                entity.HasIndex(e => e.ExportAgentCode)
                    .HasName("CLEARING_AGENT_CODE");

                entity.HasIndex(e => e.ExportAgentName)
                    .HasName("CLEARING_AGENT_NAME");

                entity.Property(e => e.ExportAgentId).HasColumnName("EXPORT_AGENT_ID");

                entity.Property(e => e.AddressLine1)
                    .HasColumnName("ADDRESS_LINE_1")
                    .HasColumnType("varchar(250)");

                entity.Property(e => e.AddressLine2)
                    .HasColumnName("ADDRESS_LINE_2")
                    .HasColumnType("varchar(150)");

                entity.Property(e => e.AddressLine3)
                    .HasColumnName("ADDRESS_LINE_3")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.Email)
                    .HasColumnName("EMAIL")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.ExportAgentCode)
                    .HasColumnName("EXPORT_AGENT_CODE")
                    .HasColumnType("varchar(15)");

                entity.Property(e => e.ExportAgentName)
                    .HasColumnName("EXPORT_AGENT_NAME")
                    .HasColumnType("varchar(150)");

                entity.Property(e => e.ExportAgentStatus).HasColumnName("EXPORT_AGENT_STATUS");

                entity.Property(e => e.Fax)
                    .HasColumnName("FAX")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Telephone)
                    .HasColumnName("TELEPHONE")
                    .HasColumnType("varchar(80)");
            });

            modelBuilder.Entity<TmsExportLoadContainers>(entity =>
            {
                entity.HasKey(e => e.ExportContainerId);

                entity.ToTable("tms_export_load_containers");

                entity.HasIndex(e => e.SessionContainerId)
                    .HasName("VOYAGE_ID_2")
                    .IsUnique();

                entity.Property(e => e.ExportContainerId).HasColumnName("EXPORT_CONTAINER_ID");

                entity.Property(e => e.Consignee)
                    .HasColumnName("CONSIGNEE")
                    .HasColumnType("varchar(200)");

                entity.Property(e => e.DepotStockId)
                    .HasColumnName("DEPOT_STOCK_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.ExportAgentId)
                    .HasColumnName("EXPORT_AGENT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.GoodsDescription)
                    .HasColumnName("GOODS_DESCRIPTION")
                    .HasColumnType("varchar(500)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ReleaseOrderId)
                    .HasColumnName("RELEASE_ORDER_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.SessionContainerId).HasColumnName("SESSION_CONTAINER_ID");

                entity.Property(e => e.VesselId)
                    .HasColumnName("VESSEL_ID")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TmsExportReleaseOrder>(entity =>
            {
                entity.HasKey(e => e.ReleaseOrderId);

                entity.ToTable("tms_export_release_order");

                entity.HasIndex(e => e.BookingNumber)
                    .HasName("UX_BOOKING_NUMBER")
                    .IsUnique();

                entity.Property(e => e.ReleaseOrderId).HasColumnName("RELEASE_ORDER_ID");

                entity.Property(e => e.AgentId)
                    .HasColumnName("AGENT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.BookingInstruction)
                    .HasColumnName("BOOKING_INSTRUCTION")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.BookingNumber)
                    .IsRequired()
                    .HasColumnName("BOOKING_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ReleaseOrderDate)
                    .HasColumnName("RELEASE_ORDER_DATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsExtraRentFreeCustomers>(entity =>
            {
                entity.HasKey(e => e.CustomerId);

                entity.ToTable("tms_extra_rent_free_customers");

                entity.HasIndex(e => e.CustomerCode)
                    .HasName("CUSTOMER_CODE");

                entity.HasIndex(e => e.CustomerName)
                    .HasName("CUSTOMER_NAME");

                entity.Property(e => e.CustomerId).HasColumnName("CUSTOMER_ID");

                entity.Property(e => e.AddressLine1)
                    .HasColumnName("ADDRESS_LINE_1")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.AddressLine2)
                    .HasColumnName("ADDRESS_LINE_2")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.AddressLine3)
                    .HasColumnName("ADDRESS_LINE_3")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.CustomerCode)
                    .HasColumnName("CUSTOMER_CODE")
                    .HasColumnType("varchar(15)");

                entity.Property(e => e.CustomerName)
                    .HasColumnName("CUSTOMER_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.CustomerStatus).HasColumnName("CUSTOMER_STATUS");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.Email)
                    .HasColumnName("EMAIL")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Fax)
                    .HasColumnName("FAX")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.RentFreeDays)
                    .HasColumnName("RENT_FREE_DAYS")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Telephone)
                    .HasColumnName("TELEPHONE")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsGaterecord>(entity =>
            {
                entity.HasKey(e => e.GateRecordId);

                entity.ToTable("tms_gaterecord");

                entity.HasIndex(e => e.GateId)
                    .HasName("GATE_ID");

                entity.HasIndex(e => e.GateRecordTypeId)
                    .HasName("GATE_RECORD_TYPE_ID");

                entity.HasIndex(e => e.SessionContainerId)
                    .HasName("SESSIONCONTAINER_ID");

                entity.HasIndex(e => e.VehicleId)
                    .HasName("VEHICLE_ID");

                entity.HasIndex(e => e.VoyageId)
                    .HasName("VOYAGE_ID");

                entity.Property(e => e.GateRecordId).HasColumnName("GATE_RECORD_ID");

                entity.Property(e => e.Consignee)
                    .HasColumnName("CONSIGNEE")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DepotId)
                    .HasColumnName("DEPOT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.DriverId)
                    .HasColumnName("DRIVER_ID")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.DriverName)
                    .HasColumnName("DRIVER_NAME")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.ExternalReference)
                    .HasColumnName("EXTERNAL_REFERENCE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.GateId).HasColumnName("GATE_ID");

                entity.Property(e => e.GateRecordDate)
                    .HasColumnName("GATE_RECORD_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GateRecordStatus)
                    .HasColumnName("GATE_RECORD_STATUS")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.GateRecordTypeId).HasColumnName("GATE_RECORD_TYPE_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionContainerId)
                    .HasColumnName("SESSION_CONTAINER_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.TruckingCompanyId).HasColumnName("TRUCKING_COMPANY_ID");

                entity.Property(e => e.VehicleId).HasColumnName("VEHICLE_ID");

                entity.Property(e => e.VesselId)
                    .HasColumnName("VESSEL_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.VoyageId).HasColumnName("VOYAGE_ID");
            });

            modelBuilder.Entity<TmsGaterecordArchive>(entity =>
            {
                entity.HasKey(e => e.GateRecordId);

                entity.ToTable("tms_gaterecord_archive");

                entity.HasIndex(e => e.DriverName)
                    .HasName("TARGET_OBJECT_ID");

                entity.HasIndex(e => e.GateId)
                    .HasName("EXTERNAL_REFERENCE");

                entity.HasIndex(e => e.GateRecordTypeId)
                    .HasName("WAYBILL_REFERENCE");

                entity.HasIndex(e => e.TruckingCompanyId)
                    .HasName("SOURCE_OBJECT_ID");

                entity.HasIndex(e => e.VehicleId)
                    .HasName("VEHICLE_ID");

                entity.Property(e => e.GateRecordId).HasColumnName("GATE_RECORD_ID");

                entity.Property(e => e.Consignee)
                    .HasColumnName("CONSIGNEE")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DepotId)
                    .HasColumnName("DEPOT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.DriverId)
                    .HasColumnName("DRIVER_ID")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.DriverName)
                    .HasColumnName("DRIVER_NAME")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.ExternalReference)
                    .HasColumnName("EXTERNAL_REFERENCE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.GateId).HasColumnName("GATE_ID");

                entity.Property(e => e.GateRecordDate)
                    .HasColumnName("GATE_RECORD_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GateRecordStatus)
                    .HasColumnName("GATE_RECORD_STATUS")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.GateRecordTypeId).HasColumnName("GATE_RECORD_TYPE_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionContainerId)
                    .HasColumnName("SESSION_CONTAINER_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.TruckingCompanyId).HasColumnName("TRUCKING_COMPANY_ID");

                entity.Property(e => e.VehicleId).HasColumnName("VEHICLE_ID");

                entity.Property(e => e.VesselId)
                    .HasColumnName("VESSEL_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.VoyageId).HasColumnName("VOYAGE_ID");
            });

            modelBuilder.Entity<TmsGaterecordContainerCondition>(entity =>
            {
                entity.HasKey(e => e.ConditionId);

                entity.ToTable("tms_gaterecord_container_condition");

                entity.HasIndex(e => e.AssessorId)
                    .HasName("ASSESSOR_ID");

                entity.HasIndex(e => e.GateRecordId)
                    .HasName("WAYBILL_CONTAINER_ID");

                entity.Property(e => e.ConditionId).HasColumnName("CONDITION_ID");

                entity.Property(e => e.AssessorId).HasColumnName("ASSESSOR_ID");

                entity.Property(e => e.ConditionDate)
                    .HasColumnName("CONDITION_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ConditionNotes)
                    .HasColumnName("CONDITION_NOTES")
                    .HasColumnType("text");

                entity.Property(e => e.ConditionStatus).HasColumnName("CONDITION_STATUS");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.GateRecordId).HasColumnName("GATE_RECORD_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsGaterecordContainerConditionDetail>(entity =>
            {
                entity.HasKey(e => e.DetailId);

                entity.ToTable("tms_gaterecord_container_condition_detail");

                entity.HasIndex(e => e.ConditionId)
                    .HasName("CONDITION_ID");

                entity.HasIndex(e => e.ContainerSectionId)
                    .HasName("CONTAINER_SECTION_ID");

                entity.HasIndex(e => e.DamageSeverityId)
                    .HasName("DAMAGE_SEVERITY_ID");

                entity.HasIndex(e => e.DamageTypeId)
                    .HasName("DAMAGE_TYPE_ID");

                entity.Property(e => e.DetailId).HasColumnName("DETAIL_ID");

                entity.Property(e => e.ConditionId).HasColumnName("CONDITION_ID");

                entity.Property(e => e.ContainerSectionId).HasColumnName("CONTAINER_SECTION_ID");

                entity.Property(e => e.DamageSeverityId).HasColumnName("DAMAGE_SEVERITY_ID");

                entity.Property(e => e.DamageTypeId).HasColumnName("DAMAGE_TYPE_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DetailNotes)
                    .HasColumnName("DETAIL_NOTES")
                    .HasColumnType("text");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsHolidays>(entity =>
            {
                entity.HasKey(e => e.HolidayId);

                entity.ToTable("tms_holidays");

                entity.HasIndex(e => e.HolidayDate)
                    .HasName("HOLIDAY_DATE");

                entity.HasIndex(e => e.HolidayName)
                    .HasName("HOLIDAY_NAME");

                entity.Property(e => e.HolidayId).HasColumnName("HOLIDAY_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.HolidayDate)
                    .HasColumnName("HOLIDAY_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.HolidayName)
                    .HasColumnName("HOLIDAY_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.HolidayStatus).HasColumnName("HOLIDAY_STATUS");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsIcds>(entity =>
            {
                entity.HasKey(e => e.IcdId);

                entity.ToTable("tms_icds");

                entity.HasIndex(e => e.IcdCode)
                    .HasName("ICD_CODE");

                entity.HasIndex(e => e.IcdName)
                    .HasName("ICD_NAME");

                entity.Property(e => e.IcdId).HasColumnName("ICD_ID");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.IcdCode)
                    .HasColumnName("ICD_CODE")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.IcdName)
                    .HasColumnName("ICD_NAME")
                    .HasColumnType("varchar(100)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.IcdStatus)
                    .HasColumnName("ICD_STATUS")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsImages>(entity =>
            {
                entity.HasKey(e => e.Dataid);

                entity.ToTable("tms_images");

                entity.Property(e => e.Dataid)
                    .HasColumnName("DATAID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Image)
                    .HasColumnName("IMAGE")
                    .HasColumnType("blob");

                entity.Property(e => e.ImageType)
                    .HasColumnName("IMAGE_TYPE")
                    .HasColumnType("varchar(15)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ObjectId)
                    .HasColumnName("OBJECT_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ObjectType)
                    .IsRequired()
                    .HasColumnName("OBJECT_TYPE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Remarks)
                    .HasColumnName("REMARKS")
                    .HasColumnType("varchar(255)");
            });

            modelBuilder.Entity<TmsImdgCodes>(entity =>
            {
                entity.HasKey(e => e.Dataid);

                entity.ToTable("tms_imdg_codes");

                entity.HasIndex(e => e.UndgNo)
                    .HasName("UX_UNDG_CODE")
                    .IsUnique();

                entity.Property(e => e.Dataid)
                    .HasColumnName("DATAID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ImdgGroupId)
                    .HasColumnName("IMDG_GROUP_ID")
                    .HasColumnType("int(4)");

                entity.Property(e => e.ImdgGroupName)
                    .IsRequired()
                    .HasColumnName("IMDG_GROUP_NAME")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ImoCode)
                    .IsRequired()
                    .HasColumnName("IMO_CODE")
                    .HasColumnType("varchar(6)");

                entity.Property(e => e.UndgNo)
                    .IsRequired()
                    .HasColumnName("UNDG_NO")
                    .HasColumnType("varchar(4)");
            });

            modelBuilder.Entity<TmsInterchangeWaybill>(entity =>
            {
                entity.HasKey(e => e.WaybillId);

                entity.ToTable("tms_interchange_waybill");

                entity.HasIndex(e => e.WaybillDate)
                    .HasName("WAYBILL_DATE");

                entity.HasIndex(e => e.WaybillReference)
                    .HasName("WAYBILL_REFERENCE");

                entity.Property(e => e.WaybillId).HasColumnName("WAYBILL_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.GateRecordId)
                    .HasColumnName("GATE_RECORD_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.WaybillDate)
                    .HasColumnName("WAYBILL_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.WaybillReference)
                    .HasColumnName("WAYBILL_REFERENCE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.WaybillStatus)
                    .HasColumnName("WAYBILL_STATUS")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.WaybillTypeId).HasColumnName("WAYBILL_TYPE_ID");
            });

            modelBuilder.Entity<TmsInvoiceCarparkVehicles>(entity =>
            {
                entity.HasKey(e => e.InvoiceCarparkVehicleId);

                entity.ToTable("tms_invoice_carpark_vehicles");

                entity.HasIndex(e => e.CarparkVehicleId)
                    .HasName("HOUSE_CONTAINER_ID");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("INVOICE_ID");

                entity.Property(e => e.InvoiceCarparkVehicleId).HasColumnName("INVOICE_CARPARK_VEHICLE_ID");

                entity.Property(e => e.CarparkVehicleId).HasColumnName("CARPARK_VEHICLE_ID");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.InvoiceId).HasColumnName("INVOICE_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsInvoiceContainers>(entity =>
            {
                entity.HasKey(e => e.InvoiceContainerId);

                entity.ToTable("tms_invoice_containers");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("INVOICE_ID");

                entity.HasIndex(e => e.SessionContainerId)
                    .HasName("HOUSE_CONTAINER_ID");

                entity.Property(e => e.InvoiceContainerId).HasColumnName("INVOICE_CONTAINER_ID");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.InvoiceId).HasColumnName("INVOICE_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionContainerId).HasColumnName("SESSION_CONTAINER_ID");

                entity.Property(e => e.WaybillId)
                    .HasColumnName("WAYBILL_ID")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TmsInvoiceContainersSplit>(entity =>
            {
                entity.HasKey(e => e.InvoiceContainerId);

                entity.ToTable("tms_invoice_containers_split");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("INVOICE_ID");

                entity.HasIndex(e => e.SessionContainerId)
                    .HasName("HOUSE_CONTAINER_ID");

                entity.Property(e => e.InvoiceContainerId).HasColumnName("INVOICE_CONTAINER_ID");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.InvoiceId).HasColumnName("INVOICE_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionContainerId).HasColumnName("SESSION_CONTAINER_ID");

                entity.Property(e => e.WaybillId)
                    .HasColumnName("WAYBILL_ID")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TmsInvoiceDetails>(entity =>
            {
                entity.HasKey(e => e.InvoiceDetailId);

                entity.ToTable("tms_invoice_details");

                entity.HasIndex(e => e.ChargeId)
                    .HasName("CHARGE_ID");

                entity.HasIndex(e => e.ChargeTypeId)
                    .HasName("CHARGE_TYPE_ID");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("INVOICE_ID");

                entity.HasIndex(e => e.InvoiceItemRef)
                    .HasName("INVOICE_ITEM_REF");

                entity.HasIndex(e => e.Narration)
                    .HasName("NARRATION");

                entity.HasIndex(e => e.SessionContainerId)
                    .HasName("HOUSE_CONTAINER_ID");

                entity.HasIndex(e => e.VatCodeId)
                    .HasName("VAT_CODE_ID");

                entity.Property(e => e.InvoiceDetailId).HasColumnName("INVOICE_DETAIL_ID");

                entity.Property(e => e.ChargeId).HasColumnName("CHARGE_ID");

                entity.Property(e => e.ChargeRate)
                    .HasColumnName("CHARGE_RATE")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.ChargeTypeId).HasColumnName("CHARGE_TYPE_ID");

                entity.Property(e => e.CovidRate)
                    .HasColumnName("COVID_RATE")
                    .HasColumnType("decimal(15,4)")
                    .HasDefaultValueSql("'0.0000'");

                entity.Property(e => e.GetfRate)
                    .HasColumnName("GETF_RATE")
                    .HasColumnType("decimal(15,4)")
                    .HasDefaultValueSql("'0.0000'");

                entity.Property(e => e.InvoiceId).HasColumnName("INVOICE_ID");

                entity.Property(e => e.InvoiceItemRef)
                    .HasColumnName("INVOICE_ITEM_REF")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Narration)
                    .HasColumnName("NARRATION")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.NhilRate)
                    .HasColumnName("NHIL_RATE")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.Quantity).HasColumnName("QUANTITY");

                entity.Property(e => e.SessionContainerId).HasColumnName("SESSION_CONTAINER_ID");

                entity.Property(e => e.VatCodeId).HasColumnName("VAT_CODE_ID");

                entity.Property(e => e.VatRate)
                    .HasColumnName("VAT_RATE")
                    .HasColumnType("decimal(15,4)");
            });

            modelBuilder.Entity<TmsInvoiceNumbers>(entity =>
            {
                entity.HasKey(e => e.InvoiceGroupId);

                entity.ToTable("tms_invoice_numbers");

                entity.Property(e => e.InvoiceGroupId).HasColumnName("INVOICE_GROUP_ID");

                entity.Property(e => e.InvoiceCount).HasColumnName("INVOICE_COUNT");

                entity.Property(e => e.InvoiceMonth).HasColumnName("INVOICE_MONTH");

                entity.Property(e => e.InvoiceYear).HasColumnName("INVOICE_YEAR");
            });

            modelBuilder.Entity<TmsInvoicePaycheques>(entity =>
            {
                entity.HasKey(e => e.PaychequeId);

                entity.ToTable("tms_invoice_paycheques");

                entity.HasIndex(e => e.PaymentId)
                    .HasName("INVOICE_NUMBER");

                entity.Property(e => e.PaychequeId).HasColumnName("PAYCHEQUE_ID");

                entity.Property(e => e.BankId).HasColumnName("BANK_ID");

                entity.Property(e => e.ChequeAmount)
                    .HasColumnName("CHEQUE_AMOUNT")
                    .HasColumnType("decimal(10,4)");

                entity.Property(e => e.ChequeNumber)
                    .IsRequired()
                    .HasColumnName("CHEQUE_NUMBER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PaymentId)
                    .HasColumnName("PAYMENT_ID")
                    .HasColumnType("int(11)");
            });

            modelBuilder.Entity<TmsInvoicePayments>(entity =>
            {
                entity.HasKey(e => e.PaymentId);

                entity.ToTable("tms_invoice_payments");

                entity.HasIndex(e => e.CustomerId)
                    .HasName("MAIN_INVOICE_ID");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("INVOICE_ID")
                    .IsUnique();

                entity.HasIndex(e => e.PaymentDate)
                    .HasName("INVOICE_TYPE_ID");

                entity.HasIndex(e => e.PaymentStatus)
                    .HasName("DELIVERY_ORDER_ID");

                entity.HasIndex(e => e.ReceiptNumber)
                    .HasName("RECEIPT_NUMBER")
                    .IsUnique();

                entity.Property(e => e.PaymentId).HasColumnName("PAYMENT_ID");

                entity.Property(e => e.BankId).HasColumnName("BANK_ID");

                entity.Property(e => e.CashAmount)
                    .HasColumnName("CASH_AMOUNT")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.ChequeAmount)
                    .HasColumnName("CHEQUE_AMOUNT")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.ChequeNumber)
                    .HasColumnName("CHEQUE_NUMBER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CreatedBy).HasColumnName("CREATED_BY");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.CustomerId).HasColumnName("CUSTOMER_ID");

                entity.Property(e => e.DebitAccAmount)
                    .HasColumnName("DEBIT_ACC_AMOUNT")
                    .HasColumnType("decimal(15,4) unsigned")
                    .HasDefaultValueSql("'0.0000'");

                entity.Property(e => e.DebitAccBalance)
                    .HasColumnName("DEBIT_ACC_BALANCE")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.InvoiceId)
                    .HasColumnName("INVOICE_ID")
                    .HasColumnType("int(20)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.PaymentAmount)
                    .HasColumnName("PAYMENT_AMOUNT")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.PaymentDate)
                    .HasColumnName("PAYMENT_DATE")
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("'0000-00-00 00:00:00'");

                entity.Property(e => e.PaymentModeId).HasColumnName("PAYMENT_MODE_ID");

                entity.Property(e => e.PaymentStatus).HasColumnName("PAYMENT_STATUS");

                entity.Property(e => e.PrintStatus)
                    .HasColumnName("PRINT_STATUS")
                    .HasColumnType("int(1)");

                entity.Property(e => e.ReceiptNumber)
                    .HasColumnName("RECEIPT_NUMBER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TmsInvoices>(entity =>
            {
                entity.HasKey(e => e.InvoiceId);

                entity.ToTable("tms_invoices");

                entity.HasIndex(e => e.CustomerId)
                    .HasName("CUSTOMER_ID");

                entity.HasIndex(e => e.DeliveryOrderId)
                    .HasName("DELIVERY_ORDER_ID");

                entity.HasIndex(e => e.InvoiceNumber)
                    .HasName("INVOICE_NUMBER")
                    .IsUnique();

                entity.HasIndex(e => e.InvoiceTypeId)
                    .HasName("INVOICE_TYPE_ID");

                entity.HasIndex(e => e.MainInvoiceId)
                    .HasName("MAIN_INVOICE_ID");

                entity.Property(e => e.InvoiceId).HasColumnName("INVOICE_ID");

                entity.Property(e => e.CancellationRemarks)
                    .HasColumnName("CANCELLATION_REMARKS")
                    .HasColumnType("text");

                entity.Property(e => e.Cancelled)
                    .HasColumnName("CANCELLED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CancelledBy)
                    .HasColumnName("CANCELLED_BY")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CancelledOn)
                    .HasColumnName("CANCELLED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.CreatedBy).HasColumnName("CREATED_BY");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.CustomerId)
                    .HasColumnName("CUSTOMER_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DeferralRemarks)
                    .HasColumnName("DEFERRAL_REMARKS")
                    .HasColumnType("text");

                entity.Property(e => e.DeferredBy)
                    .HasColumnName("DEFERRED_BY")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DeferredOn)
                    .HasColumnName("DEFERRED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DeliveryOrderId).HasColumnName("DELIVERY_ORDER_ID");

                entity.Property(e => e.InvoiceDate)
                    .HasColumnName("INVOICE_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InvoiceNumber)
                    .HasColumnName("INVOICE_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.InvoiceStatus).HasColumnName("INVOICE_STATUS");

                entity.Property(e => e.InvoiceTypeId)
                    .HasColumnName("INVOICE_TYPE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.MainInvoiceId).HasColumnName("MAIN_INVOICE_ID");

                entity.Property(e => e.PaymentDate)
                    .HasColumnName("PAYMENT_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.PaymentDeferred)
                    .HasColumnName("PAYMENT_DEFERRED")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PaymentModeId)
                    .HasColumnName("PAYMENT_MODE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PaymentReference)
                    .HasColumnName("PAYMENT_REFERENCE")
                    .HasColumnType("varchar(100)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.PaymentStatus)
                    .HasColumnName("PAYMENT_STATUS")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PostedBy)
                    .HasColumnName("POSTED_BY")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PrintStatus).HasColumnName("PRINT_STATUS");

                entity.Property(e => e.Recalled)
                    .HasColumnName("RECALLED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.RecalledBy)
                    .HasColumnName("RECALLED_BY")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.RecalledOn)
                    .HasColumnName("RECALLED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.RecalledRemarks)
                    .HasColumnName("RECALLED_REMARKS")
                    .HasColumnType("text");

                entity.Property(e => e.ReleaseDate)
                    .HasColumnName("RELEASE_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.RequestedDate)
                    .HasColumnName("REQUESTED_DATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsInvoicesCopy>(entity =>
            {
                entity.HasKey(e => e.InvoiceId);

                entity.ToTable("tms_invoices_copy");

                entity.HasIndex(e => e.CustomerId)
                    .HasName("CUSTOMER_ID");

                entity.HasIndex(e => e.DeliveryOrderId)
                    .HasName("DELIVERY_ORDER_ID");

                entity.HasIndex(e => e.InvoiceNumber)
                    .HasName("INVOICE_NUMBER")
                    .IsUnique();

                entity.HasIndex(e => e.InvoiceTypeId)
                    .HasName("INVOICE_TYPE_ID");

                entity.HasIndex(e => e.MainInvoiceId)
                    .HasName("MAIN_INVOICE_ID");

                entity.Property(e => e.InvoiceId).HasColumnName("INVOICE_ID");

                entity.Property(e => e.CancellationRemarks)
                    .HasColumnName("CANCELLATION_REMARKS")
                    .HasColumnType("text");

                entity.Property(e => e.Cancelled)
                    .HasColumnName("CANCELLED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CancelledBy)
                    .HasColumnName("CANCELLED_BY")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.CancelledOn)
                    .HasColumnName("CANCELLED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.CreatedBy).HasColumnName("CREATED_BY");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.CustomerId)
                    .HasColumnName("CUSTOMER_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DeferralRemarks)
                    .HasColumnName("DEFERRAL_REMARKS")
                    .HasColumnType("text");

                entity.Property(e => e.DeferredBy)
                    .HasColumnName("DEFERRED_BY")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DeferredOn)
                    .HasColumnName("DEFERRED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DeliveryOrderId).HasColumnName("DELIVERY_ORDER_ID");

                entity.Property(e => e.InvoiceDate)
                    .HasColumnName("INVOICE_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InvoiceNumber)
                    .HasColumnName("INVOICE_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.InvoiceStatus).HasColumnName("INVOICE_STATUS");

                entity.Property(e => e.InvoiceTypeId)
                    .HasColumnName("INVOICE_TYPE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.MainInvoiceId).HasColumnName("MAIN_INVOICE_ID");

                entity.Property(e => e.PaymentDate)
                    .HasColumnName("PAYMENT_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.PaymentDeferred)
                    .HasColumnName("PAYMENT_DEFERRED")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PaymentModeId)
                    .HasColumnName("PAYMENT_MODE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PaymentReference)
                    .HasColumnName("PAYMENT_REFERENCE")
                    .HasColumnType("varchar(100)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.PaymentStatus)
                    .HasColumnName("PAYMENT_STATUS")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PostedBy)
                    .HasColumnName("POSTED_BY")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PrintStatus).HasColumnName("PRINT_STATUS");

                entity.Property(e => e.Recalled)
                    .HasColumnName("RECALLED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.RecalledBy)
                    .HasColumnName("RECALLED_BY")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.RecalledOn)
                    .HasColumnName("RECALLED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.RecalledRemarks)
                    .HasColumnName("RECALLED_REMARKS")
                    .HasColumnType("text");

                entity.Property(e => e.ReleaseDate)
                    .HasColumnName("RELEASE_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.RequestedDate)
                    .HasColumnName("REQUESTED_DATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsInvoiceSummary>(entity =>
            {
                entity.HasKey(e => e.InvoiceSummaryId);

                entity.ToTable("tms_invoice_summary");

                entity.HasIndex(e => e.ChargeTypeId)
                    .HasName("CHARGE_TYPE_ID");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("INVOICE_ID");

                entity.HasIndex(e => e.Narration)
                    .HasName("NARRATION");

                entity.HasIndex(e => e.VatCodeId)
                    .HasName("VAT_CODE_ID");

                entity.Property(e => e.InvoiceSummaryId).HasColumnName("INVOICE_SUMMARY_ID");

                entity.Property(e => e.ChargeRate)
                    .HasColumnName("CHARGE_RATE")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.ChargeTypeId).HasColumnName("CHARGE_TYPE_ID");

                entity.Property(e => e.CovidRate)
                    .HasColumnName("COVID_RATE")
                    .HasColumnType("decimal(15,4)")
                    .HasDefaultValueSql("'0.0000'");

                entity.Property(e => e.GetfRate)
                    .HasColumnName("GETF_RATE")
                    .HasColumnType("decimal(15,4)")
                    .HasDefaultValueSql("'0.0000'");

                entity.Property(e => e.InvoiceId).HasColumnName("INVOICE_ID");

                entity.Property(e => e.Narration)
                    .HasColumnName("NARRATION")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.NhilRate)
                    .HasColumnName("NHIL_RATE")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.Quantity).HasColumnName("QUANTITY");

                entity.Property(e => e.VatCodeId).HasColumnName("VAT_CODE_ID");

                entity.Property(e => e.VatRate)
                    .HasColumnName("VAT_RATE")
                    .HasColumnType("decimal(15,4)");
            });

            modelBuilder.Entity<TmsInvoiceTruckTrips>(entity =>
            {
                entity.HasKey(e => e.InvoiceTripId);

                entity.ToTable("tms_invoice_truck_trips");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("INVOICE_ID");

                entity.HasIndex(e => e.TruckTripId)
                    .HasName("HOUSE_CONTAINER_ID");

                entity.Property(e => e.InvoiceTripId).HasColumnName("INVOICE_TRIP_ID");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.InvoiceId).HasColumnName("INVOICE_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.TruckTripId).HasColumnName("TRUCK_TRIP_ID");
            });

            modelBuilder.Entity<TmsInvoiceWaivers>(entity =>
            {
                entity.HasKey(e => e.WaiverId);

                entity.ToTable("tms_invoice_waivers");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("INVOICE_NUMBER");

                entity.HasIndex(e => e.WaiverDate)
                    .HasName("INVOICE_TYPE_ID");

                entity.HasIndex(e => e.WaiverStatus)
                    .HasName("DELIVERY_ORDER_ID");

                entity.Property(e => e.WaiverId).HasColumnName("WAIVER_ID");

                entity.Property(e => e.CreatedBy).HasColumnName("CREATED_BY");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.InvoiceId)
                    .HasColumnName("INVOICE_ID")
                    .HasColumnType("int(20)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.WaiverAmount)
                    .HasColumnName("WAIVER_AMOUNT")
                    .HasColumnType("decimal(15,2)");

                entity.Property(e => e.WaiverDate)
                    .HasColumnName("WAIVER_DATE")
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("'0000-00-00 00:00:00'");

                entity.Property(e => e.WaiverRemarks)
                    .HasColumnName("WAIVER_REMARKS")
                    .HasColumnType("varchar(500)");

                entity.Property(e => e.WaiverStatus).HasColumnName("WAIVER_STATUS");
            });

            modelBuilder.Entity<TmsInvoiceWarehouseOrders>(entity =>
            {
                entity.HasKey(e => e.InvoiceWarehouseOrderId);

                entity.ToTable("tms_invoice_warehouse_orders");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("INVOICE_ID");

                entity.HasIndex(e => e.WarehouseOrderId)
                    .HasName("HOUSE_CONTAINER_ID");

                entity.Property(e => e.InvoiceWarehouseOrderId).HasColumnName("INVOICE_WAREHOUSE_ORDER_ID");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.InvoiceId).HasColumnName("INVOICE_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.WarehouseOrderId).HasColumnName("WAREHOUSE_ORDER_ID");
            });

            modelBuilder.Entity<TmsIsoContainerSizeCodes>(entity =>
            {
                entity.HasKey(e => e.ContainerSizeId);

                entity.ToTable("tms_iso_container_size_codes");

                entity.HasIndex(e => e.AnalysisCodeId)
                    .HasName("ANALYSIS_CODE");

                entity.HasIndex(e => e.ContainerSizeCode)
                    .HasName("CONTAINER_SIZE_CODE");

                entity.Property(e => e.ContainerSizeId).HasColumnName("CONTAINER_SIZE_ID");

                entity.Property(e => e.AnalysisCodeId)
                    .HasColumnName("ANALYSIS_CODE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ContainerSizeCode)
                    .HasColumnName("CONTAINER_SIZE_CODE")
                    .HasColumnType("varchar(2)");

                entity.Property(e => e.ContainerSizeStatus)
                    .HasColumnName("CONTAINER_SIZE_STATUS")
                    .HasDefaultValueSql("'1'");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.HeightImperial)
                    .HasColumnName("HEIGHT_IMPERIAL")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.HeightMetric)
                    .HasColumnName("HEIGHT_METRIC")
                    .HasColumnType("decimal(9,4)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LengthImperial)
                    .HasColumnName("LENGTH_IMPERIAL")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.LengthMetric)
                    .HasColumnName("LENGTH_METRIC")
                    .HasColumnType("decimal(9,4)");

                entity.Property(e => e.Teu)
                    .HasColumnName("TEU")
                    .HasColumnType("decimal(3,1)")
                    .HasDefaultValueSql("'0.0'");

                entity.Property(e => e.WidthImperial)
                    .HasColumnName("WIDTH_IMPERIAL")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.WidthMetric)
                    .HasColumnName("WIDTH_METRIC")
                    .HasColumnType("decimal(9,4)");
            });

            modelBuilder.Entity<TmsIsoContainerTypeCodes>(entity =>
            {
                entity.HasKey(e => e.ContainerTypeId);

                entity.ToTable("tms_iso_container_type_codes");

                entity.HasIndex(e => e.AnalysisCodeId)
                    .HasName("ANALYSIS_CODE");

                entity.HasIndex(e => e.ContainerTypeCode)
                    .HasName("CONTAINER_TYPE_CODE");

                entity.Property(e => e.ContainerTypeId).HasColumnName("CONTAINER_TYPE_ID");

                entity.Property(e => e.AnalysisCodeId)
                    .HasColumnName("ANALYSIS_CODE_ID")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ContainerTypeCode)
                    .HasColumnName("CONTAINER_TYPE_CODE")
                    .HasColumnType("varchar(3)");

                entity.Property(e => e.ContainerTypeStatus)
                    .HasColumnName("CONTAINER_TYPE_STATUS")
                    .HasColumnType("int(1)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)");

                entity.Property(e => e.DescAbbreviation)
                    .HasColumnName("DESC_ABBREVIATION")
                    .HasColumnType("text");

                entity.Property(e => e.Description)
                    .HasColumnName("DESCRIPTION")
                    .HasColumnType("text");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsIsoCountryCodes>(entity =>
            {
                entity.HasKey(e => e.CountryId);

                entity.ToTable("tms_iso_country_codes");

                entity.HasIndex(e => e.CountryAlpha2Code)
                    .HasName("COUNTRY_CODE");

                entity.HasIndex(e => e.CountryName)
                    .HasName("COUNTRY_NAME");

                entity.Property(e => e.CountryId).HasColumnName("COUNTRY_ID");

                entity.Property(e => e.CountryAlpha2Code)
                    .HasColumnName("COUNTRY_ALPHA_2_CODE")
                    .HasColumnType("varchar(3)");

                entity.Property(e => e.CountryAlpha3Code)
                    .HasColumnName("COUNTRY_ALPHA_3_CODE")
                    .HasColumnType("varchar(3)");

                entity.Property(e => e.CountryName)
                    .HasColumnName("COUNTRY_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.CountryNumericCode).HasColumnName("COUNTRY_NUMERIC_CODE");

                entity.Property(e => e.CountryStatus).HasColumnName("COUNTRY_STATUS");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsLogisticsClients>(entity =>
            {
                entity.HasKey(e => e.ClientId);

                entity.ToTable("tms_logistics_clients");

                entity.HasIndex(e => e.ClientObjectId)
                    .HasName("CUSTOMER_CODE");

                entity.HasIndex(e => e.ClientObjectType)
                    .HasName("CUSTOMER_NAME");

                entity.Property(e => e.ClientId).HasColumnName("CLIENT_ID");

                entity.Property(e => e.Address)
                    .HasColumnName("ADDRESS")
                    .HasColumnType("varchar(200)");

                entity.Property(e => e.ClientName)
                    .HasColumnName("CLIENT_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.ClientObjectId)
                    .HasColumnName("CLIENT_OBJECT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.ClientObjectType)
                    .HasColumnName("CLIENT_OBJECT_TYPE")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.PhoneNo)
                    .HasColumnName("PHONE_NO")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsLogisticsJobOrders>(entity =>
            {
                entity.HasKey(e => e.JobOrderId);

                entity.ToTable("tms_logistics_job_orders");

                entity.HasIndex(e => e.ClientId)
                    .HasName("CUSTOMER_NAME");

                entity.HasIndex(e => e.JobNumber)
                    .HasName("CUSTOMER_CODE");

                entity.HasIndex(e => e.Mileage)
                    .HasName("SUN_ACCOUNT_CODE");

                entity.Property(e => e.JobOrderId).HasColumnName("JOB_ORDER_ID");

                entity.Property(e => e.ClientId)
                    .HasColumnName("CLIENT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.ClientReference)
                    .HasColumnName("CLIENT_REFERENCE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.CreatedBy)
                    .HasColumnName("CREATED_BY")
                    .HasColumnType("int(10)");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DischargePointId)
                    .HasColumnName("DISCHARGE_POINT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.JobNumber)
                    .HasColumnName("JOB_NUMBER")
                    .HasColumnType("varchar(15)");

                entity.Property(e => e.JobOrderDate)
                    .HasColumnName("JOB_ORDER_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.JobStatus)
                    .HasColumnName("JOB_STATUS")
                    .HasColumnType("int(10)");

                entity.Property(e => e.JobType)
                    .HasColumnName("JOB_TYPE")
                    .HasColumnType("int(10)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LoadingPointId)
                    .HasColumnName("LOADING_POINT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Mileage)
                    .HasColumnName("MILEAGE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.QtyRequested)
                    .HasColumnName("QTY_REQUESTED")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TmsLogisticsTruckBreakdowns>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("tms_logistics_truck_breakdowns");

                entity.HasIndex(e => e.JobTruckId)
                    .HasName("CUSTOMER_CODE");

                entity.HasIndex(e => e.ReportedTime)
                    .HasName("CUSTOMER_NAME");

                entity.Property(e => e.DataId).HasColumnName("DATA_ID");

                entity.Property(e => e.BreakdownLocation)
                    .HasColumnName("BREAKDOWN_LOCATION")
                    .HasColumnType("varchar(200)");

                entity.Property(e => e.DamageReport)
                    .HasColumnName("DAMAGE_REPORT")
                    .HasColumnType("varchar(200)");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.JobTruckId)
                    .HasColumnName("JOB_TRUCK_ID")
                    .HasColumnType("int(15)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ReportedTime)
                    .HasColumnName("REPORTED_TIME")
                    .HasColumnType("datetime");

                entity.Property(e => e.ResumedTime)
                    .HasColumnName("RESUMED_TIME")
                    .HasColumnType("datetime");

                entity.Property(e => e.StopTime)
                    .HasColumnName("STOP_TIME")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<TmsLogisticsTrucks>(entity =>
            {
                entity.HasKey(e => e.JobTruckId);

                entity.ToTable("tms_logistics_trucks");

                entity.HasIndex(e => e.JobOrderId)
                    .HasName("CUSTOMER_CODE");

                entity.HasIndex(e => e.StartDate)
                    .HasName("CUSTOMER_NAME");

                entity.Property(e => e.JobTruckId).HasColumnName("JOB_TRUCK_ID");

                entity.Property(e => e.CargoDescription)
                    .HasColumnName("CARGO_DESCRIPTION")
                    .HasColumnType("varchar(200)");

                entity.Property(e => e.CargoType)
                    .HasColumnName("CARGO_TYPE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.DayDriverId)
                    .HasColumnName("DAY_DRIVER_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.EndDate)
                    .HasColumnName("END_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.EntryDate)
                    .HasColumnName("ENTRY_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.JobOrderId)
                    .HasColumnName("JOB_ORDER_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.NightDriverId)
                    .HasColumnName("NIGHT_DRIVER_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.StartDate)
                    .HasColumnName("START_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.TruckStatus)
                    .HasColumnName("TRUCK_STATUS")
                    .HasColumnType("int(10)");

                entity.Property(e => e.VehicleId)
                    .HasColumnName("VEHICLE_ID")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TmsLogisticsTruckTrips>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("tms_logistics_truck_trips");

                entity.HasIndex(e => e.Isocode)
                    .HasName("CUSTOMER_NAME");

                entity.HasIndex(e => e.JobTruckId)
                    .HasName("CUSTOMER_CODE");

                entity.Property(e => e.DataId).HasColumnName("DATA_ID");

                entity.Property(e => e.CargoDescription)
                    .HasColumnName("CARGO_DESCRIPTION")
                    .HasColumnType("varchar(200)");

                entity.Property(e => e.CargoType)
                    .HasColumnName("CARGO_TYPE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ContainerNumber)
                    .HasColumnName("CONTAINER_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ContainerNumber2)
                    .HasColumnName("CONTAINER_NUMBER2")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ContainerSize)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DischargePointId)
                    .HasColumnName("DISCHARGE_POINT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.DriverId)
                    .HasColumnName("DRIVER_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.EntryDate)
                    .HasColumnName("ENTRY_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Isocode)
                    .HasColumnName("ISOCODE")
                    .HasColumnType("varchar(4)");

                entity.Property(e => e.Isocode2)
                    .HasColumnName("ISOCODE2")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.JobTruckId)
                    .HasColumnName("JOB_TRUCK_ID")
                    .HasColumnType("int(15)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LoadingPointId)
                    .HasColumnName("LOADING_POINT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Shift)
                    .HasColumnName("SHIFT")
                    .HasColumnType("varchar(10)");
            });

            modelBuilder.Entity<TmsMessaging>(entity =>
            {
                entity.HasKey(e => e.MessageId);

                entity.ToTable("tms_messaging");

                entity.Property(e => e.MessageId)
                    .HasColumnName("MESSAGE_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Delivered)
                    .HasColumnName("DELIVERED")
                    .HasColumnType("int(11)");

                entity.Property(e => e.DeliveryDate)
                    .HasColumnName("DELIVERY_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.EntryDate)
                    .HasColumnName("ENTRY_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.MessageReference)
                    .HasColumnName("MESSAGE_REFERENCE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.MessageType)
                    .HasColumnName("MESSAGE_TYPE")
                    .HasColumnType("int(11)");

                entity.Property(e => e.SessionContainerId)
                    .HasColumnName("SESSION_CONTAINER_ID")
                    .HasColumnType("int(11)");
            });

            modelBuilder.Entity<TmsPaymentAddonInfo>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("tms_payment_addon_info");

                entity.HasIndex(e => e.InvoiceId)
                    .HasName("UX_INVOICE_ID")
                    .IsUnique();

                entity.HasIndex(e => e.PaymentId)
                    .HasName("UX_PAYMENT_ID")
                    .IsUnique();

                entity.Property(e => e.DataId)
                    .HasColumnName("DATA_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.BankId)
                    .HasColumnName("BANK_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.BranchCode)
                    .IsRequired()
                    .HasColumnName("BRANCH_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.BranchName)
                    .IsRequired()
                    .HasColumnName("BRANCH_NAME")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.CurrencyCode)
                    .IsRequired()
                    .HasColumnName("CURRENCY_CODE")
                    .HasColumnType("varchar(3)");

                entity.Property(e => e.CurrencyId)
                    .HasColumnName("CURRENCY_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.CurrencyName)
                    .IsRequired()
                    .HasColumnName("CURRENCY_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.InvoiceId)
                    .HasColumnName("INVOICE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Narrative)
                    .IsRequired()
                    .HasColumnName("NARRATIVE")
                    .HasColumnType("varchar(2000)");

                entity.Property(e => e.Payer)
                    .IsRequired()
                    .HasColumnName("PAYER")
                    .HasColumnType("varchar(5000)");

                entity.Property(e => e.PayerContact)
                    .IsRequired()
                    .HasColumnName("PAYER_CONTACT")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.PaymentId)
                    .HasColumnName("PAYMENT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.PaymentModeCode)
                    .IsRequired()
                    .HasColumnName("PAYMENT_MODE_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.PaymentModeId)
                    .HasColumnName("PAYMENT_MODE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.PaymentModeName)
                    .IsRequired()
                    .HasColumnName("PAYMENT_MODE_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Teller)
                    .IsRequired()
                    .HasColumnName("TELLER")
                    .HasColumnType("varchar(500)");

                entity.Property(e => e.TransactionId)
                    .IsRequired()
                    .HasColumnName("TRANSACTION_ID")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.TransactionSource)
                    .IsRequired()
                    .HasColumnName("TRANSACTION_SOURCE")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsPorts>(entity =>
            {
                entity.HasKey(e => e.PortId);

                entity.ToTable("tms_ports");

                entity.HasIndex(e => e.PortCode)
                    .HasName("PORT_CODE");

                entity.HasIndex(e => e.PortName)
                    .HasName("PORT_NAME");

                entity.Property(e => e.PortId).HasColumnName("PORT_ID");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.PortCode)
                    .HasColumnName("PORT_CODE")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.PortName)
                    .HasColumnName("PORT_NAME")
                    .HasColumnType("varchar(100)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.PortStatus)
                    .HasColumnName("PORT_STATUS")
                    .HasDefaultValueSql("'1'");
            });

            modelBuilder.Entity<TmsReceiptNumbers>(entity =>
            {
                entity.HasKey(e => e.ReceiptGroupId);

                entity.ToTable("tms_receipt_numbers");

                entity.Property(e => e.ReceiptGroupId).HasColumnName("RECEIPT_GROUP_ID");

                entity.Property(e => e.ReceiptCount).HasColumnName("RECEIPT_COUNT");

                entity.Property(e => e.ReceiptMonth).HasColumnName("RECEIPT_MONTH");

                entity.Property(e => e.ReceiptYear).HasColumnName("RECEIPT_YEAR");
            });

            modelBuilder.Entity<TmsServiceRequests>(entity =>
            {
                entity.HasKey(e => e.Pkid);

                entity.ToTable("tms_service_requests");

                entity.HasIndex(e => e.DoNo)
                    .HasName("nx_do_no");

                entity.HasIndex(e => e.ServiceRequestNo)
                    .HasName("ux_request_no")
                    .IsUnique();

                entity.Property(e => e.Pkid)
                    .HasColumnName("pkid")
                    .HasColumnType("int(11)");

                entity.Property(e => e.AgentName)
                    .HasColumnName("agentName")
                    .HasColumnType("varchar(500)");

                entity.Property(e => e.CreationDate).HasColumnType("datetime");

                entity.Property(e => e.DoNo)
                    .HasColumnName("doNo")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.IntProcessed)
                    .HasColumnName("intProcessed")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ProcessStatus).HasColumnType("text");

                entity.Property(e => e.RequestDt)
                    .HasColumnName("requestDt")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.RiskLevelColor)
                    .HasColumnName("riskLevelColor")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.ServiceRequestNo)
                    .HasColumnName("serviceRequestNo")
                    .HasColumnType("varchar(100)");
            });

            modelBuilder.Entity<TmsSessionContainers>(entity =>
            {
                entity.HasKey(e => e.SessionContainerId);

                entity.ToTable("tms_session_containers");

                entity.HasIndex(e => e.AgentId)
                    .HasName("AGENT_ID");

                entity.HasIndex(e => e.ContainerId)
                    .HasName("CONTAINER_ID");

                entity.HasIndex(e => e.DeliveryTypeId)
                    .HasName("DELIVERY_TYPE_ID");

                entity.HasIndex(e => e.ImdgCodeId)
                    .HasName("IMDG_CODE_ID");

                entity.HasIndex(e => e.PackingCodeId)
                    .HasName("PACKING_CODE_ID");

                entity.HasIndex(e => e.TradeTypeId)
                    .HasName("TRADE_TYPE_ID");

                entity.Property(e => e.SessionContainerId).HasColumnName("SESSION_CONTAINER_ID");

                entity.Property(e => e.AgentId).HasColumnName("AGENT_ID");

                entity.Property(e => e.ContainerId).HasColumnName("CONTAINER_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DeliveryTypeId).HasColumnName("DELIVERY_TYPE_ID");

                entity.Property(e => e.ExcelContainerId).HasColumnName("EXCEL_CONTAINER_ID");

                entity.Property(e => e.FullStatus).HasColumnName("FULL_STATUS");

                entity.Property(e => e.ImdgCodeId).HasColumnName("IMDG_CODE_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.OogStatus).HasColumnName("OOG_STATUS");

                entity.Property(e => e.PackingCodeId).HasColumnName("PACKING_CODE_ID");

                entity.Property(e => e.SealNumber1)
                    .HasColumnName("SEAL_NUMBER_1")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.SealNumber2)
                    .HasColumnName("SEAL_NUMBER_2")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ShippingLineId).HasColumnName("SHIPPING_LINE_ID");

                entity.Property(e => e.TerminalId)
                    .HasColumnName("TERMINAL_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.TerminalOperatorId)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.TonnageFreight)
                    .HasColumnName("TONNAGE_FREIGHT")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.TonnageWeightMetric)
                    .HasColumnName("TONNAGE_WEIGHT_METRIC")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.TradeTypeId).HasColumnName("TRADE_TYPE_ID");
            });

            modelBuilder.Entity<TmsShipAgents>(entity =>
            {
                entity.HasKey(e => e.AgentId);

                entity.ToTable("tms_ship_agents");

                entity.HasIndex(e => e.AgentCode)
                    .HasName("AGENT_CODE")
                    .IsUnique();

                entity.HasIndex(e => e.AgentName)
                    .HasName("AGENT_NAME")
                    .IsUnique();

                entity.Property(e => e.AgentId).HasColumnName("AGENT_ID");

                entity.Property(e => e.AgentCode)
                    .HasColumnName("AGENT_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.AgentName)
                    .HasColumnName("AGENT_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.AgentStatus).HasColumnName("AGENT_STATUS");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LineId)
                    .HasColumnName("LINE_ID")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TmsShippingLines>(entity =>
            {
                entity.HasKey(e => e.LineId);

                entity.ToTable("tms_shipping_lines");

                entity.HasIndex(e => e.LineCode)
                    .HasName("LINE_CODE")
                    .IsUnique();

                entity.HasIndex(e => e.LineName)
                    .HasName("LINE_NAME")
                    .IsUnique();

                entity.Property(e => e.LineId).HasColumnName("LINE_ID");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LineCode)
                    .HasColumnName("LINE_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.LineName)
                    .HasColumnName("LINE_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.LineStatus)
                    .HasColumnName("LINE_STATUS")
                    .HasDefaultValueSql("'1'");
            });

            modelBuilder.Entity<TmsSpecificLineCharge>(entity =>
            {
                entity.HasKey(e => new { e.LineId, e.ChargeId, e.ChargeTypeId });

                entity.ToTable("tms_specific_line_charge");

                entity.Property(e => e.LineId)
                    .HasColumnName("LINE_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ChargeId)
                    .HasColumnName("CHARGE_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ChargeTypeId)
                    .HasColumnName("CHARGE_TYPE_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.TradeTypeId)
                    .HasColumnName("TRADE_TYPE_ID")
                    .HasColumnType("int(11)");
            });

            modelBuilder.Entity<TmsTCodes>(entity =>
            {
                entity.HasKey(e => e.TCodeId);

                entity.ToTable("tms_t_codes");

                entity.HasIndex(e => e.TCode)
                    .HasName("T_CODE");

                entity.HasIndex(e => e.TCodeName)
                    .HasName("T_CODE_NAME");

                entity.HasIndex(e => e.TCodeTypeId)
                    .HasName("T_CODE_TYPE_ID");

                entity.Property(e => e.TCodeId).HasColumnName("T_CODE_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.TCode)
                    .HasColumnName("T_CODE")
                    .HasColumnType("varchar(5)");

                entity.Property(e => e.TCodeName)
                    .HasColumnName("T_CODE_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.TCodeTypeId).HasColumnName("T_CODE_TYPE_ID");
            });

            modelBuilder.Entity<TmsTerminalOperator>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("tms_terminal_operator");

                entity.Property(e => e.DataId).HasColumnName("DATA_ID");

                entity.Property(e => e.DefaultValue)
                    .HasColumnName("DEFAULT_VALUE")
                    .HasColumnType("int(1)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.OperatorId)
                    .HasColumnName("OPERATOR_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.OperatorName)
                    .IsRequired()
                    .HasColumnName("OPERATOR_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.TerminalId)
                    .HasColumnName("TERMINAL_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.TerminalName)
                    .IsRequired()
                    .HasColumnName("TERMINAL_NAME")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsTradeTypes>(entity =>
            {
                entity.HasKey(e => e.TradeTypeId);

                entity.ToTable("tms_trade_types");

                entity.HasIndex(e => e.HandlingCodeId)
                    .HasName("HANDLING_CODE_ID");

                entity.HasIndex(e => e.TradeTypeCode)
                    .HasName("TRADE_TYPE_CODE");

                entity.HasIndex(e => e.TradeTypeName)
                    .HasName("TRADE_TYPE_NAME");

                entity.Property(e => e.TradeTypeId).HasColumnName("TRADE_TYPE_ID");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.HandlingCodeId).HasColumnName("HANDLING_CODE_ID");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.RentFreeDays).HasColumnName("RENT_FREE_DAYS");

                entity.Property(e => e.TradeTypeCode)
                    .HasColumnName("TRADE_TYPE_CODE")
                    .HasColumnType("varchar(6)");

                entity.Property(e => e.TradeTypeName)
                    .HasColumnName("TRADE_TYPE_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.TradeTypeStatus).HasColumnName("TRADE_TYPE_STATUS");
            });

            modelBuilder.Entity<TmsTruckGates>(entity =>
            {
                entity.HasKey(e => e.TruckGateId);

                entity.ToTable("tms_truck_gates");

                entity.Property(e => e.TruckGateId)
                    .HasColumnName("TRUCK_GATE_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DepotId)
                    .HasColumnName("DEPOT_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DriverId)
                    .HasColumnName("DRIVER_ID")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.DriverName)
                    .HasColumnName("DRIVER_NAME")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.GateId)
                    .HasColumnName("GATE_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.GateInDate)
                    .HasColumnName("GATE_IN_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GateOutDate)
                    .HasColumnName("GATE_OUT_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GateStatus)
                    .HasColumnName("GATE_STATUS")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.InvoiceDetailId)
                    .HasColumnName("INVOICE_DETAIL_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.InvoiceId)
                    .HasColumnName("INVOICE_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Remarks)
                    .IsRequired()
                    .HasColumnName("REMARKS")
                    .HasColumnType("varchar(500)");

                entity.Property(e => e.SessionId)
                    .HasColumnName("SESSION_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.VehicleId)
                    .HasColumnName("VEHICLE_ID")
                    .HasColumnType("int(11)");
            });

            modelBuilder.Entity<TmsVatCodes>(entity =>
            {
                entity.HasKey(e => e.VatCodeId);

                entity.ToTable("tms_vat_codes");

                entity.HasIndex(e => e.VatCode)
                    .HasName("VAT_CODE");

                entity.HasIndex(e => e.VatCodeName)
                    .HasName("VAT_CODE_NAME");

                entity.Property(e => e.VatCodeId).HasColumnName("VAT_CODE_ID");

                entity.Property(e => e.CovidRate)
                    .HasColumnName("COVID_RATE")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(11)");

                entity.Property(e => e.GetfRate)
                    .HasColumnName("GETF_RATE")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.NhilRate)
                    .HasColumnName("NHIL_RATE")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.VatCode)
                    .HasColumnName("VAT_CODE")
                    .HasColumnType("varchar(1)");

                entity.Property(e => e.VatCodeName)
                    .HasColumnName("VAT_CODE_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.VatRate)
                    .HasColumnName("VAT_RATE")
                    .HasColumnType("decimal(15,4)");
            });

            modelBuilder.Entity<TmsVehicleDrivers>(entity =>
            {
                entity.HasKey(e => e.VehicleDriverId);

                entity.ToTable("tms_vehicle_drivers");

                entity.Property(e => e.VehicleDriverId).HasColumnName("VEHICLE_DRIVER_ID");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DriverId)
                    .HasColumnName("DRIVER_ID")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.DriverName)
                    .HasColumnName("DRIVER_NAME")
                    .HasColumnType("varchar(200)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.TruckingCompanyId)
                    .HasColumnName("TRUCKING_COMPANY_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.VehicleDriverStatus)
                    .HasColumnName("VEHICLE_DRIVER_STATUS")
                    .HasDefaultValueSql("'1'");
            });

            modelBuilder.Entity<TmsVehicles>(entity =>
            {
                entity.HasKey(e => e.VehicleId);

                entity.ToTable("tms_vehicles");

                entity.HasIndex(e => e.Description)
                    .HasName("DESCRIPTION");

                entity.HasIndex(e => e.VehicleNumber)
                    .HasName("VEHICLE_NUMBER");

                entity.HasIndex(e => e.VehicleTypeId)
                    .HasName("VEHICLE_TYPE_ID");

                entity.Property(e => e.VehicleId).HasColumnName("VEHICLE_ID");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Description)
                    .HasColumnName("DESCRIPTION")
                    .HasColumnType("varchar(100)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.TruckingCompanyId)
                    .HasColumnName("TRUCKING_COMPANY_ID")
                    .HasColumnType("int(11)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.VehicleNumber)
                    .HasColumnName("VEHICLE_NUMBER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.VehicleStatus)
                    .HasColumnName("VEHICLE_STATUS")
                    .HasDefaultValueSql("'1'");

                entity.Property(e => e.VehicleTypeId)
                    .HasColumnName("VEHICLE_TYPE_ID")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TmsVessels>(entity =>
            {
                entity.HasKey(e => e.VesselId);

                entity.ToTable("tms_vessels");

                entity.HasIndex(e => e.CountryId)
                    .HasName("COUNTRY_ID");

                entity.HasIndex(e => e.VesselCode)
                    .HasName("VESSEL_CODE_2");

                entity.HasIndex(e => e.VesselName)
                    .HasName("VESSEL_NAME")
                    .IsUnique();

                entity.HasIndex(e => e.VesselTypeId)
                    .HasName("VESSEL_TYPE_ID");

                entity.Property(e => e.VesselId).HasColumnName("VESSEL_ID");

                entity.Property(e => e.CountryId).HasColumnName("COUNTRY_ID");

                entity.Property(e => e.DeadWeightTonnage)
                    .HasColumnName("DEAD_WEIGHT_TONNAGE")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.GrossTonnage)
                    .HasColumnName("GROSS_TONNAGE")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.ImoNumber)
                    .HasColumnName("IMO_NUMBER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LengthOverAll)
                    .HasColumnName("LENGTH_OVER_ALL")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.NetTonnage)
                    .HasColumnName("NET_TONNAGE")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.RegistryPortId)
                    .HasColumnName("REGISTRY_PORT_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.TeuCapacity)
                    .HasColumnName("TEU_CAPACITY")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.VesselCode)
                    .HasColumnName("VESSEL_CODE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.VesselName)
                    .HasColumnName("VESSEL_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.VesselStatus).HasColumnName("VESSEL_STATUS");

                entity.Property(e => e.VesselTypeId).HasColumnName("VESSEL_TYPE_ID");

                entity.Property(e => e.YearBuilt)
                    .HasColumnName("YEAR_BUILT")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TmsVesselsNameChange>(entity =>
            {
                entity.HasKey(e => e.TransactionId);

                entity.ToTable("tms_vessels_name_change");

                entity.HasIndex(e => e.NewVesselName)
                    .HasName("NEW_VESSEL_NAME");

                entity.HasIndex(e => e.PrevVesselName)
                    .HasName("PREV_VESSEL_NAME");

                entity.HasIndex(e => e.VesselId)
                    .HasName("VESSEL_ID");

                entity.Property(e => e.TransactionId).HasColumnName("TRANSACTION_ID");

                entity.Property(e => e.EntryDate)
                    .HasColumnName("ENTRY_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.NewVesselName)
                    .HasColumnName("NEW_VESSEL_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.PrevVesselName)
                    .HasColumnName("PREV_VESSEL_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.TransactionDate)
                    .HasColumnName("TRANSACTION_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.VesselId).HasColumnName("VESSEL_ID");
            });

            modelBuilder.Entity<TmsVoyageCoLoaders>(entity =>
            {
                entity.HasKey(e => e.ColoadId);

                entity.ToTable("tms_voyage_co_loaders");

                entity.Property(e => e.ColoadId).HasColumnName("COLOAD_ID");

                entity.Property(e => e.AgentId)
                    .HasColumnName("AGENT_ID")
                    .HasColumnType("bigint(20)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.LineId)
                    .HasColumnName("LINE_ID")
                    .HasColumnType("bigint(20)");

                entity.Property(e => e.VoyageId)
                    .HasColumnName("VOYAGE_ID")
                    .HasColumnType("bigint(20)");
            });

            modelBuilder.Entity<TmsVoyageExcelContainers>(entity =>
            {
                entity.HasKey(e => e.ContainerId);

                entity.ToTable("tms_voyage_excel_containers");

                entity.HasIndex(e => e.BlNumber)
                    .HasName("BL_NUMBER");

                entity.HasIndex(e => e.ContainerNumber)
                    .HasName("CONTAINER_NUMBER");

                entity.HasIndex(e => e.ContainerOperator)
                    .HasName("CONTAINER_OPERATOR");

                entity.HasIndex(e => e.CountryOfOrigin)
                    .HasName("COUNTRY_OF_ORIGIN");

                entity.HasIndex(e => e.Icd)
                    .HasName("ICD");

                entity.HasIndex(e => e.ImportId)
                    .HasName("IMPORT_ID");

                entity.HasIndex(e => e.IsoCode)
                    .HasName("ISO_CODE");

                entity.Property(e => e.ContainerId).HasColumnName("CONTAINER_ID");

                entity.Property(e => e.BlNumber)
                    .HasColumnName("BL_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.ContainerNumber)
                    .HasColumnName("CONTAINER_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ContainerOperator)
                    .HasColumnName("CONTAINER_OPERATOR")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.ContentOfGoods)
                    .HasColumnName("CONTENT_OF_GOODS")
                    .HasColumnType("text");

                entity.Property(e => e.CountryOfOrigin)
                    .HasColumnName("COUNTRY_OF_ORIGIN")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.FinalPortOfDischarge)
                    .HasColumnName("FINAL_PORT_OF_DISCHARGE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.FullStatus)
                    .HasColumnName("FULL_STATUS")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.GrossWeight)
                    .HasColumnName("GROSS_WEIGHT")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.HsCode)
                    .HasColumnName("HS_CODE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Humidity)
                    .HasColumnName("HUMIDITY")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Icd)
                    .HasColumnName("ICD")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Imco)
                    .HasColumnName("IMCO")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.ImportId).HasColumnName("IMPORT_ID");

                entity.Property(e => e.ImporterAddress)
                    .HasColumnName("IMPORTER_ADDRESS")
                    .HasColumnType("text");

                entity.Property(e => e.IsoCode)
                    .HasColumnName("ISO_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.ItemSerial)
                    .HasColumnName("ITEM_SERIAL")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.NetWeight)
                    .HasColumnName("NET_WEIGHT")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.Oog)
                    .HasColumnName("OOG")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.PortOfDischarge)
                    .HasColumnName("PORT_OF_DISCHARGE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.PortOfLoading)
                    .HasColumnName("PORT_OF_LOADING")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Position)
                    .HasColumnName("POSITION")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.SealNumber)
                    .HasColumnName("SEAL_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Soc)
                    .HasColumnName("SOC")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.TareWeight)
                    .HasColumnName("TARE_WEIGHT")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.TempRequired)
                    .HasColumnName("TEMP_REQUIRED")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.TempUnit)
                    .HasColumnName("TEMP_UNIT")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.TradeType)
                    .HasColumnName("TRADE_TYPE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.UnNumber)
                    .HasColumnName("UN_NUMBER")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Ventilation)
                    .HasColumnName("VENTILATION")
                    .HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TmsVoyageExcelImports>(entity =>
            {
                entity.HasKey(e => e.ImportId);

                entity.ToTable("tms_voyage_excel_imports");

                entity.HasIndex(e => e.SourceFile)
                    .HasName("SOURCE_FILE");

                entity.HasIndex(e => e.VoyageId)
                    .HasName("VOYAGE_ID");

                entity.Property(e => e.ImportId).HasColumnName("IMPORT_ID");

                entity.Property(e => e.Agency)
                    .HasColumnName("AGENCY")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.AgencyCode)
                    .HasColumnName("AGENCY_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.EstimatedArrival)
                    .HasColumnName("ESTIMATED_ARRIVAL")
                    .HasColumnType("varchar(12)");

                entity.Property(e => e.EstimatedDeparture)
                    .HasColumnName("ESTIMATED_DEPARTURE")
                    .HasColumnType("varchar(12)");

                entity.Property(e => e.ImportDate)
                    .HasColumnName("IMPORT_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ImportStatus).HasColumnName("IMPORT_STATUS");

                entity.Property(e => e.NextPort)
                    .HasColumnName("NEXT_PORT")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.PrevPort)
                    .HasColumnName("PREV_PORT")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.SendersContactEmail)
                    .HasColumnName("SENDERS_CONTACT_EMAIL")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.SendersContactNumber)
                    .HasColumnName("SENDERS_CONTACT_NUMBER")
                    .HasColumnType("varchar(30)");

                entity.Property(e => e.ShippingLine)
                    .HasColumnName("SHIPPING_LINE")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.SourceFile)
                    .HasColumnName("SOURCE_FILE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.VesselCode)
                    .HasColumnName("VESSEL_CODE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.VesselName)
                    .HasColumnName("VESSEL_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.VoyageId).HasColumnName("VOYAGE_ID");

                entity.Property(e => e.VoyageReference)
                    .HasColumnName("VOYAGE_REFERENCE")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.WorkbookType)
                    .HasColumnName("WORKBOOK_TYPE")
                    .HasColumnType("varchar(20)");
            });

            modelBuilder.Entity<TmsVoyageLoadList>(entity =>
            {
                entity.HasKey(e => e.VoyageContainerId);

                entity.ToTable("tms_voyage_load_list");

                entity.HasIndex(e => e.SessionContainerId)
                    .HasName("SESSION_CONTAINER_ID");

                entity.HasIndex(e => e.VoyageId)
                    .HasName("VOYAGE_ID");

                entity.HasIndex(e => new { e.VoyageId, e.SessionContainerId })
                    .HasName("VOYAGE_ID_2")
                    .IsUnique();

                entity.Property(e => e.VoyageContainerId).HasColumnName("VOYAGE_CONTAINER_ID");

                entity.Property(e => e.SessionContainerId).HasColumnName("SESSION_CONTAINER_ID");

                entity.Property(e => e.VoyageContainerStatus)
                    .HasColumnName("VOYAGE_CONTAINER_STATUS")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.VoyageId).HasColumnName("VOYAGE_ID");
            });

            modelBuilder.Entity<TmsVoyages>(entity =>
            {
                entity.HasKey(e => e.VoyageId);

                entity.ToTable("tms_voyages");

                entity.HasIndex(e => e.ActualArrival)
                    .HasName("ACTUAL_ARRIVAL");

                entity.HasIndex(e => e.ActualDeparture)
                    .HasName("ACTUAL_DEPARTURE");

                entity.HasIndex(e => e.AgentId)
                    .HasName("AGENT_ID");

                entity.HasIndex(e => e.EstimatedArrival)
                    .HasName("ESTIMATED_ARRIVAL");

                entity.HasIndex(e => e.EstimatedDeparture)
                    .HasName("ESTIMATED_DEPARTURE");

                entity.HasIndex(e => e.GcnetJobNumber)
                    .HasName("GCNET_JOB_NUMBER");

                entity.HasIndex(e => e.NextPortId)
                    .HasName("NEXT_PORT_ID");

                entity.HasIndex(e => e.PrevPortId)
                    .HasName("PREV_PORT_ID");

                entity.HasIndex(e => e.RotationNumber)
                    .HasName("ROTATION_NUMBER");

                entity.HasIndex(e => e.VesselId)
                    .HasName("VESSEL_ID");

                entity.HasIndex(e => e.VoyageReference)
                    .HasName("VOYAGE_REFERENCE");

                entity.HasIndex(e => e.VoyageStatusId)
                    .HasName("VOYAGE_STATUS_ID");

                entity.Property(e => e.VoyageId).HasColumnName("VOYAGE_ID");

                entity.Property(e => e.ActualArrival)
                    .HasColumnName("ACTUAL_ARRIVAL")
                    .HasColumnType("datetime");

                entity.Property(e => e.ActualDeparture)
                    .HasColumnName("ACTUAL_DEPARTURE")
                    .HasColumnType("datetime");

                entity.Property(e => e.AgentId).HasColumnName("AGENT_ID");

                entity.Property(e => e.ArrivalDraft)
                    .HasColumnName("ARRIVAL_DRAFT")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DischargeFrom)
                    .HasColumnName("DISCHARGE_FROM")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.DischargeTo)
                    .HasColumnName("DISCHARGE_TO")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.EntryDate)
                    .HasColumnName("ENTRY_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.EntryStatus).HasColumnName("ENTRY_STATUS");

                entity.Property(e => e.EstimatedArrival)
                    .HasColumnName("ESTIMATED_ARRIVAL")
                    .HasColumnType("datetime");

                entity.Property(e => e.EstimatedDeparture)
                    .HasColumnName("ESTIMATED_DEPARTURE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GateClose)
                    .HasColumnName("GATE_CLOSE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GateOpen)
                    .HasColumnName("GATE_OPEN")
                    .HasColumnType("datetime");

                entity.Property(e => e.GcnetJobNumber)
                    .HasColumnName("GCNET_JOB_NUMBER")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.GrossTonnage)
                    .HasColumnName("GROSS_TONNAGE")
                    .HasColumnType("decimal(15,4)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.NextPortId).HasColumnName("NEXT_PORT_ID");

                entity.Property(e => e.PrevPortId).HasColumnName("PREV_PORT_ID");

                entity.Property(e => e.RotationNumber)
                    .HasColumnName("ROTATION_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.VesselId).HasColumnName("VESSEL_ID");

                entity.Property(e => e.VoyageReference)
                    .HasColumnName("VOYAGE_REFERENCE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.VoyageStatusId).HasColumnName("VOYAGE_STATUS_ID");
            });

            modelBuilder.Entity<TmsWarehouseHistory>(entity =>
            {
                entity.HasKey(e => e.HistoryId);

                entity.ToTable("tms_warehouse_history");

                entity.Property(e => e.HistoryId)
                    .HasColumnName("HISTORY_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Action)
                    .HasColumnName("ACTION")
                    .HasColumnType("varchar(510)");

                entity.Property(e => e.ActionBy)
                    .HasColumnName("ACTION_BY")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.ActionDate)
                    .HasColumnName("ACTION_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ActionType)
                    .HasColumnName("ACTION_TYPE")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.BlNumber)
                    .HasColumnName("BL_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.SessionId)
                    .HasColumnName("SESSION_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.WarehouseOrderId).HasColumnName("WAREHOUSE_ORDER_ID");
            });

            modelBuilder.Entity<TmsWarehouseItemRelocation>(entity =>
            {
                entity.HasKey(e => e.Dataid);

                entity.ToTable("tms_warehouse_item_relocation");

                entity.Property(e => e.Dataid)
                    .HasColumnName("DATAID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.NewBayid)
                    .HasColumnName("NEW_BAYID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.NewBaylocation)
                    .IsRequired()
                    .HasColumnName("NEW_BAYLOCATION")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.PreviousBayid)
                    .HasColumnName("PREVIOUS_BAYID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.PreviousBaylocation)
                    .IsRequired()
                    .HasColumnName("PREVIOUS_BAYLOCATION")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.RelocationDate)
                    .HasColumnName("RELOCATION_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.WarehouseOrderId)
                    .HasColumnName("WAREHOUSE_ORDER_ID")
                    .HasColumnType("int(11)");
            });

            modelBuilder.Entity<TmsWarehousingBays>(entity =>
            {
                entity.HasKey(e => e.Dataid);

                entity.ToTable("tms_warehousing_bays");

                entity.Property(e => e.Dataid)
                    .HasColumnName("DATAID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Bayid)
                    .HasColumnName("BAYID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Baylocation)
                    .IsRequired()
                    .HasColumnName("BAYLOCATION")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.Notes)
                    .HasColumnName("NOTES")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.WarehouseOrderId)
                    .HasColumnName("WAREHOUSE_ORDER_ID")
                    .HasColumnType("int(11)");
            });

            modelBuilder.Entity<TmsWarehousingOrders>(entity =>
            {
                entity.HasKey(e => e.WarehouseOrderId);

                entity.ToTable("tms_warehousing_orders");

                entity.HasIndex(e => e.DeliveryOrderNumber)
                    .HasName("DELIVERY_ORDER_NUMBER");

                entity.Property(e => e.WarehouseOrderId).HasColumnName("WAREHOUSE_ORDER_ID");

                entity.Property(e => e.ActualQty)
                    .HasColumnName("ACTUAL_QTY")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ActualWt)
                    .HasColumnName("ACTUAL_WT")
                    .HasColumnType("decimal(15,2)")
                    .HasDefaultValueSql("'0.00'");

                entity.Property(e => e.ArrivalDate)
                    .HasColumnName("ARRIVAL_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.BayLocation)
                    .HasColumnName("BAY_LOCATION")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.BayLocationId)
                    .HasColumnName("BAY_LOCATION_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.BlNumber)
                    .HasColumnName("BL_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.BoeNumber)
                    .HasColumnName("BOE_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.ClearingAgentId)
                    .HasColumnName("CLEARING_AGENT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.ConditionRemarks)
                    .HasColumnName("CONDITION_REMARKS")
                    .HasColumnType("varchar(500)");

                entity.Property(e => e.Consignee)
                    .HasColumnName("CONSIGNEE")
                    .HasColumnType("text");

                entity.Property(e => e.ContainerNumber)
                    .HasColumnName("CONTAINER_NUMBER")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.CreatedBy)
                    .HasColumnName("CREATED_BY")
                    .HasColumnType("int(10)");

                entity.Property(e => e.CreatedOn)
                    .HasColumnName("CREATED_ON")
                    .HasColumnType("datetime");

                entity.Property(e => e.DateIn)
                    .HasColumnName("DATE_IN")
                    .HasColumnType("datetime");

                entity.Property(e => e.DateOut)
                    .HasColumnName("DATE_OUT")
                    .HasColumnType("datetime");

                entity.Property(e => e.Declarant)
                    .HasColumnName("DECLARANT")
                    .HasColumnType("text");

                entity.Property(e => e.Deleted).HasColumnName("DELETED");

                entity.Property(e => e.DeliveryOrderDate)
                    .HasColumnName("DELIVERY_ORDER_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.DeliveryOrderExpiry)
                    .HasColumnName("DELIVERY_ORDER_EXPIRY")
                    .HasColumnType("datetime");

                entity.Property(e => e.DeliveryOrderNumber)
                    .HasColumnName("DELIVERY_ORDER_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.DeliveryOrderType)
                    .HasColumnName("DELIVERY_ORDER_TYPE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.DepartureDate)
                    .HasColumnName("DEPARTURE_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.GoodsDescription)
                    .HasColumnName("GOODS_DESCRIPTION")
                    .HasColumnType("text");

                entity.Property(e => e.Importer)
                    .HasColumnName("IMPORTER")
                    .HasColumnType("text");

                entity.Property(e => e.ItemCondition)
                    .HasColumnName("ITEM_CONDITION")
                    .HasColumnType("int(1)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.ManifestedQty)
                    .HasColumnName("MANIFESTED_QTY")
                    .HasColumnType("int(10)");

                entity.Property(e => e.ManifestedWt)
                    .HasColumnName("MANIFESTED_WT")
                    .HasColumnType("decimal(15,2)");

                entity.Property(e => e.Marks)
                    .HasColumnName("MARKS")
                    .HasColumnType("text");

                entity.Property(e => e.OrderStatus)
                    .HasColumnName("ORDER_STATUS")
                    .HasColumnType("int(10)");

                entity.Property(e => e.ReleaseInstructionId)
                    .HasColumnName("RELEASE_INSTRUCTION_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.RotationNumber)
                    .HasColumnName("ROTATION_NUMBER")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.TradeTypeId)
                    .HasColumnName("TRADE_TYPE_ID")
                    .HasColumnType("int(1)");

                entity.Property(e => e.VesselName)
                    .HasColumnName("VESSEL_NAME")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.VoyageNumber)
                    .HasColumnName("VOYAGE_NUMBER")
                    .HasColumnType("varchar(20)");
            });

            modelBuilder.Entity<TPiClientDeposits>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("t_pi_client_deposits");

                entity.Property(e => e.DataId)
                    .HasColumnName("DataID")
                    .HasColumnType("int(5)");

                entity.Property(e => e.AmtReceived).HasColumnType("decimal(18,2)");

                entity.Property(e => e.ClientId)
                    .HasColumnName("ClientID")
                    .HasColumnType("int(5)");

                entity.Property(e => e.ICancel)
                    .HasColumnName("iCancel")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.PaidBy).HasColumnType("varchar(50)");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.ReceivedBy).HasColumnType("varchar(50)");

                entity.Property(e => e.TransDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPiClients>(entity =>
            {
                entity.HasKey(e => e.ClientId);

                entity.ToTable("t_pi_clients");

                entity.Property(e => e.ClientId)
                    .HasColumnName("ClientID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.AccountBal).HasColumnType("decimal(18,2)");

                entity.Property(e => e.ChargeRate).HasColumnType("decimal(10,2)");

                entity.Property(e => e.ClearingAgentId)
                    .HasColumnName("Clearing_Agent_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ClientCode).HasColumnType("varchar(10)");

                entity.Property(e => e.ClientName).HasColumnType("varchar(50)");

                entity.Property(e => e.Deleted)
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.EmailAdd1).HasColumnType("varchar(255)");

                entity.Property(e => e.EmailAdd2).HasColumnType("varchar(255)");

                entity.Property(e => e.EmailAdd3).HasColumnType("varchar(255)");

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.Fax).HasColumnType("varchar(30)");

                entity.Property(e => e.LastUpdate).HasColumnType("datetime");

                entity.Property(e => e.PostalAdd).HasColumnType("varchar(200)");

                entity.Property(e => e.Telephone).HasColumnType("varchar(30)");

                entity.Property(e => e.TotalDeposit).HasColumnType("decimal(18,2)");

                entity.Property(e => e.Website).HasColumnType("varchar(50)");
            });

            modelBuilder.Entity<TPiMessages>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("t_pi_messages");

                entity.Property(e => e.DataId).HasColumnType("int(11)");

                entity.Property(e => e.ClientCode).HasColumnType("varchar(20)");

                entity.Property(e => e.Deleted)
                    .HasColumnType("tinyint(4)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.ExamValue).HasColumnType("varchar(20)");

                entity.Property(e => e.Examination).HasColumnType("varchar(4)");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.Imei)
                    .HasColumnName("IMei")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.Message).HasColumnType("varchar(255)");

                entity.Property(e => e.PhoneNumber).HasColumnType("varchar(20)");

                entity.Property(e => e.RecordDate).HasColumnType("datetime");

                entity.Property(e => e.Replied)
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.ReplyDate).HasColumnType("datetime");

                entity.Property(e => e.SearchType).HasColumnType("varchar(10)");

                entity.Property(e => e.SearchValue).HasColumnType("varchar(200)");

                entity.Property(e => e.SimNo).HasColumnType("varchar(50)");

                entity.Property(e => e.Topic).HasColumnType("varchar(4)");
            });

            modelBuilder.Entity<TPiMsgChargeRate>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("t_pi_msg_charge_rate");

                entity.Property(e => e.DataId)
                    .HasColumnName("DataID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.ChargeRate).HasColumnType("decimal(18,2)");

                entity.Property(e => e.IActive)
                    .HasColumnName("iActive")
                    .HasColumnType("int(1)");

                entity.Property(e => e.TransDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TPiSalesTransaction>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("t_pi_sales_transaction");

                entity.Property(e => e.DataId)
                    .HasColumnName("DataID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ChargedAmt).HasColumnType("decimal(4,2)");

                entity.Property(e => e.ClientId)
                    .HasColumnName("ClientID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.PiFileName)
                    .HasColumnName("PI_FileName")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.PiNumber)
                    .HasColumnName("PI_Number")
                    .HasColumnType("varchar(30)");

                entity.Property(e => e.ReadStatus).HasColumnType("tinyint(4)");

                entity.Property(e => e.RequestId)
                    .HasColumnName("RequestID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.TransactionDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TReceipientsVrs1001>(entity =>
            {
                entity.HasKey(e => e.ReceipientId);

                entity.ToTable("t_receipients_vrs_1.0.0.1");

                entity.Property(e => e.ReceipientId)
                    .HasColumnName("RECEIPIENT_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.AgentId)
                    .HasColumnName("AGENT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Entrydate)
                    .HasColumnName("ENTRYDATE")
                    .HasColumnType("timestamp")
                    .HasDefaultValueSql("'CURRENT_TIMESTAMP'");

                entity.Property(e => e.FtpDownloadFolder)
                    .HasColumnName("FTP_DOWNLOAD_FOLDER")
                    .HasColumnType("varchar(200)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpPassword)
                    .HasColumnName("FTP_PASSWORD")
                    .HasColumnType("varchar(255)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpPort)
                    .HasColumnName("FTP_PORT")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpServer)
                    .HasColumnName("FTP_SERVER")
                    .HasColumnType("varchar(255)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpUploadFolder)
                    .HasColumnName("FTP_UPLOAD_FOLDER")
                    .HasColumnType("varchar(200)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpUsername)
                    .HasColumnName("FTP_USERNAME")
                    .HasColumnType("varchar(255)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.Lastupdate)
                    .HasColumnName("LASTUPDATE")
                    .HasColumnType("timestamp");

                entity.Property(e => e.LineId)
                    .HasColumnName("LINE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.MsgReceptionCode)
                    .HasColumnName("MSG_RECEPTION_CODE")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.MsgRef)
                    .HasColumnName("MSG_REF")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("'0000'");

                entity.Property(e => e.MsgSendingCode)
                    .HasColumnName("MSG_SENDING_CODE")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.MsgVersion)
                    .HasColumnName("MSG_VERSION")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.Receipient)
                    .HasColumnName("RECEIPIENT")
                    .HasColumnType("varchar(10)");

                entity.Property(e => e.ReceipientName)
                    .HasColumnName("RECEIPIENT_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.ReceipientStatus)
                    .HasColumnName("RECEIPIENT_STATUS")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Sender)
                    .HasColumnName("SENDER")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.TransmissionMode)
                    .HasColumnName("TRANSMISSION_MODE")
                    .HasColumnType("varchar(20)");
            });

            modelBuilder.Entity<TRecipients>(entity =>
            {
                entity.HasKey(e => e.RecipientId);

                entity.ToTable("t_recipients");

                entity.Property(e => e.RecipientId)
                    .HasColumnName("RECIPIENT_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Entrydate)
                    .HasColumnName("ENTRYDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.FtpDownloadFolder)
                    .HasColumnName("FTP_DOWNLOAD_FOLDER")
                    .HasColumnType("varchar(255)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpDownloadFolderGpha)
                    .HasColumnName("FTP_DOWNLOAD_FOLDER_GPHA")
                    .HasColumnType("varchar(200)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpPassword)
                    .HasColumnName("FTP_PASSWORD")
                    .HasColumnType("varchar(255)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpPort)
                    .HasColumnName("FTP_PORT")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpServer)
                    .HasColumnName("FTP_SERVER")
                    .HasColumnType("varchar(255)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpSharedFolder)
                    .HasColumnName("FTP_SHARED_FOLDER")
                    .HasColumnType("varchar(200)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpUploadFolder)
                    .HasColumnName("FTP_UPLOAD_FOLDER")
                    .HasColumnType("varchar(255)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpUploadFolderGpha)
                    .HasColumnName("FTP_UPLOAD_FOLDER_GPHA")
                    .HasColumnType("varchar(200)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpUsername)
                    .HasColumnName("FTP_USERNAME")
                    .HasColumnType("varchar(255)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.GphaFtp)
                    .HasColumnName("GPHA_FTP")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.InterchangeControlRef)
                    .HasColumnName("INTERCHANGE_CONTROL_REF")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("'00000'");

                entity.Property(e => e.Interval)
                    .HasColumnName("INTERVAL")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'5'");

                entity.Property(e => e.LastProcessingTime)
                    .HasColumnName("LAST_PROCESSING_TIME")
                    .HasColumnType("datetime");

                entity.Property(e => e.Lastupdate)
                    .HasColumnName("LASTUPDATE")
                    .HasColumnType("timestamp")
                    .HasDefaultValueSql("'CURRENT_TIMESTAMP'");

                entity.Property(e => e.MessageVersion)
                    .HasColumnName("MESSAGE_VERSION")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.NextProcessingTime)
                    .HasColumnName("NEXT_PROCESSING_TIME")
                    .HasColumnType("datetime");

                entity.Property(e => e.RecipientCode)
                    .HasColumnName("RECIPIENT_CODE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.RecipientInterchangeId)
                    .HasColumnName("RECIPIENT_INTERCHANGE_ID")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.RecipientName)
                    .HasColumnName("RECIPIENT_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.RecipientStatus)
                    .HasColumnName("RECIPIENT_STATUS")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.StartProcessingTime)
                    .HasColumnName("START_PROCESSING_TIME")
                    .HasColumnType("datetime");

                entity.Property(e => e.TransmissionMode)
                    .HasColumnName("TRANSMISSION_MODE")
                    .HasColumnType("varchar(20)");
            });

            modelBuilder.Entity<TRecipientsEmail>(entity =>
            {
                entity.HasKey(e => e.EmailId);

                entity.ToTable("t_recipients_email");

                entity.Property(e => e.EmailId)
                    .HasColumnName("EMAIL_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Email)
                    .HasColumnName("EMAIL")
                    .HasColumnType("varchar(225)");

                entity.Property(e => e.EmailStatus)
                    .HasColumnName("EMAIL_STATUS")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.RecipientId)
                    .HasColumnName("RECIPIENT_ID")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TRecipientsEmailVrs1001>(entity =>
            {
                entity.HasKey(e => e.EmailId);

                entity.ToTable("t_recipients_email_vrs_1.0.0.1");

                entity.Property(e => e.EmailId)
                    .HasColumnName("EMAIL_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Email)
                    .HasColumnName("EMAIL")
                    .HasColumnType("varchar(225)");

                entity.Property(e => e.RecipientId)
                    .HasColumnName("RECIPIENT_ID")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TRecipientsEmailVrs1002>(entity =>
            {
                entity.HasKey(e => e.EmailId);

                entity.ToTable("t_recipients_email_vrs_1.0.0.2");

                entity.Property(e => e.EmailId)
                    .HasColumnName("EMAIL_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("int(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Email)
                    .HasColumnName("EMAIL")
                    .HasColumnType("varchar(225)");

                entity.Property(e => e.RecipientId)
                    .HasColumnName("RECIPIENT_ID")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TRecipientsLines>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("t_recipients_lines");

                entity.Property(e => e.DataId)
                    .HasColumnName("DATA_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Lastupdate)
                    .HasColumnName("LASTUPDATE")
                    .HasColumnType("timestamp");

                entity.Property(e => e.LineId)
                    .HasColumnName("LINE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.RecipientId)
                    .HasColumnName("RECIPIENT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.RecipientStatus)
                    .HasColumnName("RECIPIENT_STATUS")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");
            });

            modelBuilder.Entity<TRecipientsVrs1002>(entity =>
            {
                entity.HasKey(e => e.RecipientId);

                entity.ToTable("t_recipients_vrs_1.0.0.2");

                entity.Property(e => e.RecipientId)
                    .HasColumnName("RECIPIENT_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Entrydate)
                    .HasColumnName("ENTRYDATE")
                    .HasColumnType("timestamp");

                entity.Property(e => e.FtpDownloadFolder)
                    .HasColumnName("FTP_DOWNLOAD_FOLDER")
                    .HasColumnType("varchar(200)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpPassword)
                    .HasColumnName("FTP_PASSWORD")
                    .HasColumnType("varchar(255)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpPort)
                    .HasColumnName("FTP_PORT")
                    .HasColumnType("varchar(10)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpServer)
                    .HasColumnName("FTP_SERVER")
                    .HasColumnType("varchar(255)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpSharedFolder)
                    .HasColumnName("FTP_SHARED_FOLDER")
                    .HasColumnType("varchar(200)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpUploadFolder)
                    .HasColumnName("FTP_UPLOAD_FOLDER")
                    .HasColumnType("varchar(200)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.FtpUsername)
                    .HasColumnName("FTP_USERNAME")
                    .HasColumnType("varchar(255)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.InterchangeControlRef)
                    .HasColumnName("INTERCHANGE_CONTROL_REF")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.Interval)
                    .HasColumnName("INTERVAL")
                    .HasColumnType("int(10)")
                    .HasDefaultValueSql("'5'");

                entity.Property(e => e.LastProcessingTime)
                    .HasColumnName("LAST_PROCESSING_TIME")
                    .HasColumnType("timestamp");

                entity.Property(e => e.Lastupdate)
                    .HasColumnName("LASTUPDATE")
                    .HasColumnType("timestamp")
                    .HasDefaultValueSql("'CURRENT_TIMESTAMP'");

                entity.Property(e => e.MessageVersion)
                    .HasColumnName("MESSAGE_VERSION")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.NextProcessingTime)
                    .HasColumnName("NEXT_PROCESSING_TIME")
                    .HasColumnType("timestamp");

                entity.Property(e => e.RecipientCode)
                    .HasColumnName("RECIPIENT_CODE")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.RecipientInterchangeId)
                    .HasColumnName("RECIPIENT_INTERCHANGE_ID")
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.RecipientName)
                    .HasColumnName("RECIPIENT_NAME")
                    .HasColumnType("varchar(100)");

                entity.Property(e => e.RecipientStatus)
                    .HasColumnName("RECIPIENT_STATUS")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.StartProcessingTime)
                    .HasColumnName("START_PROCESSING_TIME")
                    .HasColumnType("timestamp");

                entity.Property(e => e.TransmissionMode)
                    .HasColumnName("TRANSMISSION_MODE")
                    .HasColumnType("varchar(20)");
            });

            modelBuilder.Entity<TSenders>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("t_senders");

                entity.Property(e => e.DataId)
                    .HasColumnName("DATA_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DepotId)
                    .HasColumnName("DEPOT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Lastupdate)
                    .HasColumnName("LASTUPDATE")
                    .HasColumnType("timestamp");

                entity.Property(e => e.MessageSenderId)
                    .HasColumnName("MESSAGE_SENDER_ID")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.RecipientId)
                    .HasColumnName("RECIPIENT_ID")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TSendersVrs1001>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("t_senders_vrs_1.0.0.1");

                entity.Property(e => e.DataId)
                    .HasColumnName("DATA_ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.Entrydate)
                    .HasColumnName("ENTRYDATE")
                    .HasColumnType("timestamp")
                    .HasDefaultValueSql("'CURRENT_TIMESTAMP'");

                entity.Property(e => e.Lastupdate)
                    .HasColumnName("LASTUPDATE")
                    .HasColumnType("timestamp");

                entity.Property(e => e.LineId)
                    .HasColumnName("LINE_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.LineStatus)
                    .HasColumnName("LINE_STATUS")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.MessageSenderId)
                    .HasColumnName("MESSAGE_SENDER_ID")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.TerminalId)
                    .HasColumnName("TERMINAL_ID")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TSendersVrs1002>(entity =>
            {
                entity.HasKey(e => e.DataId);

                entity.ToTable("t_senders_vrs_1.0.0.2");

                entity.Property(e => e.DataId)
                    .HasColumnName("DATA_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Deleted)
                    .HasColumnName("DELETED")
                    .HasColumnType("tinyint(1)")
                    .HasDefaultValueSql("'0'");

                entity.Property(e => e.DepotId)
                    .HasColumnName("DEPOT_ID")
                    .HasColumnType("int(10)");

                entity.Property(e => e.Lastupdate)
                    .HasColumnName("LASTUPDATE")
                    .HasColumnType("timestamp");

                entity.Property(e => e.MessageSenderId)
                    .HasColumnName("MESSAGE_SENDER_ID")
                    .HasColumnType("varchar(20)")
                    .HasDefaultValueSql("''");

                entity.Property(e => e.RecipientId)
                    .HasColumnName("RECIPIENT_ID")
                    .HasColumnType("int(10)");
            });

            modelBuilder.Entity<TSetting>(entity =>
            {
                entity.HasKey(e => e.IdSetting);

                entity.ToTable("t_setting");

                entity.Property(e => e.IdSetting).HasColumnName("idSetting");

                entity.Property(e => e.SettingName)
                    .IsRequired()
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.SettingValue).HasColumnType("text");
            });

            modelBuilder.Entity<TTempPasswords>(entity =>
            {
                entity.HasKey(e => e.Userid);

                entity.ToTable("t_temp_passwords");

                entity.Property(e => e.Userid)
                    .HasColumnName("USERID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("LAST_UPDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.NewPassword)
                    .IsRequired()
                    .HasColumnName("NEW_PASSWORD")
                    .HasColumnType("varchar(255)");

                entity.Property(e => e.OldPassword)
                    .IsRequired()
                    .HasColumnName("OLD_PASSWORD")
                    .HasColumnType("varchar(255)");
            });
        }
    }
}
