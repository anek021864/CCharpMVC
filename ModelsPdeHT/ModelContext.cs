using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace JobRequestTDM.ModelsPdeHT;

public partial class ModelContext : DbContext
{
    public ModelContext()
    {
    }

    public ModelContext(DbContextOptions<ModelContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Approval> Approvals { get; set; }

    public virtual DbSet<DeliverySlip> DeliverySlips { get; set; }

    public virtual DbSet<DeliverySlipApproval> DeliverySlipApprovals { get; set; }

    public virtual DbSet<DeliveryStatus> DeliveryStatuses { get; set; }

    public virtual DbSet<IChietechLevel1> IChietechLevel1s { get; set; }

    public virtual DbSet<IChietechLevel4> IChietechLevel4s { get; set; }

    public virtual DbSet<JobRequest> JobRequests { get; set; }

    public virtual DbSet<JobStatus> JobStatuses { get; set; }

    public virtual DbSet<TChietechAdmin> TChietechAdmins { get; set; }

    public virtual DbSet<TChietechLibrary> TChietechLibraries { get; set; }

    public virtual DbSet<TMaintenanceCoversheet> TMaintenanceCoversheets { get; set; }

    public virtual DbSet<TMaintenanceJ3Check> TMaintenanceJ3Checks { get; set; }

    public virtual DbSet<TMaintenanceJpCheck> TMaintenanceJpChecks { get; set; }

    public virtual DbSet<TMaintenanceM1Present> TMaintenanceM1Presents { get; set; }

    public virtual DbSet<TMaintenanceMApprove> TMaintenanceMApproves { get; set; }

    public virtual DbSet<TMaintenanceModel> TMaintenanceModels { get; set; }

    public virtual DbSet<TMaintenanceToolForSearch> TMaintenanceToolForSearches { get; set; }

    public virtual DbSet<TMaintenanceTroubleSearch> TMaintenanceTroubleSearches { get; set; }

    public virtual DbSet<TMaintenanceTss> TMaintenanceTsses { get; set; }

    public virtual DbSet<TMaintenanceUser> TMaintenanceUsers { get; set; }

    public virtual DbSet<TPmCheckCover> TPmCheckCovers { get; set; }

    public virtual DbSet<TPmCheckMaster> TPmCheckMasters { get; set; }

    public virtual DbSet<TPmCheckPoin> TPmCheckPoins { get; set; }

    public virtual DbSet<TPmContent> TPmContents { get; set; }

    public virtual DbSet<TPmCriterion> TPmCriteria { get; set; }

    public virtual DbSet<TPmGroup> TPmGroups { get; set; }

    public virtual DbSet<TPmModel> TPmModels { get; set; }

    public virtual DbSet<TPmPlan> TPmPlans { get; set; }

    public virtual DbSet<TPmPlanCover> TPmPlanCovers { get; set; }

    public virtual DbSet<TPmPlanList> TPmPlanLists { get; set; }

    public virtual DbSet<TPmRecord> TPmRecords { get; set; }

    public virtual DbSet<TPmRecordReport> TPmRecordReports { get; set; }

    public virtual DbSet<TPmRecordRevcheck> TPmRecordRevchecks { get; set; }

    public virtual DbSet<TProblemApproval> TProblemApprovals { get; set; }

    public virtual DbSet<TProblemBusiness> TProblemBusinesses { get; set; }

    public virtual DbSet<TProblemCause> TProblemCauses { get; set; }

    public virtual DbSet<TProblemCauseTroble> TProblemCauseTrobles { get; set; }

    public virtual DbSet<TProblemFlow> TProblemFlows { get; set; }

    public virtual DbSet<TProblemJigType> TProblemJigTypes { get; set; }

    public virtual DbSet<TProblemNoiseTarget> TProblemNoiseTargets { get; set; }

    public virtual DbSet<TProblemRecoad> TProblemRecoads { get; set; }

    public virtual DbSet<TProblemTssTarget> TProblemTssTargets { get; set; }

    public virtual DbSet<TRepairjigCoversheet> TRepairjigCoversheets { get; set; }

    public virtual DbSet<TRepairjigStatus> TRepairjigStatuses { get; set; }

    public virtual DbSet<TStjigApproveRate> TStjigApproveRates { get; set; }

    public virtual DbSet<TStjigBudget> TStjigBudgets { get; set; }

    public virtual DbSet<TStjigCatgory> TStjigCatgories { get; set; }

    public virtual DbSet<TStjigCell> TStjigCells { get; set; }

    public virtual DbSet<TStjigCenter> TStjigCenters { get; set; }

    public virtual DbSet<TStjigCenterHistory> TStjigCenterHistories { get; set; }

    public virtual DbSet<TStjigClassifier> TStjigClassifiers { get; set; }

    public virtual DbSet<TStjigControlBudget> TStjigControlBudgets { get; set; }

    public virtual DbSet<TStjigControlBudgetEp> TStjigControlBudgetEps { get; set; }

    public virtual DbSet<TStjigCountLabel> TStjigCountLabels { get; set; }

    public virtual DbSet<TStjigCurrency> TStjigCurrencies { get; set; }

    public virtual DbSet<TStjigDesignCost> TStjigDesignCosts { get; set; }

    public virtual DbSet<TStjigHisOrderTdm> TStjigHisOrderTdms { get; set; }

    public virtual DbSet<TStjigHistory> TStjigHistories { get; set; }

    public virtual DbSet<TStjigInvenGruop> TStjigInvenGruops { get; set; }

    public virtual DbSet<TStjigJiglist> TStjigJiglists { get; set; }

    public virtual DbSet<TStjigLocation> TStjigLocations { get; set; }

    public virtual DbSet<TStjigMember> TStjigMembers { get; set; }

    public virtual DbSet<TStjigModel> TStjigModels { get; set; }

    public virtual DbSet<TStjigModelName> TStjigModelNames { get; set; }

    public virtual DbSet<TStjigNumberControl> TStjigNumberControls { get; set; }

    public virtual DbSet<TStjigOrderjig> TStjigOrderjigs { get; set; }

    public virtual DbSet<TStjigOrderjigSpare> TStjigOrderjigSpares { get; set; }

    public virtual DbSet<TStjigPartRequest> TStjigPartRequests { get; set; }

    public virtual DbSet<TStjigPartRequestCover> TStjigPartRequestCovers { get; set; }

    public virtual DbSet<TStjigPartSumary> TStjigPartSumaries { get; set; }

    public virtual DbSet<TStjigPay> TStjigPays { get; set; }

    public virtual DbSet<TStjigPhase> TStjigPhases { get; set; }

    public virtual DbSet<TStjigPosition> TStjigPositions { get; set; }

    public virtual DbSet<TStjigProductGroup> TStjigProductGroups { get; set; }

    public virtual DbSet<TStjigProxid> TStjigProxids { get; set; }

    public virtual DbSet<TStjigReply> TStjigReplies { get; set; }

    public virtual DbSet<TStjigRequest> TStjigRequests { get; set; }

    public virtual DbSet<TStjigScrap> TStjigScraps { get; set; }

    public virtual DbSet<TStjigSendingControl> TStjigSendingControls { get; set; }

    public virtual DbSet<TStjigSendingFormat> TStjigSendingFormats { get; set; }

    public virtual DbSet<TStjigStatusSending> TStjigStatusSendings { get; set; }

    public virtual DbSet<TStjigStatusTransfer> TStjigStatusTransfers { get; set; }

    public virtual DbSet<TStjigStatusUsing> TStjigStatusUsings { get; set; }

    public virtual DbSet<TStjigStatuslabel> TStjigStatuslabels { get; set; }

    public virtual DbSet<TStjigStock> TStjigStocks { get; set; }

    public virtual DbSet<TStjigSubcatgory> TStjigSubcatgories { get; set; }

    public virtual DbSet<TStjigSupplier> TStjigSuppliers { get; set; }

    public virtual DbSet<TStjigTdmCategory> TStjigTdmCategories { get; set; }

    public virtual DbSet<TStjigTdmControl> TStjigTdmControls { get; set; }

    public virtual DbSet<TStjigTdmDetail> TStjigTdmDetails { get; set; }

    public virtual DbSet<TStjigTdmJoin> TStjigTdmJoins { get; set; }

    public virtual DbSet<TStjigTdmProdDetail> TStjigTdmProdDetails { get; set; }

    public virtual DbSet<TStjigTdmProdFunction> TStjigTdmProdFunctions { get; set; }

    public virtual DbSet<TStjigTdmProdStep> TStjigTdmProdSteps { get; set; }

    public virtual DbSet<TStjigTdmType> TStjigTdmTypes { get; set; }

    public virtual DbSet<TStjigTopic> TStjigTopics { get; set; }

    public virtual DbSet<TStjigTransfer> TStjigTransfers { get; set; }

    public virtual DbSet<TStjigType> TStjigTypes { get; set; }

    public virtual DbSet<TStjigUse> TStjigUses { get; set; }

    public virtual DbSet<TStjigUsing> TStjigUsings { get; set; }

    public virtual DbSet<TView306> TView306s { get; set; }

    public virtual DbSet<V306Pde> V306Pdes { get; set; }

    public virtual DbSet<VChampPdejJigOrder> VChampPdejJigOrders { get; set; }

    public virtual DbSet<VCountDebuging> VCountDebugings { get; set; }

    public virtual DbSet<VCountReceived> VCountReceiveds { get; set; }

    public virtual DbSet<VCountSending> VCountSendings { get; set; }

    public virtual DbSet<VCountTotal> VCountTotals { get; set; }

    public virtual DbSet<VCountWaitreceived> VCountWaitreceiveds { get; set; }

    public virtual DbSet<VCountWaitsending> VCountWaitsendings { get; set; }

    public virtual DbSet<VJignetJigname> VJignetJignames { get; set; }

    public virtual DbSet<VJignetPrPass> VJignetPrPasses { get; set; }

    public virtual DbSet<VJoin> VJoins { get; set; }

    public virtual DbSet<VJoinStock> VJoinStocks { get; set; }

    public virtual DbSet<VModel> VModels { get; set; }

    public virtual DbSet<VPmRecord> VPmRecords { get; set; }

    public virtual DbSet<VScrap> VScraps { get; set; }

    public virtual DbSet<VStjigTopfail> VStjigTopfails { get; set; }

    public virtual DbSet<VStock> VStocks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseOracle("Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=PDE-DB-TEST)(PORT=1521))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=jigdwhtest)));User ID=jigctrltest_ht;Password=jigctrltest_ht;Persist Security Info=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("JIGCTRLTEST_HT");

        modelBuilder.Entity<Approval>(entity =>
        {
            entity.HasKey(e => new { e.JobNumber, e.StatusId });

            entity.ToTable("Approval");

            entity.Property(e => e.JobNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StatusId)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.ApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UserId)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DeliverySlip>(entity =>
        {
            entity.HasKey(e => e.IssueNo);

            entity.ToTable("DeliverySlip");

            entity.Property(e => e.IssueNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Attention)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.AttentionContactName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CurrentStatusId)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.DivContactName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Division)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InspectionResult)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.IssueDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.IssueDelivery)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Issue_Delivery");
            entity.Property(e => e.JobNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.OrderNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DeliverySlipApproval>(entity =>
        {
            entity.HasKey(e => new { e.IssueNo, e.StatusId });

            entity.ToTable("DeliverySlipApproval");

            entity.Property(e => e.IssueNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StatusId)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.ApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UserId)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DeliveryStatus>(entity =>
        {
            entity.HasKey(e => e.IdStatus).HasName("DELIVERYSTATUS_PK");

            entity.ToTable("DeliveryStatus");

            entity.Property(e => e.IdStatus)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Process)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StatusName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<IChietechLevel1>(entity =>
        {
            entity.HasKey(e => e.Lvl1).HasName("I_CHIETECH_LEVEL1_PK");

            entity.ToTable("I_CHIETECH_LEVEL1");

            entity.Property(e => e.Lvl1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LVL1");
            entity.Property(e => e.Lvl1Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LVL1_NAME");
        });

        modelBuilder.Entity<IChietechLevel4>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("I_CHIETECH_LEVEL4");

            entity.Property(e => e.Lvl4)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LVL4");
            entity.Property(e => e.Lvl4Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LVL4_NAME");
        });

        modelBuilder.Entity<JobRequest>(entity =>
        {
            entity.HasKey(e => e.JobNumber);

            entity.ToTable("JobRequest");

            entity.Property(e => e.JobNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.AbilityAdjustment)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.AbilityAdjustmentRemark)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.AccountCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Amount)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BudgetCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ChargeWc)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("ChargeWC");
            entity.Property(e => e.Classify)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CompleteDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ContactPers)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CurrentStatusId)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("CurrentStatusID");
            entity.Property(e => e.DeliveryDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DeliveryDateRemark)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.EstDueDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.IssueDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.JigType)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.JobType)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Memo)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Model3D)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Objective)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.OrderId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("OrderID");
            entity.Property(e => e.OrderNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PartName)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.PartNo)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.Place)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PriceOf)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.ProcessCost)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ProductDetail)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.ProductFunction)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.ProductFunctionStep)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.ProductType)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.Qty)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Ratio)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RequesterAccept)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Result)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Subledger)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TargetCost)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Tel)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.TotalCost)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UnitPrice)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Urgent)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UrgentRemark)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UseFor)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.VariableCost)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Vstarget)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("VSTarget");
            entity.Property(e => e.Wcrequest)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("WCRequest");
        });

        modelBuilder.Entity<JobStatus>(entity =>
        {
            entity.HasKey(e => e.IdStatus).HasName("JOBSTATUS_PK");

            entity.ToTable("JobStatus");

            entity.Property(e => e.IdStatus)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Process)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StatusName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TChietechAdmin>(entity =>
        {
            entity.HasKey(e => new { e.Email, e.Password }).HasName("T_CHIETECH_ADMIN_PK");

            entity.ToTable("T_CHIETECH_ADMIN");

            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.Password)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAME");
        });

        modelBuilder.Entity<TChietechLibrary>(entity =>
        {
            entity.HasKey(e => new { e.Level1, e.Level2, e.Level3, e.Level4, e.Level5 }).HasName("T_CHIETECH_LIBRARY_PK");

            entity.ToTable("T_CHIETECH_LIBRARY");

            entity.Property(e => e.Level1)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("LEVEL1");
            entity.Property(e => e.Level2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LEVEL2");
            entity.Property(e => e.Level3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LEVEL3");
            entity.Property(e => e.Level4)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LEVEL4");
            entity.Property(e => e.Level5)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LEVEL5");
            entity.Property(e => e.Detail)
                .HasColumnType("CLOB")
                .HasColumnName("DETAIL");
        });

        modelBuilder.Entity<TMaintenanceCoversheet>(entity =>
        {
            entity.HasKey(e => e.No).HasName("T_MAINTENANCE_COVERSHEET_PK");

            entity.ToTable("T_MAINTENANCE_COVERSHEET");

            entity.Property(e => e.No)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NO");
            entity.Property(e => e.Barcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("BARCODE");
            entity.Property(e => e.Category)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATEGORY");
            entity.Property(e => e.Cause)
                .IsUnicode(false)
                .HasColumnName("CAUSE");
            entity.Property(e => e.CauseDetail)
                .IsUnicode(false)
                .HasColumnName("CAUSE_DETAIL");
            entity.Property(e => e.Cooperated)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COOPERATED");
            entity.Property(e => e.DateM1Comment)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_M1_COMMENT");
            entity.Property(e => e.DatePrepare)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_PREPARE");
            entity.Property(e => e.DateProblem)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_PROBLEM");
            entity.Property(e => e.DesignCheck)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("DESIGN_CHECK");
            entity.Property(e => e.Empno)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("EMPNO");
            entity.Property(e => e.Form)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("FORM");
            entity.Property(e => e.J3Comment)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("J3_COMMENT");
            entity.Property(e => e.JigCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.JigName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JIG_NAME");
            entity.Property(e => e.LinkFile)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("LINK_FILE");
            entity.Property(e => e.M1Comment)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("M1_COMMENT");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.NoFk)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NO_FK");
            entity.Property(e => e.Noise)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("NOISE");
            entity.Property(e => e.PermanentAction)
                .IsUnicode(false)
                .HasColumnName("PERMANENT_ACTION");
            entity.Property(e => e.Place)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PLACE");
            entity.Property(e => e.RankJig)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("RANK_JIG");
            entity.Property(e => e.Schedule)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SCHEDULE");
            entity.Property(e => e.StockId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.TempAction)
                .IsUnicode(false)
                .HasColumnName("TEMP_ACTION");
            entity.Property(e => e.TimeStartEnd)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TIME_START_END");
            entity.Property(e => e.TimeUse)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("TIME_USE");
            entity.Property(e => e.ToolForSearchName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TOOL_FOR_SEARCH_NAME");
            entity.Property(e => e.Trouble)
                .IsUnicode(false)
                .HasColumnName("TROUBLE");
            entity.Property(e => e.TroubleForSearchName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TROUBLE_FOR_SEARCH_NAME");
            entity.Property(e => e.WiCheck)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("WI_CHECK");
        });

        modelBuilder.Entity<TMaintenanceJ3Check>(entity =>
        {
            entity.HasKey(e => e.NoFk).HasName("T_MAINTENANCE_J3_CHECK_PK");

            entity.ToTable("T_MAINTENANCE_J3_CHECK");

            entity.Property(e => e.NoFk)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NO_FK");
            entity.Property(e => e.J3CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("J3_CHECK_DATE");
            entity.Property(e => e.J3CheckName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("J3_CHECK_NAME");
            entity.Property(e => e.J3CheckStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("J3_CHECK_STATUS");
            entity.Property(e => e.J3CheckTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("J3_CHECK_TIME");
        });

        modelBuilder.Entity<TMaintenanceJpCheck>(entity =>
        {
            entity.HasKey(e => e.NoFk).HasName("T_MAINTENANCE_JP_CHECK_PK");

            entity.ToTable("T_MAINTENANCE_JP_CHECK");

            entity.Property(e => e.NoFk)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NO_FK");
            entity.Property(e => e.JpCheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JP_CHECK_DATE");
            entity.Property(e => e.JpCheckName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("JP_CHECK_NAME");
            entity.Property(e => e.JpCheckStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JP_CHECK_STATUS");
            entity.Property(e => e.JpCheckTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JP_CHECK_TIME");
        });

        modelBuilder.Entity<TMaintenanceM1Present>(entity =>
        {
            entity.HasKey(e => e.NoFk).HasName("T_MAINTENANCE_M1_PRESENT_PK");

            entity.ToTable("T_MAINTENANCE_M1_PRESENT");

            entity.Property(e => e.NoFk)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NO_FK");
            entity.Property(e => e.MPresentComment)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M_PRESENT_COMMENT");
            entity.Property(e => e.MPresentDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M_PRESENT_DATE");
            entity.Property(e => e.MPresentName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("M_PRESENT_NAME");
            entity.Property(e => e.MPresentStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M_PRESENT_STATUS");
            entity.Property(e => e.MPresentTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M_PRESENT_TIME");
        });

        modelBuilder.Entity<TMaintenanceMApprove>(entity =>
        {
            entity.HasKey(e => e.NoFk).HasName("T_MAINTENANCE_M_APPROVE_PK");

            entity.ToTable("T_MAINTENANCE_M_APPROVE");

            entity.Property(e => e.NoFk)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NO_FK");
            entity.Property(e => e.MApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M_APPROVE_DATE");
            entity.Property(e => e.MApproveName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("M_APPROVE_NAME");
            entity.Property(e => e.MApproveStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M_APPROVE_STATUS");
            entity.Property(e => e.MApproveTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M_APPROVE_TIME");
        });

        modelBuilder.Entity<TMaintenanceModel>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_MAINTENANCE_MODEL");

            entity.Property(e => e.Model)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.ModelDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_DATE");
        });

        modelBuilder.Entity<TMaintenanceToolForSearch>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_MAINTENANCE_TOOL_FOR_SEARCH");

            entity.Property(e => e.ToolForSearchDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TOOL_FOR_SEARCH_DATE");
            entity.Property(e => e.ToolForSearchName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TOOL_FOR_SEARCH_NAME");
            entity.Property(e => e.ToolForSearchNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TOOL_FOR_SEARCH_NO");
            entity.Property(e => e.ToolForSearchSearch)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TOOL_FOR_SEARCH_SEARCH");
        });

        modelBuilder.Entity<TMaintenanceTroubleSearch>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_MAINTENANCE_TROUBLE_SEARCH");

            entity.Property(e => e.TroubleForSearchDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TROUBLE_FOR_SEARCH_DATE");
            entity.Property(e => e.TroubleForSearchName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TROUBLE_FOR_SEARCH_NAME");
            entity.Property(e => e.TroubleForSearchNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TROUBLE_FOR_SEARCH_NO");
            entity.Property(e => e.TroubleForSearchSearch)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TROUBLE_FOR_SEARCH_SEARCH");
        });

        modelBuilder.Entity<TMaintenanceTss>(entity =>
        {
            entity.HasKey(e => e.NoFk).HasName("T_MAINTENANCE_TSS_PK");

            entity.ToTable("T_MAINTENANCE_TSS");

            entity.Property(e => e.NoFk)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NO_FK");
            entity.Property(e => e.TssTimeMin)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("TSS_TIME_MIN");
        });

        modelBuilder.Entity<TMaintenanceUser>(entity =>
        {
            entity.HasKey(e => e.Empno).HasName("T_MAINTENANCE_USERS_PK");

            entity.ToTable("T_MAINTENANCE_USERS");

            entity.Property(e => e.Empno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EMPNO");
            entity.Property(e => e.Cht)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHT");
            entity.Property(e => e.Dep)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DEP");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.FirstName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FIRST_NAME");
            entity.Property(e => e.LastName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LAST_NAME");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Phonnumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHONNUMBER");
            entity.Property(e => e.Picture)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PICTURE");
            entity.Property(e => e.PositionId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("POSITION_ID");
            entity.Property(e => e.Salutation)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SALUTATION");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.Wc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WC");
        });

        modelBuilder.Entity<TPmCheckCover>(entity =>
        {
            entity.HasKey(e => new { e.JigCode, e.Rev }).HasName("T_PM_CHECK_COVER_PK");

            entity.ToTable("T_PM_CHECK_COVER");

            entity.Property(e => e.JigCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.Rev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REV");
            entity.Property(e => e.ApproveBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_BY");
            entity.Property(e => e.ApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_DATE");
            entity.Property(e => e.CheckBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_BY");
            entity.Property(e => e.CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_DATE");
            entity.Property(e => e.FileAttach)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FILE_ATTACH");
            entity.Property(e => e.PrepareBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_BY");
            entity.Property(e => e.PrepareDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_DATE");
            entity.Property(e => e.RejectComment)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REJECT_COMMENT");
            entity.Property(e => e.ReqSpecSheet)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQ_SPEC_SHEET");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.StrandardWoringTime)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STRANDARD_WORING_TIME");
        });

        modelBuilder.Entity<TPmCheckMaster>(entity =>
        {
            entity.HasKey(e => new { e.JigCode, e.CriteriaId, e.Rev }).HasName("T_PM_CHECK_MASTER_PK");

            entity.ToTable("T_PM_CHECK_MASTER");

            entity.Property(e => e.JigCode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.CriteriaId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_ID");
            entity.Property(e => e.Rev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REV");
            entity.Property(e => e.CriteriaNameRef)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_NAME_REF");
            entity.Property(e => e.CriteriaSpecRef)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_SPEC_REF");
            entity.Property(e => e.Picture)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("PICTURE");
            entity.Property(e => e.ReqAttachFile)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQ_ATTACH_FILE");
            entity.Property(e => e.SpecSheetFile)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SPEC_SHEET_FILE");
            entity.Property(e => e.WorkingTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("WORKING_TIME");
        });

        modelBuilder.Entity<TPmCheckPoin>(entity =>
        {
            entity.HasKey(e => e.CheckpId).HasName("T_PM_CHECKPOIN_PK");

            entity.ToTable("T_PM_CHECK_POIN");

            entity.Property(e => e.CheckpId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECKP_ID");
            entity.Property(e => e.CheckName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("CHECK_NAME");
            entity.Property(e => e.GroupId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("GROUP_ID");
        });

        modelBuilder.Entity<TPmContent>(entity =>
        {
            entity.HasKey(e => e.ContentId).HasName("T_PM_CONTENT_PK");

            entity.ToTable("T_PM_CONTENT");

            entity.Property(e => e.ContentId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CONTENT_ID");
            entity.Property(e => e.CheckpId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECKP_ID");
            entity.Property(e => e.ContentName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("CONTENT_NAME");
        });

        modelBuilder.Entity<TPmCriterion>(entity =>
        {
            entity.HasKey(e => e.CriteriaId).HasName("T_PM_CRITERIA_PK");

            entity.ToTable("T_PM_CRITERIA");

            entity.Property(e => e.CriteriaId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_ID");
            entity.Property(e => e.ContentId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CONTENT_ID");
            entity.Property(e => e.CriteriaMethod)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_METHOD");
            entity.Property(e => e.CriteriaName)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_NAME");
            entity.Property(e => e.CriteriaPic)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_PIC");
            entity.Property(e => e.CriteriaSpec)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_SPEC");
            entity.Property(e => e.CriteriaType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_TYPE");
        });

        modelBuilder.Entity<TPmGroup>(entity =>
        {
            entity.HasKey(e => e.GroupId).HasName("T_PM_GROUP_PK");

            entity.ToTable("T_PM_GROUP");

            entity.Property(e => e.GroupId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("GROUP_ID");
            entity.Property(e => e.GroupName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("GROUP_NAME");
        });

        modelBuilder.Entity<TPmModel>(entity =>
        {
            entity.HasKey(e => e.ModelId).HasName("T_PM_MODEL_PK");

            entity.ToTable("T_PM_MODEL");

            entity.Property(e => e.ModelId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.ModelName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_NAME");
        });

        modelBuilder.Entity<TPmPlan>(entity =>
        {
            entity.HasKey(e => new { e.ModelId, e.Rev, e.JigCode }).HasName("T_PM_PLAN_PK");

            entity.ToTable("T_PM_PLAN");

            entity.Property(e => e.ModelId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.Rev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REV");
            entity.Property(e => e.JigCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.Frequency)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FREQUENCY");
            entity.Property(e => e.Plan)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PLAN");
        });

        modelBuilder.Entity<TPmPlanCover>(entity =>
        {
            entity.HasKey(e => e.StockId).HasName("T_PM_PLAN_COVER_PK");

            entity.ToTable("T_PM_PLAN_COVER");

            entity.Property(e => e.StockId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.ApproveBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_BY");
            entity.Property(e => e.ApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_DATE");
            entity.Property(e => e.CheckBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_BY");
            entity.Property(e => e.CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_DATE");
            entity.Property(e => e.Frequency)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FREQUENCY");
            entity.Property(e => e.PlanStart)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PLAN_START");
            entity.Property(e => e.PrepareBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_BY");
            entity.Property(e => e.PrepareDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_DATE");
            entity.Property(e => e.Remark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.Rev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REV");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS");
        });

        modelBuilder.Entity<TPmPlanList>(entity =>
        {
            entity.HasKey(e => new { e.StockId, e.Plan }).HasName("T_PM_PLAN_LIST_PK");

            entity.ToTable("T_PM_PLAN_LIST");

            entity.Property(e => e.StockId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.Plan)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PLAN");
            entity.Property(e => e.JigCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.ModelId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.Rev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REV");
        });

        modelBuilder.Entity<TPmRecord>(entity =>
        {
            entity.HasKey(e => new { e.StockId, e.CriteriaId, e.Times }).HasName("T_PM_RECORD_PK");

            entity.ToTable("T_PM_RECORD");

            entity.Property(e => e.StockId)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.CriteriaId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_ID");
            entity.Property(e => e.Times)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIMES");
            entity.Property(e => e.AbDefPoin)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("AB_DEF_POIN");
            entity.Property(e => e.Approve2processBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_2PROCESS_BY");
            entity.Property(e => e.Approve2processDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_2PROCESS_DATE");
            entity.Property(e => e.Attach2processFile)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ATTACH_2PROCESS_FILE");
            entity.Property(e => e.Check2processBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_2PROCESS_BY");
            entity.Property(e => e.Check2processDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_2PROCESS_DATE");
            entity.Property(e => e.DateCheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_CHECK");
            entity.Property(e => e.JigCode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.LatestUpdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LATEST_UPDATE");
            entity.Property(e => e.Prepare2processBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_2PROCESS_BY");
            entity.Property(e => e.Prepare2processDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_2PROCESS_DATE");
            entity.Property(e => e.RecordBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RECORD_BY");
            entity.Property(e => e.Remark)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.Result)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RESULT");
            entity.Property(e => e.Solution)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("SOLUTION");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.Status2process)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS_2PROCESS");
            entity.Property(e => e.TimeCheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_CHECK");
            entity.Property(e => e.Value)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("VALUE");
        });

        modelBuilder.Entity<TPmRecordReport>(entity =>
        {
            entity.HasKey(e => new { e.StockId, e.Times }).HasName("T_PMCHECK_REPORT_PK");

            entity.ToTable("T_PM_RECORD_REPORT");

            entity.Property(e => e.StockId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.Times)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIMES");
            entity.Property(e => e.AbDefPoin)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("AB_DEF_POIN");
            entity.Property(e => e.ApproveBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_BY");
            entity.Property(e => e.ApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_DATE");
            entity.Property(e => e.AttachFile)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ATTACH_FILE");
            entity.Property(e => e.CheckBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_BY");
            entity.Property(e => e.CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_DATE");
            entity.Property(e => e.CheckSheetRev)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("CHECK_SHEET_REV");
            entity.Property(e => e.Fixasset)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FIXASSET");
            entity.Property(e => e.FollowDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FOLLOW_DATE");
            entity.Property(e => e.JigCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.PersonBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PERSON_BY");
            entity.Property(e => e.PersonDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PERSON_DATE");
            entity.Property(e => e.RecordStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RECORD_STATUS");
            entity.Property(e => e.Solution)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("SOLUTION");
            entity.Property(e => e.TreatentDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TREATENT_DATE");
            entity.Property(e => e.WorkingTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("WORKING_TIME");
        });

        modelBuilder.Entity<TPmRecordRevcheck>(entity =>
        {
            entity.HasKey(e => new { e.StockId, e.Times }).HasName("T_PM_RECORD_REVCHECK_PK");

            entity.ToTable("T_PM_RECORD_REVCHECK");

            entity.Property(e => e.StockId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.Times)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIMES");
            entity.Property(e => e.ApproveBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_BY");
            entity.Property(e => e.ApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_DATE");
            entity.Property(e => e.CheckBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_BY");
            entity.Property(e => e.CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_DATE");
            entity.Property(e => e.DateCheck1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_CHECK1");
            entity.Property(e => e.DateCheck2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_CHECK2");
            entity.Property(e => e.JigRevCheck1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JIG_REV_CHECK1");
            entity.Property(e => e.JigRevCheck2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JIG_REV_CHECK2");
            entity.Property(e => e.PrepareBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_BY");
            entity.Property(e => e.PrepareDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_DATE");
            entity.Property(e => e.ReasonAb)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REASON_AB");
            entity.Property(e => e.ReportFile)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("REPORT_FILE");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS");
        });

        modelBuilder.Entity<TProblemApproval>(entity =>
        {
            entity.HasKey(e => new { e.PId, e.FRev, e.FStep }).HasName("T_REPORT_APPROVAL_PK");

            entity.ToTable("T_PROBLEM_APPROVAL");

            entity.Property(e => e.PId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("P_ID");
            entity.Property(e => e.FRev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_REV");
            entity.Property(e => e.FStep)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_STEP");
            entity.Property(e => e.ApproverDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVER_DATE");
            entity.Property(e => e.ApproverId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVER_ID");
        });

        modelBuilder.Entity<TProblemBusiness>(entity =>
        {
            entity.HasKey(e => e.BusinessId).HasName("T_PROBLEM_BUSINESS_PK");

            entity.ToTable("T_PROBLEM_BUSINESS");

            entity.Property(e => e.BusinessId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BUSINESS_ID");
            entity.Property(e => e.BusinessName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BUSINESS_NAME");
        });

        modelBuilder.Entity<TProblemCause>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("T_PROBLEM_CAUSE_PK");

            entity.ToTable("T_PROBLEM_CAUSE");

            entity.Property(e => e.Id)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NAME");
        });

        modelBuilder.Entity<TProblemCauseTroble>(entity =>
        {
            entity.HasKey(e => e.CauseTrobleId).HasName("T_PROBLEM_CAUSE_TROBLE_PK");

            entity.ToTable("T_PROBLEM_CAUSE_TROBLE");

            entity.Property(e => e.CauseTrobleId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CAUSE_TROBLE_ID");
            entity.Property(e => e.CauseTrobleName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CAUSE_TROBLE_NAME");
        });

        modelBuilder.Entity<TProblemFlow>(entity =>
        {
            entity.HasKey(e => e.FStep).HasName("T_PROBLEM_FLOW_PK");

            entity.ToTable("T_PROBLEM_FLOW");

            entity.Property(e => e.FStep)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_STEP");
            entity.Property(e => e.FBrand)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_BRAND");
            entity.Property(e => e.FCreateDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_CREATE_DATE");
            entity.Property(e => e.FFirstFinal)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_FIRST_FINAL");
            entity.Property(e => e.FRev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_REV");
            entity.Property(e => e.FStepName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("F_STEP_NAME");
        });

        modelBuilder.Entity<TProblemJigType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("T_PROBLEM_JIG_TYPE_PK");

            entity.ToTable("T_PROBLEM_JIG_TYPE");

            entity.Property(e => e.Id)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NAME");
        });

        modelBuilder.Entity<TProblemNoiseTarget>(entity =>
        {
            entity.HasKey(e => new { e.Year, e.Months, e.Business }).HasName("T_PROBLEM_NOISE_TARGET_PK");

            entity.ToTable("T_PROBLEM_NOISE_TARGET");

            entity.Property(e => e.Year)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("YEAR");
            entity.Property(e => e.Months)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MONTHS");
            entity.Property(e => e.Business)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BUSINESS");
            entity.Property(e => e.Target)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TARGET");
        });

        modelBuilder.Entity<TProblemRecoad>(entity =>
        {
            entity.HasKey(e => e.PId).HasName("T_PROBLEM_RECOAD_PK");

            entity.ToTable("T_PROBLEM_RECOAD");

            entity.Property(e => e.PId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("P_ID");
            entity.Property(e => e.BusinessGroup)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BUSINESS_GROUP");
            entity.Property(e => e.CauseOfProblem)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CAUSE_OF_PROBLEM");
            entity.Property(e => e.CommentMail)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("COMMENT_MAIL");
            entity.Property(e => e.CurrentStep)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CURRENT_STEP");
            entity.Property(e => e.DetailProblem)
                .IsUnicode(false)
                .HasColumnName("DETAIL_PROBLEM");
            entity.Property(e => e.F1Approve2By)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("F1_APPROVE2_BY");
            entity.Property(e => e.F1Approve2Date)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F1_APPROVE2_DATE");
            entity.Property(e => e.F1ApproveBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("F1_APPROVE_BY");
            entity.Property(e => e.F1ApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F1_APPROVE_DATE");
            entity.Property(e => e.F1CheckBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("F1_CHECK_BY");
            entity.Property(e => e.F1CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F1_CHECK_DATE");
            entity.Property(e => e.F1PrepareBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("F1_PREPARE_BY");
            entity.Property(e => e.F1PrepareDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F1_PREPARE_DATE");
            entity.Property(e => e.F2ApproveBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("F2_APPROVE_BY");
            entity.Property(e => e.F2ApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F2_APPROVE_DATE");
            entity.Property(e => e.F2Check2By)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("F2_CHECK2_BY");
            entity.Property(e => e.F2Check2Date)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F2_CHECK2_DATE");
            entity.Property(e => e.F2CheckBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("F2_CHECK_BY");
            entity.Property(e => e.F2CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F2_CHECK_DATE");
            entity.Property(e => e.F2ConfirmBy)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("F2_CONFIRM_BY");
            entity.Property(e => e.F2ConfirmDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F2_CONFIRM_DATE");
            entity.Property(e => e.FeedbackDesign)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FEEDBACK_DESIGN");
            entity.Property(e => e.FlowRev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FLOW_REV");
            entity.Property(e => e.JigTypeId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JIG_TYPE_ID");
            entity.Property(e => e.ModelId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.Noise)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NOISE");
            entity.Property(e => e.PermanentAction)
                .IsUnicode(false)
                .HasColumnName("PERMANENT_ACTION");
            entity.Property(e => e.Place)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PLACE");
            entity.Property(e => e.ProblemDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PROBLEM_DATE");
            entity.Property(e => e.ProblemTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PROBLEM_TIME");
            entity.Property(e => e.ProblemTypeId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PROBLEM_TYPE_ID");
            entity.Property(e => e.ReportFile)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REPORT_FILE");
            entity.Property(e => e.ReportNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REPORT_NUMBER");
            entity.Property(e => e.ReportType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REPORT_TYPE");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.StockId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.TempAction)
                .IsUnicode(false)
                .HasColumnName("TEMP_ACTION");
            entity.Property(e => e.Trouble)
                .IsUnicode(false)
                .HasColumnName("TROUBLE");
            entity.Property(e => e.Tss)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TSS");
        });

        modelBuilder.Entity<TProblemTssTarget>(entity =>
        {
            entity.HasKey(e => new { e.Year, e.Months, e.Business }).HasName("T_PROBLEM_TSS_TARGET_PK");

            entity.ToTable("T_PROBLEM_TSS_TARGET");

            entity.Property(e => e.Year)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("YEAR");
            entity.Property(e => e.Months)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MONTHS");
            entity.Property(e => e.Business)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BUSINESS");
            entity.Property(e => e.Target)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TARGET");
        });

        modelBuilder.Entity<TRepairjigCoversheet>(entity =>
        {
            entity.HasKey(e => e.RepairNumber).HasName("T_REPAIRJIG_COVERSHEET_PK");

            entity.ToTable("T_REPAIRJIG_COVERSHEET");

            entity.Property(e => e.RepairNumber)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REPAIR_NUMBER");
            entity.Property(e => e.AttachFile)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ATTACH_FILE");
            entity.Property(e => e.AttachProblem)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("ATTACH_PROBLEM");
            entity.Property(e => e.Barcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("BARCODE");
            entity.Property(e => e.CaseRepair)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CASE_REPAIR");
            entity.Property(e => e.CommentMgrPm)
                .IsUnicode(false)
                .HasColumnName("COMMENT_MGR_PM");
            entity.Property(e => e.CommentReject)
                .IsUnicode(false)
                .HasColumnName("COMMENT_REJECT");
            entity.Property(e => e.DateCoversheet)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_COVERSHEET");
            entity.Property(e => e.DatePdeApprove)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_PDE_APPROVE");
            entity.Property(e => e.DatePdeJustment)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_PDE_JUSTMENT");
            entity.Property(e => e.DatePdeRepair)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_PDE_REPAIR");
            entity.Property(e => e.DatePdeSendjig)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_PDE_SENDJIG");
            entity.Property(e => e.DatePdeShareload)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_PDE_SHARELOAD");
            entity.Property(e => e.DatePmApprove)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_PM_APPROVE");
            entity.Property(e => e.DatePmCheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_PM_CHECK");
            entity.Property(e => e.DatePmReceivejig)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_PM_RECEIVEJIG");
            entity.Property(e => e.DateReceive)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_RECEIVE");
            entity.Property(e => e.DetailProblemPm)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("DETAIL_PROBLEM_PM");
            entity.Property(e => e.DetailProblemRepair)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("DETAIL_PROBLEM_REPAIR");
            entity.Property(e => e.Fixedassatenumber)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FIXEDASSATENUMBER");
            entity.Property(e => e.J3CheckJudgment)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("J3_CHECK_JUDGMENT");
            entity.Property(e => e.J3PdeJustmentBy)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("J3_PDE_JUSTMENT_BY");
            entity.Property(e => e.J3PdeShareloadBy)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("J3_PDE_SHARELOAD_BY");
            entity.Property(e => e.J3PdeShareloadTo)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("J3_PDE_SHARELOAD_TO");
            entity.Property(e => e.J3PmCheckBy)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("J3_PM_CHECK_BY");
            entity.Property(e => e.MemberPdeSendjigBy)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("MEMBER_PDE_SENDJIG_BY");
            entity.Property(e => e.Menu)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MENU");
            entity.Property(e => e.MgrPdeApproveBy)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("MGR_PDE_APPROVE_BY");
            entity.Property(e => e.MgrPdeConfirm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MGR_PDE_CONFIRM");
            entity.Property(e => e.MgrPdeConfirmDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MGR_PDE_CONFIRM_DATE");
            entity.Property(e => e.MgrPdeConfirmTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MGR_PDE_CONFIRM_TIME");
            entity.Property(e => e.MgrPmApproveBy)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("MGR_PM_APPROVE_BY");
            entity.Property(e => e.ModelRepair)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_REPAIR");
            entity.Property(e => e.PmInputBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PM_INPUT_BY");
            entity.Property(e => e.PmReceivejigBy)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("PM_RECEIVEJIG_BY");
            entity.Property(e => e.ReceiveJigBy)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("RECEIVE_JIG_BY");
            entity.Property(e => e.RemainSpare)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REMAIN_SPARE");
            entity.Property(e => e.RepairId)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("REPAIR_ID");
            entity.Property(e => e.Result)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("RESULT");
            entity.Property(e => e.StatusId)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("STATUS_ID");
            entity.Property(e => e.TimeCoversheet)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_COVERSHEET");
            entity.Property(e => e.TimePdeApprove)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_PDE_APPROVE");
            entity.Property(e => e.TimePdeJustment)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_PDE_JUSTMENT");
            entity.Property(e => e.TimePdeRepair)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_PDE_REPAIR");
            entity.Property(e => e.TimePdeSdendjig)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_PDE_SDENDJIG");
            entity.Property(e => e.TimePdeShareload)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_PDE_SHARELOAD");
            entity.Property(e => e.TimePmApprove)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_PM_APPROVE");
            entity.Property(e => e.TimePmCheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_PM_CHECK");
            entity.Property(e => e.TimePmReceivejig)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_PM_RECEIVEJIG");
            entity.Property(e => e.TimeReceive)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_RECEIVE");
            entity.Property(e => e.TotalSapre)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TOTAL_SAPRE");
        });

        modelBuilder.Entity<TRepairjigStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("T_REPAIRJIG_STATUS_PK");

            entity.ToTable("T_REPAIRJIG_STATUS");

            entity.Property(e => e.StatusId)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("STATUS_ID");
            entity.Property(e => e.StatusName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUS_NAME");
        });

        modelBuilder.Entity<TStjigApproveRate>(entity =>
        {
            entity.HasKey(e => e.ApproveTimeId).HasName("T_STJIG_APPROVE_RATE_PK");

            entity.ToTable("T_STJIG_APPROVE_RATE");

            entity.Property(e => e.ApproveTimeId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_TIME_ID");
            entity.Property(e => e.ApproveTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_TIME");
            entity.Property(e => e.ApproveTimeName)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("APPROVE_TIME_NAME");
        });

        modelBuilder.Entity<TStjigBudget>(entity =>
        {
            entity.HasKey(e => e.Budgetcode).HasName("BUDGET_PK");

            entity.ToTable("T_STJIG_BUDGET");

            entity.Property(e => e.Budgetcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BUDGETCODE");
            entity.Property(e => e.Bgtotal)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BGTOTAL");
            entity.Property(e => e.Wc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WC");
        });

        modelBuilder.Entity<TStjigCatgory>(entity =>
        {
            entity.HasKey(e => e.CatId).HasName("T_STJIG_CATGORY_PK");

            entity.ToTable("T_STJIG_CATGORY");

            entity.Property(e => e.CatId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CAT_ID");
            entity.Property(e => e.CatName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CAT_NAME");
        });

        modelBuilder.Entity<TStjigCell>(entity =>
        {
            entity.HasKey(e => new { e.Model, e.Cell }).HasName("CELL_PK");

            entity.ToTable("T_STJIG_CELL");

            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Cell)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CELL");
        });

        modelBuilder.Entity<TStjigCenter>(entity =>
        {
            entity.HasKey(e => e.CenterId).HasName("T_STJIG_CENTER_PK");

            entity.ToTable("T_STJIG_CENTER");

            entity.Property(e => e.CenterId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CENTER_ID");
            entity.Property(e => e.Approve)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE");
            entity.Property(e => e.Catgory)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATGORY");
            entity.Property(e => e.Checked)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECKED");
            entity.Property(e => e.Cht)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHT");
            entity.Property(e => e.Cost2d)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COST2D");
            entity.Property(e => e.Cost3d)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COST3D");
            entity.Property(e => e.Cpq)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CPQ");
            entity.Property(e => e.DateJ4check)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_J4CHECK");
            entity.Property(e => e.DateJpcheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_JPCHECK");
            entity.Property(e => e.DateMtcheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_MTCHECK");
            entity.Property(e => e.Dateapprove)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATEAPPROVE");
            entity.Property(e => e.Datecheck)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATECHECK");
            entity.Property(e => e.Dateprepared)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATEPREPARED");
            entity.Property(e => e.Depcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DEPCODE");
            entity.Property(e => e.DesignCost)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DESIGN_COST");
            entity.Property(e => e.DesignReview)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DESIGN_REVIEW");
            entity.Property(e => e.DesignTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DESIGN_TIME");
            entity.Property(e => e.Designer)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DESIGNER");
            entity.Property(e => e.Document)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DOCUMENT");
            entity.Property(e => e.Drawing)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DRAWING");
            entity.Property(e => e.DrawingBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DRAWING_BY");
            entity.Property(e => e.DrawingDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DRAWING_DATE");
            entity.Property(e => e.EcnCatgory)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ECN_CATGORY");
            entity.Property(e => e.EcnDesignCost)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ECN_DESIGN_COST");
            entity.Property(e => e.EcnDesignTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ECN_DESIGN_TIME");
            entity.Property(e => e.EstcostBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ESTCOST_BY");
            entity.Property(e => e.EstcostDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ESTCOST_DATE");
            entity.Property(e => e.Image)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("IMAGE");
            entity.Property(e => e.InsBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("INS_BY");
            entity.Property(e => e.InsDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("INS_DATE");
            entity.Property(e => e.InsFile)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("INS_FILE");
            entity.Property(e => e.InvenCatg)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("INVEN_CATG");
            entity.Property(e => e.J4checkBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("J4CHECK_BY");
            entity.Property(e => e.JigCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.JigCombo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JIG_COMBO");
            entity.Property(e => e.JigName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_NAME");
            entity.Property(e => e.Jigrank)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JIGRANK");
            entity.Property(e => e.Jigtype)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("JIGTYPE");
            entity.Property(e => e.JpcheckBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JPCHECK_BY");
            entity.Property(e => e.LabelAttach)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LABEL_ATTACH");
            entity.Property(e => e.LabelSize)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LABEL_SIZE");
            entity.Property(e => e.Mainsub)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MAINSUB");
            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Modifier)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODIFIER");
            entity.Property(e => e.Modifydate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODIFYDATE");
            entity.Property(e => e.MtcheckBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MTCHECK_BY");
            entity.Property(e => e.PhaseRequest)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHASE_REQUEST");
            entity.Property(e => e.PictureBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PICTURE_BY");
            entity.Property(e => e.PictureDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PICTURE_DATE");
            entity.Property(e => e.Prepared)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PREPARED");
            entity.Property(e => e.ReasonEcn)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REASON_ECN");
            entity.Property(e => e.ReasonRequest)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REASON_REQUEST");
            entity.Property(e => e.Remarkcenter)
                .HasColumnType("CLOB")
                .HasColumnName("REMARKCENTER");
            entity.Property(e => e.RequestSpec)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REQUEST_SPEC");
            entity.Property(e => e.Rev)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REV");
            entity.Property(e => e.SpecsheetFile)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SPECSHEET_FILE");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.Subcatgory)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUBCATGORY");
            entity.Property(e => e.TypeAttach)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_ATTACH");
            entity.Property(e => e.TypeProduct)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TYPE_PRODUCT");
            entity.Property(e => e.TypeRegister)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_REGISTER");
            entity.Property(e => e.Wccode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WCCODE");
        });

        modelBuilder.Entity<TStjigCenterHistory>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_CENTER_HISTORY");

            entity.Property(e => e.Approve)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE");
            entity.Property(e => e.Catgory)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATGORY");
            entity.Property(e => e.CenterId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CENTER_ID");
            entity.Property(e => e.Checked)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECKED");
            entity.Property(e => e.Cht)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHT");
            entity.Property(e => e.Cost2d)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COST2D");
            entity.Property(e => e.Cost3d)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COST3D");
            entity.Property(e => e.Cpq)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CPQ");
            entity.Property(e => e.DateJ4check)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_J4CHECK");
            entity.Property(e => e.DateJpcheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_JPCHECK");
            entity.Property(e => e.DateMtcheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_MTCHECK");
            entity.Property(e => e.Dateapprove)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATEAPPROVE");
            entity.Property(e => e.Datecheck)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATECHECK");
            entity.Property(e => e.Dateprepared)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATEPREPARED");
            entity.Property(e => e.Depcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DEPCODE");
            entity.Property(e => e.DesignCost)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DESIGN_COST");
            entity.Property(e => e.DesignReview)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DESIGN_REVIEW");
            entity.Property(e => e.DesignTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DESIGN_TIME");
            entity.Property(e => e.Designer)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DESIGNER");
            entity.Property(e => e.Document)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DOCUMENT");
            entity.Property(e => e.Drawing)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DRAWING");
            entity.Property(e => e.DrawingBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DRAWING_BY");
            entity.Property(e => e.DrawingDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DRAWING_DATE");
            entity.Property(e => e.EcnCatgory)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ECN_CATGORY");
            entity.Property(e => e.EcnDesignCost)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ECN_DESIGN_COST");
            entity.Property(e => e.EcnDesignTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ECN_DESIGN_TIME");
            entity.Property(e => e.EstcostBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ESTCOST_BY");
            entity.Property(e => e.EstcostDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ESTCOST_DATE");
            entity.Property(e => e.Image)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("IMAGE");
            entity.Property(e => e.InsBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("INS_BY");
            entity.Property(e => e.InsDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("INS_DATE");
            entity.Property(e => e.InsFile1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("INS_FILE1");
            entity.Property(e => e.InvenCatg)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("INVEN_CATG");
            entity.Property(e => e.J4checkBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("J4CHECK_BY");
            entity.Property(e => e.JigCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.JigCombo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JIG_COMBO");
            entity.Property(e => e.JigName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_NAME");
            entity.Property(e => e.Jigrank)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JIGRANK");
            entity.Property(e => e.Jigtype)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("JIGTYPE");
            entity.Property(e => e.JpcheckBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JPCHECK_BY");
            entity.Property(e => e.LabelAttach)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LABEL_ATTACH");
            entity.Property(e => e.LabelSize)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LABEL_SIZE");
            entity.Property(e => e.Mainsub)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MAINSUB");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Modifier)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODIFIER");
            entity.Property(e => e.Modifydate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODIFYDATE");
            entity.Property(e => e.MtcheckBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MTCHECK_BY");
            entity.Property(e => e.PhaseRequest)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHASE_REQUEST");
            entity.Property(e => e.PictureBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PICTURE_BY");
            entity.Property(e => e.PictureDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PICTURE_DATE");
            entity.Property(e => e.Prepared)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PREPARED");
            entity.Property(e => e.ReasonEcn)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REASON_ECN");
            entity.Property(e => e.ReasonRequest)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REASON_REQUEST");
            entity.Property(e => e.Remarkcenter)
                .HasColumnType("CLOB")
                .HasColumnName("REMARKCENTER");
            entity.Property(e => e.RequestSpec)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REQUEST_SPEC");
            entity.Property(e => e.Rev)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REV");
            entity.Property(e => e.SpecsheetFile)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SPECSHEET_FILE");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.Subcatgory)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUBCATGORY");
            entity.Property(e => e.TypeAttach)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_ATTACH");
            entity.Property(e => e.TypeProduct)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TYPE_PRODUCT");
            entity.Property(e => e.TypeRegister)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_REGISTER");
            entity.Property(e => e.Wccode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WCCODE");
        });

        modelBuilder.Entity<TStjigClassifier>(entity =>
        {
            entity.HasKey(e => e.ClassifierId).HasName("T_STJIG_CLASSIFIER_PK");

            entity.ToTable("T_STJIG_CLASSIFIER");

            entity.Property(e => e.ClassifierId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CLASSIFIER_ID");
            entity.Property(e => e.ClassifierName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CLASSIFIER_NAME");
        });

        modelBuilder.Entity<TStjigControlBudget>(entity =>
        {
            entity.HasKey(e => new { e.YearBudget, e.Model, e.BudgetCode }).HasName("T_STJIG_CONTROL_BUDGET_PK");

            entity.ToTable("T_STJIG_CONTROL_BUDGET");

            entity.Property(e => e.YearBudget)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("YEAR_BUDGET");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.BudgetCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BUDGET_CODE");
            entity.Property(e => e.BudgetTotal)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BUDGET_TOTAL");
            entity.Property(e => e.M01a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M01A");
            entity.Property(e => e.M01c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M01C");
            entity.Property(e => e.M01p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M01P");
            entity.Property(e => e.M02a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M02A");
            entity.Property(e => e.M02c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M02C");
            entity.Property(e => e.M02p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M02P");
            entity.Property(e => e.M03a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M03A");
            entity.Property(e => e.M03c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M03C");
            entity.Property(e => e.M03p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M03P");
            entity.Property(e => e.M04a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M04A");
            entity.Property(e => e.M04c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M04C");
            entity.Property(e => e.M04p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M04P");
            entity.Property(e => e.M05a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M05A");
            entity.Property(e => e.M05c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M05C");
            entity.Property(e => e.M05p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M05P");
            entity.Property(e => e.M06a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M06A");
            entity.Property(e => e.M06c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M06C");
            entity.Property(e => e.M06p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M06P");
            entity.Property(e => e.M07a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M07A");
            entity.Property(e => e.M07c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M07C");
            entity.Property(e => e.M07p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M07P");
            entity.Property(e => e.M08a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M08A");
            entity.Property(e => e.M08c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M08C");
            entity.Property(e => e.M08p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M08P");
            entity.Property(e => e.M09a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M09A");
            entity.Property(e => e.M09c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M09C");
            entity.Property(e => e.M09p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M09P");
            entity.Property(e => e.M10a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M10A");
            entity.Property(e => e.M10c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M10C");
            entity.Property(e => e.M10p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M10P");
            entity.Property(e => e.M11a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M11A");
            entity.Property(e => e.M11c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M11C");
            entity.Property(e => e.M11p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M11P");
            entity.Property(e => e.M12a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M12A");
            entity.Property(e => e.M12c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M12C");
            entity.Property(e => e.M12p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M12P");
        });

        modelBuilder.Entity<TStjigControlBudgetEp>(entity =>
        {
            entity.HasKey(e => new { e.YearBudget, e.Model, e.BudgetCode }).HasName("T_STJIG_CONTROL_BUDGET_EQ_PK");

            entity.ToTable("T_STJIG_CONTROL_BUDGET_EP");

            entity.Property(e => e.YearBudget)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("YEAR_BUDGET");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.BudgetCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BUDGET_CODE");
            entity.Property(e => e.BudgetTotal)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BUDGET_TOTAL");
            entity.Property(e => e.M01a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M01A");
            entity.Property(e => e.M01c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M01C");
            entity.Property(e => e.M01p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M01P");
            entity.Property(e => e.M02a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M02A");
            entity.Property(e => e.M02c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M02C");
            entity.Property(e => e.M02p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M02P");
            entity.Property(e => e.M03a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M03A");
            entity.Property(e => e.M03c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M03C");
            entity.Property(e => e.M03p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M03P");
            entity.Property(e => e.M04a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M04A");
            entity.Property(e => e.M04c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M04C");
            entity.Property(e => e.M04p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M04P");
            entity.Property(e => e.M05a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M05A");
            entity.Property(e => e.M05c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M05C");
            entity.Property(e => e.M05p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M05P");
            entity.Property(e => e.M06a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M06A");
            entity.Property(e => e.M06c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M06C");
            entity.Property(e => e.M06p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M06P");
            entity.Property(e => e.M07a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M07A");
            entity.Property(e => e.M07c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M07C");
            entity.Property(e => e.M07p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M07P");
            entity.Property(e => e.M08a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M08A");
            entity.Property(e => e.M08c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M08C");
            entity.Property(e => e.M08p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M08P");
            entity.Property(e => e.M09a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M09A");
            entity.Property(e => e.M09c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M09C");
            entity.Property(e => e.M09p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M09P");
            entity.Property(e => e.M10a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M10A");
            entity.Property(e => e.M10c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M10C");
            entity.Property(e => e.M10p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M10P");
            entity.Property(e => e.M11a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M11A");
            entity.Property(e => e.M11c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M11C");
            entity.Property(e => e.M11p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M11P");
            entity.Property(e => e.M12a)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M12A");
            entity.Property(e => e.M12c)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M12C");
            entity.Property(e => e.M12p)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("M12P");
        });

        modelBuilder.Entity<TStjigCountLabel>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_COUNT_LABEL");

            entity.Property(e => e.Dateadd)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATEADD");
            entity.Property(e => e.Empno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EMPNO");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.StockId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
        });

        modelBuilder.Entity<TStjigCurrency>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_CURRENCY");

            entity.Property(e => e.Currency)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CURRENCY");
            entity.Property(e => e.CurrencyName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CURRENCY_NAME");
            entity.Property(e => e.ExchangeRate)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EXCHANGE_RATE");
            entity.Property(e => e.Updatedate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UPDATEDATE");
        });

        modelBuilder.Entity<TStjigDesignCost>(entity =>
        {
            entity.HasKey(e => e.DesignCostId).HasName("T_STJIG_DESIGN_COST_PK");

            entity.ToTable("T_STJIG_DESIGN_COST");

            entity.Property(e => e.DesignCostId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DESIGN_COST_ID");
            entity.Property(e => e.DesignCostRate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DESIGN_COST_RATE");
        });

        modelBuilder.Entity<TStjigHisOrderTdm>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("T_STJIG_HIS_ORDER_TDM");

            entity.ToTable("T_STJIG_HIS_ORDER_TDM");

            entity.Property(e => e.OrderId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ORDER_ID");
            entity.Property(e => e.Actualsup)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACTUALSUP");
            entity.Property(e => e.ActucPrice)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACTUC_PRICE");
            entity.Property(e => e.ActucSuppCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACTUC_SUPP_CODE");
            entity.Property(e => e.ActucSuppName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ACTUC_SUPP_NAME");
            entity.Property(e => e.Amount)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Approve2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE2");
            entity.Property(e => e.Approve2Date)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE2_DATE");
            entity.Property(e => e.ApprovedDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("APPROVED_DATE");
            entity.Property(e => e.Approveorder)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVEORDER");
            entity.Property(e => e.Budget)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BUDGET");
            entity.Property(e => e.CenterId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CENTER_ID");
            entity.Property(e => e.ChangDue)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHANG_DUE");
            entity.Property(e => e.Checkorderdate)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHECKORDERDATE");
            entity.Property(e => e.Cht)
                .IsUnicode(false)
                .HasColumnName("CHT");
            entity.Property(e => e.Classifier)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CLASSIFIER");
            entity.Property(e => e.Column1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COLUMN1");
            entity.Property(e => e.Country)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COUNTRY");
            entity.Property(e => e.Currency)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CURRENCY");
            entity.Property(e => e.CurrencyActual)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CURRENCY_ACTUAL");
            entity.Property(e => e.Dateapproveorder)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATEAPPROVEORDER");
            entity.Property(e => e.Dateorder)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATEORDER");
            entity.Property(e => e.Debugdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DEBUGDATE");
            entity.Property(e => e.Deldate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DELDATE");
            entity.Property(e => e.DesignCost)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DESIGN_COST");
            entity.Property(e => e.DocDesignFee)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DOC_DESIGN_FEE");
            entity.Property(e => e.EcnOrder)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ECN_ORDER");
            entity.Property(e => e.Free)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FREE");
            entity.Property(e => e.Inspection)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("INSPECTION");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Model3d)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_3D");
            entity.Property(e => e.ModelId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.Modifyfix)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODIFYFIX");
            entity.Property(e => e.NeedByDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("NEED_BY_DATE");
            entity.Property(e => e.OrderedDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ORDERED_DATE");
            entity.Property(e => e.PartlistModify)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PARTLIST_MODIFY");
            entity.Property(e => e.Pay)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PAY");
            entity.Property(e => e.Phase)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHASE");
            entity.Property(e => e.PricOfSup)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRIC_OF_SUP");
            entity.Property(e => e.Price)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRICE");
            entity.Property(e => e.Prnumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PRNUMBER");
            entity.Property(e => e.PromisedDate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PROMISED_DATE");
            entity.Property(e => e.Qty)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("QTY");
            entity.Property(e => e.ReasonOrderOutside)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REASON_ORDER_OUTSIDE");
            entity.Property(e => e.ReceiveDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("RECEIVE_DATE");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.Req)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQ");
            entity.Property(e => e.ReqCreationDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("REQ_CREATION_DATE");
            entity.Property(e => e.Requestby)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQUESTBY");
            entity.Property(e => e.RevOrder)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REV_ORDER");
            entity.Property(e => e.S1)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.S2)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.S3)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SendingDocument)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("SENDING_DOCUMENT");
            entity.Property(e => e.Sendingcheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SENDINGCHECK");
            entity.Property(e => e.Sendingdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SENDINGDATE");
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.SubQty)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SUB_QTY");
            entity.Property(e => e.Subledger)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUBLEDGER");
            entity.Property(e => e.SubledgerNewDesign)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SUBLEDGER_NEW_DESIGN");
            entity.Property(e => e.Supplier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUPPLIER");
            entity.Property(e => e.TdmJoinId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TDM_JOIN_ID");
            entity.Property(e => e.TdmTypeJig)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TDM_TYPE_JIG");
            entity.Property(e => e.Transport)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TRANSPORT");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE");
            entity.Property(e => e.TypeSub)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_SUB");
            entity.Property(e => e.Upbarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UPBARCODE");
            entity.Property(e => e.Updrawing)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UPDRAWING");
            entity.Property(e => e.Urgent)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("URGENT");
            entity.Property(e => e.UrgentReson)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("URGENT_RESON");
            entity.Property(e => e.Use)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USE");
        });

        modelBuilder.Entity<TStjigHistory>(entity =>
        {
            entity.HasKey(e => e.StockId).HasName("T_STJIG_HISTORY_PK");

            entity.ToTable("T_STJIG_HISTORY");

            entity.Property(e => e.StockId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.Dateuphistory)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATEUPHISTORY");
            entity.Property(e => e.Empno)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("EMPNO");
        });

        modelBuilder.Entity<TStjigInvenGruop>(entity =>
        {
            entity.HasKey(e => e.InvenGroupId).HasName("T_STJIG_INVEN_GRUOP_PK");

            entity.ToTable("T_STJIG_INVEN_GRUOP");

            entity.Property(e => e.InvenGroupId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("INVEN_GROUP_ID");
            entity.Property(e => e.InvenGroupName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("INVEN_GROUP_NAME");
        });

        modelBuilder.Entity<TStjigJiglist>(entity =>
        {
            entity.HasKey(e => e.JigId).HasName("T_JIGLIST_STJIG_PK");

            entity.ToTable("T_STJIG_JIGLIST");

            entity.Property(e => e.JigId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_ID");
            entity.Property(e => e.Catgory)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATGORY");
            entity.Property(e => e.JigCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.JigName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_NAME");
            entity.Property(e => e.Jigrank)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JIGRANK");
            entity.Property(e => e.Rev)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REV");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.SubCatgory)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SUB_CATGORY");
            entity.Property(e => e.Updatedate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UPDATEDATE");
        });

        modelBuilder.Entity<TStjigLocation>(entity =>
        {
            entity.HasKey(e => new { e.Model, e.Cell }).HasName("T_STJIG_LOCATION_PK");

            entity.ToTable("T_STJIG_LOCATION");

            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Cell)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("CELL");
        });

        modelBuilder.Entity<TStjigMember>(entity =>
        {
            entity.HasKey(e => e.Empno).HasName("MEMBER_PK");

            entity.ToTable("T_STJIG_MEMBER");

            entity.Property(e => e.Empno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EMPNO");
            entity.Property(e => e.Cht)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHT");
            entity.Property(e => e.Dep)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DEP");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.FirstName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FIRST_NAME");
            entity.Property(e => e.LastName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LAST_NAME");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Phonnumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHONNUMBER");
            entity.Property(e => e.Picture)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PICTURE");
            entity.Property(e => e.PositionId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("POSITION_ID");
            entity.Property(e => e.Salutation)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SALUTATION");
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.Team)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TEAM");
            entity.Property(e => e.Wc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WC");
        });

        modelBuilder.Entity<TStjigModel>(entity =>
        {
            entity.HasKey(e => new { e.Model, e.Bg }).HasName("T_STJIG_MODEL_PK");

            entity.ToTable("T_STJIG_MODEL");

            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Bg)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("BG");
            entity.Property(e => e.Amount)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Dateadd)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATEADD");
            entity.Property(e => e.Wc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WC");
        });

        modelBuilder.Entity<TStjigModelName>(entity =>
        {
            entity.HasKey(e => e.ModelId).HasName("T_STJIG_MODEL_NAME_PK");

            entity.ToTable("T_STJIG_MODEL_NAME");

            entity.Property(e => e.ModelId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.ModelName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_NAME");
        });

        modelBuilder.Entity<TStjigNumberControl>(entity =>
        {
            entity.HasKey(e => new { e.ControlNumber, e.Model }).HasName("T_STJIG_NUMBER_CONTROL_PK");

            entity.ToTable("T_STJIG_NUMBER_CONTROL");

            entity.Property(e => e.ControlNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CONTROL_NUMBER");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.JigCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.Position1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("POSITION1");
            entity.Property(e => e.Position2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("POSITION2");
            entity.Property(e => e.Position3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("POSITION3");
            entity.Property(e => e.RunNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RUN_NUMBER");
        });

        modelBuilder.Entity<TStjigOrderjig>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("T_STJIG_ORDERJIG_PK");

            entity.ToTable("T_STJIG_ORDERJIG");

            entity.Property(e => e.OrderId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ORDER_ID");
            entity.Property(e => e.Actualsup)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACTUALSUP");
            entity.Property(e => e.ActucPrice)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACTUC_PRICE");
            entity.Property(e => e.ActucSuppCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACTUC_SUPP_CODE");
            entity.Property(e => e.ActucSuppName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ACTUC_SUPP_NAME");
            entity.Property(e => e.Amount)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Approve2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE2");
            entity.Property(e => e.Approve2Date)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE2_DATE");
            entity.Property(e => e.ApprovedDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("APPROVED_DATE");
            entity.Property(e => e.Approveorder)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVEORDER");
            entity.Property(e => e.Budget)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BUDGET");
            entity.Property(e => e.CenterId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CENTER_ID");
            entity.Property(e => e.ChangDue)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHANG_DUE");
            entity.Property(e => e.Checkorderdate)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHECKORDERDATE");
            entity.Property(e => e.Cht)
                .IsUnicode(false)
                .HasColumnName("CHT");
            entity.Property(e => e.Classifier)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CLASSIFIER");
            entity.Property(e => e.Country)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COUNTRY");
            entity.Property(e => e.Currency)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CURRENCY");
            entity.Property(e => e.CurrencyActual)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CURRENCY_ACTUAL");
            entity.Property(e => e.Dateapproveorder)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATEAPPROVEORDER");
            entity.Property(e => e.Dateorder)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATEORDER");
            entity.Property(e => e.Debugdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DEBUGDATE");
            entity.Property(e => e.Deldate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DELDATE");
            entity.Property(e => e.DesignCost)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DESIGN_COST");
            entity.Property(e => e.DocDesignFee)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DOC_DESIGN_FEE");
            entity.Property(e => e.EcnOrder)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ECN_ORDER");
            entity.Property(e => e.Free)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FREE");
            entity.Property(e => e.Inspection)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("INSPECTION");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Model3d)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_3D");
            entity.Property(e => e.ModelId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.Modifyfix)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODIFYFIX");
            entity.Property(e => e.NeedByDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("NEED_BY_DATE");
            entity.Property(e => e.OrderedDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ORDERED_DATE");
            entity.Property(e => e.PartlistModify)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PARTLIST_MODIFY");
            entity.Property(e => e.Pay)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PAY");
            entity.Property(e => e.Phase)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHASE");
            entity.Property(e => e.PricOfSup)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRIC_OF_SUP");
            entity.Property(e => e.Price)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRICE");
            entity.Property(e => e.Prnumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PRNUMBER");
            entity.Property(e => e.PromisedDate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PROMISED_DATE");
            entity.Property(e => e.Qty)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("QTY");
            entity.Property(e => e.ReasonOrderOutside)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REASON_ORDER_OUTSIDE");
            entity.Property(e => e.ReceiveDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("RECEIVE_DATE");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.Req)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQ");
            entity.Property(e => e.ReqCreationDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("REQ_CREATION_DATE");
            entity.Property(e => e.Requestby)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQUESTBY");
            entity.Property(e => e.RevOrder)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REV_ORDER");
            entity.Property(e => e.S1)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.S2)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.S3)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SendingDocument)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("SENDING_DOCUMENT");
            entity.Property(e => e.Sendingcheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SENDINGCHECK");
            entity.Property(e => e.Sendingdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SENDINGDATE");
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.SubQty)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SUB_QTY");
            entity.Property(e => e.Subledger)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUBLEDGER");
            entity.Property(e => e.SubledgerNewDesign)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SUBLEDGER_NEW_DESIGN");
            entity.Property(e => e.Supplier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUPPLIER");
            entity.Property(e => e.TdmJoinId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TDM_JOIN_ID");
            entity.Property(e => e.TdmTypeJig)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TDM_TYPE_JIG");
            entity.Property(e => e.Transport)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TRANSPORT");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE");
            entity.Property(e => e.TypeSub)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_SUB");
            entity.Property(e => e.Upbarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UPBARCODE");
            entity.Property(e => e.Updrawing)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UPDRAWING");
            entity.Property(e => e.Urgent)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("URGENT");
            entity.Property(e => e.UrgentReson)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("URGENT_RESON");
            entity.Property(e => e.Use)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USE");
        });

        modelBuilder.Entity<TStjigOrderjigSpare>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("T_STJIG_ORDERJIG_SPARE_PK");

            entity.ToTable("T_STJIG_ORDERJIG_SPARE");

            entity.Property(e => e.OrderId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ORDER_ID");
            entity.Property(e => e.Actualsup)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ACTUALSUP");
            entity.Property(e => e.ActucPrice)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACTUC_PRICE");
            entity.Property(e => e.ActucSuppCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACTUC_SUPP_CODE");
            entity.Property(e => e.ActucSuppName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ACTUC_SUPP_NAME");
            entity.Property(e => e.Amount)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Approve2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE2");
            entity.Property(e => e.Approve2Date)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE2_DATE");
            entity.Property(e => e.ApprovedDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("APPROVED_DATE");
            entity.Property(e => e.Approveorder)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVEORDER");
            entity.Property(e => e.Budget)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BUDGET");
            entity.Property(e => e.ChangDue)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHANG_DUE");
            entity.Property(e => e.Checkorderdate)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHECKORDERDATE");
            entity.Property(e => e.Cht)
                .IsUnicode(false)
                .HasColumnName("CHT");
            entity.Property(e => e.Classifier)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CLASSIFIER");
            entity.Property(e => e.Country)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COUNTRY");
            entity.Property(e => e.Currency)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CURRENCY");
            entity.Property(e => e.CurrencyActual)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CURRENCY_ACTUAL");
            entity.Property(e => e.Dateapproveorder)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATEAPPROVEORDER");
            entity.Property(e => e.Dateorder)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATEORDER");
            entity.Property(e => e.Debugdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DEBUGDATE");
            entity.Property(e => e.Deldate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DELDATE");
            entity.Property(e => e.Free)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FREE");
            entity.Property(e => e.Jigcode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("JIGCODE");
            entity.Property(e => e.Jigname)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("JIGNAME");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.ModelId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.Modifyfix)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODIFYFIX");
            entity.Property(e => e.NeedByDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("NEED_BY_DATE");
            entity.Property(e => e.OrderedDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("ORDERED_DATE");
            entity.Property(e => e.PartlistModify)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PARTLIST_MODIFY");
            entity.Property(e => e.Pay)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PAY");
            entity.Property(e => e.Phase)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHASE");
            entity.Property(e => e.Price)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRICE");
            entity.Property(e => e.Prnumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PRNUMBER");
            entity.Property(e => e.PromisedDate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PROMISED_DATE");
            entity.Property(e => e.Qty)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("QTY");
            entity.Property(e => e.ReceiveDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("RECEIVE_DATE");
            entity.Property(e => e.Remark)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.Req)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQ");
            entity.Property(e => e.ReqCreationDate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("REQ_CREATION_DATE");
            entity.Property(e => e.Requestby)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQUESTBY");
            entity.Property(e => e.RevOrder)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REV_ORDER");
            entity.Property(e => e.S1)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.S2)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.S3)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SendingDocument)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("SENDING_DOCUMENT");
            entity.Property(e => e.Sendingcheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SENDINGCHECK");
            entity.Property(e => e.Sendingdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SENDINGDATE");
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.SubQty)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SUB_QTY");
            entity.Property(e => e.Subledger)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUBLEDGER");
            entity.Property(e => e.Supplier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUPPLIER");
            entity.Property(e => e.Transport)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TRANSPORT");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE");
            entity.Property(e => e.TypeSub)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_SUB");
            entity.Property(e => e.Upbarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UPBARCODE");
            entity.Property(e => e.Updrawing)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UPDRAWING");
            entity.Property(e => e.Use)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USE");
        });

        modelBuilder.Entity<TStjigPartRequest>(entity =>
        {
            entity.HasKey(e => new { e.IssueNumber, e.RequestId }).HasName("T_STJIG_PART_REQUEST_PK");

            entity.ToTable("T_STJIG_PART_REQUEST");

            entity.Property(e => e.IssueNumber)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ISSUE_NUMBER");
            entity.Property(e => e.RequestId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQUEST_ID");
            entity.Property(e => e.Amount)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Dim)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DIM");
            entity.Property(e => e.Extra)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EXTRA");
            entity.Property(e => e.NeedDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NEED_DATE");
            entity.Property(e => e.PartName)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("PART_NAME");
            entity.Property(e => e.PartNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PART_NO");
            entity.Property(e => e.Process)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PROCESS");
            entity.Property(e => e.Qty)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("QTY");
            entity.Property(e => e.UnitPrice)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UNIT_PRICE");
        });

        modelBuilder.Entity<TStjigPartRequestCover>(entity =>
        {
            entity.HasKey(e => e.IssueNumber).HasName("T_STJIG_REQUEST_PART_COVER_PK");

            entity.ToTable("T_STJIG_PART_REQUEST_COVER");

            entity.Property(e => e.IssueNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ISSUE_NUMBER");
            entity.Property(e => e.Amount)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Approve1By)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE1_BY");
            entity.Property(e => e.Approve1Date)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE1_DATE");
            entity.Property(e => e.Approve2By)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE2_BY");
            entity.Property(e => e.Approve2Date)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE2_DATE");
            entity.Property(e => e.CheckBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_BY");
            entity.Property(e => e.CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_DATE");
            entity.Property(e => e.Distribution)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("DISTRIBUTION");
            entity.Property(e => e.DownloadDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DOWNLOAD_DATE");
            entity.Property(e => e.DownloadStatus)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("DOWNLOAD_STATUS");
            entity.Property(e => e.Extra)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EXTRA");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.NeedDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NEED_DATE");
            entity.Property(e => e.PayWc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PAY_WC");
            entity.Property(e => e.PrepareBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_BY");
            entity.Property(e => e.PrepareDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_DATE");
            entity.Property(e => e.ProductGroupId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRODUCT_GROUP_ID");
            entity.Property(e => e.Purpose)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("PURPOSE");
            entity.Property(e => e.ReceivePartId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RECEIVE_PART_ID");
            entity.Property(e => e.RejectComment)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REJECT_COMMENT");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.Subledger)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SUBLEDGER");
            entity.Property(e => e.SuppId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SUPP_ID");
            entity.Property(e => e.Tell)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TELL");
            entity.Property(e => e.TypeId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_ID");
        });

        modelBuilder.Entity<TStjigPartSumary>(entity =>
        {
            entity.HasKey(e => e.SumId).HasName("T_STJIG_PART_SUMARY_PK");

            entity.ToTable("T_STJIG_PART_SUMARY");

            entity.Property(e => e.SumId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SUM_ID");
            entity.Property(e => e.Acct)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACCT");
            entity.Property(e => e.CodeName)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("CODE_NAME");
            entity.Property(e => e.ExtraCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EXTRA_CODE");
            entity.Property(e => e.PayWc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PAY_WC");
            entity.Property(e => e.ProdId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PROD_ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.Subledger)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SUBLEDGER");
            entity.Property(e => e.TypeId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_ID");
        });

        modelBuilder.Entity<TStjigPay>(entity =>
        {
            entity.HasKey(e => e.PayId).HasName("T_STJIG_PAY_PK");

            entity.ToTable("T_STJIG_PAY");

            entity.Property(e => e.PayId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PAY_ID");
            entity.Property(e => e.PayName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PAY_NAME");
        });

        modelBuilder.Entity<TStjigPhase>(entity =>
        {
            entity.HasKey(e => e.PhaseId).HasName("T_STJIG_PHASE_PK");

            entity.ToTable("T_STJIG_PHASE");

            entity.Property(e => e.PhaseId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHASE_ID");
            entity.Property(e => e.PhaseName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHASE_NAME");
        });

        modelBuilder.Entity<TStjigPosition>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("T_STJIG_POSITION_PK");

            entity.ToTable("T_STJIG_POSITION");

            entity.Property(e => e.Id)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Brand)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BRAND");
            entity.Property(e => e.Position)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("POSITION");
        });

        modelBuilder.Entity<TStjigProductGroup>(entity =>
        {
            entity.HasKey(e => e.ProductGroupId).HasName("T_STJIG_PRODUCT_GROUP_PK");

            entity.ToTable("T_STJIG_PRODUCT_GROUP");

            entity.Property(e => e.ProductGroupId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRODUCT_GROUP_ID");
            entity.Property(e => e.ProductGroupName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRODUCT_GROUP_NAME");
        });

        modelBuilder.Entity<TStjigProxid>(entity =>
        {
            entity.HasKey(e => e.EmpNo).HasName("T_STJIG_PROXID_PK");

            entity.ToTable("T_STJIG_PROXID");

            entity.Property(e => e.EmpNo)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("EMP_NO");
            entity.Property(e => e.DateAdd)
                .HasColumnType("DATE")
                .HasColumnName("DATE_ADD");
            entity.Property(e => e.Proxid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PROXID");
        });

        modelBuilder.Entity<TStjigReply>(entity =>
        {
            entity.HasKey(e => new { e.Tid, e.Replyno }).HasName("T_STJIG_REPLY_PK");

            entity.ToTable("T_STJIG_REPLY");

            entity.Property(e => e.Tid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TID");
            entity.Property(e => e.Replyno)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("REPLYNO");
            entity.Property(e => e.Answer)
                .HasColumnType("CLOB")
                .HasColumnName("ANSWER");
            entity.Property(e => e.Answer1)
                .IsUnicode(false)
                .HasColumnName("ANSWER1");
            entity.Property(e => e.Ip)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IP");
            entity.Property(e => e.Replydate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("REPLYDATE");
            entity.Property(e => e.Replyname)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("REPLYNAME");
        });

        modelBuilder.Entity<TStjigRequest>(entity =>
        {
            entity.HasKey(e => e.RequestWc).HasName("T_STJIG_REQUEST_PK");

            entity.ToTable("T_STJIG_REQUEST");

            entity.Property(e => e.RequestWc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQUEST_WC");
            entity.Property(e => e.RequestName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQUEST_NAME");
        });

        modelBuilder.Entity<TStjigScrap>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_SCRAP");

            entity.Property(e => e.CellInstock)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("CELL_INSTOCK");
            entity.Property(e => e.ComputerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.DateApprovescrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_APPROVESCRAP");
            entity.Property(e => e.DateCheckscrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_CHECKSCRAP");
            entity.Property(e => e.DateDebuging)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_DEBUGING");
            entity.Property(e => e.DateModify1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_MODIFY");
            entity.Property(e => e.DateModifyjig)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_MODIFYJIG");
            entity.Property(e => e.DateReceive)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_RECEIVE");
            entity.Property(e => e.DateSending)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_SENDING");
            entity.Property(e => e.DateUserinline)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_USERINLINE");
            entity.Property(e => e.DateUserreceive)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_USERRECEIVE");
            entity.Property(e => e.Dateinstock)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATEINSTOCK");
            entity.Property(e => e.Datemodify)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATEMODIFY");
            entity.Property(e => e.Datescrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATESCRAP");
            entity.Property(e => e.DepInstock)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DEP_INSTOCK");
            entity.Property(e => e.Document)
                .HasColumnType("CLOB")
                .HasColumnName("DOCUMENT");
            entity.Property(e => e.Fixasset)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FIXASSET");
            entity.Property(e => e.FixassetOfficial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FIXASSET_OFFICIAL");
            entity.Property(e => e.FixassetTemp)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FIXASSET_TEMP");
            entity.Property(e => e.Jignumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIGNUMBER");
            entity.Property(e => e.JudgementPlan)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JUDGEMENT_PLAN");
            entity.Property(e => e.Location)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOCATION");
            entity.Property(e => e.MemberApprovescrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBER_APPROVESCRAP");
            entity.Property(e => e.MemberCheckscrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBER_CHECKSCRAP");
            entity.Property(e => e.MemberDebuging)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_DEBUGING");
            entity.Property(e => e.MemberModifyjig)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_MODIFYJIG");
            entity.Property(e => e.MemberReceive)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_RECEIVE");
            entity.Property(e => e.MemberScrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBER_SCRAP");
            entity.Property(e => e.MemberSending)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_SENDING");
            entity.Property(e => e.MembercheckModify)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBERCHECK_MODIFY");
            entity.Property(e => e.ModelInstock)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("MODEL_INSTOCK");
            entity.Property(e => e.Modifyjig)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODIFYJIG");
            entity.Property(e => e.OrderId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ORDER_ID");
            entity.Property(e => e.PlanModifyjig)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("PLAN_MODIFYJIG");
            entity.Property(e => e.Remark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.RemarkModifyjig)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REMARK_MODIFYJIG");
            entity.Property(e => e.Remarknotuprev)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REMARKNOTUPREV");
            entity.Property(e => e.RespBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RESP_BY");
            entity.Property(e => e.RevInstock)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REV_INSTOCK");
            entity.Property(e => e.StatusLabel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS_LABEL");
            entity.Property(e => e.StatusStock)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("STATUS_STOCK");
            entity.Property(e => e.StatusUsing)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS_USING");
            entity.Property(e => e.Statusdoc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUSDOC");
            entity.Property(e => e.StockId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.Userinline)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USERINLINE");
            entity.Property(e => e.Userreceive)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USERRECEIVE");
            entity.Property(e => e.WcInstock)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("WC_INSTOCK");
        });

        modelBuilder.Entity<TStjigSendingControl>(entity =>
        {
            entity.HasKey(e => new { e.RunNumber, e.Model, e.SendingNumber }).HasName("T_STJIG_SENDING_CONTROL_PK");

            entity.ToTable("T_STJIG_SENDING_CONTROL");

            entity.Property(e => e.RunNumber)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("RUN_NUMBER");
            entity.Property(e => e.Model)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.SendingNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SENDING_NUMBER");
            entity.Property(e => e.AdminReceive1By)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ADMIN_RECEIVE1_BY");
            entity.Property(e => e.AdminReceive1Date)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ADMIN_RECEIVE1_DATE");
            entity.Property(e => e.CompletedBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COMPLETED_BY");
            entity.Property(e => e.CompletedDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COMPLETED_DATE");
            entity.Property(e => e.MemberReceive1By)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBER_RECEIVE1_BY");
            entity.Property(e => e.MemberReceive1Date)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBER_RECEIVE1_DATE");
            entity.Property(e => e.OrderId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ORDER_ID");
            entity.Property(e => e.Position1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("POSITION1");
            entity.Property(e => e.Position2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("POSITION2");
            entity.Property(e => e.Position3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("POSITION3");
            entity.Property(e => e.PrNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PR_NUMBER");
            entity.Property(e => e.PrintBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRINT_BY");
            entity.Property(e => e.PrintDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRINT_DATE");
            entity.Property(e => e.Receive2By)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RECEIVE2_BY");
            entity.Property(e => e.Receive2Date)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RECEIVE2_DATE");
            entity.Property(e => e.ReceiveFamBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RECEIVE_FAM_BY");
            entity.Property(e => e.ReceiveFamDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RECEIVE_FAM_DATE");
            entity.Property(e => e.RequestFamBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQUEST_FAM_BY");
            entity.Property(e => e.RequestFamDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQUEST_FAM_DATE");
            entity.Property(e => e.RouteStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ROUTE_STATUS");
            entity.Property(e => e.Send1By)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SEND1_BY");
            entity.Property(e => e.Send1Date)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SEND1_DATE");
            entity.Property(e => e.Send2By)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SEND2_BY");
            entity.Property(e => e.Send2Date)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SEND2_DATE");
        });

        modelBuilder.Entity<TStjigSendingFormat>(entity =>
        {
            entity.HasKey(e => e.Model).HasName("T_STJIG_SENDING_FORMAT_PK");

            entity.ToTable("T_STJIG_SENDING_FORMAT");

            entity.Property(e => e.Model)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Position1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("POSITION1");
            entity.Property(e => e.Position2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("POSITION2");
            entity.Property(e => e.Position3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("POSITION3");
        });

        modelBuilder.Entity<TStjigStatusSending>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_STATUS_SENDING");

            entity.Property(e => e.RouteStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ROUTE_STATUS");
            entity.Property(e => e.RouteStatusName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("ROUTE_STATUS_NAME");
            entity.Property(e => e.RouteStatusSub)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ROUTE_STATUS_SUB");
        });

        modelBuilder.Entity<TStjigStatusTransfer>(entity =>
        {
            entity.HasKey(e => e.StatusTransfer).HasName("T_STJIG_STATUS_TRANSFER_PK");

            entity.ToTable("T_STJIG_STATUS_TRANSFER");

            entity.Property(e => e.StatusTransfer)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS_TRANSFER");
            entity.Property(e => e.StatusTransferName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUS_TRANSFER_NAME");
            entity.Property(e => e.StatusTransferNameSub)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS_TRANSFER_NAME_SUB");
        });

        modelBuilder.Entity<TStjigStatusUsing>(entity =>
        {
            entity.HasKey(e => e.UsingId).HasName("T_STJIG_STATUS_USING_PK");

            entity.ToTable("T_STJIG_STATUS_USING");

            entity.Property(e => e.UsingId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USING_ID");
            entity.Property(e => e.UsignName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("USIGN_NAME");
            entity.Property(e => e.UsignNameSub)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("USIGN_NAME_SUB");
        });

        modelBuilder.Entity<TStjigStatuslabel>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_STATUSLABEL");

            entity.Property(e => e.Lbcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LBCODE");
            entity.Property(e => e.Statuslabel)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUSLABEL");
        });

        modelBuilder.Entity<TStjigStock>(entity =>
        {
            entity.HasKey(e => e.StockId).HasName("T_STJIG_STOCK_PK");

            entity.ToTable("T_STJIG_STOCK");

            entity.Property(e => e.StockId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.CellInstock)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("CELL_INSTOCK");
            entity.Property(e => e.ComputerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.DateApprovescrap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_APPROVESCRAP");
            entity.Property(e => e.DateCheckscrap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_CHECKSCRAP");
            entity.Property(e => e.DateDebuging)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_DEBUGING");
            entity.Property(e => e.DateModify1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_MODIFY");
            entity.Property(e => e.DateModifyjig)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_MODIFYJIG");
            entity.Property(e => e.DateReceive)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_RECEIVE");
            entity.Property(e => e.DateSending)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_SENDING");
            entity.Property(e => e.DateUserinline)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_USERINLINE");
            entity.Property(e => e.DateUserreceive)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_USERRECEIVE");
            entity.Property(e => e.Dateinstock)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATEINSTOCK");
            entity.Property(e => e.Datemodify)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATEMODIFY");
            entity.Property(e => e.Datescrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATESCRAP");
            entity.Property(e => e.DepInstock)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DEP_INSTOCK");
            entity.Property(e => e.Document)
                .HasColumnType("CLOB")
                .HasColumnName("DOCUMENT");
            entity.Property(e => e.Fixasset)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FIXASSET");
            entity.Property(e => e.FixassetOfficial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FIXASSET_OFFICIAL");
            entity.Property(e => e.FixassetTemp)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FIXASSET_TEMP");
            entity.Property(e => e.Jignumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIGNUMBER");
            entity.Property(e => e.JudgementPlan)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JUDGEMENT_PLAN");
            entity.Property(e => e.Location)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOCATION");
            entity.Property(e => e.MemberApprovescrap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_APPROVESCRAP");
            entity.Property(e => e.MemberCheckscrap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_CHECKSCRAP");
            entity.Property(e => e.MemberDebuging)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_DEBUGING");
            entity.Property(e => e.MemberModifyjig)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_MODIFYJIG");
            entity.Property(e => e.MemberReceive)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_RECEIVE");
            entity.Property(e => e.MemberScrap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_SCRAP");
            entity.Property(e => e.MemberSending)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_SENDING");
            entity.Property(e => e.MembercheckModify)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBERCHECK_MODIFY");
            entity.Property(e => e.ModelInstock)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("MODEL_INSTOCK");
            entity.Property(e => e.Modifyjig)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODIFYJIG");
            entity.Property(e => e.OrderId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ORDER_ID");
            entity.Property(e => e.PlanModifyjig)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("PLAN_MODIFYJIG");
            entity.Property(e => e.Remark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.RemarkModifyjig)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REMARK_MODIFYJIG");
            entity.Property(e => e.Remarknotuprev)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REMARKNOTUPREV");
            entity.Property(e => e.RespBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RESP_BY");
            entity.Property(e => e.RevInstock)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REV_INSTOCK");
            entity.Property(e => e.StatusLabel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS_LABEL");
            entity.Property(e => e.StatusStock)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUS_STOCK");
            entity.Property(e => e.StatusUsing)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS_USING");
            entity.Property(e => e.Statusdoc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUSDOC");
            entity.Property(e => e.Userinline)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USERINLINE");
            entity.Property(e => e.Userreceive)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USERRECEIVE");
            entity.Property(e => e.WcInstock)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("WC_INSTOCK");
        });

        modelBuilder.Entity<TStjigSubcatgory>(entity =>
        {
            entity.HasKey(e => new { e.SubId, e.CatId }).HasName("T_STJIG_SUBCATGORY_PK");

            entity.ToTable("T_STJIG_SUBCATGORY");

            entity.Property(e => e.SubId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SUB_ID");
            entity.Property(e => e.CatId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CAT_ID");
            entity.Property(e => e.JigCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.JigName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_NAME");
        });

        modelBuilder.Entity<TStjigSupplier>(entity =>
        {
            entity.HasKey(e => e.SupId).HasName("T_STJIG_SUPPLIER_PK");

            entity.ToTable("T_STJIG_SUPPLIER");

            entity.Property(e => e.SupId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SUP_ID");
            entity.Property(e => e.Country)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COUNTRY");
            entity.Property(e => e.SupName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("SUP_NAME");
            entity.Property(e => e.SupNameSub)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUP_NAME_SUB");
            entity.Property(e => e.Use)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("USE");
        });

        modelBuilder.Entity<TStjigTdmCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("T_STJIG_TDM_CATEGORY_PK");

            entity.ToTable("T_STJIG_TDM_CATEGORY");

            entity.Property(e => e.CategoryId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_ID");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_NAME");
        });

        modelBuilder.Entity<TStjigTdmControl>(entity =>
        {
            entity.HasKey(e => e.TdmNo).HasName("T_STJIG_TDM_CONTROL_PK");

            entity.ToTable("T_STJIG_TDM_CONTROL");

            entity.Property(e => e.TdmNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TDM_NO");
            entity.Property(e => e.Model)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.OrderId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ORDER_ID");
            entity.Property(e => e.RunNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RUN_NUMBER");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS");
        });

        modelBuilder.Entity<TStjigTdmDetail>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("T_STJIG_TDM_DETAIL_PK");

            entity.ToTable("T_STJIG_TDM_DETAIL");

            entity.Property(e => e.OrderId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ORDER_ID");
            entity.Property(e => e.CategoryProduct)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_PRODUCT");
            entity.Property(e => e.DetailProduct)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DETAIL_PRODUCT");
            entity.Property(e => e.MissionProduct)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("MISSION_PRODUCT");
            entity.Property(e => e.UseProduct)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("USE_PRODUCT");
        });

        modelBuilder.Entity<TStjigTdmJoin>(entity =>
        {
            entity.HasKey(e => e.JoinId).HasName("T_STJIG_TDM_JOIN_PK");

            entity.ToTable("T_STJIG_TDM_JOIN");

            entity.Property(e => e.JoinId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JOIN_ID");
            entity.Property(e => e.CateId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATE_ID");
            entity.Property(e => e.DetailId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DETAIL_ID");
            entity.Property(e => e.FunctionId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FUNCTION_ID");
            entity.Property(e => e.StepId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STEP_ID");
        });

        modelBuilder.Entity<TStjigTdmProdDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("T_STJIG_TDM_PROD_DETAIL_PK");

            entity.ToTable("T_STJIG_TDM_PROD_DETAIL");

            entity.Property(e => e.DetailId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DETAIL_ID");
            entity.Property(e => e.CategoryId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_ID");
            entity.Property(e => e.DetailName)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("DETAIL_NAME");
        });

        modelBuilder.Entity<TStjigTdmProdFunction>(entity =>
        {
            entity.HasKey(e => e.FunctionId).HasName("T_STJIG_TDM_PROD_FUNCTION_PK");

            entity.ToTable("T_STJIG_TDM_PROD_FUNCTION");

            entity.Property(e => e.FunctionId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FUNCTION_ID");
            entity.Property(e => e.DetailId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DETAIL_ID");
            entity.Property(e => e.FunctionName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("FUNCTION_NAME");
        });

        modelBuilder.Entity<TStjigTdmProdStep>(entity =>
        {
            entity.HasKey(e => e.StepId).HasName("T_STJIG_TDM_PROD_STEP_PK");

            entity.ToTable("T_STJIG_TDM_PROD_STEP");

            entity.Property(e => e.StepId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STEP_ID");
            entity.Property(e => e.FunctionId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FUNCTION_ID");
            entity.Property(e => e.StepName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("STEP_NAME");
        });

        modelBuilder.Entity<TStjigTdmType>(entity =>
        {
            entity.HasKey(e => e.TdmTypeId).HasName("T_STJIG_TDM_TYPE_PK");

            entity.ToTable("T_STJIG_TDM_TYPE");

            entity.Property(e => e.TdmTypeId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TDM_TYPE_ID");
            entity.Property(e => e.TdmTypeName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TDM_TYPE_NAME");
        });

        modelBuilder.Entity<TStjigTopic>(entity =>
        {
            entity.HasKey(e => e.Tid).HasName("T_STJIG_TOPIC_PK");

            entity.ToTable("T_STJIG_TOPIC");

            entity.Property(e => e.Tid)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("TID");
            entity.Property(e => e.Description)
                .HasColumnType("CLOB")
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Description1)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION1");
            entity.Property(e => e.Document)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DOCUMENT");
            entity.Property(e => e.Recorddate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RECORDDATE");
            entity.Property(e => e.Replycount)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("REPLYCOUNT");
            entity.Property(e => e.Topic)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("TOPIC");
            entity.Property(e => e.Usertopic)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USERTOPIC");
            entity.Property(e => e.Viewcount)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("VIEWCOUNT");
        });

        modelBuilder.Entity<TStjigTransfer>(entity =>
        {
            entity.HasKey(e => new { e.StockId, e.Times }).HasName("T_STJIG_TRANSFER_PK");

            entity.ToTable("T_STJIG_TRANSFER");

            entity.Property(e => e.StockId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.Times)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIMES");
            entity.Property(e => e.FromApproveBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FROM_APPROVE_BY");
            entity.Property(e => e.FromApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FROM_APPROVE_DATE");
            entity.Property(e => e.FromCheckBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FROM_CHECK_BY");
            entity.Property(e => e.FromCheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FROM_CHECK_DATE");
            entity.Property(e => e.FromDept)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FROM_DEPT");
            entity.Property(e => e.FromRequestBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FROM_REQUEST_BY");
            entity.Property(e => e.FromRequestDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FROM_REQUEST_DATE");
            entity.Property(e => e.FromWc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FROM_WC");
            entity.Property(e => e.Reason)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REASON");
            entity.Property(e => e.ReasonCancel)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REASON_CANCEL");
            entity.Property(e => e.StatusTransfer)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS_TRANSFER");
            entity.Property(e => e.ToApproveBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TO_APPROVE_BY");
            entity.Property(e => e.ToApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TO_APPROVE_DATE");
            entity.Property(e => e.ToCheckBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TO_CHECK_BY");
            entity.Property(e => e.ToCheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TO_CHECK_DATE");
            entity.Property(e => e.ToDept)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TO_DEPT");
            entity.Property(e => e.ToReceiveBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TO_RECEIVE_BY");
            entity.Property(e => e.ToReceiveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TO_RECEIVE_DATE");
            entity.Property(e => e.ToWc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TO_WC");
        });

        modelBuilder.Entity<TStjigType>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("T_STJIG_TYPE_PK");

            entity.ToTable("T_STJIG_TYPE");

            entity.Property(e => e.TypeId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_ID");
            entity.Property(e => e.TypeName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_NAME");
        });

        modelBuilder.Entity<TStjigUse>(entity =>
        {
            entity.HasKey(e => e.UseWc).HasName("T_STJIG_USE_PK");

            entity.ToTable("T_STJIG_USE");

            entity.Property(e => e.UseWc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USE_WC");
            entity.Property(e => e.UseName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USE_NAME");
        });

        modelBuilder.Entity<TStjigUsing>(entity =>
        {
            entity.HasKey(e => new { e.StockId, e.Times }).HasName("T_STJIG_USING_PK");

            entity.ToTable("T_STJIG_USING");

            entity.Property(e => e.StockId)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.Times)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIMES");
            entity.Property(e => e.CompleteRestartBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COMPLETE_RESTART_BY");
            entity.Property(e => e.CompleteRestartDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COMPLETE_RESTART_DATE");
            entity.Property(e => e.CompleteStopBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COMPLETE_STOP_BY");
            entity.Property(e => e.CompleteStopDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COMPLETE_STOP_DATE");
            entity.Property(e => e.PdeApproveRestartBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_APPROVE_RESTART_BY");
            entity.Property(e => e.PdeApproveRestartDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_APPROVE_RESTART_DATE");
            entity.Property(e => e.PdeApproveStopBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_APPROVE_STOP_BY");
            entity.Property(e => e.PdeApproveStopDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_APPROVE_STOP_DATE");
            entity.Property(e => e.PdeCheckRestartBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_CHECK_RESTART_BY");
            entity.Property(e => e.PdeCheckRestartDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_CHECK_RESTART_DATE");
            entity.Property(e => e.PdeCheckStopBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_CHECK_STOP_BY");
            entity.Property(e => e.PdeCheckStopDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_CHECK_STOP_DATE");
            entity.Property(e => e.Reason)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REASON");
            entity.Property(e => e.RejectReason)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REJECT_REASON");
            entity.Property(e => e.RestartBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RESTART_BY");
            entity.Property(e => e.RestartDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RESTART_DATE");
            entity.Property(e => e.StatusUsing)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS_USING");
            entity.Property(e => e.StopBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STOP_BY");
            entity.Property(e => e.StopDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STOP_DATE");
            entity.Property(e => e.UserCheckRestartBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USER_CHECK_RESTART_BY");
            entity.Property(e => e.UserCheckRestartDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USER_CHECK_RESTART_DATE");
            entity.Property(e => e.UserCheckStopBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USER_CHECK_STOP_BY");
            entity.Property(e => e.UserCheckStopDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USER_CHECK_STOP_DATE");
        });

        modelBuilder.Entity<TView306>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_VIEW_306");

            entity.Property(e => e.DeptAbbName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("DEPT_ABB_NAME");
            entity.Property(e => e.DeptCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DEPT_CODE");
            entity.Property(e => e.DivAbbName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("DIV_ABB_NAME");
            entity.Property(e => e.DivCls)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("DIV_CLS");
            entity.Property(e => e.WcAbbName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("WC_ABB_NAME");
            entity.Property(e => e.WcCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WC_CODE");
        });

        modelBuilder.Entity<V306Pde>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V306_PDE");

            entity.Property(e => e.DeptAbbName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("DEPT_ABB_NAME");
            entity.Property(e => e.DeptCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DEPT_CODE");
            entity.Property(e => e.DivAbbName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("DIV_ABB_NAME");
            entity.Property(e => e.DivCls)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("DIV_CLS");
            entity.Property(e => e.WcAbbName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("WC_ABB_NAME");
            entity.Property(e => e.WcCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WC_CODE");
        });

        modelBuilder.Entity<VChampPdejJigOrder>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_CHAMP_PDEJ_JIG_ORDER");
        });

        modelBuilder.Entity<VCountDebuging>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_COUNT_DEBUGING");

            entity.Property(e => e.Debuging)
                .HasColumnType("NUMBER")
                .HasColumnName("DEBUGING");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
        });

        modelBuilder.Entity<VCountReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_COUNT_RECEIVED");

            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Received)
                .HasColumnType("NUMBER")
                .HasColumnName("RECEIVED");
        });

        modelBuilder.Entity<VCountSending>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_COUNT_SENDING");

            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Sending)
                .HasColumnType("NUMBER")
                .HasColumnName("SENDING");
        });

        modelBuilder.Entity<VCountTotal>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_COUNT_TOTAL");

            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Total)
                .HasColumnType("NUMBER")
                .HasColumnName("TOTAL");
        });

        modelBuilder.Entity<VCountWaitreceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_COUNT_WAITRECEIVED");

            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Waitreceive)
                .HasColumnType("NUMBER")
                .HasColumnName("WAITRECEIVE");
        });

        modelBuilder.Entity<VCountWaitsending>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_COUNT_WAITSENDING");

            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Waitsending)
                .HasColumnType("NUMBER")
                .HasColumnName("WAITSENDING");
        });

        modelBuilder.Entity<VJignetJigname>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_JIGNET_JIGNAME");
        });

        modelBuilder.Entity<VJignetPrPass>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_JIGNET_PR_PASS");
        });

        modelBuilder.Entity<VJoin>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_JOIN");

            entity.Property(e => e.Actualsup)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACTUALSUP");
            entity.Property(e => e.ActucPrice)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACTUC_PRICE");
            entity.Property(e => e.ActucSuppName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ACTUC_SUPP_NAME");
            entity.Property(e => e.Amount)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Budget)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BUDGET");
            entity.Property(e => e.CenterId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CENTER_ID");
            entity.Property(e => e.ChangDue)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHANG_DUE");
            entity.Property(e => e.Checked)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECKED");
            entity.Property(e => e.Cht)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHT");
            entity.Property(e => e.Classifier)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CLASSIFIER");
            entity.Property(e => e.Country)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COUNTRY");
            entity.Property(e => e.Currency)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CURRENCY");
            entity.Property(e => e.CurrencyActual)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CURRENCY_ACTUAL");
            entity.Property(e => e.Dateapprove)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATEAPPROVE");
            entity.Property(e => e.Datecheck)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATECHECK");
            entity.Property(e => e.Dateorder)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATEORDER");
            entity.Property(e => e.Dateprepared)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATEPREPARED");
            entity.Property(e => e.Debugdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DEBUGDATE");
            entity.Property(e => e.Deldate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DELDATE");
            entity.Property(e => e.Depcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DEPCODE");
            entity.Property(e => e.DesignCost)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DESIGN_COST");
            entity.Property(e => e.DocDesignFee)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DOC_DESIGN_FEE");
            entity.Property(e => e.Drawing)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DRAWING");
            entity.Property(e => e.Free)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FREE");
            entity.Property(e => e.Image)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("IMAGE");
            entity.Property(e => e.InvenGroupName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("INVEN_GROUP_NAME");
            entity.Property(e => e.JigCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.JigCombo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JIG_COMBO");
            entity.Property(e => e.JigName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_NAME");
            entity.Property(e => e.Jigrank)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JIGRANK");
            entity.Property(e => e.LabelAttach)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LABEL_ATTACH");
            entity.Property(e => e.LabelSize)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LABEL_SIZE");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.ModelId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.Modifyfix)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODIFYFIX");
            entity.Property(e => e.OrderId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ORDER_ID");
            entity.Property(e => e.PartlistModify)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PARTLIST_MODIFY");
            entity.Property(e => e.Pay)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PAY");
            entity.Property(e => e.Phase)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHASE");
            entity.Property(e => e.Prepared)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARED");
            entity.Property(e => e.Price)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRICE");
            entity.Property(e => e.Prnumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PRNUMBER");
            entity.Property(e => e.PromisedDate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PROMISED_DATE");
            entity.Property(e => e.Qty)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("QTY");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.Req)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQ");
            entity.Property(e => e.Requestby)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REQUESTBY");
            entity.Property(e => e.Rev)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REV");
            entity.Property(e => e.S1)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.S2)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.S3)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SendingDocument)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("SENDING_DOCUMENT");
            entity.Property(e => e.Sendingcheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SENDINGCHECK");
            entity.Property(e => e.Sendingdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SENDINGDATE");
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.Statuscenter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUSCENTER");
            entity.Property(e => e.Subledger)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUBLEDGER");
            entity.Property(e => e.SupNameSub)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUP_NAME_SUB");
            entity.Property(e => e.Supplier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUPPLIER");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE");
            entity.Property(e => e.TypeAttach)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_ATTACH");
            entity.Property(e => e.TypeSub)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_SUB");
            entity.Property(e => e.Upbarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UPBARCODE");
            entity.Property(e => e.Updrawing)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UPDRAWING");
            entity.Property(e => e.Use)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USE");
            entity.Property(e => e.Userorder)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USERORDER");
            entity.Property(e => e.Wc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WC");
            entity.Property(e => e.Wccode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WCCODE");
        });

        modelBuilder.Entity<VJoinStock>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_JOIN_STOCK");
        });

        modelBuilder.Entity<VModel>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_MODEL");

            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
        });

        modelBuilder.Entity<VPmRecord>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_PM_RECORD");

            entity.Property(e => e.CheckName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("CHECK_NAME");
            entity.Property(e => e.ContentName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("CONTENT_NAME");
            entity.Property(e => e.CriteriaId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_ID");
            entity.Property(e => e.CriteriaMethod)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_METHOD");
            entity.Property(e => e.CriteriaName)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_NAME");
            entity.Property(e => e.CriteriaSpec)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CRITERIA_SPEC");
        });

        modelBuilder.Entity<VScrap>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_SCRAP");

            entity.Property(e => e.CellInstock)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("CELL_INSTOCK");
            entity.Property(e => e.Checked)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECKED");
            entity.Property(e => e.ComputerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.DateApprovescrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_APPROVESCRAP");
            entity.Property(e => e.DateCheckscrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_CHECKSCRAP");
            entity.Property(e => e.DateDebuging)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_DEBUGING");
            entity.Property(e => e.DateModify1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_MODIFY");
            entity.Property(e => e.DateModifyjig)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_MODIFYJIG");
            entity.Property(e => e.DateReceive)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_RECEIVE");
            entity.Property(e => e.DateSending)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_SENDING");
            entity.Property(e => e.DateUserinline)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_USERINLINE");
            entity.Property(e => e.DateUserreceive)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_USERRECEIVE");
            entity.Property(e => e.Datecheck)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATECHECK");
            entity.Property(e => e.Dateinstock)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATEINSTOCK");
            entity.Property(e => e.Datemodify)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATEMODIFY");
            entity.Property(e => e.Dateorder)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATEORDER");
            entity.Property(e => e.Dateprepared)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATEPREPARED");
            entity.Property(e => e.Datescrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATESCRAP");
            entity.Property(e => e.DepInstock)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DEP_INSTOCK");
            entity.Property(e => e.Depcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DEPCODE");
            entity.Property(e => e.DeptAbbName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("DEPT_ABB_NAME");
            entity.Property(e => e.Document)
                .HasColumnType("CLOB")
                .HasColumnName("DOCUMENT");
            entity.Property(e => e.Fixasset)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FIXASSET");
            entity.Property(e => e.Image)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("IMAGE");
            entity.Property(e => e.JigCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.JigName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_NAME");
            entity.Property(e => e.Jignumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIGNUMBER");
            entity.Property(e => e.Jigrank)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JIGRANK");
            entity.Property(e => e.JudgementPlan)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JUDGEMENT_PLAN");
            entity.Property(e => e.Lbcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LBCODE");
            entity.Property(e => e.Location)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOCATION");
            entity.Property(e => e.MemberApprovescrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBER_APPROVESCRAP");
            entity.Property(e => e.MemberCheckscrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBER_CHECKSCRAP");
            entity.Property(e => e.MemberDebuging)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_DEBUGING");
            entity.Property(e => e.MemberModifyjig)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_MODIFYJIG");
            entity.Property(e => e.MemberReceive)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_RECEIVE");
            entity.Property(e => e.MemberScrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBER_SCRAP");
            entity.Property(e => e.MemberSending)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_SENDING");
            entity.Property(e => e.MembercheckModify)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBERCHECK_MODIFY");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.ModelInstock)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("MODEL_INSTOCK");
            entity.Property(e => e.Modifyjig)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODIFYJIG");
            entity.Property(e => e.NDebug)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("N_DEBUG");
            entity.Property(e => e.NMemberApprovescrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("N_MEMBER_APPROVESCRAP");
            entity.Property(e => e.NMemberCheckscrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("N_MEMBER_CHECKSCRAP");
            entity.Property(e => e.NMemberScrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("N_MEMBER_SCRAP");
            entity.Property(e => e.NReceive)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("N_RECEIVE");
            entity.Property(e => e.NSending)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("N_SENDING");
            entity.Property(e => e.NUpdateLocat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("N_UPDATE_LOCAT");
            entity.Property(e => e.NUserReceive)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("N_USER_RECEIVE");
            entity.Property(e => e.OrderId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ORDER_ID");
            entity.Property(e => e.PlanModifyjig)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("PLAN_MODIFYJIG");
            entity.Property(e => e.Prepared)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARED");
            entity.Property(e => e.Remark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.RemarkModifyjig)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REMARK_MODIFYJIG");
            entity.Property(e => e.Remarknotuprev)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REMARKNOTUPREV");
            entity.Property(e => e.RevInstock)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REV_INSTOCK");
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.StatusLabel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS_LABEL");
            entity.Property(e => e.StatusStock)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("STATUS_STOCK");
            entity.Property(e => e.Statusdoc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUSDOC");
            entity.Property(e => e.Statuslabel1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUSLABEL");
            entity.Property(e => e.StockId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.Upbarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UPBARCODE");
            entity.Property(e => e.Userinline)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USERINLINE");
            entity.Property(e => e.Userorder)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USERORDER");
            entity.Property(e => e.Userreceive)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USERRECEIVE");
            entity.Property(e => e.WcInstock)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("WC_INSTOCK");
            entity.Property(e => e.Wccode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WCCODE");
        });

        modelBuilder.Entity<VStjigTopfail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_STJIG_TOPFAIL");
        });

        modelBuilder.Entity<VStock>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_STOCK");

            entity.Property(e => e.ActucPrice)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACTUC_PRICE");
            entity.Property(e => e.CellInstock)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("CELL_INSTOCK");
            entity.Property(e => e.CenterId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CENTER_ID");
            entity.Property(e => e.Checked)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECKED");
            entity.Property(e => e.ComputerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.CurrencyActual)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CURRENCY_ACTUAL");
            entity.Property(e => e.DateApprovescrap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_APPROVESCRAP");
            entity.Property(e => e.DateCheckscrap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_CHECKSCRAP");
            entity.Property(e => e.DateDebuging)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_DEBUGING");
            entity.Property(e => e.DateModify1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_MODIFY");
            entity.Property(e => e.DateModifyjig)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_MODIFYJIG");
            entity.Property(e => e.DateReceive)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_RECEIVE");
            entity.Property(e => e.DateSending)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_SENDING");
            entity.Property(e => e.DateUserinline)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_USERINLINE");
            entity.Property(e => e.DateUserreceive)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_USERRECEIVE");
            entity.Property(e => e.Dateapprove)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATEAPPROVE");
            entity.Property(e => e.Datecheck)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATECHECK");
            entity.Property(e => e.Dateinstock)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATEINSTOCK");
            entity.Property(e => e.Datemodify)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATEMODIFY");
            entity.Property(e => e.Dateorder)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATEORDER");
            entity.Property(e => e.Dateprepared)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATEPREPARED");
            entity.Property(e => e.Datescrap)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATESCRAP");
            entity.Property(e => e.DepInstock)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DEP_INSTOCK");
            entity.Property(e => e.Depcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DEPCODE");
            entity.Property(e => e.DeptAbbName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("DEPT_ABB_NAME");
            entity.Property(e => e.Document)
                .HasColumnType("CLOB")
                .HasColumnName("DOCUMENT");
            entity.Property(e => e.Fixasset)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FIXASSET");
            entity.Property(e => e.FixassetOfficial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FIXASSET_OFFICIAL");
            entity.Property(e => e.FixassetTemp)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FIXASSET_TEMP");
            entity.Property(e => e.Image)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("IMAGE");
            entity.Property(e => e.InvenGroupName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("INVEN_GROUP_NAME");
            entity.Property(e => e.JigCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.JigCombo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JIG_COMBO");
            entity.Property(e => e.JigName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_NAME");
            entity.Property(e => e.Jignumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIGNUMBER");
            entity.Property(e => e.Jigrank)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JIGRANK");
            entity.Property(e => e.JudgementPlan)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JUDGEMENT_PLAN");
            entity.Property(e => e.Lbcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LBCODE");
            entity.Property(e => e.Location)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOCATION");
            entity.Property(e => e.MemberApprovescrap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_APPROVESCRAP");
            entity.Property(e => e.MemberCheckscrap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_CHECKSCRAP");
            entity.Property(e => e.MemberDebuging)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_DEBUGING");
            entity.Property(e => e.MemberModifyjig)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_MODIFYJIG");
            entity.Property(e => e.MemberReceive)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_RECEIVE");
            entity.Property(e => e.MemberScrap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_SCRAP");
            entity.Property(e => e.MemberSending)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_SENDING");
            entity.Property(e => e.MembercheckModify)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBERCHECK_MODIFY");
            entity.Property(e => e.Menu)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("MENU");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.ModelInstock)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("MODEL_INSTOCK");
            entity.Property(e => e.Modifyjig)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODIFYJIG");
            entity.Property(e => e.NDebug)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("N_DEBUG");
            entity.Property(e => e.NReceive)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("N_RECEIVE");
            entity.Property(e => e.NSending)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("N_SENDING");
            entity.Property(e => e.NUpdateLocat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("N_UPDATE_LOCAT");
            entity.Property(e => e.NUserReceive)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("N_USER_RECEIVE");
            entity.Property(e => e.OrderId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ORDER_ID");
            entity.Property(e => e.PlanModifyjig)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("PLAN_MODIFYJIG");
            entity.Property(e => e.Prepared)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARED");
            entity.Property(e => e.Prnumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PRNUMBER");
            entity.Property(e => e.PromisedDate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PROMISED_DATE");
            entity.Property(e => e.Remark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.RemarkModifyjig)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REMARK_MODIFYJIG");
            entity.Property(e => e.Remarknotuprev)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REMARKNOTUPREV");
            entity.Property(e => e.ResponsBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RESPONS_BY");
            entity.Property(e => e.Rev)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REV");
            entity.Property(e => e.RevInstock)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REV_INSTOCK");
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.StatusLabel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS_LABEL");
            entity.Property(e => e.StatusStock)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUS_STOCK");
            entity.Property(e => e.Statusdoc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUSDOC");
            entity.Property(e => e.Statuslabel1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUSLABEL");
            entity.Property(e => e.StockId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.Upbarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UPBARCODE");
            entity.Property(e => e.Use)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USE");
            entity.Property(e => e.Userinline)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USERINLINE");
            entity.Property(e => e.Userorder)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USERORDER");
            entity.Property(e => e.Userreceive)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USERRECEIVE");
            entity.Property(e => e.Wc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WC");
            entity.Property(e => e.WcInstock)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("WC_INSTOCK");
            entity.Property(e => e.Wccode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WCCODE");
        });
        modelBuilder.HasSequence("SQ_AspNetRoleClaims");
        modelBuilder.HasSequence("SQ_AspNetRoleClaims1");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
