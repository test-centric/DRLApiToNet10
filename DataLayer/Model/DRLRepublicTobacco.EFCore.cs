namespace DataLayer.Model
{
    using System;
    using Microsoft.EntityFrameworkCore;

    public partial class DRLRepubicTobaccoEntities : DbContext
    {
        public DRLRepubicTobaccoEntities()
            : base(new DbContextOptionsBuilder<DRLRepubicTobaccoEntities>().UseSqlServer(
                Environment.GetEnvironmentVariable("DRL_CONNECTION_STRING")
                ?? throw new InvalidOperationException("Set DRL_CONNECTION_STRING before using DataLayer with EF Core.")).Options)
        {
        }

        public DRLRepubicTobaccoEntities(DbContextOptions<DRLRepubicTobaccoEntities> options)
            : base(options)
        {
        }

        public DbSet<AuditCallActivity> AuditCallActivities { get; set; } = null!;
        public DbSet<AuditCustomerDocument> AuditCustomerDocuments { get; set; } = null!;
        public DbSet<AuditOrder> AuditOrders { get; set; } = null!;
        public DbSet<AuditRoute> AuditRoutes { get; set; } = null!;
        public DbSet<CategoryMaster> CategoryMasters { get; set; } = null!;
        public DbSet<CategoryProduct> CategoryProducts { get; set; } = null!;
        public DbSet<CityMaster> CityMasters { get; set; } = null!;
        public DbSet<CustomerDocument> CustomerDocuments { get; set; } = null!;
        public DbSet<CustomerProduct> CustomerProducts { get; set; } = null!;
        public DbSet<Gen_Log> Gen_Log { get; set; } = null!;
        public DbSet<OrderDetail> OrderDetails { get; set; } = null!;
        public DbSet<ProductAdditionalDocument> ProductAdditionalDocuments { get; set; } = null!;
        public DbSet<ProductRoleLink> ProductRoleLinks { get; set; } = null!;
        public DbSet<RecordResourceType> RecordResourceTypes { get; set; } = null!;
        public DbSet<RouteStation> RouteStations { get; set; } = null!;
        public DbSet<ScheduleRoute> ScheduleRoutes { get; set; } = null!;
        public DbSet<StyleMaster> StyleMasters { get; set; } = null!;
        public DbSet<SugarUpdated> SugarUpdateds { get; set; } = null!;
        public DbSet<Supply_Chain> Supply_Chain { get; set; } = null!;
        public DbSet<UserCustomer> UserCustomers { get; set; } = null!;
        public DbSet<UserMasterwithSugar> UserMasterwithSugars { get; set; } = null!;
        public DbSet<UserOldSQLiteFile> UserOldSQLiteFiles { get; set; } = null!;
        public DbSet<Vrip> Vrips { get; set; } = null!;
        public DbSet<InvoiceDetail> InvoiceDetails { get; set; } = null!;
        public DbSet<ZRT> ZRTs { get; set; } = null!;
        public DbSet<AppVersion> AppVersions { get; set; } = null!;
        public DbSet<UserApplicationDetail> UserApplicationDetails { get; set; } = null!;
        public DbSet<Configuration> Configurations { get; set; } = null!;
        public DbSet<SquareConfiguration> SquareConfigurations { get; set; } = null!;
        public DbSet<UserSquare> UserSquare { get; set; } = null!;
        public DbSet<StateMaster> StateMasters { get; set; } = null!;
        public DbSet<NoteMaster> NoteMasters { get; set; } = null!;
        public DbSet<AuditContact> AuditContacts { get; set; } = null!;
        public DbSet<AuditCustomer> AuditCustomers { get; set; } = null!;
        public DbSet<IPADSyncData> IPADSyncDatas { get; set; } = null!;
        public DbSet<ContactMaster> ContactMasters { get; set; } = null!;
        public DbSet<OrderMaster> OrderMasters { get; set; } = null!;
        public DbSet<AuditUserTax> AuditUserTaxes { get; set; } = null!;
        public DbSet<UserTaxStatement> UserTaxStatements { get; set; } = null!;
        public DbSet<ContactTypeMaster> ContactTypeMasters { get; set; } = null!;
        public DbSet<PositionMaster> PositionMasters { get; set; } = null!;
        public DbSet<RankMaster> RankMasters { get; set; } = null!;
        public DbSet<Web_Users> Web_Users { get; set; } = null!;
        public DbSet<OrderHistoryEmail> OrderHistoryEmails { get; set; } = null!;
        public DbSet<CustomerDistributor> CustomerDistributors { get; set; } = null!;
        public DbSet<LnkPOPItem> LnkPOPItems { get; set; } = null!;
        public DbSet<LnkRackItem> LnkRackItems { get; set; } = null!;
        public DbSet<BrandStyleMaster> BrandStyleMasters { get; set; } = null!;
        public DbSet<ActionHistory> ActionHistories { get; set; } = null!;
        public DbSet<RoleMaster> RoleMasters { get; set; } = null!;
        public DbSet<RegionMaster> RegionMasters { get; set; } = null!;
        public DbSet<SalesType> SalesTypes { get; set; } = null!;
        public DbSet<Calendar> Calendars { get; set; } = null!;
        public DbSet<vUserCustomer> vUserCustomers { get; set; } = null!;
        public DbSet<TobeCorrected> TobeCorrecteds { get; set; } = null!;
        public DbSet<TPTview> TPTviews { get; set; } = null!;
        public DbSet<UserCustomerList> UserCustomerLists { get; set; } = null!;
        public DbSet<vNestedUserTerritoryId> vNestedUserTerritoryIds { get; set; } = null!;
        public DbSet<ZRT1> ZRT1 { get; set; } = null!;
        public DbSet<ZRTU> ZRTUs { get; set; } = null!;
        public DbSet<Favorite> Favorites { get; set; } = null!;
        public DbSet<Promotion> Promotions { get; set; } = null!;
        public DbSet<AccountClassificationTypeMaster> AccountClassificationTypeMasters { get; set; } = null!;
        public DbSet<ContractProgram> ContractPrograms { get; set; } = null!;
        public DbSet<ProductMaster> ProductMasters { get; set; } = null!;
        public DbSet<CustomerActivityType> CustomerActivityTypes { get; set; } = null!;
        public DbSet<UserActivityType> UserActivityTypes { get; set; } = null!;
        public DbSet<CustomerDocumentType> CustomerDocumentTypes { get; set; } = null!;
        public DbSet<RackCategoryDetail> RackCategoryDetail { get; set; } = null!;
        public DbSet<RackCategoryMaster> RackCategoryMaster { get; set; } = null!;
        public DbSet<RackImage> RackImages { get; set; } = null!;
        public DbSet<SalesDocument> SalesDocuments { get; set; } = null!;
        public DbSet<CustomerMaster> CustomerMasters { get; set; } = null!;
        public DbSet<CallActivity> CallActivities { get; set; } = null!;
        public DbSet<UserMaster> UserMasters { get; set; } = null!;
        public DbSet<TerritoryMaster> TerritoryMasters { get; set; } = null!;
        public DbSet<AVPMaster> AVPMasters { get; set; } = null!;
        public DbSet<ZoneMaster> ZoneMasters { get; set; } = null!;
        public DbSet<BDMaster> BDMasters { get; set; } = null!;
        public DbSet<AuditLogin> AuditLogins { get; set; } = null!;
        public DbSet<CorporateProgram> CorporatePrograms { get; set; } = null!;
        public DbSet<Travel> Travels { get; set; } = null!;
        public DbSet<MapClassification> MapClassifications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DRLRepubicTobaccoEntities).Assembly);
        }
    }
}
