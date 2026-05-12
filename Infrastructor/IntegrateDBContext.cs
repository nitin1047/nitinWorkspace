using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Infrastructor.Models;

namespace Infrastructor
{
    public partial class IntegrateDbContext : DbContext
    {
        public IntegrateDbContext()
        {
        }

        public IntegrateDbContext(DbContextOptions<IntegrateDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<AmazonDelayOrder> AmazonDelayOrders { get; set; }

        public virtual DbSet<BulkOperationRequest> BulkOperationRequests { get; set; }

        public virtual DbSet<BulkOrderImportRequest> BulkOrderImportRequests { get; set; }

        public virtual DbSet<CostAnalysis> CostAnalyses { get; set; }

        public virtual DbSet<DatabaseVersion> DatabaseVersions { get; set; }

        public virtual DbSet<DatabaseVersion1> DatabaseVersions1 { get; set; }

        public virtual DbSet<DatabaseVersion2> DatabaseVersions2 { get; set; }

        public virtual DbSet<DboLogNlOld> DboLogNlOlds { get; set; }

        public virtual DbSet<DelayedInventoryQuantityTracking> DelayedInventoryQuantityTrackings { get; set; }

        public virtual DbSet<Empsalary> Empsalaries { get; set; }

        public virtual DbSet<ExternalLineItemInventoryMapping> ExternalLineItemInventoryMappings { get; set; }

        public virtual DbSet<FulfillmentProgram> FulfillmentPrograms { get; set; }

        public virtual DbSet<IntegrationSyncStatus> IntegrationSyncStatuses { get; set; }

        public virtual DbSet<IntegrationType> IntegrationTypes { get; set; }

        public virtual DbSet<IntegrationsSyncMetric> IntegrationsSyncMetrics { get; set; }

        public virtual DbSet<InventoryLastSyncCount> InventoryLastSyncCounts { get; set; }

        public virtual DbSet<InventoryLastSyncCountsClone> InventoryLastSyncCountsClones { get; set; }

        public virtual DbSet<InventorySyncLog> InventorySyncLogs { get; set; }

        public virtual DbSet<InventorySyncLog1> InventorySyncLogs1 { get; set; }

        public virtual DbSet<InventorySyncLogInventorySyncLogIdStg> InventorySyncLogInventorySyncLogIdStgs { get; set; }

        public virtual DbSet<InventorySyncLogStg> InventorySyncLogStgs { get; set; }

        public virtual DbSet<InventorySyncLogType> InventorySyncLogTypes { get; set; }

        public virtual DbSet<LineItemTrackingError> LineItemTrackingErrors { get; set; }

        public virtual DbSet<LineItemTrackingErrorLineItemTrackingErrorIdStg> LineItemTrackingErrorLineItemTrackingErrorIdStgs { get; set; }

        public virtual DbSet<LineItemTrackingErrorStg> LineItemTrackingErrorStgs { get; set; }

        public virtual DbSet<LineItemTrackingErrorTrackingUploadErrorIdStg> LineItemTrackingErrorTrackingUploadErrorIdStgs { get; set; }

        public virtual DbSet<LoadOrderCarrierMetric> LoadOrderCarrierMetrics { get; set; }

        public virtual DbSet<LogNl> LogNls { get; set; }

        public virtual DbSet<LogNlbigInt> LogNlbigInts { get; set; }

        public virtual DbSet<MasterSync> MasterSyncs { get; set; }

        public virtual DbSet<Merchant> Merchants { get; set; }

        public virtual DbSet<OrderActionLog> OrderActionLogs { get; set; }

        public virtual DbSet<OrderCarrierMetric> OrderCarrierMetrics { get; set; }

        public virtual DbSet<OrderIngestionError> OrderIngestionErrors { get; set; }

        public virtual DbSet<OrderIngestionErrorOrderIngestionErrorIdStg> OrderIngestionErrorOrderIngestionErrorIdStgs { get; set; }

        public virtual DbSet<OrderIngestionErrorStg> OrderIngestionErrorStgs { get; set; }

        public virtual DbSet<OrderIngestionErrorType> OrderIngestionErrorTypes { get; set; }

        public virtual DbSet<OrderIngestionLog> OrderIngestionLogs { get; set; }

        public virtual DbSet<OrderIngestionLog1> OrderIngestionLogs1 { get; set; }

        public virtual DbSet<OrderPullType> OrderPullTypes { get; set; }

        public virtual DbSet<ParagonIntegrationSetting> ParagonIntegrationSettings { get; set; }

        public virtual DbSet<PlatformCarrierNameMapping> PlatformCarrierNameMappings { get; set; }

        public virtual DbSet<PlatformConfiguration> PlatformConfigurations { get; set; }

        public virtual DbSet<PlatformOrderStatus> PlatformOrderStatuses { get; set; }

        public virtual DbSet<PlatformProgramCarrierMapping> PlatformProgramCarrierMappings { get; set; }

        public virtual DbSet<PlatformProgramMapping> PlatformProgramMappings { get; set; }

        public virtual DbSet<PlatformShipBobCarrierMapping> PlatformShipBobCarrierMappings { get; set; }

        public virtual DbSet<PlatformStoreMetadatum> PlatformStoreMetadata { get; set; }

        public virtual DbSet<ProductSyncLog> ProductSyncLogs { get; set; }

        public virtual DbSet<ProductSyncLogProductSyncLogIdStg> ProductSyncLogProductSyncLogIdStgs { get; set; }

        public virtual DbSet<ProductSyncLogStg> ProductSyncLogStgs { get; set; }

        public virtual DbSet<ProductSyncLogType> ProductSyncLogTypes { get; set; }

        public virtual DbSet<QrtzBlobTrigger> QrtzBlobTriggers { get; set; }

        public virtual DbSet<QrtzCalendar> QrtzCalendars { get; set; }

        public virtual DbSet<QrtzCronTrigger> QrtzCronTriggers { get; set; }

        public virtual DbSet<QrtzFiredTrigger> QrtzFiredTriggers { get; set; }

        public virtual DbSet<QrtzJobDetail> QrtzJobDetails { get; set; }

        public virtual DbSet<QrtzLock> QrtzLocks { get; set; }

        public virtual DbSet<QrtzPausedTriggerGrp> QrtzPausedTriggerGrps { get; set; }

        public virtual DbSet<QrtzSchedulerState> QrtzSchedulerStates { get; set; }

        public virtual DbSet<QrtzSimpleTrigger> QrtzSimpleTriggers { get; set; }

        public virtual DbSet<QrtzSimpropTrigger> QrtzSimpropTriggers { get; set; }

        public virtual DbSet<QrtzTrigger> QrtzTriggers { get; set; }

        public virtual DbSet<ShipmentLineItem> ShipmentLineItems { get; set; }

        public virtual DbSet<ShipmentTracking> ShipmentTrackings { get; set; }

        public virtual DbSet<SourceOrder> SourceOrders { get; set; }

        public virtual DbSet<SourceOrderLineItem> SourceOrderLineItems { get; set; }

        public virtual DbSet<StoreInvQtySyncStatus> StoreInvQtySyncStatuses { get; set; }

        public virtual DbSet<StoreInventoryQuantitySyncStatus> StoreInventoryQuantitySyncStatuses { get; set; }

        public virtual DbSet<SyncDetail> SyncDetails { get; set; }

        public virtual DbSet<SyncFailureErrorType> SyncFailureErrorTypes { get; set; }

        public virtual DbSet<SyncType> SyncTypes { get; set; }

        public virtual DbSet<SystemSettingsNl> SystemSettingsNls { get; set; }

        public virtual DbSet<TikTokIntegration> TikTokIntegrations { get; set; }

        public virtual DbSet<TrackingEventStatus> TrackingEventStatuses { get; set; }

        public virtual DbSet<TrackingUploadError> TrackingUploadErrors { get; set; }

        public virtual DbSet<TrackingUploadErrorStg> TrackingUploadErrorStgs { get; set; }

        public virtual DbSet<TrackingUploadErrorTrackingUploadErrorIdStg> TrackingUploadErrorTrackingUploadErrorIdStgs { get; set; }

        public virtual DbSet<TrackingUploadErrorType> TrackingUploadErrorTypes { get; set; }

        public virtual DbSet<TrackingUploadStatus> TrackingUploadStatuses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer("Name=ConnectionStrings:DefaultConnection");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AmazonDelayOrder>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("AmazonDelayOrder", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.OperationId).HasDefaultValueSql("(NULL)");
                entity.Property(e => e.ReleaseAt).HasDefaultValueSql("(sysutcdatetime())");
            });

            modelBuilder.Entity<BulkOperationRequest>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__BulkOper__3214EC07A73E8C00");

                entity
                    .ToTable("BulkOperationRequest", tb => tb.HasComment("Bulk operation requests with support for both external and internal request tracking. Includes Type classification for different operation categories."))
                    .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("BulkOperationRequest", "History");
                        ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                        ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                    }));

                entity.HasIndex(e => e.InternalRequestId, "IX_BulkOperationRequest_InternalRequestId")
                    .HasFilter("([InternalRequestId] IS NOT NULL)")
                    .HasFillFactor(85);

                entity.HasIndex(e => e.StoreIntegrationId, "IX_BulkOperationRequest_StoreIntegration").HasFillFactor(85);

                entity.HasIndex(e => new { e.Type, e.Status }, "IX_BulkOperationRequest_Type_Status").HasFillFactor(85);
            });

            modelBuilder.Entity<BulkOrderImportRequest>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__tmp_ms_x__3214EC07D803784B");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("BulkOrderImportRequests", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));
            });

            modelBuilder.Entity<CostAnalysis>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__CostAnal__3214EC07546EA5A1");
            });

            modelBuilder.Entity<DatabaseVersion>(entity =>
            {
                entity.Property(e => e.VersionId).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<DatabaseVersion1>(entity =>
            {
                entity.HasKey(e => e.DatabaseVersionId).HasName("PKDatabaseVersion");

                entity.Property(e => e.DatabaseVersionId).ValueGeneratedNever();
                entity.Property(e => e.CreatedBy).HasDefaultValue("");
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");
                entity.Property(e => e.ModifiedBy).HasDefaultValue("");
                entity.Property(e => e.ModifiedOn).HasDefaultValueSql("(getutcdate())");
            });

            modelBuilder.Entity<DatabaseVersion2>(entity =>
            {
                entity.HasKey(e => e.DatabaseVersionId).HasName("PK_IPSDatabaseVersion");

                entity.Property(e => e.DatabaseVersionId).ValueGeneratedNever();
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");
            });

            modelBuilder.Entity<DboLogNlOld>(entity =>
            {
                entity.HasKey(e => e.LogId).HasName("PK__LogNL__5E5499A84F661CD7");
            });

            modelBuilder.Entity<DelayedInventoryQuantityTracking>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_DelayedInventory");

                entity
                    .ToTable("DelayedInventoryQuantityTracking", tb => tb.HasComment("Tracks delayed inventory quantities from orders for accurate inventory level syncing back to platforms. Links to SourceOrders for order details."))
                    .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("DelayedInventoryQuantityTracking", "History");
                        ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                        ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                    }));

                entity.HasIndex(e => new { e.InventoryId, e.IsActive }, "IX_DelayedInventoryQuantityTracking_Inventory")
                    .HasFilter("([IsActive]=(1))")
                    .HasFillFactor(85);

                entity.HasIndex(e => new { e.ReleaseTimestamp, e.IsActive }, "IX_DelayedInventoryQuantityTracking_Release")
                    .HasFilter("([IsActive]=(1))")
                    .HasFillFactor(85);

                entity.HasIndex(e => new { e.UserId, e.StoreReferenceId }, "IX_DelayedInventoryQuantityTracking_SourceOrder").HasFillFactor(85);

                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.ModifiedAt).HasDefaultValueSql("(sysutcdatetime())");
            });

            modelBuilder.Entity<Empsalary>(entity =>
            {
                entity.Property(e => e.EmpId).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<ExternalLineItemInventoryMapping>(entity =>
            {
                entity
                    .ToTable(tb => tb.HasComment("Maps source line items to internal inventory. If COUNT(*)>1 for a SourceOrderLineItemId, its a bundle. ResolutionType in SourceOrderLineItems indicates the type."))
                    .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("ExternalLineItemInventoryMappings", "History");
                        ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                        ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                    }));

                entity.HasIndex(e => e.InventoryId, "IX_ExternalLineItemInventoryMappings_InventoryId").HasFillFactor(85);

                entity.HasIndex(e => e.SourceOrderLineItemId, "IX_ExternalLineItemInventoryMappings_LineItemId").HasFillFactor(85);

                entity.Property(e => e.InsertDate).HasDefaultValueSql("(sysutcdatetime())");

                entity.HasOne(d => d.SourceOrderLineItem).WithMany(p => p.ExternalLineItemInventoryMappings)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ExternalLineItemInventoryMappings_LineItems");
            });

            modelBuilder.Entity<FulfillmentProgram>(entity =>
            {
                entity.HasKey(e => e.FulfillmentProgramId).HasName("PK_FulfillmentProgramId");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("FulfillmentProgram", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.FulfillmentProgramId).ValueGeneratedNever();
            });

            modelBuilder.Entity<IntegrationSyncStatus>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("IntegrationSyncStatus", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.StatusId).ValueGeneratedNever();
            });

            modelBuilder.Entity<IntegrationType>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("IntegrationType", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));
            });

            modelBuilder.Entity<IntegrationsSyncMetric>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__tmp_ms_x__3214EC073ACA2B73");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("IntegrationsSyncMetrics", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.InsertDateTime).HasDefaultValueSql("(sysutcdatetime())");

                entity.HasOne(d => d.ErrorTypeNavigation).WithMany(p => p.IntegrationsSyncMetrics)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_IntegrationsSyncMetrics_SyncFailureErrorType");

                entity.HasOne(d => d.SyncTypeNavigation).WithMany(p => p.IntegrationsSyncMetrics)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_IntegrationsSyncMetrics_SyncType");
            });

            modelBuilder.Entity<InventoryLastSyncCount>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__tmp_ms_x__3214EC2719D0B560");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("InventoryLastSyncCounts", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));
            });

            modelBuilder.Entity<InventorySyncLog>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("InventorySyncLog", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.LogTimeStamp).HasDefaultValueSql("(sysutcdatetime())");

                entity.HasOne(d => d.InventorySyncLogType).WithMany(p => p.InventorySyncLogs)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_InventorySyncLogTypeId");
            });

            modelBuilder.Entity<InventorySyncLog1>(entity =>
            {
                entity.HasKey(e => e.InventorySyncLogId).HasName("PK_telemetry_InventorySyncLog");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("telemetry_InventorySyncLog", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.LogTimeStamp).HasDefaultValueSql("(sysutcdatetime())");

                entity.HasOne(d => d.InventorySyncLogType).WithMany(p => p.InventorySyncLog1s)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_telemetry_InventorySyncLog_InventorySyncLogTypeId");
            });

            modelBuilder.Entity<InventorySyncLogInventorySyncLogIdStg>(entity =>
            {
                entity.HasIndex(e => e.InventorySyncLogId, "idx_archive_InventorySyncLog_InventorySyncLogId_stg").IsClustered();
            });

            modelBuilder.Entity<InventorySyncLogStg>(entity =>
            {
                entity.HasIndex(e => e.InventorySyncLogId, "idx_archive_InventorySyncLog_stg").IsClustered();
            });

            modelBuilder.Entity<InventorySyncLogType>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("InventorySyncLogType", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.InventorySyncLogTypeId).ValueGeneratedNever();
            });

            modelBuilder.Entity<LineItemTrackingError>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("LineItemTrackingError", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.HasOne(d => d.ErrorType).WithMany(p => p.LineItemTrackingErrors)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ErrorTypeId");

                entity.HasOne(d => d.TrackingUploadError).WithMany(p => p.LineItemTrackingErrors)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TrackingUploadErrorId");
            });

            modelBuilder.Entity<LineItemTrackingErrorLineItemTrackingErrorIdStg>(entity =>
            {
                entity.HasIndex(e => e.LineItemTrackingErrorId, "idx_archive_LineItemTrackingError_LineItemTrackingErrorId_stg").IsClustered();
            });

            modelBuilder.Entity<LineItemTrackingErrorStg>(entity =>
            {
                entity.HasIndex(e => e.LineItemTrackingErrorId, "idx_archive_LineItemTrackingError_stg").IsClustered();
            });

            modelBuilder.Entity<LineItemTrackingErrorTrackingUploadErrorIdStg>(entity =>
            {
                entity.HasIndex(e => e.LineItemTrackingErrorId, "idx_archive_LineItemTrackingError_TrackingUploadErrorId_stg").IsClustered();
            });

            modelBuilder.Entity<LogNl>(entity =>
            {
                entity.ToView("LogNL");

                entity.Property(e => e.LogId).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<LogNlbigInt>(entity =>
            {
                entity.HasKey(e => e.LogId).HasName("PK__LogNLBig__5E5499A887343582");
            });

            modelBuilder.Entity<MasterSync>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("MasterSync", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.HasIndex(e => e.TenantName, "UX_MasterSync_TenantName_StatusId_InProgress")
                    .IsUnique()
                    .HasFilter("([StatusId]=(1))")
                    .HasFillFactor(81);

                entity.HasOne(d => d.IntegrationType).WithMany(p => p.MasterSyncs)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MasterSync_IntegrationTypeId");

                entity.HasOne(d => d.Status).WithMany(p => p.MasterSyncs)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MasterSync_StatusId");
            });

            modelBuilder.Entity<Merchant>(entity =>
            {
                entity.HasKey(e => e.MerchantId).HasName("PK_MerchantId");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("Merchant", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.MerchantId).ValueGeneratedNever();
            });

            modelBuilder.Entity<OrderActionLog>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("OrderActionLog", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.InsertTimeStamp).HasDefaultValueSql("(sysutcdatetime())");

                entity.HasOne(d => d.User).WithMany(p => p.OrderActionLogs)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_UserId_MerchantId");
            });

            modelBuilder.Entity<OrderCarrierMetric>(entity =>
            {
                entity.HasKey(e => e.OrderId).IsClustered(false);

                entity.HasIndex(e => new { e.FulfillmentCenterId, e.BillableWeightOunces, e.InsertDate }, "IX_OrderCarrierMetrics_FulfillmentCenterId_BillableWeightOunces_InsertDate").IsClustered();

                entity.Property(e => e.OrderId).ValueGeneratedNever();
                entity.Property(e => e.InsertDate).HasDefaultValueSql("(sysutcdatetime())");
            });

            modelBuilder.Entity<OrderIngestionError>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("OrderIngestionError", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.ErrorTime).HasDefaultValueSql("(sysutcdatetime())");

                entity.HasOne(d => d.OrderIngestionErrorType).WithMany(p => p.OrderIngestionErrors)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_OrderIngestionErrorTypeId");

                entity.HasOne(d => d.OrderPullType).WithMany(p => p.OrderIngestionErrors)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_OrderPullTypeId");
            });

            modelBuilder.Entity<OrderIngestionErrorOrderIngestionErrorIdStg>(entity =>
            {
                entity.HasIndex(e => e.OrderIngestionErrorId, "idx_archive_OrderIngestionError_OrderIngestionErrorId_stg").IsClustered();
            });

            modelBuilder.Entity<OrderIngestionErrorStg>(entity =>
            {
                entity.HasIndex(e => e.OrderIngestionErrorId, "idx_archive_OrderIngestionError_stg").IsClustered();
            });

            modelBuilder.Entity<OrderIngestionErrorType>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("OrderIngestionErrorType", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.OrderIngestionErrorTypeId).ValueGeneratedNever();
            });

            modelBuilder.Entity<OrderIngestionLog>(entity =>
            {
                entity.HasIndex(e => new { e.ValidTo, e.ValidFrom }, "ix_OrderIngestionLog").IsClustered();
            });

            modelBuilder.Entity<OrderIngestionLog1>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("telemetry_OrderIngestionLog", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.HasIndex(e => new { e.ErrorTypeId, e.EventTimestamp }, "IX_OrderIngestionLog_ErrorTypeId_EventTimestamp").HasFilter("([ErrorTypeId] IS NOT NULL)");

                entity.Property(e => e.EventTimestamp).HasDefaultValueSql("(sysutcdatetime())");
                entity.Property(e => e.InsertTimestamp).HasDefaultValueSql("(sysutcdatetime())");
            });

            modelBuilder.Entity<OrderPullType>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("OrderPullType", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));
            });

            modelBuilder.Entity<ParagonIntegrationSetting>(entity =>
            {
                entity.HasKey(e => e.IntegrationId).HasName("PK__ParagonI__D89568352967ABC9");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("ParagonIntegrationSetting", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.InsertDate).HasDefaultValueSql("(sysutcdatetime())");
            });

            modelBuilder.Entity<PlatformCarrierNameMapping>(entity =>
            {
                entity.HasKey(e => e.PlatformCarrierNameMappingId).HasName("PK__Platform__110385EE47C5A55D");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("PlatformCarrierNameMapping", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));
            });

            modelBuilder.Entity<PlatformConfiguration>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("PlatformConfiguration", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysutcdatetime())");
                entity.Property(e => e.Enabled).HasDefaultValue(true);
                entity.Property(e => e.ModifiedBy).HasDefaultValue(1);
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(sysutcdatetime())");
            });

            modelBuilder.Entity<PlatformOrderStatus>(entity =>
            {
                entity.HasKey(e => e.PlatformOrderStatusId).HasName("PK_PlatformOrderStatusId");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("PlatformOrderStatus", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.StatusUpdateTime).HasDefaultValueSql("(sysutcdatetime())");
            });

            modelBuilder.Entity<PlatformProgramCarrierMapping>(entity =>
            {
                entity.HasKey(e => e.PlatformProgramCarrierMappingId).HasName("PK_PlatformProgramCarrierMappingId");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("PlatformProgramCarrierMapping", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.PlatformProgramCarrierMappingId).ValueGeneratedNever();

                entity.HasOne(d => d.PlatformProgramMapping).WithMany(p => p.PlatformProgramCarrierMappings)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PlatformProgramMappingId");
            });

            modelBuilder.Entity<PlatformProgramMapping>(entity =>
            {
                entity.HasKey(e => e.PlatformProgramMappingId).HasName("PK_PlatformProgramMappingId");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("PlatformProgramMapping", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.PlatformProgramMappingId).ValueGeneratedNever();

                entity.HasOne(d => d.FulfillmentProgram).WithMany(p => p.PlatformProgramMappings)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FulfillmentProgramId");
            });

            modelBuilder.Entity<PlatformShipBobCarrierMapping>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("PlatformShipBobCarrierMapping", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));
            });

            modelBuilder.Entity<PlatformStoreMetadatum>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("PlatformStoreMetadata", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(sysutcdatetime())");
            });

            modelBuilder.Entity<ProductSyncLog>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("ProductSyncLog", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.FailedProductsCount).HasDefaultValueSql("(NULL)");
                entity.Property(e => e.LogTimeStamp).HasDefaultValueSql("(sysutcdatetime())");

                entity.HasOne(d => d.ProductSyncLogType).WithMany(p => p.ProductSyncLogs)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ProductSyncLogTypeId");
            });

            modelBuilder.Entity<ProductSyncLogProductSyncLogIdStg>(entity =>
            {
                entity.HasIndex(e => e.ProductSyncLogId, "idx_archive_ProductSyncLog_ProductSyncLogId_stg").IsClustered();
            });

            modelBuilder.Entity<ProductSyncLogStg>(entity =>
            {
                entity.HasIndex(e => e.ProductSyncLogId, "idx_archive_ProductSyncLog_stg").IsClustered();
            });

            modelBuilder.Entity<ProductSyncLogType>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("ProductSyncLogType", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.ProductSyncLogTypeId).ValueGeneratedNever();
            });

            modelBuilder.Entity<QrtzBlobTrigger>(entity =>
            {
                entity.HasOne(d => d.QrtzTrigger).WithOne(p => p.QrtzBlobTrigger)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_QRTZ_BLOB_TRIGGERS_QRTZ_TRIGGERS");
            });

            modelBuilder.Entity<QrtzCronTrigger>(entity =>
            {
                entity.HasOne(d => d.QrtzTrigger).WithOne(p => p.QrtzCronTrigger)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_QRTZ_CRON_TRIGGERS_QRTZ_TRIGGERS");
            });

            modelBuilder.Entity<QrtzSimpleTrigger>(entity =>
            {
                entity.HasOne(d => d.QrtzTrigger).WithOne(p => p.QrtzSimpleTrigger)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_QRTZ_SIMPLE_TRIGGERS_QRTZ_TRIGGERS");
            });

            modelBuilder.Entity<QrtzSimpropTrigger>(entity =>
            {
                entity.HasOne(d => d.QrtzTrigger).WithOne(p => p.QrtzSimpropTrigger)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_QRTZ_SIMPROP_TRIGGERS_QRTZ_TRIGGERS");
            });

            modelBuilder.Entity<QrtzTrigger>(entity =>
            {
                entity.HasOne(d => d.QrtzJobDetail).WithMany(p => p.QrtzTriggers)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_QRTZ_TRIGGERS_QRTZ_JOB_DETAILS");
            });

            modelBuilder.Entity<ShipmentLineItem>(entity =>
            {
                entity
                    .ToTable(tb => tb.HasComment("Many-to-many junction table: Tracks which line items are in which shipments. Supports partial fulfillment where one line item spans multiple shipments."))
                    .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("ShipmentLineItems", "History");
                        ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                        ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                    }));

                entity.HasIndex(e => e.SourceOrderLineItemId, "IX_ShipmentLineItems_LineItemId").HasFillFactor(85);

                entity.HasIndex(e => e.ShipmentTrackingId, "IX_ShipmentLineItems_ShipmentId").HasFillFactor(85);

                entity.Property(e => e.InsertDate).HasDefaultValueSql("(sysutcdatetime())");

                entity.HasOne(d => d.ShipmentTracking).WithMany(p => p.ShipmentLineItems).HasConstraintName("FK_ShipmentLineItems_ShipmentTracking");

                entity.HasOne(d => d.SourceOrderLineItem).WithMany(p => p.ShipmentLineItems)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ShipmentLineItems_SourceOrderLineItems");
            });

            modelBuilder.Entity<ShipmentTracking>(entity =>
            {
                entity
                    .ToTable("ShipmentTracking", tb => tb.HasComment("Shipment tracking header. Line items tracked via ShipmentLineItems junction table. Jobs query by ShipmentTrackingStatus=2 and UpdatedAt."))
                    .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("ShipmentTracking", "History");
                        ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                        ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                    }));

                entity.HasIndex(e => e.ShipmentId, "IX_ShipmentTracking_ShipmentId").HasFillFactor(85);

                entity.HasIndex(e => new { e.SourceOrderId, e.ShipmentTrackingStatus }, "IX_ShipmentTracking_SourceOrderStatus").HasFillFactor(85);

                entity.HasIndex(e => new { e.ShipmentTrackingStatus, e.UpdatedAt }, "IX_ShipmentTracking_StatusUpdated")
                    .HasFilter("([ShipmentTrackingStatus]=(0))")
                    .HasFillFactor(85);

                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");

                entity.HasOne(d => d.SourceOrder).WithMany(p => p.ShipmentTrackings).HasConstraintName("FK_ShipmentTracking_SourceOrders");
            });

            modelBuilder.Entity<SourceOrder>(entity =>
            {
                entity
                    .ToTable(tb => tb.HasComment("External order references from ecommerce platforms. UserId and StoreIntegrationId identify the merchant."))
                    .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("SourceOrders", "History");
                        ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                        ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                    }));

                entity.HasIndex(e => e.ProcessingStatus, "IX_SourceOrders_ProcessingStatus").HasFillFactor(85);

                entity.HasIndex(e => new { e.UserId, e.ProcessingStatus }, "IX_SourceOrders_UserStore").HasFillFactor(85);

                entity.HasIndex(e => new { e.UserId, e.StoreReferenceId }, "IX_SourceOrders_UserStoreRef").HasFillFactor(85);

                entity.Property(e => e.InsertDate).HasDefaultValueSql("(sysutcdatetime())");
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasOne(d => d.OrderIngestionErrorType).WithMany(p => p.SourceOrders)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_SourceOrders_OrderIngestionErrorTypeId");
            });

            modelBuilder.Entity<SourceOrderLineItem>(entity =>
            {
                entity
                    .ToTable(tb => tb.HasComment("Line items from external orders. FulfilledQuantity is updated after pushing to Shopify."))
                    .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("SourceOrderLineItems", "History");
                        ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                        ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                    }));

                entity.HasIndex(e => e.SourceOrderId, "IX_SourceOrderLineItems_SourceOrderId").HasFillFactor(85);

                entity.Property(e => e.InsertDate).HasDefaultValueSql("(sysutcdatetime())");
                entity.Property(e => e.IsIncluded).HasDefaultValue(true);

                entity.HasOne(d => d.SourceOrder).WithMany(p => p.SourceOrderLineItems).HasConstraintName("FK_SourceOrderLineItems_SourceOrders");
            });

            modelBuilder.Entity<StoreInvQtySyncStatus>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__StoreInv__3214EC27A3ADF33E");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("StoreInvQtySyncStatuses", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));
            });

            modelBuilder.Entity<StoreInventoryQuantitySyncStatus>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__StoreInv__3214EC27353219BB");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("StoreInventoryQuantitySyncStatuses", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));
            });

            modelBuilder.Entity<SyncDetail>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("SyncDetail", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.HasOne(d => d.MasterSync).WithMany(p => p.SyncDetails)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_SyncDetail_MasterSyncId");

                entity.HasOne(d => d.Status).WithMany(p => p.SyncDetails)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_SyncDetail_StatusId");

                entity.HasOne(d => d.SyncType).WithMany(p => p.SyncDetails)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_SyncDetail_SyncTypeId");
            });

            modelBuilder.Entity<SyncFailureErrorType>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__SyncFail__3214EC07BF7FF5FD");

                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("SyncFailureErrorType", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            modelBuilder.Entity<SyncType>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("SyncType", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.SyncTypeId).ValueGeneratedNever();
            });

            modelBuilder.Entity<SystemSettingsNl>(entity =>
            {
                entity.HasKey(e => e.SystemSettingId).HasName("PK__SystemSe__0191E9BD1DE9C044");
            });

            modelBuilder.Entity<TikTokIntegration>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("TikTokIntegrations", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.StoreIntegrationId).ValueGeneratedNever();
                entity.Property(e => e.TokenStatus).HasDefaultValue(1);
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");
            });

            modelBuilder.Entity<TrackingEventStatus>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("TrackingEventStatus", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.TrackingEventStatusId).ValueGeneratedNever();
            });

            modelBuilder.Entity<TrackingUploadError>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("TrackingUploadError", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.ErrorTime).HasDefaultValueSql("(sysutcdatetime())");

                entity.HasOne(d => d.TrackingUploadErrorType).WithMany(p => p.TrackingUploadErrors)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TrackingUploadErrorTypeId");
            });

            modelBuilder.Entity<TrackingUploadErrorStg>(entity =>
            {
                entity.HasIndex(e => e.TrackingUploadErrorId, "idx_archive_TrackingUploadError_stg").IsClustered();
            });

            modelBuilder.Entity<TrackingUploadErrorTrackingUploadErrorIdStg>(entity =>
            {
                entity.HasIndex(e => e.TrackingUploadErrorId, "idx_archive_TrackingUploadError_TrackingUploadErrorId_stg").IsClustered();
            });

            modelBuilder.Entity<TrackingUploadErrorType>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("TrackingUploadErrorType", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.Property(e => e.TrackingUploadErrorTypeId).ValueGeneratedNever();
            });

            modelBuilder.Entity<TrackingUploadStatus>(entity =>
            {
                entity.ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("TrackingUploadStatus", "History");
                    ttb
                        .HasPeriodStart("ValidFrom")
                        .HasColumnName("ValidFrom");
                    ttb
                        .HasPeriodEnd("ValidTo")
                        .HasColumnName("ValidTo");
                }));

                entity.HasOne(d => d.TrackingEventStatus).WithMany(p => p.TrackingUploadStatuses).HasConstraintName("FK_TrackingEventStatusId");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
