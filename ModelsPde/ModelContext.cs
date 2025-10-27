using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace JobRequestTDM.ModelsPde;

public partial class ModelContext : DbContext
{
    public ModelContext()
    {
    }

    public ModelContext(DbContextOptions<ModelContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Accessdatabasemcaddress> Accessdatabasemcaddresses { get; set; }

    public virtual DbSet<Contact> Contacts { get; set; }

    public virtual DbSet<D03> D03s { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<DocumentApproval> DocumentApprovals { get; set; }

    public virtual DbSet<DocumentCategory> DocumentCategories { get; set; }

    public virtual DbSet<DocumentContenTraining> DocumentContenTrainings { get; set; }

    public virtual DbSet<DocumentFlow> DocumentFlows { get; set; }

    public virtual DbSet<DocumentFormatControl> DocumentFormatControls { get; set; }

    public virtual DbSet<DocumentModel> DocumentModels { get; set; }

    public virtual DbSet<DocumentStatus> DocumentStatuses { get; set; }

    public virtual DbSet<DocumentTraining> DocumentTrainings { get; set; }

    public virtual DbSet<DocumentTrainingAttach> DocumentTrainingAttaches { get; set; }

    public virtual DbSet<Et0049197f0001> Et0049197f0001s { get; set; }

    public virtual DbSet<Et04ae28510001> Et04ae28510001s { get; set; }

    public virtual DbSet<Et0d9d0fb50001> Et0d9d0fb50001s { get; set; }

    public virtual DbSet<ProtectUsb> ProtectUsbs { get; set; }

    public virtual DbSet<SysImportFull01> SysImportFull01s { get; set; }

    public virtual DbSet<SysImportFull02> SysImportFull02s { get; set; }

    public virtual DbSet<SysImportTable01> SysImportTable01s { get; set; }

    public virtual DbSet<T1problemApprove> T1problemApproves { get; set; }

    public virtual DbSet<T1problemCheck> T1problemChecks { get; set; }

    public virtual DbSet<T1problemCoversheet> T1problemCoversheets { get; set; }

    public virtual DbSet<T1problemModel> T1problemModels { get; set; }

    public virtual DbSet<T1problemProblemKey> T1problemProblemKeys { get; set; }

    public virtual DbSet<T1problemToolKey> T1problemToolKeys { get; set; }

    public virtual DbSet<T1problemTss> T1problemTsses { get; set; }

    public virtual DbSet<T1problemUser> T1problemUsers { get; set; }

    public virtual DbSet<TBorrowReturnAccessorie> TBorrowReturnAccessories { get; set; }

    public virtual DbSet<TBorrowReturnAcsCatgory> TBorrowReturnAcsCatgories { get; set; }

    public virtual DbSet<TBorrowReturnCad> TBorrowReturnCads { get; set; }

    public virtual DbSet<TBorrowReturnList> TBorrowReturnLists { get; set; }

    public virtual DbSet<TBorrowReturnMember> TBorrowReturnMembers { get; set; }

    public virtual DbSet<TBorrowReturnPosition> TBorrowReturnPositions { get; set; }

    public virtual DbSet<TBorrowReturnStau> TBorrowReturnStaus { get; set; }

    public virtual DbSet<TCheckerMonitoring> TCheckerMonitorings { get; set; }

    public virtual DbSet<TCheckerMonitoring1> TCheckerMonitoring1s { get; set; }

    public virtual DbSet<TCheckerMonitoringCh> TCheckerMonitoringChes { get; set; }

    public virtual DbSet<TDocumentCatgory> TDocumentCatgories { get; set; }

    public virtual DbSet<TDocumentFile> TDocumentFiles { get; set; }

    public virtual DbSet<TDocumentLocker> TDocumentLockers { get; set; }

    public virtual DbSet<TDocumentModel> TDocumentModels { get; set; }

    public virtual DbSet<TDocumentModelHt> TDocumentModelHts { get; set; }

    public virtual DbSet<TGetcomautoComname> TGetcomautoComnames { get; set; }

    public virtual DbSet<TGetcomautoModel> TGetcomautoModels { get; set; }

    public virtual DbSet<THddMonitoring> THddMonitorings { get; set; }

    public virtual DbSet<TIotLogDelete> TIotLogDeletes { get; set; }

    public virtual DbSet<TIotMaster> TIotMasters { get; set; }

    public virtual DbSet<TIotMaster4> TIotMaster4s { get; set; }

    public virtual DbSet<TIotMasterChecker> TIotMasterCheckers { get; set; }

    public virtual DbSet<TJignetCell> TJignetCells { get; set; }

    public virtual DbSet<TJignetChecker> TJignetCheckers { get; set; }

    public virtual DbSet<TJignetControlVersion> TJignetControlVersions { get; set; }

    public virtual DbSet<TJignetHistoryVersion> TJignetHistoryVersions { get; set; }

    public virtual DbSet<TJignetModel> TJignetModels { get; set; }

    public virtual DbSet<TJignetProcess> TJignetProcesses { get; set; }

    public virtual DbSet<TJignetProgramtest> TJignetProgramtests { get; set; }

    public virtual DbSet<TKadouMcAlarm> TKadouMcAlarms { get; set; }

    public virtual DbSet<TKadouMcAlarmName> TKadouMcAlarmNames { get; set; }

    public virtual DbSet<TKadouMcDatum> TKadouMcData { get; set; }

    public virtual DbSet<TKadouMcHoliday> TKadouMcHolidays { get; set; }

    public virtual DbSet<TKadouMcName> TKadouMcNames { get; set; }

    public virtual DbSet<TKadouMcStatus> TKadouMcStatuses { get; set; }

    public virtual DbSet<TLifetimeControl> TLifetimeControls { get; set; }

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

    public virtual DbSet<TPmScheduleActual> TPmScheduleActuals { get; set; }

    public virtual DbSet<TPmScheduleCover> TPmScheduleCovers { get; set; }

    public virtual DbSet<TPmScheduleList> TPmScheduleLists { get; set; }

    public virtual DbSet<TPmSchedulePlan> TPmSchedulePlans { get; set; }

    public virtual DbSet<TPrice> TPrices { get; set; }

    public virtual DbSet<TProblemApproval> TProblemApprovals { get; set; }

    public virtual DbSet<TProblemBusiness> TProblemBusinesses { get; set; }

    public virtual DbSet<TProblemCause> TProblemCauses { get; set; }

    public virtual DbSet<TProblemCauseTroble> TProblemCauseTrobles { get; set; }

    public virtual DbSet<TProblemFlow> TProblemFlows { get; set; }

    public virtual DbSet<TProblemFlowShort> TProblemFlowShorts { get; set; }

    public virtual DbSet<TProblemJigType> TProblemJigTypes { get; set; }

    public virtual DbSet<TProblemNoiseTarget> TProblemNoiseTargets { get; set; }

    public virtual DbSet<TProblemRecoad> TProblemRecoads { get; set; }

    public virtual DbSet<TProblemTssTarget> TProblemTssTargets { get; set; }

    public virtual DbSet<TRepairjigCoversheet> TRepairjigCoversheets { get; set; }

    public virtual DbSet<TRepairjigMemberrepair> TRepairjigMemberrepairs { get; set; }

    public virtual DbSet<TRepairjigStatus> TRepairjigStatuses { get; set; }

    public virtual DbSet<TSoftwareChecker> TSoftwareCheckers { get; set; }

    public virtual DbSet<TSoftwareControl> TSoftwareControls { get; set; }

    public virtual DbSet<TSoftwareControlMac> TSoftwareControlMacs { get; set; }

    public virtual DbSet<TSoftwareLog> TSoftwareLogs { get; set; }

    public virtual DbSet<TSoftwareMember> TSoftwareMembers { get; set; }

    public virtual DbSet<TSoftwareModel> TSoftwareModels { get; set; }

    public virtual DbSet<TSoftwareModelMac> TSoftwareModelMacs { get; set; }

    public virtual DbSet<TSoftwareResultMac> TSoftwareResultMacs { get; set; }

    public virtual DbSet<TSoftwareTypeMac> TSoftwareTypeMacs { get; set; }

    public virtual DbSet<TStjigApproveRate> TStjigApproveRates { get; set; }

    public virtual DbSet<TStjigBudget> TStjigBudgets { get; set; }

    public virtual DbSet<TStjigCell> TStjigCells { get; set; }

    public virtual DbSet<TStjigCenter> TStjigCenters { get; set; }

    public virtual DbSet<TStjigCenterHistory> TStjigCenterHistories { get; set; }

    public virtual DbSet<TStjigClassifier> TStjigClassifiers { get; set; }

    public virtual DbSet<TStjigContectReveicePart> TStjigContectReveiceParts { get; set; }

    public virtual DbSet<TStjigControlBudget> TStjigControlBudgets { get; set; }

    public virtual DbSet<TStjigControlBudgetEp> TStjigControlBudgetEps { get; set; }

    public virtual DbSet<TStjigCountLabel> TStjigCountLabels { get; set; }

    public virtual DbSet<TStjigCurrency> TStjigCurrencies { get; set; }

    public virtual DbSet<TStjigDesignCost> TStjigDesignCosts { get; set; }

    public virtual DbSet<TStjigDocument> TStjigDocuments { get; set; }

    public virtual DbSet<TStjigEcn> TStjigEcns { get; set; }

    public virtual DbSet<TStjigHisOrderTdm> TStjigHisOrderTdms { get; set; }

    public virtual DbSet<TStjigHistory> TStjigHistories { get; set; }

    public virtual DbSet<TStjigHistoryRepair> TStjigHistoryRepairs { get; set; }

    public virtual DbSet<TStjigHistoryTranfer> TStjigHistoryTranfers { get; set; }

    public virtual DbSet<TStjigInvenGruop> TStjigInvenGruops { get; set; }

    public virtual DbSet<TStjigJiglist> TStjigJiglists { get; set; }

    public virtual DbSet<TStjigJiglistF01> TStjigJiglistF01s { get; set; }

    public virtual DbSet<TStjigJiglistF10> TStjigJiglistF10s { get; set; }

    public virtual DbSet<TStjigJiglistF34> TStjigJiglistF34s { get; set; }

    public virtual DbSet<TStjigJigliste71> TStjigJigliste71s { get; set; }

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

    public virtual DbSet<TStjigRepairCategory> TStjigRepairCategories { get; set; }

    public virtual DbSet<TStjigReply> TStjigReplies { get; set; }

    public virtual DbSet<TStjigRequest> TStjigRequests { get; set; }

    public virtual DbSet<TStjigScrap> TStjigScraps { get; set; }

    public virtual DbSet<TStjigSendingControl> TStjigSendingControls { get; set; }

    public virtual DbSet<TStjigSendingFormat> TStjigSendingFormats { get; set; }

    public virtual DbSet<TStjigStatusSending> TStjigStatusSendings { get; set; }

    public virtual DbSet<TStjigStatusStock> TStjigStatusStocks { get; set; }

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

    public virtual DbSet<TStjigTotalOrder> TStjigTotalOrders { get; set; }

    public virtual DbSet<TStjigTransfer> TStjigTransfers { get; set; }

    public virtual DbSet<TStjigType> TStjigTypes { get; set; }

    public virtual DbSet<TStjigUse> TStjigUses { get; set; }

    public virtual DbSet<TStjigUsing> TStjigUsings { get; set; }

    public virtual DbSet<TTool> TTools { get; set; }

    public virtual DbSet<TToolCpq> TToolCpqs { get; set; }

    public virtual DbSet<TToolMember> TToolMembers { get; set; }

    public virtual DbSet<TToolModel> TToolModels { get; set; }

    public virtual DbSet<TToolPrepared> TToolPrepareds { get; set; }

    public virtual DbSet<TView306> TView306s { get; set; }

    public virtual DbSet<TWebpage> TWebpages { get; set; }

    public virtual DbSet<TWebpageCount> TWebpageCounts { get; set; }

    public virtual DbSet<TWebpageFormat> TWebpageFormats { get; set; }

    public virtual DbSet<Test> Tests { get; set; }

    public virtual DbSet<TestAuinc> TestAuincs { get; set; }

    public virtual DbSet<TestBk1711> TestBk1711s { get; set; }

    public virtual DbSet<TpmboxId> TpmboxIds { get; set; }

    public virtual DbSet<TpmdailyCheckApproval> TpmdailyCheckApprovals { get; set; }

    public virtual DbSet<TpmdailyCheckCover> TpmdailyCheckCovers { get; set; }

    public virtual DbSet<TpmdailyCheckDay> TpmdailyCheckDays { get; set; }

    public virtual DbSet<Tpmmaster> Tpmmasters { get; set; }

    public virtual DbSet<V306Pde> V306Pdes { get; set; }

    public virtual DbSet<VBrAccessory> VBrAccessories { get; set; }

    public virtual DbSet<VBrMember> VBrMembers { get; set; }

    public virtual DbSet<VChampPdejJigOrder> VChampPdejJigOrders { get; set; }

    public virtual DbSet<VCountDebuging> VCountDebugings { get; set; }

    public virtual DbSet<VCountModify> VCountModifies { get; set; }

    public virtual DbSet<VCountReceived> VCountReceiveds { get; set; }

    public virtual DbSet<VCountSending> VCountSendings { get; set; }

    public virtual DbSet<VCountTotal> VCountTotals { get; set; }

    public virtual DbSet<VCountWaitreceived> VCountWaitreceiveds { get; set; }

    public virtual DbSet<VCountWaitsending> VCountWaitsendings { get; set; }

    public virtual DbSet<VJignetJigname> VJignetJignames { get; set; }

    public virtual DbSet<VJignetPrPass> VJignetPrPasses { get; set; }

    public virtual DbSet<VJoin> VJoins { get; set; }

    public virtual DbSet<VModel> VModels { get; set; }

    public virtual DbSet<VPmRecord> VPmRecords { get; set; }

    public virtual DbSet<VRegister> VRegisters { get; set; }

    public virtual DbSet<VScrap> VScraps { get; set; }

    public virtual DbSet<VStjigTanaoroshi> VStjigTanaoroshis { get; set; }

    public virtual DbSet<VStjigTopfail> VStjigTopfails { get; set; }

    public virtual DbSet<VStock> VStocks { get; set; }

    public virtual DbSet<ViewComparePc> ViewComparePcs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseOracle("Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=PDE-DB-TEST)(PORT=1521))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=jigdwhtest)));User ID=jigctrltest_ra;Password=jigctrltest_ra;Persist Security Info=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("JIGCTRLTEST_RA");

        modelBuilder.Entity<Accessdatabasemcaddress>(entity =>
        {
            entity.HasKey(e => e.Mcaddress).HasName("ACCESSDATABASEMCADDRESS_PK");

            entity.ToTable("ACCESSDATABASEMCADDRESS");

            entity.Property(e => e.Mcaddress)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MCADDRESS");
            entity.Property(e => e.Datecheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATECHECK");
            entity.Property(e => e.ReadMcaddress)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("READ_MCADDRESS");
        });

        modelBuilder.Entity<Contact>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Phone).HasPrecision(19);
        });

        modelBuilder.Entity<D03>(entity =>
        {
            entity.HasKey(e => e.Jigcode).HasName("D03_PK");

            entity.ToTable("D03");

            entity.Property(e => e.Jigcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("JIGCODE");
            entity.Property(e => e.Price)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRICE");
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => new { e.DocCategoryId, e.JigCode }).HasName("Document_PK");

            entity.ToTable("Document");

            entity.Property(e => e.DocCategoryId)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("DocCategoryID");
            entity.Property(e => e.JigCode)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CurrentStatus)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Dept)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FileApprove)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FileOriginal)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FileOriginal ");
            entity.Property(e => e.FormatNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Model)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ResultTraining)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Revise)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocumentApproval>(entity =>
        {
            entity.HasKey(e => new { e.JigCode, e.FlowId, e.DocCategoryId }).HasName("DocumentApproval_PK");

            entity.ToTable("DocumentApproval");

            entity.Property(e => e.JigCode)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FlowId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FlowID");
            entity.Property(e => e.DocCategoryId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DocCategoryID");
            entity.Property(e => e.ApproveBy)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.ApproveDate)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocumentCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("CocumentCategory_PK");

            entity.ToTable("DocumentCategory");

            entity.Property(e => e.CategoryId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CategoryID");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocumentContenTraining>(entity =>
        {
            entity.HasKey(e => new { e.JigCode, e.DocCategoryId, e.Revise, e.Mode }).HasName("DocumentContenTraining_PK");

            entity.ToTable("DocumentContenTraining");

            entity.Property(e => e.JigCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DocCategoryId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DocCategoryID");
            entity.Property(e => e.Revise)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Mode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Content)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Date)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Dept)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StatusId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("StatusID");
            entity.Property(e => e.TrainerEmpNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TrainerName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocumentFlow>(entity =>
        {
            entity.HasKey(e => new { e.FlowId, e.CategoryId, e.FlowRev }).HasName("DOCUMENTFLOW_PK");

            entity.ToTable("DocumentFlow");

            entity.Property(e => e.FlowId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FlowID");
            entity.Property(e => e.CategoryId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CategoryID");
            entity.Property(e => e.FlowRev)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Brand)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FlowName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocumentFormatControl>(entity =>
        {
            entity.HasKey(e => new { e.CatId, e.FormatNumber, e.No }).HasName("DOCUMENTFORMATCONTROL_PK");

            entity.ToTable("DocumentFormatControl");

            entity.Property(e => e.CatId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CatID");
            entity.Property(e => e.FormatNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.No)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FormatName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocumentModel>(entity =>
        {
            entity.HasKey(e => e.ModelId).HasName("DocumentModel_PK");

            entity.ToTable("DocumentModel");

            entity.Property(e => e.ModelId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ModelID");
            entity.Property(e => e.Modelname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODELNAME");
        });

        modelBuilder.Entity<DocumentStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("DocumentStatus_PK");

            entity.ToTable("DocumentStatus");

            entity.Property(e => e.StatusId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("StatusID");
            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocumentTraining>(entity =>
        {
            entity.HasKey(e => new { e.JigCode, e.DocCategoryId, e.Revise, e.Number, e.Mode }).HasName("DocumentTraining_PK");

            entity.ToTable("DocumentTraining");

            entity.Property(e => e.JigCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DocCategoryId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DocCategoryID");
            entity.Property(e => e.Revise)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Number)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Mode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DeptName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.EmpNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TraineeName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TraineePosition)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TrainingDate)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DocumentTrainingAttach>(entity =>
        {
            entity.HasKey(e => new { e.DocCategoryId, e.JigCode, e.Revise }).HasName("DocumentTrainingAttach_PK");

            entity.ToTable("DocumentTrainingAttach");

            entity.Property(e => e.DocCategoryId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DocCategoryID");
            entity.Property(e => e.JigCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Revise)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Et0049197f0001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ET$0049197F0001");

            entity.Property(e => e.CheckerType)
                .HasPrecision(1)
                .HasColumnName("CHECKER_TYPE");
            entity.Property(e => e.ChekerName)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("CHEKER_NAME");
            entity.Property(e => e.ComputerName)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.Countclearflg)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COUNTCLEARFLG");
            entity.Property(e => e.Data)
                .HasColumnType("CLOB")
                .HasColumnName("DATA");
            entity.Property(e => e.Datainfo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATAINFO");
            entity.Property(e => e.Destination)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DESTINATION");
            entity.Property(e => e.Failcode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("FAILCODE");
            entity.Property(e => e.Failname)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("FAILNAME");
            entity.Property(e => e.FinishTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FINISH_TIME");
            entity.Property(e => e.Id)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Info)
                .IsUnicode(false)
                .HasColumnName("INFO");
            entity.Property(e => e.Location)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("LOCATION");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Noticeconditionflg)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOTICECONDITIONFLG");
            entity.Property(e => e.Orderno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ORDERNO");
            entity.Property(e => e.ProductSn)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRODUCT_SN");
            entity.Property(e => e.ProductionType)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("PRODUCTION_TYPE");
            entity.Property(e => e.Productionline)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRODUCTIONLINE");
            entity.Property(e => e.Productiontime)
                .HasColumnType("DATE")
                .HasColumnName("PRODUCTIONTIME");
            entity.Property(e => e.ProgramVersion)
                .HasColumnType("FLOAT")
                .HasColumnName("PROGRAM_VERSION");
            entity.Property(e => e.Ref1Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF1_VALUE");
            entity.Property(e => e.Ref2Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF2_VALUE");
            entity.Property(e => e.Ref3Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF3_VALUE");
            entity.Property(e => e.Ref4Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF4_VALUE");
            entity.Property(e => e.Ref5Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF5_VALUE");
            entity.Property(e => e.Result)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("RESULT");
            entity.Property(e => e.Romversion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ROMVERSION");
            entity.Property(e => e.Shift)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("SHIFT");
            entity.Property(e => e.Spechi)
                .HasColumnType("CLOB")
                .HasColumnName("SPECHI");
            entity.Property(e => e.Speclow)
                .HasColumnType("CLOB")
                .HasColumnName("SPECLOW");
            entity.Property(e => e.StartTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("START_TIME");
            entity.Property(e => e.StepType)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("STEP_TYPE");
            entity.Property(e => e.StepVersion)
                .HasColumnType("FLOAT")
                .HasColumnName("STEP_VERSION");
            entity.Property(e => e.Tacttime)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TACTTIME");
            entity.Property(e => e.Testname)
                .HasColumnType("CLOB")
                .HasColumnName("TESTNAME");
            entity.Property(e => e.Testno)
                .HasColumnType("CLOB")
                .HasColumnName("TESTNO");
            entity.Property(e => e.Unit)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Usbserial)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USBSERIAL");
        });

        modelBuilder.Entity<Et04ae28510001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ET$04AE28510001");

            entity.Property(e => e.CheckerType)
                .HasPrecision(1)
                .HasColumnName("CHECKER_TYPE");
            entity.Property(e => e.ChekerName)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("CHEKER_NAME");
            entity.Property(e => e.ComputerName)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.Countclearflg)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COUNTCLEARFLG");
            entity.Property(e => e.Data)
                .HasColumnType("CLOB")
                .HasColumnName("DATA");
            entity.Property(e => e.Datainfo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATAINFO");
            entity.Property(e => e.Destination)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DESTINATION");
            entity.Property(e => e.Failcode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("FAILCODE");
            entity.Property(e => e.Failname)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("FAILNAME");
            entity.Property(e => e.FinishTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FINISH_TIME");
            entity.Property(e => e.Id)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Info)
                .IsUnicode(false)
                .HasColumnName("INFO");
            entity.Property(e => e.Location)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("LOCATION");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Noticeconditionflg)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOTICECONDITIONFLG");
            entity.Property(e => e.Orderno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ORDERNO");
            entity.Property(e => e.ProductSn)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRODUCT_SN");
            entity.Property(e => e.ProductionType)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("PRODUCTION_TYPE");
            entity.Property(e => e.Productionline)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRODUCTIONLINE");
            entity.Property(e => e.Productiontime)
                .HasColumnType("DATE")
                .HasColumnName("PRODUCTIONTIME");
            entity.Property(e => e.ProgramVersion)
                .HasColumnType("FLOAT")
                .HasColumnName("PROGRAM_VERSION");
            entity.Property(e => e.Ref1Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF1_VALUE");
            entity.Property(e => e.Ref2Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF2_VALUE");
            entity.Property(e => e.Ref3Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF3_VALUE");
            entity.Property(e => e.Ref4Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF4_VALUE");
            entity.Property(e => e.Ref5Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF5_VALUE");
            entity.Property(e => e.Result)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("RESULT");
            entity.Property(e => e.Romversion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ROMVERSION");
            entity.Property(e => e.Shift)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("SHIFT");
            entity.Property(e => e.Spechi)
                .HasColumnType("CLOB")
                .HasColumnName("SPECHI");
            entity.Property(e => e.Speclow)
                .HasColumnType("CLOB")
                .HasColumnName("SPECLOW");
            entity.Property(e => e.StartTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("START_TIME");
            entity.Property(e => e.StepType)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("STEP_TYPE");
            entity.Property(e => e.StepVersion)
                .HasColumnType("FLOAT")
                .HasColumnName("STEP_VERSION");
            entity.Property(e => e.Tacttime)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TACTTIME");
            entity.Property(e => e.Testname)
                .HasColumnType("CLOB")
                .HasColumnName("TESTNAME");
            entity.Property(e => e.Testno)
                .HasColumnType("CLOB")
                .HasColumnName("TESTNO");
            entity.Property(e => e.Unit)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Usbserial)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USBSERIAL");
        });

        modelBuilder.Entity<Et0d9d0fb50001>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ET$0D9D0FB50001");

            entity.Property(e => e.CheckerType)
                .HasPrecision(1)
                .HasColumnName("CHECKER_TYPE");
            entity.Property(e => e.ChekerName)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("CHEKER_NAME");
            entity.Property(e => e.ComputerName)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.Countclearflg)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COUNTCLEARFLG");
            entity.Property(e => e.Data)
                .HasColumnType("CLOB")
                .HasColumnName("DATA");
            entity.Property(e => e.Datainfo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATAINFO");
            entity.Property(e => e.Destination)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DESTINATION");
            entity.Property(e => e.Failcode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("FAILCODE");
            entity.Property(e => e.Failname)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("FAILNAME");
            entity.Property(e => e.FinishTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FINISH_TIME");
            entity.Property(e => e.Id)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Info)
                .IsUnicode(false)
                .HasColumnName("INFO");
            entity.Property(e => e.Location)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("LOCATION");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Noticeconditionflg)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOTICECONDITIONFLG");
            entity.Property(e => e.Orderno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ORDERNO");
            entity.Property(e => e.ProductSn)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRODUCT_SN");
            entity.Property(e => e.ProductionType)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("PRODUCTION_TYPE");
            entity.Property(e => e.Productionline)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRODUCTIONLINE");
            entity.Property(e => e.Productiontime)
                .HasColumnType("DATE")
                .HasColumnName("PRODUCTIONTIME");
            entity.Property(e => e.ProgramVersion)
                .HasColumnType("FLOAT")
                .HasColumnName("PROGRAM_VERSION");
            entity.Property(e => e.Ref1Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF1_VALUE");
            entity.Property(e => e.Ref2Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF2_VALUE");
            entity.Property(e => e.Ref3Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF3_VALUE");
            entity.Property(e => e.Ref4Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF4_VALUE");
            entity.Property(e => e.Ref5Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF5_VALUE");
            entity.Property(e => e.Result)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("RESULT");
            entity.Property(e => e.Romversion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ROMVERSION");
            entity.Property(e => e.Shift)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("SHIFT");
            entity.Property(e => e.Spechi)
                .HasColumnType("CLOB")
                .HasColumnName("SPECHI");
            entity.Property(e => e.Speclow)
                .HasColumnType("CLOB")
                .HasColumnName("SPECLOW");
            entity.Property(e => e.StartTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("START_TIME");
            entity.Property(e => e.StepType)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("STEP_TYPE");
            entity.Property(e => e.StepVersion)
                .HasColumnType("FLOAT")
                .HasColumnName("STEP_VERSION");
            entity.Property(e => e.Tacttime)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TACTTIME");
            entity.Property(e => e.Testname)
                .HasColumnType("CLOB")
                .HasColumnName("TESTNAME");
            entity.Property(e => e.Testno)
                .HasColumnType("CLOB")
                .HasColumnName("TESTNO");
            entity.Property(e => e.Unit)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Usbserial)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USBSERIAL");
        });

        modelBuilder.Entity<ProtectUsb>(entity =>
        {
            entity.HasKey(e => e.UsbNumber).HasName("PROTECT_USB_PK");

            entity.ToTable("PROTECT_USB");

            entity.Property(e => e.UsbNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USB_NUMBER");
            entity.Property(e => e.Status)
                .HasColumnType("NUMBER")
                .HasColumnName("STATUS");
            entity.Property(e => e.UsbDate)
                .HasColumnType("DATE")
                .HasColumnName("USB_DATE");
            entity.Property(e => e.UsbTime)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USB_TIME");
        });

        modelBuilder.Entity<SysImportFull01>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SYS_IMPORT_FULL_01");

            entity.HasIndex(e => new { e.ProcessOrder, e.Duplicate }, "SYS_C0014148").IsUnique();

            entity.HasIndex(e => new { e.ObjectSchema, e.ObjectName, e.ObjectType }, "SYS_MTABLE_00001E44B_IND_1");

            entity.HasIndex(e => e.BaseProcessOrder, "SYS_MTABLE_00001E44B_IND_2");

            entity.HasIndex(e => e.ObjectPathSeqno, "SYS_MTABLE_00001E44B_IND_3");

            entity.Property(e => e.AbortStep)
                .HasColumnType("NUMBER")
                .HasColumnName("ABORT_STEP");
            entity.Property(e => e.AncestorProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("ANCESTOR_PROCESS_ORDER");
            entity.Property(e => e.BaseObjectName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("BASE_OBJECT_NAME");
            entity.Property(e => e.BaseObjectSchema)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("BASE_OBJECT_SCHEMA");
            entity.Property(e => e.BaseObjectType)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("BASE_OBJECT_TYPE");
            entity.Property(e => e.BaseProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("BASE_PROCESS_ORDER");
            entity.Property(e => e.BlockSize)
                .HasColumnType("NUMBER")
                .HasColumnName("BLOCK_SIZE");
            entity.Property(e => e.ClusterOk)
                .HasColumnType("NUMBER")
                .HasColumnName("CLUSTER_OK");
            entity.Property(e => e.CompletedBytes)
                .HasColumnType("NUMBER")
                .HasColumnName("COMPLETED_BYTES");
            entity.Property(e => e.CompletedRows)
                .HasColumnType("NUMBER")
                .HasColumnName("COMPLETED_ROWS");
            entity.Property(e => e.CompletionTime)
                .HasColumnType("DATE")
                .HasColumnName("COMPLETION_TIME");
            entity.Property(e => e.ControlQueue)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CONTROL_QUEUE");
            entity.Property(e => e.CreationLevel)
                .HasColumnType("NUMBER")
                .HasColumnName("CREATION_LEVEL");
            entity.Property(e => e.CumulativeTime)
                .HasColumnType("NUMBER")
                .HasColumnName("CUMULATIVE_TIME");
            entity.Property(e => e.DataBufferSize)
                .HasColumnType("NUMBER")
                .HasColumnName("DATA_BUFFER_SIZE");
            entity.Property(e => e.DataIo)
                .HasColumnType("NUMBER")
                .HasColumnName("DATA_IO");
            entity.Property(e => e.DataobjNum)
                .HasColumnType("NUMBER")
                .HasColumnName("DATAOBJ_NUM");
            entity.Property(e => e.DbVersion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("DB_VERSION");
            entity.Property(e => e.Degree)
                .HasColumnType("NUMBER")
                .HasColumnName("DEGREE");
            entity.Property(e => e.DomainProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("DOMAIN_PROCESS_ORDER");
            entity.Property(e => e.DumpAllocation)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_ALLOCATION");
            entity.Property(e => e.DumpFileid)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_FILEID");
            entity.Property(e => e.DumpLength)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_LENGTH");
            entity.Property(e => e.DumpOrigLength)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_ORIG_LENGTH");
            entity.Property(e => e.DumpPosition)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_POSITION");
            entity.Property(e => e.Duplicate)
                .HasColumnType("NUMBER")
                .HasColumnName("DUPLICATE");
            entity.Property(e => e.ElapsedTime)
                .HasColumnType("NUMBER")
                .HasColumnName("ELAPSED_TIME");
            entity.Property(e => e.ErrorCount)
                .HasColumnType("NUMBER")
                .HasColumnName("ERROR_COUNT");
            entity.Property(e => e.ExtendSize)
                .HasColumnType("NUMBER")
                .HasColumnName("EXTEND_SIZE");
            entity.Property(e => e.FileMaxSize)
                .HasColumnType("NUMBER")
                .HasColumnName("FILE_MAX_SIZE");
            entity.Property(e => e.FileName)
                .IsUnicode(false)
                .HasColumnName("FILE_NAME");
            entity.Property(e => e.FileType)
                .HasColumnType("NUMBER")
                .HasColumnName("FILE_TYPE");
            entity.Property(e => e.Flags)
                .HasColumnType("NUMBER")
                .HasColumnName("FLAGS");
            entity.Property(e => e.Grantor)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GRANTOR");
            entity.Property(e => e.Granules)
                .HasColumnType("NUMBER")
                .HasColumnName("GRANULES");
            entity.Property(e => e.Guid).HasColumnName("GUID");
            entity.Property(e => e.InProgress)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("IN_PROGRESS");
            entity.Property(e => e.Instance)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("INSTANCE");
            entity.Property(e => e.InstanceId)
                .HasColumnType("NUMBER")
                .HasColumnName("INSTANCE_ID");
            entity.Property(e => e.IsDefault)
                .HasColumnType("NUMBER")
                .HasColumnName("IS_DEFAULT");
            entity.Property(e => e.JobMode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("JOB_MODE");
            entity.Property(e => e.JobVersion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("JOB_VERSION");
            entity.Property(e => e.LastFile)
                .HasColumnType("NUMBER")
                .HasColumnName("LAST_FILE");
            entity.Property(e => e.LastUpdate)
                .HasColumnType("DATE")
                .HasColumnName("LAST_UPDATE");
            entity.Property(e => e.LoadMethod)
                .HasColumnType("NUMBER")
                .HasColumnName("LOAD_METHOD");
            entity.Property(e => e.MetadataBufferSize)
                .HasColumnType("NUMBER")
                .HasColumnName("METADATA_BUFFER_SIZE");
            entity.Property(e => e.MetadataIo)
                .HasColumnType("NUMBER")
                .HasColumnName("METADATA_IO");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("NAME");
            entity.Property(e => e.ObjectIntOid)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("OBJECT_INT_OID");
            entity.Property(e => e.ObjectLongName)
                .IsUnicode(false)
                .HasColumnName("OBJECT_LONG_NAME");
            entity.Property(e => e.ObjectName)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("OBJECT_NAME");
            entity.Property(e => e.ObjectNumber)
                .HasColumnType("NUMBER")
                .HasColumnName("OBJECT_NUMBER");
            entity.Property(e => e.ObjectPathSeqno)
                .HasColumnType("NUMBER")
                .HasColumnName("OBJECT_PATH_SEQNO");
            entity.Property(e => e.ObjectRow)
                .HasColumnType("NUMBER")
                .HasColumnName("OBJECT_ROW");
            entity.Property(e => e.ObjectSchema)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OBJECT_SCHEMA");
            entity.Property(e => e.ObjectTablespace)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OBJECT_TABLESPACE");
            entity.Property(e => e.ObjectType)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OBJECT_TYPE");
            entity.Property(e => e.ObjectTypePath)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("OBJECT_TYPE_PATH");
            entity.Property(e => e.OldValue)
                .IsUnicode(false)
                .HasColumnName("OLD_VALUE");
            entity.Property(e => e.Operation)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OPERATION");
            entity.Property(e => e.OriginalObjectName)
                .IsUnicode(false)
                .HasColumnName("ORIGINAL_OBJECT_NAME");
            entity.Property(e => e.OriginalObjectSchema)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ORIGINAL_OBJECT_SCHEMA");
            entity.Property(e => e.PacketNumber)
                .HasColumnType("NUMBER")
                .HasColumnName("PACKET_NUMBER");
            entity.Property(e => e.Parallelization)
                .HasColumnType("NUMBER")
                .HasColumnName("PARALLELIZATION");
            entity.Property(e => e.ParentProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("PARENT_PROCESS_ORDER");
            entity.Property(e => e.PartitionName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PARTITION_NAME");
            entity.Property(e => e.Phase)
                .HasColumnType("NUMBER")
                .HasColumnName("PHASE");
            entity.Property(e => e.Platform)
                .HasMaxLength(101)
                .IsUnicode(false)
                .HasColumnName("PLATFORM");
            entity.Property(e => e.ProcessName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PROCESS_NAME");
            entity.Property(e => e.ProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("PROCESS_ORDER");
            entity.Property(e => e.ProcessingState)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PROCESSING_STATE");
            entity.Property(e => e.ProcessingStatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PROCESSING_STATUS");
            entity.Property(e => e.Property)
                .HasColumnType("NUMBER")
                .HasColumnName("PROPERTY");
            entity.Property(e => e.QueueTabnum)
                .HasColumnType("NUMBER")
                .HasColumnName("QUEUE_TABNUM");
            entity.Property(e => e.RemoteLink)
                .IsUnicode(false)
                .HasColumnName("REMOTE_LINK");
            entity.Property(e => e.Scn)
                .HasColumnType("NUMBER")
                .HasColumnName("SCN");
            entity.Property(e => e.Seed)
                .HasColumnType("NUMBER")
                .HasColumnName("SEED");
            entity.Property(e => e.ServiceName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SERVICE_NAME");
            entity.Property(e => e.SizeEstimate)
                .HasColumnType("NUMBER")
                .HasColumnName("SIZE_ESTIMATE");
            entity.Property(e => e.StartTime)
                .HasColumnType("DATE")
                .HasColumnName("START_TIME");
            entity.Property(e => e.State)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("STATE");
            entity.Property(e => e.StatusQueue)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("STATUS_QUEUE");
            entity.Property(e => e.SubpartitionName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SUBPARTITION_NAME");
            entity.Property(e => e.TargetXmlClob)
                .HasColumnType("CLOB")
                .HasColumnName("TARGET_XML_CLOB");
            entity.Property(e => e.Timezone)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("TIMEZONE");
            entity.Property(e => e.TotalBytes)
                .HasColumnType("NUMBER")
                .HasColumnName("TOTAL_BYTES");
            entity.Property(e => e.Trigflag)
                .HasColumnType("NUMBER")
                .HasColumnName("TRIGFLAG");
            entity.Property(e => e.UnloadMethod)
                .HasColumnType("NUMBER")
                .HasColumnName("UNLOAD_METHOD");
            entity.Property(e => e.UserDirectory)
                .IsUnicode(false)
                .HasColumnName("USER_DIRECTORY");
            entity.Property(e => e.UserFileName)
                .IsUnicode(false)
                .HasColumnName("USER_FILE_NAME");
            entity.Property(e => e.UserName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("USER_NAME");
            entity.Property(e => e.ValueN)
                .HasColumnType("NUMBER")
                .HasColumnName("VALUE_N");
            entity.Property(e => e.ValueT)
                .IsUnicode(false)
                .HasColumnName("VALUE_T");
            entity.Property(e => e.Version)
                .HasColumnType("NUMBER")
                .HasColumnName("VERSION");
            entity.Property(e => e.WorkItem)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("WORK_ITEM");
            entity.Property(e => e.XmlClob)
                .HasColumnType("CLOB")
                .HasColumnName("XML_CLOB");
        });

        modelBuilder.Entity<SysImportFull02>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SYS_IMPORT_FULL_02");

            entity.HasIndex(e => new { e.ProcessOrder, e.Duplicate }, "SYS_C0014153").IsUnique();

            entity.HasIndex(e => new { e.ObjectSchema, e.ObjectName, e.ObjectType }, "SYS_MTABLE_00001E464_IND_1");

            entity.HasIndex(e => e.BaseProcessOrder, "SYS_MTABLE_00001E464_IND_2");

            entity.HasIndex(e => e.ObjectPathSeqno, "SYS_MTABLE_00001E464_IND_3");

            entity.Property(e => e.AbortStep)
                .HasColumnType("NUMBER")
                .HasColumnName("ABORT_STEP");
            entity.Property(e => e.AncestorProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("ANCESTOR_PROCESS_ORDER");
            entity.Property(e => e.BaseObjectName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("BASE_OBJECT_NAME");
            entity.Property(e => e.BaseObjectSchema)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("BASE_OBJECT_SCHEMA");
            entity.Property(e => e.BaseObjectType)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("BASE_OBJECT_TYPE");
            entity.Property(e => e.BaseProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("BASE_PROCESS_ORDER");
            entity.Property(e => e.BlockSize)
                .HasColumnType("NUMBER")
                .HasColumnName("BLOCK_SIZE");
            entity.Property(e => e.ClusterOk)
                .HasColumnType("NUMBER")
                .HasColumnName("CLUSTER_OK");
            entity.Property(e => e.CompletedBytes)
                .HasColumnType("NUMBER")
                .HasColumnName("COMPLETED_BYTES");
            entity.Property(e => e.CompletedRows)
                .HasColumnType("NUMBER")
                .HasColumnName("COMPLETED_ROWS");
            entity.Property(e => e.CompletionTime)
                .HasColumnType("DATE")
                .HasColumnName("COMPLETION_TIME");
            entity.Property(e => e.ControlQueue)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CONTROL_QUEUE");
            entity.Property(e => e.CreationLevel)
                .HasColumnType("NUMBER")
                .HasColumnName("CREATION_LEVEL");
            entity.Property(e => e.CumulativeTime)
                .HasColumnType("NUMBER")
                .HasColumnName("CUMULATIVE_TIME");
            entity.Property(e => e.DataBufferSize)
                .HasColumnType("NUMBER")
                .HasColumnName("DATA_BUFFER_SIZE");
            entity.Property(e => e.DataIo)
                .HasColumnType("NUMBER")
                .HasColumnName("DATA_IO");
            entity.Property(e => e.DataobjNum)
                .HasColumnType("NUMBER")
                .HasColumnName("DATAOBJ_NUM");
            entity.Property(e => e.DbVersion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("DB_VERSION");
            entity.Property(e => e.Degree)
                .HasColumnType("NUMBER")
                .HasColumnName("DEGREE");
            entity.Property(e => e.DomainProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("DOMAIN_PROCESS_ORDER");
            entity.Property(e => e.DumpAllocation)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_ALLOCATION");
            entity.Property(e => e.DumpFileid)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_FILEID");
            entity.Property(e => e.DumpLength)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_LENGTH");
            entity.Property(e => e.DumpOrigLength)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_ORIG_LENGTH");
            entity.Property(e => e.DumpPosition)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_POSITION");
            entity.Property(e => e.Duplicate)
                .HasColumnType("NUMBER")
                .HasColumnName("DUPLICATE");
            entity.Property(e => e.ElapsedTime)
                .HasColumnType("NUMBER")
                .HasColumnName("ELAPSED_TIME");
            entity.Property(e => e.ErrorCount)
                .HasColumnType("NUMBER")
                .HasColumnName("ERROR_COUNT");
            entity.Property(e => e.ExtendSize)
                .HasColumnType("NUMBER")
                .HasColumnName("EXTEND_SIZE");
            entity.Property(e => e.FileMaxSize)
                .HasColumnType("NUMBER")
                .HasColumnName("FILE_MAX_SIZE");
            entity.Property(e => e.FileName)
                .IsUnicode(false)
                .HasColumnName("FILE_NAME");
            entity.Property(e => e.FileType)
                .HasColumnType("NUMBER")
                .HasColumnName("FILE_TYPE");
            entity.Property(e => e.Flags)
                .HasColumnType("NUMBER")
                .HasColumnName("FLAGS");
            entity.Property(e => e.Grantor)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GRANTOR");
            entity.Property(e => e.Granules)
                .HasColumnType("NUMBER")
                .HasColumnName("GRANULES");
            entity.Property(e => e.Guid).HasColumnName("GUID");
            entity.Property(e => e.InProgress)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("IN_PROGRESS");
            entity.Property(e => e.Instance)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("INSTANCE");
            entity.Property(e => e.InstanceId)
                .HasColumnType("NUMBER")
                .HasColumnName("INSTANCE_ID");
            entity.Property(e => e.IsDefault)
                .HasColumnType("NUMBER")
                .HasColumnName("IS_DEFAULT");
            entity.Property(e => e.JobMode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("JOB_MODE");
            entity.Property(e => e.JobVersion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("JOB_VERSION");
            entity.Property(e => e.LastFile)
                .HasColumnType("NUMBER")
                .HasColumnName("LAST_FILE");
            entity.Property(e => e.LastUpdate)
                .HasColumnType("DATE")
                .HasColumnName("LAST_UPDATE");
            entity.Property(e => e.LoadMethod)
                .HasColumnType("NUMBER")
                .HasColumnName("LOAD_METHOD");
            entity.Property(e => e.MetadataBufferSize)
                .HasColumnType("NUMBER")
                .HasColumnName("METADATA_BUFFER_SIZE");
            entity.Property(e => e.MetadataIo)
                .HasColumnType("NUMBER")
                .HasColumnName("METADATA_IO");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("NAME");
            entity.Property(e => e.ObjectIntOid)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("OBJECT_INT_OID");
            entity.Property(e => e.ObjectLongName)
                .IsUnicode(false)
                .HasColumnName("OBJECT_LONG_NAME");
            entity.Property(e => e.ObjectName)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("OBJECT_NAME");
            entity.Property(e => e.ObjectNumber)
                .HasColumnType("NUMBER")
                .HasColumnName("OBJECT_NUMBER");
            entity.Property(e => e.ObjectPathSeqno)
                .HasColumnType("NUMBER")
                .HasColumnName("OBJECT_PATH_SEQNO");
            entity.Property(e => e.ObjectRow)
                .HasColumnType("NUMBER")
                .HasColumnName("OBJECT_ROW");
            entity.Property(e => e.ObjectSchema)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OBJECT_SCHEMA");
            entity.Property(e => e.ObjectTablespace)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OBJECT_TABLESPACE");
            entity.Property(e => e.ObjectType)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OBJECT_TYPE");
            entity.Property(e => e.ObjectTypePath)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("OBJECT_TYPE_PATH");
            entity.Property(e => e.OldValue)
                .IsUnicode(false)
                .HasColumnName("OLD_VALUE");
            entity.Property(e => e.Operation)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OPERATION");
            entity.Property(e => e.OriginalObjectName)
                .IsUnicode(false)
                .HasColumnName("ORIGINAL_OBJECT_NAME");
            entity.Property(e => e.OriginalObjectSchema)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ORIGINAL_OBJECT_SCHEMA");
            entity.Property(e => e.PacketNumber)
                .HasColumnType("NUMBER")
                .HasColumnName("PACKET_NUMBER");
            entity.Property(e => e.Parallelization)
                .HasColumnType("NUMBER")
                .HasColumnName("PARALLELIZATION");
            entity.Property(e => e.ParentProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("PARENT_PROCESS_ORDER");
            entity.Property(e => e.PartitionName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PARTITION_NAME");
            entity.Property(e => e.Phase)
                .HasColumnType("NUMBER")
                .HasColumnName("PHASE");
            entity.Property(e => e.Platform)
                .HasMaxLength(101)
                .IsUnicode(false)
                .HasColumnName("PLATFORM");
            entity.Property(e => e.ProcessName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PROCESS_NAME");
            entity.Property(e => e.ProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("PROCESS_ORDER");
            entity.Property(e => e.ProcessingState)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PROCESSING_STATE");
            entity.Property(e => e.ProcessingStatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PROCESSING_STATUS");
            entity.Property(e => e.Property)
                .HasColumnType("NUMBER")
                .HasColumnName("PROPERTY");
            entity.Property(e => e.QueueTabnum)
                .HasColumnType("NUMBER")
                .HasColumnName("QUEUE_TABNUM");
            entity.Property(e => e.RemoteLink)
                .IsUnicode(false)
                .HasColumnName("REMOTE_LINK");
            entity.Property(e => e.Scn)
                .HasColumnType("NUMBER")
                .HasColumnName("SCN");
            entity.Property(e => e.Seed)
                .HasColumnType("NUMBER")
                .HasColumnName("SEED");
            entity.Property(e => e.ServiceName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SERVICE_NAME");
            entity.Property(e => e.SizeEstimate)
                .HasColumnType("NUMBER")
                .HasColumnName("SIZE_ESTIMATE");
            entity.Property(e => e.StartTime)
                .HasColumnType("DATE")
                .HasColumnName("START_TIME");
            entity.Property(e => e.State)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("STATE");
            entity.Property(e => e.StatusQueue)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("STATUS_QUEUE");
            entity.Property(e => e.SubpartitionName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SUBPARTITION_NAME");
            entity.Property(e => e.TargetXmlClob)
                .HasColumnType("CLOB")
                .HasColumnName("TARGET_XML_CLOB");
            entity.Property(e => e.Timezone)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("TIMEZONE");
            entity.Property(e => e.TotalBytes)
                .HasColumnType("NUMBER")
                .HasColumnName("TOTAL_BYTES");
            entity.Property(e => e.Trigflag)
                .HasColumnType("NUMBER")
                .HasColumnName("TRIGFLAG");
            entity.Property(e => e.UnloadMethod)
                .HasColumnType("NUMBER")
                .HasColumnName("UNLOAD_METHOD");
            entity.Property(e => e.UserDirectory)
                .IsUnicode(false)
                .HasColumnName("USER_DIRECTORY");
            entity.Property(e => e.UserFileName)
                .IsUnicode(false)
                .HasColumnName("USER_FILE_NAME");
            entity.Property(e => e.UserName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("USER_NAME");
            entity.Property(e => e.ValueN)
                .HasColumnType("NUMBER")
                .HasColumnName("VALUE_N");
            entity.Property(e => e.ValueT)
                .IsUnicode(false)
                .HasColumnName("VALUE_T");
            entity.Property(e => e.Version)
                .HasColumnType("NUMBER")
                .HasColumnName("VERSION");
            entity.Property(e => e.WorkItem)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("WORK_ITEM");
            entity.Property(e => e.XmlClob)
                .HasColumnType("CLOB")
                .HasColumnName("XML_CLOB");
        });

        modelBuilder.Entity<SysImportTable01>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SYS_IMPORT_TABLE_01");

            entity.HasIndex(e => new { e.ProcessOrder, e.Duplicate }, "SYS_C0014143").IsUnique();

            entity.HasIndex(e => new { e.ObjectSchema, e.ObjectName, e.ObjectType }, "SYS_MTABLE_00001E433_IND_1");

            entity.HasIndex(e => e.BaseProcessOrder, "SYS_MTABLE_00001E433_IND_2");

            entity.HasIndex(e => e.ObjectPathSeqno, "SYS_MTABLE_00001E433_IND_3");

            entity.Property(e => e.AbortStep)
                .HasColumnType("NUMBER")
                .HasColumnName("ABORT_STEP");
            entity.Property(e => e.AncestorProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("ANCESTOR_PROCESS_ORDER");
            entity.Property(e => e.BaseObjectName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("BASE_OBJECT_NAME");
            entity.Property(e => e.BaseObjectSchema)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("BASE_OBJECT_SCHEMA");
            entity.Property(e => e.BaseObjectType)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("BASE_OBJECT_TYPE");
            entity.Property(e => e.BaseProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("BASE_PROCESS_ORDER");
            entity.Property(e => e.BlockSize)
                .HasColumnType("NUMBER")
                .HasColumnName("BLOCK_SIZE");
            entity.Property(e => e.ClusterOk)
                .HasColumnType("NUMBER")
                .HasColumnName("CLUSTER_OK");
            entity.Property(e => e.CompletedBytes)
                .HasColumnType("NUMBER")
                .HasColumnName("COMPLETED_BYTES");
            entity.Property(e => e.CompletedRows)
                .HasColumnType("NUMBER")
                .HasColumnName("COMPLETED_ROWS");
            entity.Property(e => e.CompletionTime)
                .HasColumnType("DATE")
                .HasColumnName("COMPLETION_TIME");
            entity.Property(e => e.ControlQueue)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CONTROL_QUEUE");
            entity.Property(e => e.CreationLevel)
                .HasColumnType("NUMBER")
                .HasColumnName("CREATION_LEVEL");
            entity.Property(e => e.CumulativeTime)
                .HasColumnType("NUMBER")
                .HasColumnName("CUMULATIVE_TIME");
            entity.Property(e => e.DataBufferSize)
                .HasColumnType("NUMBER")
                .HasColumnName("DATA_BUFFER_SIZE");
            entity.Property(e => e.DataIo)
                .HasColumnType("NUMBER")
                .HasColumnName("DATA_IO");
            entity.Property(e => e.DataobjNum)
                .HasColumnType("NUMBER")
                .HasColumnName("DATAOBJ_NUM");
            entity.Property(e => e.DbVersion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("DB_VERSION");
            entity.Property(e => e.Degree)
                .HasColumnType("NUMBER")
                .HasColumnName("DEGREE");
            entity.Property(e => e.DomainProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("DOMAIN_PROCESS_ORDER");
            entity.Property(e => e.DumpAllocation)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_ALLOCATION");
            entity.Property(e => e.DumpFileid)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_FILEID");
            entity.Property(e => e.DumpLength)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_LENGTH");
            entity.Property(e => e.DumpOrigLength)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_ORIG_LENGTH");
            entity.Property(e => e.DumpPosition)
                .HasColumnType("NUMBER")
                .HasColumnName("DUMP_POSITION");
            entity.Property(e => e.Duplicate)
                .HasColumnType("NUMBER")
                .HasColumnName("DUPLICATE");
            entity.Property(e => e.ElapsedTime)
                .HasColumnType("NUMBER")
                .HasColumnName("ELAPSED_TIME");
            entity.Property(e => e.ErrorCount)
                .HasColumnType("NUMBER")
                .HasColumnName("ERROR_COUNT");
            entity.Property(e => e.ExtendSize)
                .HasColumnType("NUMBER")
                .HasColumnName("EXTEND_SIZE");
            entity.Property(e => e.FileMaxSize)
                .HasColumnType("NUMBER")
                .HasColumnName("FILE_MAX_SIZE");
            entity.Property(e => e.FileName)
                .IsUnicode(false)
                .HasColumnName("FILE_NAME");
            entity.Property(e => e.FileType)
                .HasColumnType("NUMBER")
                .HasColumnName("FILE_TYPE");
            entity.Property(e => e.Flags)
                .HasColumnType("NUMBER")
                .HasColumnName("FLAGS");
            entity.Property(e => e.Grantor)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("GRANTOR");
            entity.Property(e => e.Granules)
                .HasColumnType("NUMBER")
                .HasColumnName("GRANULES");
            entity.Property(e => e.Guid).HasColumnName("GUID");
            entity.Property(e => e.InProgress)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("IN_PROGRESS");
            entity.Property(e => e.Instance)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("INSTANCE");
            entity.Property(e => e.InstanceId)
                .HasColumnType("NUMBER")
                .HasColumnName("INSTANCE_ID");
            entity.Property(e => e.IsDefault)
                .HasColumnType("NUMBER")
                .HasColumnName("IS_DEFAULT");
            entity.Property(e => e.JobMode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("JOB_MODE");
            entity.Property(e => e.JobVersion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("JOB_VERSION");
            entity.Property(e => e.LastFile)
                .HasColumnType("NUMBER")
                .HasColumnName("LAST_FILE");
            entity.Property(e => e.LastUpdate)
                .HasColumnType("DATE")
                .HasColumnName("LAST_UPDATE");
            entity.Property(e => e.LoadMethod)
                .HasColumnType("NUMBER")
                .HasColumnName("LOAD_METHOD");
            entity.Property(e => e.MetadataBufferSize)
                .HasColumnType("NUMBER")
                .HasColumnName("METADATA_BUFFER_SIZE");
            entity.Property(e => e.MetadataIo)
                .HasColumnType("NUMBER")
                .HasColumnName("METADATA_IO");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("NAME");
            entity.Property(e => e.ObjectIntOid)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("OBJECT_INT_OID");
            entity.Property(e => e.ObjectLongName)
                .IsUnicode(false)
                .HasColumnName("OBJECT_LONG_NAME");
            entity.Property(e => e.ObjectName)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("OBJECT_NAME");
            entity.Property(e => e.ObjectNumber)
                .HasColumnType("NUMBER")
                .HasColumnName("OBJECT_NUMBER");
            entity.Property(e => e.ObjectPathSeqno)
                .HasColumnType("NUMBER")
                .HasColumnName("OBJECT_PATH_SEQNO");
            entity.Property(e => e.ObjectRow)
                .HasColumnType("NUMBER")
                .HasColumnName("OBJECT_ROW");
            entity.Property(e => e.ObjectSchema)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OBJECT_SCHEMA");
            entity.Property(e => e.ObjectTablespace)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OBJECT_TABLESPACE");
            entity.Property(e => e.ObjectType)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OBJECT_TYPE");
            entity.Property(e => e.ObjectTypePath)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("OBJECT_TYPE_PATH");
            entity.Property(e => e.OldValue)
                .IsUnicode(false)
                .HasColumnName("OLD_VALUE");
            entity.Property(e => e.Operation)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OPERATION");
            entity.Property(e => e.OriginalObjectName)
                .IsUnicode(false)
                .HasColumnName("ORIGINAL_OBJECT_NAME");
            entity.Property(e => e.OriginalObjectSchema)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ORIGINAL_OBJECT_SCHEMA");
            entity.Property(e => e.PacketNumber)
                .HasColumnType("NUMBER")
                .HasColumnName("PACKET_NUMBER");
            entity.Property(e => e.Parallelization)
                .HasColumnType("NUMBER")
                .HasColumnName("PARALLELIZATION");
            entity.Property(e => e.ParentProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("PARENT_PROCESS_ORDER");
            entity.Property(e => e.PartitionName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PARTITION_NAME");
            entity.Property(e => e.Phase)
                .HasColumnType("NUMBER")
                .HasColumnName("PHASE");
            entity.Property(e => e.Platform)
                .HasMaxLength(101)
                .IsUnicode(false)
                .HasColumnName("PLATFORM");
            entity.Property(e => e.ProcessName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PROCESS_NAME");
            entity.Property(e => e.ProcessOrder)
                .HasColumnType("NUMBER")
                .HasColumnName("PROCESS_ORDER");
            entity.Property(e => e.ProcessingState)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PROCESSING_STATE");
            entity.Property(e => e.ProcessingStatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PROCESSING_STATUS");
            entity.Property(e => e.Property)
                .HasColumnType("NUMBER")
                .HasColumnName("PROPERTY");
            entity.Property(e => e.QueueTabnum)
                .HasColumnType("NUMBER")
                .HasColumnName("QUEUE_TABNUM");
            entity.Property(e => e.RemoteLink)
                .IsUnicode(false)
                .HasColumnName("REMOTE_LINK");
            entity.Property(e => e.Scn)
                .HasColumnType("NUMBER")
                .HasColumnName("SCN");
            entity.Property(e => e.Seed)
                .HasColumnType("NUMBER")
                .HasColumnName("SEED");
            entity.Property(e => e.ServiceName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SERVICE_NAME");
            entity.Property(e => e.SizeEstimate)
                .HasColumnType("NUMBER")
                .HasColumnName("SIZE_ESTIMATE");
            entity.Property(e => e.StartTime)
                .HasColumnType("DATE")
                .HasColumnName("START_TIME");
            entity.Property(e => e.State)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("STATE");
            entity.Property(e => e.StatusQueue)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("STATUS_QUEUE");
            entity.Property(e => e.SubpartitionName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SUBPARTITION_NAME");
            entity.Property(e => e.TargetXmlClob)
                .HasColumnType("CLOB")
                .HasColumnName("TARGET_XML_CLOB");
            entity.Property(e => e.Timezone)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("TIMEZONE");
            entity.Property(e => e.TotalBytes)
                .HasColumnType("NUMBER")
                .HasColumnName("TOTAL_BYTES");
            entity.Property(e => e.Trigflag)
                .HasColumnType("NUMBER")
                .HasColumnName("TRIGFLAG");
            entity.Property(e => e.UnloadMethod)
                .HasColumnType("NUMBER")
                .HasColumnName("UNLOAD_METHOD");
            entity.Property(e => e.UserDirectory)
                .IsUnicode(false)
                .HasColumnName("USER_DIRECTORY");
            entity.Property(e => e.UserFileName)
                .IsUnicode(false)
                .HasColumnName("USER_FILE_NAME");
            entity.Property(e => e.UserName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("USER_NAME");
            entity.Property(e => e.ValueN)
                .HasColumnType("NUMBER")
                .HasColumnName("VALUE_N");
            entity.Property(e => e.ValueT)
                .IsUnicode(false)
                .HasColumnName("VALUE_T");
            entity.Property(e => e.Version)
                .HasColumnType("NUMBER")
                .HasColumnName("VERSION");
            entity.Property(e => e.WorkItem)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("WORK_ITEM");
            entity.Property(e => e.XmlClob)
                .HasColumnType("CLOB")
                .HasColumnName("XML_CLOB");
        });

        modelBuilder.Entity<T1problemApprove>(entity =>
        {
            entity.HasKey(e => e.No).HasName("T_PROBLEM_APPROVE_PK");

            entity.ToTable("T_1PROBLEM_APPROVE");

            entity.Property(e => e.No)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NO");
            entity.Property(e => e.ApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_DATE");
            entity.Property(e => e.ApproveName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("APPROVE_NAME");
            entity.Property(e => e.ApproveStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("APPROVE_STATUS");
            entity.Property(e => e.ApproveTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_TIME");
        });

        modelBuilder.Entity<T1problemCheck>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_1PROBLEM_CHECK");

            entity.Property(e => e.CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_DATE");
            entity.Property(e => e.CheckName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CHECK_NAME");
            entity.Property(e => e.CheckStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_STATUS");
            entity.Property(e => e.CheckTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_TIME");
            entity.Property(e => e.No)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NO");
        });

        modelBuilder.Entity<T1problemCoversheet>(entity =>
        {
            entity.HasKey(e => e.No).HasName("T_PROBLEM_COVERSHEET_PK");

            entity.ToTable("T_1PROBLEM_COVERSHEET");

            entity.Property(e => e.No)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("NO");
            entity.Property(e => e.Cause)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("CAUSE");
            entity.Property(e => e.DateProblem)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_PROBLEM");
            entity.Property(e => e.EmpNo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("EMP_NO");
            entity.Property(e => e.JigToolCode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("JIG_TOOL_CODE");
            entity.Property(e => e.JigToolName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("JIG_TOOL_NAME");
            entity.Property(e => e.LinkFile)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("LINK_FILE");
            entity.Property(e => e.Model)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Noise)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("NOISE");
            entity.Property(e => e.PermanentAction)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PERMANENT_ACTION");
            entity.Property(e => e.PhaseMtMp)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("PHASE_MT_MP");
            entity.Property(e => e.Place)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PLACE");
            entity.Property(e => e.Problem)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PROBLEM");
            entity.Property(e => e.ProblemKeyName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("PROBLEM_KEY_NAME");
            entity.Property(e => e.ProblemType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PROBLEM_TYPE");
            entity.Property(e => e.RankJig)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("RANK_JIG");
            entity.Property(e => e.Schedule)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SCHEDULE");
            entity.Property(e => e.StockId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.TempAction)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("TEMP_ACTION");
            entity.Property(e => e.ToolKeyName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TOOL_KEY_NAME");

            entity.HasOne(d => d.EmpNoNavigation).WithMany(p => p.T1problemCoversheets)
                .HasForeignKey(d => d.EmpNo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ONEUSER_TO_MANYPROBLEM");
        });

        modelBuilder.Entity<T1problemModel>(entity =>
        {
            entity.HasKey(e => e.Model).HasName("T_PROBLEM_MASTERDATA_PK");

            entity.ToTable("T_1PROBLEM_MODEL");

            entity.Property(e => e.Model)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.ModelDate)
                .HasMaxLength(21)
                .IsUnicode(false)
                .HasColumnName("MODEL_DATE");
        });

        modelBuilder.Entity<T1problemProblemKey>(entity =>
        {
            entity.HasKey(e => e.ProblemKey).HasName("T_PROBLEM_PROBLEML_KEY_PK");

            entity.ToTable("T_1PROBLEM_PROBLEM_KEY");

            entity.Property(e => e.ProblemKey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PROBLEM_KEY");
            entity.Property(e => e.ProblemKeyDate)
                .HasMaxLength(21)
                .IsUnicode(false)
                .HasColumnName("PROBLEM_KEY_DATE");
            entity.Property(e => e.ProblemKeyName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PROBLEM_KEY_NAME");
            entity.Property(e => e.ProblemKeySearch)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PROBLEM_KEY_SEARCH");
        });

        modelBuilder.Entity<T1problemToolKey>(entity =>
        {
            entity.HasKey(e => e.ToolKey).HasName("T_PROBLEM_TOOL_KEY_PK");

            entity.ToTable("T_1PROBLEM_TOOL_KEY");

            entity.Property(e => e.ToolKey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TOOL_KEY");
            entity.Property(e => e.ToolKeyDate)
                .HasMaxLength(21)
                .IsUnicode(false)
                .HasColumnName("TOOL_KEY_DATE");
            entity.Property(e => e.ToolKeyName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("TOOL_KEY_NAME");
            entity.Property(e => e.ToolKeySearch)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("TOOL_KEY_SEARCH");
        });

        modelBuilder.Entity<T1problemTss>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_1PROBLEM_TSS");

            entity.Property(e => e.No)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("NO");
            entity.Property(e => e.TssTimeMin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TSS_TIME_MIN");
        });

        modelBuilder.Entity<T1problemUser>(entity =>
        {
            entity.HasKey(e => e.EmpNo).HasName("T_PROBLEM_USER_PK");

            entity.ToTable("T_1PROBLEM_USER");

            entity.Property(e => e.EmpNo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("EMP_NO");
            entity.Property(e => e.Depts)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DEPTS");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.EmpLastname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EMP_LASTNAME");
            entity.Property(e => e.EmpName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EMP_NAME");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Piture)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PITURE");
            entity.Property(e => e.PositionId)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("POSITION_ID");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("STATUS");
        });

        modelBuilder.Entity<TBorrowReturnAccessorie>(entity =>
        {
            entity.HasKey(e => e.AccessorieItasset).HasName("T_BORROW_RETURN_ACCESSORIE_PK");

            entity.ToTable("T_BORROW_RETURN_ACCESSORIE");

            entity.Property(e => e.AccessorieItasset)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_ITASSET");
            entity.Property(e => e.AccessorieCatgoryId)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_CATGORY_ID");
            entity.Property(e => e.AccessorieName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_NAME");
            entity.Property(e => e.AccessoriePicture)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_PICTURE");
            entity.Property(e => e.AccessorieStatus)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_STATUS");
        });

        modelBuilder.Entity<TBorrowReturnAcsCatgory>(entity =>
        {
            entity.HasKey(e => e.CatgoryId).HasName("T_BORROW_RETURN_ACS_CATGOR_PK");

            entity.ToTable("T_BORROW_RETURN_ACS_CATGORY");

            entity.Property(e => e.CatgoryId)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("CATGORY_ID");
            entity.Property(e => e.CatgoryControl)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATGORY_CONTROL");
            entity.Property(e => e.CatgoryName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CATGORY_NAME");
            entity.Property(e => e.CatgoryType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATGORY_TYPE");
        });

        modelBuilder.Entity<TBorrowReturnCad>(entity =>
        {
            entity.HasKey(e => e.BrId).HasName("T_BORROW_RETURN_CAD_PK");

            entity.ToTable("T_BORROW_RETURN_CAD");

            entity.Property(e => e.BrId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BR_ID");
            entity.Property(e => e.BrDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BR_DATE");
            entity.Property(e => e.BrFinishTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BR_FINISH_TIME");
            entity.Property(e => e.BrName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BR_NAME");
            entity.Property(e => e.BrReason)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("BR_REASON");
            entity.Property(e => e.BrStartTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BR_START_TIME");
            entity.Property(e => e.CodeDelete)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CODE_DELETE");
            entity.Property(e => e.Dept)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DEPT");
            entity.Property(e => e.InputDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("INPUT_DATE");
            entity.Property(e => e.Itasset)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ITASSET");
            entity.Property(e => e.Tell)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TELL");
        });

        modelBuilder.Entity<TBorrowReturnList>(entity =>
        {
            entity.HasKey(e => e.BrId).HasName("T_BORROW_RETURN_LIST_PK");

            entity.ToTable("T_BORROW_RETURN_LIST");

            entity.Property(e => e.BrId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BR_ID");
            entity.Property(e => e.AccessorieItasset)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_ITASSET");
            entity.Property(e => e.ApprovedDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVED_DATE");
            entity.Property(e => e.ApprovedMember)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("APPROVED_MEMBER");
            entity.Property(e => e.BrDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BR_DATE");
            entity.Property(e => e.BrFinishTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BR_FINISH_TIME");
            entity.Property(e => e.BrMember)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BR_MEMBER");
            entity.Property(e => e.BrReason)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("BR_REASON");
            entity.Property(e => e.BrStartTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BR_START_TIME");
            entity.Property(e => e.CheckedDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECKED_DATE");
            entity.Property(e => e.CheckedMember)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CHECKED_MEMBER");
            entity.Property(e => e.DeleteData)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("DELETE_DATA");
            entity.Property(e => e.InputDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("INPUT_DATE");
            entity.Property(e => e.OvCauseReturn)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("OV_CAUSE_RETURN");
            entity.Property(e => e.OvCheckMember)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("OV_CHECK_MEMBER");
            entity.Property(e => e.OvDate)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("OV_DATE");
            entity.Property(e => e.OvHowtoFollow)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("OV_HOWTO_FOLLOW");
            entity.Property(e => e.PreparedDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARED_DATE");
            entity.Property(e => e.PreparedMember)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PREPARED_MEMBER");
            entity.Property(e => e.Report)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("REPORT");
            entity.Property(e => e.RtDate)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("RT_DATE");
            entity.Property(e => e.RtMember)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("RT_MEMBER");
            entity.Property(e => e.RtReason)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("RT_REASON");
            entity.Property(e => e.RtTargetDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RT_TARGET_DATE");
            entity.Property(e => e.StatusId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("STATUS_ID");
        });

        modelBuilder.Entity<TBorrowReturnMember>(entity =>
        {
            entity.HasKey(e => e.MemberId).HasName("T_BORROW_RETURN_MEMBER_PK");

            entity.ToTable("T_BORROW_RETURN_MEMBER");

            entity.Property(e => e.MemberId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MEMBER_ID");
            entity.Property(e => e.MemberBrand)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MEMBER_BRAND");
            entity.Property(e => e.MemberDeptCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBER_DEPT_CODE");
            entity.Property(e => e.MemberDeptName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_DEPT_NAME");
            entity.Property(e => e.MemberEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_EMAIL");
            entity.Property(e => e.MemberFirstName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_FIRST_NAME");
            entity.Property(e => e.MemberGebder)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("MEMBER_GEBDER");
            entity.Property(e => e.MemberLastName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_LAST_NAME");
            entity.Property(e => e.MemberPassword)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBER_PASSWORD");
            entity.Property(e => e.MemberPosition)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_POSITION");
            entity.Property(e => e.MemberTell)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBER_TELL");
        });

        modelBuilder.Entity<TBorrowReturnPosition>(entity =>
        {
            entity.HasKey(e => e.Brand).HasName("T_BORROW_RETURN_POSITION_PK");

            entity.ToTable("T_BORROW_RETURN_POSITION");

            entity.Property(e => e.Brand)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BRAND");
            entity.Property(e => e.BrandName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BRAND_NAME");
            entity.Property(e => e.Position)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("POSITION");
        });

        modelBuilder.Entity<TBorrowReturnStau>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("T_BORROW_RETURN_STAUS_PK");

            entity.ToTable("T_BORROW_RETURN_STAUS");

            entity.Property(e => e.StatusId)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("STATUS_ID");
            entity.Property(e => e.StatusName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUS_NAME");
        });

        modelBuilder.Entity<TCheckerMonitoring>(entity =>
        {
            entity.HasKey(e => e.Pcname).HasName("T_CHECKER_MONITORING_PK");

            entity.ToTable("T_CHECKER_MONITORING");

            entity.Property(e => e.Pcname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PCNAME");
            entity.Property(e => e.AverageUse)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("AVERAGE_USE");
            entity.Property(e => e.BiosMode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BIOS_MODE");
            entity.Property(e => e.Cell)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CELL");
            entity.Property(e => e.Checker)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECKER");
            entity.Property(e => e.Cpu)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CPU");
            entity.Property(e => e.DateDelete)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DATE_DELETE");
            entity.Property(e => e.DateUpdate)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DATE_UPDATE");
            entity.Property(e => e.DateUpdateRemark)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DATE_UPDATE_REMARK");
            entity.Property(e => e.EveningUse)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EVENING_USE");
            entity.Property(e => e.FreeSpace)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FREE_SPACE");
            entity.Property(e => e.FuntionDelete)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FUNTION_DELETE");
            entity.Property(e => e.Ip)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("IP");
            entity.Property(e => e.MbModel)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("MB_MODEL");
            entity.Property(e => e.Memory)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMORY");
            entity.Property(e => e.MinSpace)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("MIN_SPACE");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.MorningUes)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MORNING_UES");
            entity.Property(e => e.NameUpdateRemark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAME_UPDATE_REMARK");
            entity.Property(e => e.Os)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("OS");
            entity.Property(e => e.OsBit)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OS_BIT");
            entity.Property(e => e.Percent)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PERCENT");
            entity.Property(e => e.Permission)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PERMISSION");
            entity.Property(e => e.ProgramVersion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PROGRAM_VERSION");
            entity.Property(e => e.Remark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.Space)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SPACE");
            entity.Property(e => e.StatusDelete)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("STATUS_DELETE");
            entity.Property(e => e.TimeUpdate)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TIME_UPDATE");
        });

        modelBuilder.Entity<TCheckerMonitoring1>(entity =>
        {
            entity.HasKey(e => e.Pcname).HasName("T_CHECKER_MONITORING1_PK");

            entity.ToTable("T_CHECKER_MONITORING1");

            entity.Property(e => e.Pcname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PCNAME");
            entity.Property(e => e.AverageUse)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("AVERAGE_USE");
            entity.Property(e => e.BiosMode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BIOS_MODE");
            entity.Property(e => e.Cell)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CELL");
            entity.Property(e => e.CheckDriver)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_DRIVER");
            entity.Property(e => e.Checker)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECKER");
            entity.Property(e => e.Cpu)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CPU");
            entity.Property(e => e.DateDelete)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DATE_DELETE");
            entity.Property(e => e.DateUpdate)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DATE_UPDATE");
            entity.Property(e => e.DateUpdateRemark)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DATE_UPDATE_REMARK");
            entity.Property(e => e.EveningUse)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EVENING_USE");
            entity.Property(e => e.FreeSpace)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FREE_SPACE");
            entity.Property(e => e.FuntionDelete)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FUNTION_DELETE");
            entity.Property(e => e.Ip)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("IP");
            entity.Property(e => e.MbModel)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("MB_MODEL");
            entity.Property(e => e.Memory)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMORY");
            entity.Property(e => e.MinSpace)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("MIN_SPACE");
            entity.Property(e => e.ModeCh)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODE_CH");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.MorningUes)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MORNING_UES");
            entity.Property(e => e.NameUpdateRemark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAME_UPDATE_REMARK");
            entity.Property(e => e.Os)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("OS");
            entity.Property(e => e.OsBit)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OS_BIT");
            entity.Property(e => e.Percent)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PERCENT");
            entity.Property(e => e.Permission)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PERMISSION");
            entity.Property(e => e.ProgramVersion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PROGRAM_VERSION");
            entity.Property(e => e.Remark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.Space)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SPACE");
            entity.Property(e => e.StatusDelete)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("STATUS_DELETE");
            entity.Property(e => e.StatusDriver)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("STATUS_DRIVER");
            entity.Property(e => e.TimeUpdate)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TIME_UPDATE");
        });

        modelBuilder.Entity<TCheckerMonitoringCh>(entity =>
        {
            entity.HasKey(e => e.CheckerId).HasName("T_CHECKER_MONITORING_CH_PK");

            entity.ToTable("T_CHECKER_MONITORING_CH");

            entity.Property(e => e.CheckerId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECKER_ID");
            entity.Property(e => e.CheckerName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHECKER_NAME");
        });

        modelBuilder.Entity<TDocumentCatgory>(entity =>
        {
            entity.HasKey(e => e.CatgId).HasName("T_DOCUMENT_CATGORY_PK");

            entity.ToTable("T_DOCUMENT_CATGORY");

            entity.Property(e => e.CatgId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATG_ID");
            entity.Property(e => e.CatgDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATG_DATE");
            entity.Property(e => e.CatgName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CATG_NAME");
            entity.Property(e => e.LockerId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOCKER_ID");
        });

        modelBuilder.Entity<TDocumentFile>(entity =>
        {
            entity.HasKey(e => new { e.FileNo, e.CatgId }).HasName("T_DOCUMENT_FILE_PK");

            entity.ToTable("T_DOCUMENT_FILE");

            entity.Property(e => e.FileNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FILE_NO");
            entity.Property(e => e.CatgId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATG_ID");
            entity.Property(e => e.FileApproveName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("FILE_APPROVE_NAME");
            entity.Property(e => e.FileCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FILE_CODE");
            entity.Property(e => e.FileInputDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FILE_INPUT_DATE");
            entity.Property(e => e.FileIssueBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FILE_ISSUE_BY");
            entity.Property(e => e.FileModel)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("FILE_MODEL");
            entity.Property(e => e.FileName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("FILE_NAME");
            entity.Property(e => e.FileReamrk)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("FILE_REAMRK");
            entity.Property(e => e.FileRev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FILE_REV");
            entity.Property(e => e.FileTempName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("FILE_TEMP_NAME");
        });

        modelBuilder.Entity<TDocumentLocker>(entity =>
        {
            entity.HasKey(e => e.LockerId).HasName("T_DOCUMENT_LOCKER_PK");

            entity.ToTable("T_DOCUMENT_LOCKER");

            entity.Property(e => e.LockerId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOCKER_ID");
            entity.Property(e => e.LockerName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LOCKER_NAME");
        });

        modelBuilder.Entity<TDocumentModel>(entity =>
        {
            entity.HasKey(e => e.ModelId).HasName("T_DOCUMENT_MODEL_PK");

            entity.ToTable("T_DOCUMENT_MODEL");

            entity.Property(e => e.ModelId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.ModelName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("MODEL_NAME");
        });

        modelBuilder.Entity<TDocumentModelHt>(entity =>
        {
            entity.HasKey(e => e.ModelId).HasName("T_DOCUMENT_MODEL_HT_PK");

            entity.ToTable("T_DOCUMENT_MODEL_HT");

            entity.Property(e => e.ModelId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.ModelName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("MODEL_NAME");
        });

        modelBuilder.Entity<TGetcomautoComname>(entity =>
        {
            entity.HasKey(e => e.Comname).HasName("T_GETCOMAUTO_COMNAME_PK");

            entity.ToTable("T_GETCOMAUTO_COMNAME");

            entity.Property(e => e.Comname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COMNAME");
            entity.Property(e => e.Cell)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CELL");
            entity.Property(e => e.Modle)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MODLE");
        });

        modelBuilder.Entity<TGetcomautoModel>(entity =>
        {
            entity.HasKey(e => new { e.Model, e.Cell }).HasName("T_GETCOMAUTO_MODEL_PK");

            entity.ToTable("T_GETCOMAUTO_MODEL");

            entity.Property(e => e.Model)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Cell)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CELL");
        });

        modelBuilder.Entity<THddMonitoring>(entity =>
        {
            entity.HasKey(e => e.Pcname).HasName("T_HDD_MONITORING_PK");

            entity.ToTable("T_HDD_MONITORING");

            entity.Property(e => e.Pcname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PCNAME");
            entity.Property(e => e.AverageUse)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("AVERAGE_USE");
            entity.Property(e => e.Cpu)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CPU");
            entity.Property(e => e.DateDelete)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DATE_DELETE");
            entity.Property(e => e.DateUpdate)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DATE_UPDATE");
            entity.Property(e => e.DateUpdateRemark)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DATE_UPDATE_REMARK");
            entity.Property(e => e.EveningUse)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EVENING_USE");
            entity.Property(e => e.FreeSpace)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FREE_SPACE");
            entity.Property(e => e.FuntionDelete)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FUNTION_DELETE");
            entity.Property(e => e.Ip)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("IP");
            entity.Property(e => e.Memory)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMORY");
            entity.Property(e => e.MinSpace)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("MIN_SPACE");
            entity.Property(e => e.MorningUes)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MORNING_UES");
            entity.Property(e => e.NameUpdateRemark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAME_UPDATE_REMARK");
            entity.Property(e => e.Os)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("OS");
            entity.Property(e => e.OsBit)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OS_BIT");
            entity.Property(e => e.Percent)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PERCENT");
            entity.Property(e => e.Permission)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PERMISSION");
            entity.Property(e => e.ProgramVersion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PROGRAM_VERSION");
            entity.Property(e => e.Remark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.Space)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SPACE");
            entity.Property(e => e.StatusDelete)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("STATUS_DELETE");
            entity.Property(e => e.TimeUpdate)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TIME_UPDATE");
        });

        modelBuilder.Entity<TIotLogDelete>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("T_IOT_LOG_DELETE_PK");

            entity.ToTable("T_IOT_LOG_DELETE");

            entity.Property(e => e.Id)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.EndTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("END_TIME");
            entity.Property(e => e.RowsDelete10y)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ROWS_DELETE10Y");
            entity.Property(e => e.RowsDelete1y)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ROWS_DELETE1Y");
            entity.Property(e => e.StartTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("START_TIME");
            entity.Property(e => e.Status)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.TactTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TACT_TIME");
        });

        modelBuilder.Entity<TIotMaster>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_IOT_MASTER");

            entity.Property(e => e.CheckerType)
                .HasPrecision(1)
                .HasColumnName("CHECKER_TYPE");
            entity.Property(e => e.ChekerName)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("CHEKER_NAME");
            entity.Property(e => e.ComputerName)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.Countclearflg)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COUNTCLEARFLG");
            entity.Property(e => e.Data)
                .HasColumnType("CLOB")
                .HasColumnName("DATA");
            entity.Property(e => e.Datainfo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATAINFO");
            entity.Property(e => e.Destination)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DESTINATION");
            entity.Property(e => e.Failcode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("FAILCODE");
            entity.Property(e => e.Failname)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("FAILNAME");
            entity.Property(e => e.FinishTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FINISH_TIME");
            entity.Property(e => e.Id)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Info)
                .IsUnicode(false)
                .HasColumnName("INFO");
            entity.Property(e => e.Location)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("LOCATION");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Noticeconditionflg)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOTICECONDITIONFLG");
            entity.Property(e => e.Orderno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ORDERNO");
            entity.Property(e => e.ProductSn)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRODUCT_SN");
            entity.Property(e => e.ProductionType)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("PRODUCTION_TYPE");
            entity.Property(e => e.Productionline)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRODUCTIONLINE");
            entity.Property(e => e.Productiontime)
                .HasColumnType("DATE")
                .HasColumnName("PRODUCTIONTIME");
            entity.Property(e => e.ProgramVersion)
                .HasColumnType("FLOAT")
                .HasColumnName("PROGRAM_VERSION");
            entity.Property(e => e.Ref1Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF1_VALUE");
            entity.Property(e => e.Ref2Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF2_VALUE");
            entity.Property(e => e.Ref3Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF3_VALUE");
            entity.Property(e => e.Ref4Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF4_VALUE");
            entity.Property(e => e.Ref5Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF5_VALUE");
            entity.Property(e => e.Result)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("RESULT");
            entity.Property(e => e.Romversion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ROMVERSION");
            entity.Property(e => e.Shift)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("SHIFT");
            entity.Property(e => e.Spechi)
                .HasColumnType("CLOB")
                .HasColumnName("SPECHI");
            entity.Property(e => e.Speclow)
                .HasColumnType("CLOB")
                .HasColumnName("SPECLOW");
            entity.Property(e => e.StartTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("START_TIME");
            entity.Property(e => e.StepType)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("STEP_TYPE");
            entity.Property(e => e.StepVersion)
                .HasColumnType("FLOAT")
                .HasColumnName("STEP_VERSION");
            entity.Property(e => e.Tacttime)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TACTTIME");
            entity.Property(e => e.Testname)
                .HasColumnType("CLOB")
                .HasColumnName("TESTNAME");
            entity.Property(e => e.Testno)
                .HasColumnType("CLOB")
                .HasColumnName("TESTNO");
            entity.Property(e => e.Unit)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Usbserial)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USBSERIAL");
        });

        modelBuilder.Entity<TIotMaster4>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_IOT_MASTER4");

            entity.Property(e => e.CheckerType)
                .HasPrecision(1)
                .HasColumnName("CHECKER_TYPE");
            entity.Property(e => e.ChekerName)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("CHEKER_NAME");
            entity.Property(e => e.ComputerName)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.Countclearflg)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COUNTCLEARFLG");
            entity.Property(e => e.Data)
                .HasColumnType("CLOB")
                .HasColumnName("DATA");
            entity.Property(e => e.Datainfo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATAINFO");
            entity.Property(e => e.Destination)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DESTINATION");
            entity.Property(e => e.Failcode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("FAILCODE");
            entity.Property(e => e.Failname)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("FAILNAME");
            entity.Property(e => e.FinishTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("FINISH_TIME");
            entity.Property(e => e.Id)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Info)
                .IsUnicode(false)
                .HasColumnName("INFO");
            entity.Property(e => e.Location)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("LOCATION");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Noticeconditionflg)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOTICECONDITIONFLG");
            entity.Property(e => e.Orderno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ORDERNO");
            entity.Property(e => e.ProductSn)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PRODUCT_SN");
            entity.Property(e => e.ProductionType)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("PRODUCTION_TYPE");
            entity.Property(e => e.Productionline)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRODUCTIONLINE");
            entity.Property(e => e.Productiontime)
                .HasColumnType("DATE")
                .HasColumnName("PRODUCTIONTIME");
            entity.Property(e => e.ProgramVersion)
                .HasColumnType("FLOAT")
                .HasColumnName("PROGRAM_VERSION");
            entity.Property(e => e.Ref1Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF1_VALUE");
            entity.Property(e => e.Ref2Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF2_VALUE");
            entity.Property(e => e.Ref3Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF3_VALUE");
            entity.Property(e => e.Ref4Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF4_VALUE");
            entity.Property(e => e.Ref5Value)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REF5_VALUE");
            entity.Property(e => e.Result)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("RESULT");
            entity.Property(e => e.Romversion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ROMVERSION");
            entity.Property(e => e.Shift)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("SHIFT");
            entity.Property(e => e.Spechi)
                .HasColumnType("CLOB")
                .HasColumnName("SPECHI");
            entity.Property(e => e.Speclow)
                .HasColumnType("CLOB")
                .HasColumnName("SPECLOW");
            entity.Property(e => e.StartTime)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("START_TIME");
            entity.Property(e => e.StepType)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("STEP_TYPE");
            entity.Property(e => e.StepVersion)
                .HasColumnType("FLOAT")
                .HasColumnName("STEP_VERSION");
            entity.Property(e => e.Tacttime)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TACTTIME");
            entity.Property(e => e.Testname)
                .HasColumnType("CLOB")
                .HasColumnName("TESTNAME");
            entity.Property(e => e.Testno)
                .HasColumnType("CLOB")
                .HasColumnName("TESTNO");
            entity.Property(e => e.Unit)
                .IsUnicode(false)
                .HasColumnName("UNIT");
            entity.Property(e => e.Usbserial)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USBSERIAL");
        });

        modelBuilder.Entity<TIotMasterChecker>(entity =>
        {
            entity.HasKey(e => e.ProcessId).HasName("T_IOT_MASTER_CHECKER_PK");

            entity.ToTable("T_IOT_MASTER_CHECKER");

            entity.Property(e => e.ProcessId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PROCESS_ID");
            entity.Property(e => e.ProcressName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PROCRESS_NAME");
        });

        modelBuilder.Entity<TJignetCell>(entity =>
        {
            entity.HasKey(e => new { e.Model, e.Cell }).HasName("T_JIGNET_CELL_PK");

            entity.ToTable("T_JIGNET_CELL");

            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Cell)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CELL");
        });

        modelBuilder.Entity<TJignetChecker>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("T_JIGNET_CHECKER_PK");

            entity.ToTable("T_JIGNET_CHECKER");

            entity.HasIndex(e => new { e.Prodserialno, e.Jigname }, "I_JIGNET_JIGNAME");

            entity.HasIndex(e => new { e.Datecheck, e.Model, e.Cell, e.Jigname }, "T_JIGNET_CHECKER_SCAN1");

            entity.Property(e => e.Id)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Alldatalog)
                .HasColumnType("CLOB")
                .HasColumnName("ALLDATALOG");
            entity.Property(e => e.Cell)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CELL");
            entity.Property(e => e.Cht)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHT");
            entity.Property(e => e.Computername)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("COMPUTERNAME");
            entity.Property(e => e.Data)
                .HasColumnType("CLOB")
                .HasColumnName("DATA");
            entity.Property(e => e.Datecheck)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DATECHECK");
            entity.Property(e => e.Failnumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("FAILNUMBER");
            entity.Property(e => e.Jigname)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIGNAME");
            entity.Property(e => e.Model)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Ngname)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("NGNAME");
            entity.Property(e => e.Position)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("POSITION");
            entity.Property(e => e.Prodserialno)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PRODSERIALNO");
            entity.Property(e => e.Programver)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PROGRAMVER");
            entity.Property(e => e.Resultpassfail)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("RESULTPASSFAIL");
            entity.Property(e => e.Spechi)
                .HasColumnType("CLOB")
                .HasColumnName("SPECHI");
            entity.Property(e => e.Speclow)
                .HasColumnType("CLOB")
                .HasColumnName("SPECLOW");
            entity.Property(e => e.Steplistver)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("STEPLISTVER");
            entity.Property(e => e.Testname)
                .IsUnicode(false)
                .HasColumnName("TESTNAME");
            entity.Property(e => e.Testno)
                .IsUnicode(false)
                .HasColumnName("TESTNO");
            entity.Property(e => e.Timefinish)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("TIMEFINISH");
            entity.Property(e => e.Wiressno)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("WIRESSNO");
        });

        modelBuilder.Entity<TJignetControlVersion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("T_JIGNET_CONTROL_VERSION_PK");

            entity.ToTable("T_JIGNET_CONTROL_VERSION");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.ComputerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IP_ADDRESS");
            entity.Property(e => e.Jigname)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("JIGNAME");
            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.ProgramVersion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PROGRAM_VERSION");
            entity.Property(e => e.Remark)
                .HasColumnType("CLOB")
                .HasColumnName("REMARK");
            entity.Property(e => e.Result)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RESULT");
            entity.Property(e => e.SteplistVersion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STEPLIST_VERSION");
            entity.Property(e => e.UpdateBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UPDATE_BY");
            entity.Property(e => e.UpdateDate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UPDATE_DATE");
        });

        modelBuilder.Entity<TJignetHistoryVersion>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_JIGNET_HISTORY_VERSION");

            entity.Property(e => e.ComputerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IP_ADDRESS");
            entity.Property(e => e.Jigname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JIGNAME");
            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.ProgramVersion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PROGRAM_VERSION");
            entity.Property(e => e.Remark)
                .HasColumnType("CLOB")
                .HasColumnName("REMARK");
            entity.Property(e => e.Result)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("RESULT");
            entity.Property(e => e.SteplistVersion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STEPLIST_VERSION");
            entity.Property(e => e.UpdateBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UPDATE_BY");
            entity.Property(e => e.UpdateDate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UPDATE_DATE");
        });

        modelBuilder.Entity<TJignetModel>(entity =>
        {
            entity.HasKey(e => new { e.Model, e.Year }).HasName("T_JIGNET_MODEL_PK");

            entity.ToTable("T_JIGNET_MODEL");

            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Year)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("YEAR");
        });

        modelBuilder.Entity<TJignetProcess>(entity =>
        {
            entity.HasKey(e => e.ProcessId).HasName("T_JIGNET_PROCESS_PK");

            entity.ToTable("T_JIGNET_PROCESS");

            entity.Property(e => e.ProcessId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PROCESS_ID");
            entity.Property(e => e.ProcessName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PROCESS_NAME");
        });

        modelBuilder.Entity<TJignetProgramtest>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_JIGNET_PROGRAMTEST");

            entity.Property(e => e.Cell)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CELL");
            entity.Property(e => e.Computername)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COMPUTERNAME");
            entity.Property(e => e.Jigname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("JIGNAME");
            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.ProgramVersion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PROGRAM_VERSION");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.SteplistVersion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STEPLIST_VERSION");
        });

        modelBuilder.Entity<TKadouMcAlarm>(entity =>
        {
            entity.HasKey(e => new { e.Ip, e.TimeStart, e.DataAlarm, e.DateAlarm }).HasName("T_MC_ALARM_PK");

            entity.ToTable("T_KADOU_MC_ALARM");

            entity.Property(e => e.Ip)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IP");
            entity.Property(e => e.TimeStart)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_START");
            entity.Property(e => e.DataAlarm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATA_ALARM");
            entity.Property(e => e.DateAlarm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_ALARM");
            entity.Property(e => e.AddressAlarm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ADDRESS_ALARM");
            entity.Property(e => e.Shift)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SHIFT");
            entity.Property(e => e.TimeEnd)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_END");
        });

        modelBuilder.Entity<TKadouMcAlarmName>(entity =>
        {
            entity.HasKey(e => new { e.ErrAddress, e.ErrNumber }).HasName("T_KADOU_ERROR_PK");

            entity.ToTable("T_KADOU_MC_ALARM_NAME");

            entity.Property(e => e.ErrAddress)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ERR_ADDRESS");
            entity.Property(e => e.ErrNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ERR_NUMBER");
            entity.Property(e => e.ErrName)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("ERR_NAME");
        });

        modelBuilder.Entity<TKadouMcDatum>(entity =>
        {
            entity.HasKey(e => new { e.Ip, e.Shift, e.DateOperation }).HasName("T_MC_DATA_PK");

            entity.ToTable("T_KADOU_MC_DATA");

            entity.Property(e => e.Ip)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("IP");
            entity.Property(e => e.Shift)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SHIFT");
            entity.Property(e => e.DateOperation)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_OPERATION");
            entity.Property(e => e.ActuleUnit)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACTULE_UNIT");
            entity.Property(e => e.BreakTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BREAK_TIME");
            entity.Property(e => e.CstopTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CSTOP_TIME");
            entity.Property(e => e.Cycletime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CYCLETIME");
            entity.Property(e => e.DownRollerDia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DOWN_ROLLER_DIA");
            entity.Property(e => e.EndDetection)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("END_DETECTION");
            entity.Property(e => e.EotStartStop)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EOT_START_STOP");
            entity.Property(e => e.ErrorLoss)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ERROR_LOSS");
            entity.Property(e => e.ErrorTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ERROR_TIME");
            entity.Property(e => e.ExtraTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EXTRA_TIME");
            entity.Property(e => e.FfcDrop)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FFC_DROP");
            entity.Property(e => e.FfcFullFolding)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FFC_FULL_FOLDING");
            entity.Property(e => e.FlexDropProg1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FLEX_DROP_PROG_1");
            entity.Property(e => e.FlexDropProg2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FLEX_DROP_PROG_2");
            entity.Property(e => e.FlexDropProg3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FLEX_DROP_PROG_3");
            entity.Property(e => e.FlexDropProg4)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FLEX_DROP_PROG_4");
            entity.Property(e => e.FlexDropProg5)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FLEX_DROP_PROG_5");
            entity.Property(e => e.FlexDropProg6)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FLEX_DROP_PROG_6");
            entity.Property(e => e.FlexDropProg7)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FLEX_DROP_PROG_7");
            entity.Property(e => e.FlexDropProg8)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FLEX_DROP_PROG_8");
            entity.Property(e => e.FlexDropProg9)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FLEX_DROP_PROG_9");
            entity.Property(e => e.InsertLossTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("INSERT_LOSS_TIME");
            entity.Property(e => e.ManLoss)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MAN_LOSS");
            entity.Property(e => e.McLoss)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MC_LOSS");
            entity.Property(e => e.McStatus)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("MC_STATUS");
            entity.Property(e => e.Mor)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MOR");
            entity.Property(e => e.MorFolding)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MOR_FOLDING");
            entity.Property(e => e.Mpr)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MPR");
            entity.Property(e => e.MprFolding)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MPR_FOLDING");
            entity.Property(e => e.Ng)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NG");
            entity.Property(e => e.NgEncoderProg1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NG_ENCODER_PROG_1");
            entity.Property(e => e.NgEncoderProg2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NG_ENCODER_PROG_2");
            entity.Property(e => e.NgEncoderProg3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NG_ENCODER_PROG_3");
            entity.Property(e => e.NgEncoderProg4)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NG_ENCODER_PROG_4");
            entity.Property(e => e.NgEncoderProg5)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NG_ENCODER_PROG_5");
            entity.Property(e => e.NgEncoderProg6)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NG_ENCODER_PROG_6");
            entity.Property(e => e.NgEncoderProg7)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NG_ENCODER_PROG_7");
            entity.Property(e => e.NgEncoderProg8)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NG_ENCODER_PROG_8");
            entity.Property(e => e.NgEncoderProg9)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NG_ENCODER_PROG_9");
            entity.Property(e => e.Ok)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OK");
            entity.Property(e => e.Opar)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OPAR");
            entity.Property(e => e.OparFolding)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OPAR_FOLDING");
            entity.Property(e => e.OutputHead)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OUTPUT_HEAD");
            entity.Property(e => e.OutputProg1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OUTPUT_PROG_1");
            entity.Property(e => e.OutputProg2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OUTPUT_PROG_2");
            entity.Property(e => e.OutputProg3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OUTPUT_PROG_3");
            entity.Property(e => e.OutputProg4)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OUTPUT_PROG_4");
            entity.Property(e => e.OutputProg5)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OUTPUT_PROG_5");
            entity.Property(e => e.OutputProg6)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OUTPUT_PROG_6");
            entity.Property(e => e.OutputProg7)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OUTPUT_PROG_7");
            entity.Property(e => e.OutputProg8)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OUTPUT_PROG_8");
            entity.Property(e => e.OutputProg9)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OUTPUT_PROG_9");
            entity.Property(e => e.StopTimeHead)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STOP_TIME_HEAD");
            entity.Property(e => e.SupplyTimeFolding)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SUPPLY_TIME_FOLDING");
            entity.Property(e => e.TimeUpdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_UPDATE");
            entity.Property(e => e.TipDetection)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIP_DETECTION");
            entity.Property(e => e.UnitMctAvg)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UNIT_MCT_AVG");
            entity.Property(e => e.UpRollerDia)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UP_ROLLER_DIA");
            entity.Property(e => e.WorkingTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("WORKING_TIME");
            entity.Property(e => e.WorkingTimeHead)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("WORKING_TIME_HEAD");
        });

        modelBuilder.Entity<TKadouMcHoliday>(entity =>
        {
            entity.HasKey(e => new { e.Year, e.Month }).HasName("T_KADOU_MC_HOLIDAY_PK");

            entity.ToTable("T_KADOU_MC_HOLIDAY");

            entity.Property(e => e.Year)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("YEAR");
            entity.Property(e => e.Month)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MONTH");
            entity.Property(e => e.Holiday)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("HOLIDAY");
        });

        modelBuilder.Entity<TKadouMcName>(entity =>
        {
            entity.HasKey(e => e.Ip).HasName("T_KADOU_MC_NAME_PK");

            entity.ToTable("T_KADOU_MC_NAME");

            entity.Property(e => e.Ip)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("IP");
            entity.Property(e => e.McName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MC_NAME");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REMARK");
        });

        modelBuilder.Entity<TKadouMcStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("T_KADOU_MC_STATUS_PK");

            entity.ToTable("T_KADOU_MC_STATUS");

            entity.Property(e => e.StatusId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("STATUS_ID");
            entity.Property(e => e.StatusName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("STATUS_NAME");
        });

        modelBuilder.Entity<TLifetimeControl>(entity =>
        {
            entity.HasKey(e => new { e.StockId, e.WifiNumber }).HasName("T_LIFETIME_CONTROL_PK");

            entity.ToTable("T_LIFETIME_CONTROL");

            entity.Property(e => e.StockId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.WifiNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WIFI_NUMBER");
            entity.Property(e => e.Datereset)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATERESET");
            entity.Property(e => e.Datestart)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATESTART");
            entity.Property(e => e.InputBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("INPUT_BY");
            entity.Property(e => e.Lifetime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LIFETIME");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.RemainWarning)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REMAIN_WARNING");
            entity.Property(e => e.ResetBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("RESET_BY");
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
                .HasMaxLength(1500)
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
                .HasMaxLength(6)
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
                .HasMaxLength(1500)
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
            entity
                .HasNoKey()
                .ToTable("T_MAINTENANCE_M1_PRESENT");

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
            entity.Property(e => e.NoFk)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NO_FK");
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
            entity.HasKey(e => e.Model).HasName("T_MAINTENANCE_MODEL_PK");

            entity.ToTable("T_MAINTENANCE_MODEL");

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
            entity.HasKey(e => e.ToolForSearchNo).HasName("T_MAINTENANCE_TOOL_FOR_SEA_PK");

            entity.ToTable("T_MAINTENANCE_TOOL_FOR_SEARCH");

            entity.Property(e => e.ToolForSearchNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TOOL_FOR_SEARCH_NO");
            entity.Property(e => e.ToolForSearchDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TOOL_FOR_SEARCH_DATE");
            entity.Property(e => e.ToolForSearchName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TOOL_FOR_SEARCH_NAME");
            entity.Property(e => e.ToolForSearchSearch)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TOOL_FOR_SEARCH_SEARCH");
        });

        modelBuilder.Entity<TMaintenanceTroubleSearch>(entity =>
        {
            entity.HasKey(e => e.TroubleForSearchNo).HasName("T_MAINTENANCE_TROUBLE_SEAR_PK");

            entity.ToTable("T_MAINTENANCE_TROUBLE_SEARCH");

            entity.Property(e => e.TroubleForSearchNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TROUBLE_FOR_SEARCH_NO");
            entity.Property(e => e.TroubleForSearchDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TROUBLE_FOR_SEARCH_DATE");
            entity.Property(e => e.TroubleForSearchName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TROUBLE_FOR_SEARCH_NAME");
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
                .HasMaxLength(50)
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
                .HasMaxLength(20)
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

        modelBuilder.Entity<TPmScheduleActual>(entity =>
        {
            entity.HasKey(e => new { e.JigCode, e.Year }).HasName("T_PM_SCHEDULE_ACTUAL_PK");

            entity.ToTable("T_PM_SCHEDULE_ACTUAL");

            entity.Property(e => e.JigCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.Year)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("YEAR");
            entity.Property(e => e.A01)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("A_01");
            entity.Property(e => e.A02)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("A_02");
            entity.Property(e => e.A03)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("A_03");
            entity.Property(e => e.A05)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("A_05");
            entity.Property(e => e.A06)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("A_06");
            entity.Property(e => e.A07)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("A_07");
            entity.Property(e => e.A08)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("A_08");
            entity.Property(e => e.A09)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("A_09");
            entity.Property(e => e.A10)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("A_10");
            entity.Property(e => e.A11)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("A_11");
            entity.Property(e => e.A12)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("A_12");
        });

        modelBuilder.Entity<TPmScheduleCover>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("T_PM_SCHEDULE_COVER_PK");

            entity.ToTable("T_PM_SCHEDULE_COVER");

            entity.Property(e => e.ScheduleId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SCHEDULE_ID");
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
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.PrepareBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_BY");
            entity.Property(e => e.PrepareDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_DATE");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.UserDept)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USER_DEPT");
            entity.Property(e => e.Year)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("YEAR");
        });

        modelBuilder.Entity<TPmScheduleList>(entity =>
        {
            entity.HasKey(e => e.JigCode).HasName("T_PM_SCHEDULE_LIST_PK");

            entity.ToTable("T_PM_SCHEDULE_LIST");

            entity.Property(e => e.JigCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.ScheduleId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SCHEDULE_ID");
            entity.Property(e => e.UsePlace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USE_PLACE");
        });

        modelBuilder.Entity<TPmSchedulePlan>(entity =>
        {
            entity.HasKey(e => new { e.Times, e.JigCode, e.ScheduleId }).HasName("T_PM_SCHEDULE_PLAN_PK");

            entity.ToTable("T_PM_SCHEDULE_PLAN");

            entity.Property(e => e.Times)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIMES");
            entity.Property(e => e.JigCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.ScheduleId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SCHEDULE_ID");
            entity.Property(e => e.Actual)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACTUAL");
            entity.Property(e => e.Plan)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PLAN");
            entity.Property(e => e.Remark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REMARK");
        });

        modelBuilder.Entity<TPrice>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_PRICE");

            entity.Property(e => e.JigCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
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
            entity.HasKey(e => new { e.FStep, e.FRev }).HasName("T_PROBLEM_FLOW_PK");

            entity.ToTable("T_PROBLEM_FLOW");

            entity.Property(e => e.FStep)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_STEP");
            entity.Property(e => e.FRev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_REV");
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
            entity.Property(e => e.FStepName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("F_STEP_NAME");
        });

        modelBuilder.Entity<TProblemFlowShort>(entity =>
        {
            entity.HasKey(e => new { e.FStep, e.FRev }).HasName("T_PROBLEM_FLOW_SHORT_PK");

            entity.ToTable("T_PROBLEM_FLOW_SHORT");

            entity.Property(e => e.FStep)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_STEP");
            entity.Property(e => e.FRev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_REV");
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

        modelBuilder.Entity<TRepairjigMemberrepair>(entity =>
        {
            entity.HasKey(e => e.RepairId).HasName("T_REPAIRJIG_MEMBERREPAIR_PK");

            entity.ToTable("T_REPAIRJIG_MEMBERREPAIR");

            entity.Property(e => e.RepairId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("REPAIR_ID");
            entity.Property(e => e.AmountRepair)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("AMOUNT_REPAIR");
            entity.Property(e => e.Cause)
                .HasMaxLength(1500)
                .IsUnicode(false)
                .HasColumnName("CAUSE");
            entity.Property(e => e.CommentRepariJudgment)
                .IsUnicode(false)
                .HasColumnName("COMMENT_REPARI_JUDGMENT");
            entity.Property(e => e.DateRepair)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_REPAIR");
            entity.Property(e => e.DetailRepair)
                .HasMaxLength(1500)
                .IsUnicode(false)
                .HasColumnName("DETAIL_REPAIR");
            entity.Property(e => e.RepairBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("REPAIR_BY");
            entity.Property(e => e.TimeRepair)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_REPAIR");
            entity.Property(e => e.TimeRepairjig)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TIME_REPAIRJIG");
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

        modelBuilder.Entity<TSoftwareChecker>(entity =>
        {
            entity.HasKey(e => e.CheckerId).HasName("T_SOFTWARE_CHECKER_PK");

            entity.ToTable("T_SOFTWARE_CHECKER");

            entity.Property(e => e.CheckerId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CHECKER_ID");
            entity.Property(e => e.CheckerName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHECKER_NAME");
            entity.Property(e => e.CheckerType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECKER_TYPE");
            entity.Property(e => e.DateAdd)
                .HasColumnType("DATE")
                .HasColumnName("DATE_ADD");
            entity.Property(e => e.Remark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REMARK");
        });

        modelBuilder.Entity<TSoftwareControl>(entity =>
        {
            entity.HasKey(e => new { e.MoldelId, e.CheckerId, e.MasterId, e.CheckerMode }).HasName("T_SOFTWARE_CONTROL_PK");

            entity.ToTable("T_SOFTWARE_CONTROL");

            entity.Property(e => e.MoldelId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MOLDEL_ID");
            entity.Property(e => e.CheckerId)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("CHECKER_ID");
            entity.Property(e => e.MasterId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MASTER_ID");
            entity.Property(e => e.CheckerMode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECKER_MODE");
            entity.Property(e => e.ApproveBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("APPROVE_BY");
            entity.Property(e => e.ApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_DATE");
            entity.Property(e => e.ApproveTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_TIME");
            entity.Property(e => e.AwiFile)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("AWI_FILE");
            entity.Property(e => e.AwiNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("AWI_NO");
            entity.Property(e => e.CheckBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CHECK_BY");
            entity.Property(e => e.CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_DATE");
            entity.Property(e => e.CheckTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_TIME");
            entity.Property(e => e.EffectiveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EFFECTIVE_DATE");
            entity.Property(e => e.EffectiveTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EFFECTIVE_TIME");
            entity.Property(e => e.Idcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("IDCODE");
            entity.Property(e => e.PdeComfirmDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_COMFIRM_DATE");
            entity.Property(e => e.PdeConfirmBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_CONFIRM_BY");
            entity.Property(e => e.PdeConfirmTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_CONFIRM_TIME");
            entity.Property(e => e.Porpose)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PORPOSE");
            entity.Property(e => e.PrepareBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PREPARE_BY");
            entity.Property(e => e.PrepareDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_DATE");
            entity.Property(e => e.PrepareTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_TIME");
            entity.Property(e => e.SoftwareVersion)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("SOFTWARE_VERSION");
            entity.Property(e => e.StandardTime)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("STANDARD_TIME");
            entity.Property(e => e.Status)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.SteplistFile)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STEPLIST_FILE");
            entity.Property(e => e.SteplistVersion)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("STEPLIST_VERSION");
            entity.Property(e => e.TrEnd)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TR_END");
            entity.Property(e => e.TrStart)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TR_START");
            entity.Property(e => e.WorkStarndard)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("WORK_STARNDARD");
        });

        modelBuilder.Entity<TSoftwareControlMac>(entity =>
        {
            entity.HasKey(e => new { e.TypeMac, e.ModelMac, e.IdMac }).HasName("T_SOFTWARE_CONTROL_MAC_PK");

            entity.ToTable("T_SOFTWARE_CONTROL_MAC");

            entity.Property(e => e.TypeMac)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_MAC");
            entity.Property(e => e.ModelMac)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_MAC");
            entity.Property(e => e.IdMac)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ID_MAC");
            entity.Property(e => e.ApproveBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_BY");
            entity.Property(e => e.ApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_DATE");
            entity.Property(e => e.ApproveTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("APPROVE_TIME");
            entity.Property(e => e.CheckBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_BY");
            entity.Property(e => e.CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_DATE");
            entity.Property(e => e.CheckTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_TIME");
            entity.Property(e => e.EffectiveDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EFFECTIVE_DATE");
            entity.Property(e => e.EffectiveTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EFFECTIVE_TIME");
            entity.Property(e => e.MacFile)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MAC_FILE");
            entity.Property(e => e.NewRang)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NEW_RANG");
            entity.Property(e => e.OldRang)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("OLD_RANG");
            entity.Property(e => e.PdeConfirmBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_CONFIRM_BY");
            entity.Property(e => e.PdeConfirmDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_CONFIRM_DATE");
            entity.Property(e => e.PdeConfirmTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PDE_CONFIRM_TIME");
            entity.Property(e => e.PrepareBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_BY");
            entity.Property(e => e.PrepareDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_DATE");
            entity.Property(e => e.PrepareTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_TIME");
            entity.Property(e => e.Reason)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("REASON");
            entity.Property(e => e.RevMac)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REV_MAC");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS");
        });

        modelBuilder.Entity<TSoftwareLog>(entity =>
        {
            entity.HasKey(e => new { e.ComputerName, e.Model, e.DateWarning, e.TimeWarning, e.CheckerId }).HasName("T_SOFTWARE_LOG_PK");

            entity.ToTable("T_SOFTWARE_LOG");

            entity.Property(e => e.ComputerName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.DateWarning)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_WARNING");
            entity.Property(e => e.TimeWarning)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIME_WARNING");
            entity.Property(e => e.CheckerId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHECKER_ID");
            entity.Property(e => e.ProgramCurrent)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PROGRAM_CURRENT");
            entity.Property(e => e.ProgramMaster)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PROGRAM_MASTER");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.SteplistCurrent)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STEPLIST_CURRENT");
            entity.Property(e => e.SteplistMaster)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STEPLIST_MASTER");
        });

        modelBuilder.Entity<TSoftwareMember>(entity =>
        {
            entity.HasKey(e => e.UserName).HasName("T_SOFTWARE_MEMBER_PK");

            entity.ToTable("T_SOFTWARE_MEMBER");

            entity.Property(e => e.UserName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USER_NAME");
            entity.Property(e => e.Band)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BAND");
            entity.Property(e => e.DepartmentCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DEPARTMENT_CODE");
            entity.Property(e => e.Email)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FIRST_NAME");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LAST_NAME");
            entity.Property(e => e.Password)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Security)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("SECURITY");
            entity.Property(e => e.WcCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("WC_CODE");
        });

        modelBuilder.Entity<TSoftwareModel>(entity =>
        {
            entity.HasKey(e => e.ModelId).HasName("T_SOFTWARE_MODEL_PK");

            entity.ToTable("T_SOFTWARE_MODEL");

            entity.Property(e => e.ModelId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.DateAdd)
                .HasColumnType("DATE")
                .HasColumnName("DATE_ADD");
            entity.Property(e => e.Remark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REMARK");
        });

        modelBuilder.Entity<TSoftwareModelMac>(entity =>
        {
            entity.HasKey(e => e.ModelId).HasName("T_SOFTWARE_MODEL_MAC_PK");

            entity.ToTable("T_SOFTWARE_MODEL_MAC");

            entity.Property(e => e.ModelId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.ModelName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_NAME");
            entity.Property(e => e.TypeId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_ID");
        });

        modelBuilder.Entity<TSoftwareResultMac>(entity =>
        {
            entity.HasKey(e => e.ComputerName).HasName("T_SOFTWARE_RESULT_MAC_PK");

            entity.ToTable("T_SOFTWARE_RESULT_MAC");

            entity.Property(e => e.ComputerName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.ModelMac)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_MAC");
            entity.Property(e => e.Result)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RESULT");
            entity.Property(e => e.TypeMac)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_MAC");
            entity.Property(e => e.UpdateDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UPDATE_DATE");
        });

        modelBuilder.Entity<TSoftwareTypeMac>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("T_SOFTWARE_TYPE_MAC_PK");

            entity.ToTable("T_SOFTWARE_TYPE_MAC");

            entity.Property(e => e.TypeId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_ID");
            entity.Property(e => e.TypeName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_NAME");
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
            entity.HasKey(e => new { e.CenterId, e.JigCode }).HasName("T_STJIG_CENTER_PK");

            entity.ToTable("T_STJIG_CENTER");

            entity.HasIndex(e => new { e.JigCode, e.CenterId, e.Wccode, e.Depcode, e.JigName }, "I_STJIG_REGISTER").IsUnique();

            entity.Property(e => e.CenterId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CENTER_ID");
            entity.Property(e => e.JigCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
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
                .HasMaxLength(100)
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

        modelBuilder.Entity<TStjigContectReveicePart>(entity =>
        {
            entity.HasKey(e => e.DeptCode).HasName("T_STJIG_CONTECT_REVEICE_PA_PK");

            entity.ToTable("T_STJIG_CONTECT_REVEICE_PART");

            entity.Property(e => e.DeptCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DEPT_CODE");
            entity.Property(e => e.DeptName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DEPT_NAME");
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
                .HasMaxLength(100)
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
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.BudgetCode)
                .HasMaxLength(100)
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
                .HasMaxLength(50)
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

        modelBuilder.Entity<TStjigDocument>(entity =>
        {
            entity.HasKey(e => e.Category).HasName("T_STJIG_DOCUMENT_PK");

            entity.ToTable("T_STJIG_DOCUMENT");

            entity.Property(e => e.Category)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATEGORY");
            entity.Property(e => e.DocumentName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DOCUMENT_NAME");
        });

        modelBuilder.Entity<TStjigEcn>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_ECN");

            entity.Property(e => e.EcnId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ECN_ID");
            entity.Property(e => e.EcnName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ECN_NAME");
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
            entity.Property(e => e.Use)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USE");
        });

        modelBuilder.Entity<TStjigHistory>(entity =>
        {
            entity.HasKey(e => new { e.Dateuphistory, e.StockId }).HasName("T_STJIG_HISTORY");

            entity.ToTable("T_STJIG_HISTORY");

            entity.HasIndex(e => e.StockId, "T_STJIG_HISTORY_PK").IsUnique();

            entity.Property(e => e.Dateuphistory)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATEUPHISTORY");
            entity.Property(e => e.StockId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.Empno)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("EMPNO");
        });

        modelBuilder.Entity<TStjigHistoryRepair>(entity =>
        {
            entity.HasKey(e => new { e.StockId, e.DateRepair }).HasName("T_STJIG_HISTORY_REPAIR_PK");

            entity.ToTable("T_STJIG_HISTORY_REPAIR");

            entity.Property(e => e.StockId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.DateRepair)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_REPAIR");
            entity.Property(e => e.Action)
                .IsUnicode(false)
                .HasColumnName("ACTION");
            entity.Property(e => e.Case)
                .IsUnicode(false)
                .HasColumnName("CASE");
            entity.Property(e => e.CategoryId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_ID");
            entity.Property(e => e.Cooperated)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("COOPERATED");
            entity.Property(e => e.Img)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("IMG");
            entity.Property(e => e.Pdf)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PDF");
            entity.Property(e => e.RepairBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REPAIR_BY");
            entity.Property(e => e.Schedule)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SCHEDULE");
            entity.Property(e => e.Trouble)
                .IsUnicode(false)
                .HasColumnName("TROUBLE");
            entity.Property(e => e.Worktime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("WORKTIME");
        });

        modelBuilder.Entity<TStjigHistoryTranfer>(entity =>
        {
            entity.HasKey(e => new { e.TranferDate, e.StockId }).HasName("T_STJIG_HISTORY_TRANFER_PK");

            entity.ToTable("T_STJIG_HISTORY_TRANFER");

            entity.Property(e => e.TranferDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TRANFER_DATE");
            entity.Property(e => e.StockId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.DeptCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DEPT_CODE");
            entity.Property(e => e.DeptOld)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DEPT_OLD");
            entity.Property(e => e.ReceiveTranferBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RECEIVE_TRANFER_BY");
            entity.Property(e => e.ReceiveTranferDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RECEIVE_TRANFER_DATE");
            entity.Property(e => e.Remark)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.TranferBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TRANFER_BY");
            entity.Property(e => e.WcCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("WC_CODE");
            entity.Property(e => e.WcOld)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("WC_OLD");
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

        modelBuilder.Entity<TStjigJiglistF01>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_JIGLIST_F01");

            entity.Property(e => e.Catgory)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATGORY");
            entity.Property(e => e.JigCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.JigId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_ID");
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

        modelBuilder.Entity<TStjigJiglistF10>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_JIGLIST_F10");

            entity.Property(e => e.Catgory)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATGORY");
            entity.Property(e => e.JigCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.JigId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_ID");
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

        modelBuilder.Entity<TStjigJiglistF34>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_JIGLIST_F34");

            entity.Property(e => e.Catgory)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATGORY");
            entity.Property(e => e.JigCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.JigId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_ID");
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

        modelBuilder.Entity<TStjigJigliste71>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_JIGLISTE71");

            entity.Property(e => e.Catgory)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATGORY");
            entity.Property(e => e.JigCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.JigId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_ID");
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
                .HasMaxLength(50)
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
                .HasMaxLength(50)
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
            entity.Property(e => e.ProductCat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PRODUCT_CAT");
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
                .HasMaxLength(400)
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

        modelBuilder.Entity<TStjigRepairCategory>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_REPAIR_CATEGORY");

            entity.Property(e => e.CategoryId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_ID");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_NAME");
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
                .HasMaxLength(20)
                .IsUnicode(false)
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

        modelBuilder.Entity<TStjigStatusStock>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_STATUS_STOCK");

            entity.Property(e => e.StatusId)
                .HasColumnType("NUMBER")
                .HasColumnName("STATUS_ID");
            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS_NAME");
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
                .HasMaxLength(500)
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
                .HasMaxLength(20)
                .IsUnicode(false)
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
                .HasMaxLength(500)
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

        modelBuilder.Entity<TStjigTotalOrder>(entity =>
        {
            entity.HasKey(e => e.Model).HasName("T_STJIG_TOTAL_ORDER_PK");

            entity.ToTable("T_STJIG_TOTAL_ORDER");

            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Total)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TOTAL");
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

        modelBuilder.Entity<TTool>(entity =>
        {
            entity.HasKey(e => e.ToolCode).HasName("T_TOOL_PK");

            entity.ToTable("T_TOOL");

            entity.Property(e => e.ToolCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TOOL_CODE");
            entity.Property(e => e.ContorlNumber)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("CONTORL_NUMBER");
            entity.Property(e => e.DateInsert)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_INSERT");
            entity.Property(e => e.DateUpFile)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_UP_FILE");
            entity.Property(e => e.Dept)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DEPT");
            entity.Property(e => e.Empno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("EMPNO");
            entity.Property(e => e.FileLinkExcel)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FILE_LINK_EXCEL");
            entity.Property(e => e.FileLinkPdf)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FILE_LINK_PDF");
            entity.Property(e => e.ModelCode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("MODEL_CODE");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.Rev)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("REV");
            entity.Property(e => e.ToolName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("TOOL_NAME");
            entity.Property(e => e.Wc)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("WC");
            entity.Property(e => e.Year)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("YEAR");
        });

        modelBuilder.Entity<TToolCpq>(entity =>
        {
            entity.HasKey(e => e.ToolCode).HasName("T_TOOL_CPQ_PK");

            entity.ToTable("T_TOOL_CPQ");

            entity.Property(e => e.ToolCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TOOL_CODE");
            entity.Property(e => e.DateInsert)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_INSERT");
            entity.Property(e => e.Dept)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DEPT");
            entity.Property(e => e.Empno)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMPNO");
            entity.Property(e => e.FileLinkExcel)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FILE_LINK_EXCEL");
            entity.Property(e => e.FileLinkPdf)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FILE_LINK_PDF");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Rank)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("RANK");
            entity.Property(e => e.ResponsePerson)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("RESPONSE_PERSON");
            entity.Property(e => e.Rev)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("REV");
            entity.Property(e => e.ToolName)
                .HasMaxLength(225)
                .IsUnicode(false)
                .HasColumnName("TOOL_NAME");
            entity.Property(e => e.Wc)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("WC");
            entity.Property(e => e.Year)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("YEAR");
        });

        modelBuilder.Entity<TToolMember>(entity =>
        {
            entity.HasKey(e => e.Empno).HasName("T_TOOL_MEMBER_PK");

            entity.ToTable("T_TOOL_MEMBER");

            entity.Property(e => e.Empno)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("EMPNO");
            entity.Property(e => e.Brand)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("BRAND");
            entity.Property(e => e.Dept)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DEPT");
            entity.Property(e => e.EmpLastname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EMP_LASTNAME");
            entity.Property(e => e.EmpName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EMP_NAME");
            entity.Property(e => e.Password)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.Wc)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("WC");
        });

        modelBuilder.Entity<TToolModel>(entity =>
        {
            entity.HasKey(e => e.ModelCode).HasName("T_TOOL_MODLE_PK");

            entity.ToTable("T_TOOL_MODEL");

            entity.Property(e => e.ModelCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODEL_CODE");
            entity.Property(e => e.ModelDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_DATE");
        });

        modelBuilder.Entity<TToolPrepared>(entity =>
        {
            entity.HasKey(e => e.Empno).HasName("T_TOOL_PREPARED_PK");

            entity.ToTable("T_TOOL_PREPARED");

            entity.Property(e => e.Empno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("EMPNO");
            entity.Property(e => e.EmpName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMP_NAME");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Police)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("POLICE");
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

        modelBuilder.Entity<TWebpage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("T_WEBPAGE_PK");

            entity.ToTable("T_WEBPAGE");

            entity.Property(e => e.Id)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.CountView)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COUNT_VIEW");
            entity.Property(e => e.DateUpnews)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_UPNEWS");
            entity.Property(e => e.DetailHeadNews)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("DETAIL_HEAD_NEWS");
            entity.Property(e => e.DetailNews)
                .HasColumnType("CLOB")
                .HasColumnName("DETAIL_NEWS");
            entity.Property(e => e.HeadNews)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("HEAD_NEWS");
            entity.Property(e => e.ImageHeadNews)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IMAGE_HEAD_NEWS");
            entity.Property(e => e.Updateby)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UPDATEBY");
        });

        modelBuilder.Entity<TWebpageCount>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("T_WEBPAGE_COUNT_PK");

            entity.ToTable("T_WEBPAGE_COUNT");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Count)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COUNT");
        });

        modelBuilder.Entity<TWebpageFormat>(entity =>
        {
            entity.HasKey(e => e.FormatId).HasName("T_WEBPAGE_FORMAT_PK");

            entity.ToTable("T_WEBPAGE_FORMAT");

            entity.Property(e => e.FormatId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FORMAT_ID");
            entity.Property(e => e.FormatFile)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FORMAT_FILE");
            entity.Property(e => e.FormatName)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("FORMAT_NAME");
            entity.Property(e => e.UpdateDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UPDATE_DATE");
            entity.Property(e => e.Updateby)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UPDATEBY");
        });

        modelBuilder.Entity<Test>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TEST");

            entity.Property(e => e.LotteryDown)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOTTERY_DOWN");
            entity.Property(e => e.LotteryId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOTTERY_ID");
            entity.Property(e => e.LotteryNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOTTERY_NUMBER");
            entity.Property(e => e.LotteryTod)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOTTERY_TOD");
            entity.Property(e => e.LotteryTop)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOTTERY_TOP");
        });

        modelBuilder.Entity<TestAuinc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("TABLE1_PK");

            entity.ToTable("TEST_AUINC");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID");
        });

        modelBuilder.Entity<TestBk1711>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TEST_BK1711");

            entity.Property(e => e.Alldatalog)
                .HasColumnType("CLOB")
                .HasColumnName("ALLDATALOG");
            entity.Property(e => e.Cell)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CELL");
            entity.Property(e => e.Cht)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHT");
            entity.Property(e => e.Computername)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("COMPUTERNAME");
            entity.Property(e => e.Data)
                .HasColumnType("CLOB")
                .HasColumnName("DATA");
            entity.Property(e => e.Datecheck)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DATECHECK");
            entity.Property(e => e.Failnumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("FAILNUMBER");
            entity.Property(e => e.Id)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Jigname)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIGNAME");
            entity.Property(e => e.Model)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Ngname)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("NGNAME");
            entity.Property(e => e.Position)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("POSITION");
            entity.Property(e => e.Prodserialno)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PRODSERIALNO");
            entity.Property(e => e.Programver)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PROGRAMVER");
            entity.Property(e => e.Resultpassfail)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("RESULTPASSFAIL");
            entity.Property(e => e.Spechi)
                .HasColumnType("CLOB")
                .HasColumnName("SPECHI");
            entity.Property(e => e.Speclow)
                .HasColumnType("CLOB")
                .HasColumnName("SPECLOW");
            entity.Property(e => e.Steplistver)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("STEPLISTVER");
            entity.Property(e => e.Testname)
                .IsUnicode(false)
                .HasColumnName("TESTNAME");
            entity.Property(e => e.Testno)
                .IsUnicode(false)
                .HasColumnName("TESTNO");
            entity.Property(e => e.Timefinish)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("TIMEFINISH");
            entity.Property(e => e.Wiressno)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("WIRESSNO");
        });

        modelBuilder.Entity<TpmboxId>(entity =>
        {
            entity.HasKey(e => new { e.BoxId, e.ToolCode }).HasName("T_TPM_BOX_ID_PK");

            entity.ToTable("TPMBoxId");

            entity.Property(e => e.BoxId)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ToolCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.BoxName)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Qty).HasPrecision(5);
        });

        modelBuilder.Entity<TpmdailyCheckApproval>(entity =>
        {
            entity.HasKey(e => new { e.ToolCode, e.FlowId, e.CheckDate, e.BoxId }).HasName("TPMDailyCheckApproval_PK");

            entity.ToTable("TPMDailyCheckApproval");

            entity.Property(e => e.ToolCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FlowId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BoxId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ApproveBy)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ApproveDate).HasColumnType("DATE");
        });

        modelBuilder.Entity<TpmdailyCheckCover>(entity =>
        {
            entity.HasKey(e => new { e.ToolCode, e.CurrentFlowId, e.BoxId, e.TpmcateId }).HasName("TPMDailyCheckCover_PK");

            entity.ToTable("TPMDailyCheckCover");

            entity.Property(e => e.ToolCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CurrentFlowId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BoxId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TpmcateId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TPMCateId");
        });

        modelBuilder.Entity<TpmdailyCheckDay>(entity =>
        {
            entity.HasKey(e => new { e.ToolCode, e.BoxId, e.CheckDate }).HasName("TPMDailyCheckDay_PK");

            entity.ToTable("TPMDailyCheckDay");

            entity.Property(e => e.ToolCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BoxId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Result)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Tpmmaster>(entity =>
        {
            entity.HasKey(e => e.ToolCode).HasName("T_TPM_MASTER_PK");

            entity.ToTable("TPMMaster");

            entity.Property(e => e.ToolCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Maker)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Photo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ToolName)
                .HasMaxLength(200)
                .IsUnicode(false);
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

        modelBuilder.Entity<VBrAccessory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_BR_ACCESSORIES");

            entity.Property(e => e.AccessorieCatgoryId)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_CATGORY_ID");
            entity.Property(e => e.AccessorieItasset)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_ITASSET");
            entity.Property(e => e.AccessorieName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_NAME");
            entity.Property(e => e.AccessoriePicture)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_PICTURE");
            entity.Property(e => e.AccessorieStatus)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_STATUS");
            entity.Property(e => e.CatgoryControl)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATGORY_CONTROL");
            entity.Property(e => e.CatgoryId)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("CATGORY_ID");
            entity.Property(e => e.CatgoryName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CATGORY_NAME");
            entity.Property(e => e.CatgoryType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CATGORY_TYPE");
        });

        modelBuilder.Entity<VBrMember>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_BR_MEMBER");

            entity.Property(e => e.DeptAbbName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("DEPT_ABB_NAME");
            entity.Property(e => e.DeptCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DEPT_CODE");
            entity.Property(e => e.MemberBrand)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MEMBER_BRAND");
            entity.Property(e => e.MemberDeptCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBER_DEPT_CODE");
            entity.Property(e => e.MemberDeptName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_DEPT_NAME");
            entity.Property(e => e.MemberEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_EMAIL");
            entity.Property(e => e.MemberFirstName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_FIRST_NAME");
            entity.Property(e => e.MemberGebder)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("MEMBER_GEBDER");
            entity.Property(e => e.MemberId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MEMBER_ID");
            entity.Property(e => e.MemberLastName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_LAST_NAME");
            entity.Property(e => e.MemberPosition)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MEMBER_POSITION");
            entity.Property(e => e.MemberTell)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MEMBER_TELL");
        });

        modelBuilder.Entity<VChampPdejJigOrder>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_CHAMP_PDEJ_JIG_ORDER");

            entity.Property(e => e.AcceptCorporationCode)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("ACCEPT_CORPORATION_CODE");
            entity.Property(e => e.ApprovedDate)
                .HasColumnType("DATE")
                .HasColumnName("APPROVED_DATE");
            entity.Property(e => e.AssetsCode)
                .HasMaxLength(33)
                .IsUnicode(false)
                .HasColumnName("ASSETS_CODE");
            entity.Property(e => e.AttachmentClass)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("ATTACHMENT_CLASS");
            entity.Property(e => e.AuctionNumber)
                .HasMaxLength(90)
                .IsUnicode(false)
                .HasColumnName("AUCTION_NUMBER");
            entity.Property(e => e.AuthorizationNote)
                .HasMaxLength(720)
                .IsUnicode(false)
                .HasColumnName("AUTHORIZATION_NOTE");
            entity.Property(e => e.AuthorizerInfo)
                .HasMaxLength(90)
                .IsUnicode(false)
                .HasColumnName("AUTHORIZER_INFO");
            entity.Property(e => e.BaseUnitPrice)
                .HasColumnType("NUMBER(17,2)")
                .HasColumnName("BASE_UNIT_PRICE");
            entity.Property(e => e.BillNumber)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("BILL_NUMBER");
            entity.Property(e => e.BudgetCodeFiller)
                .HasMaxLength(27)
                .IsUnicode(false)
                .HasColumnName("BUDGET_CODE_FILLER");
            entity.Property(e => e.BuyerCorporationCode)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("BUYER_CORPORATION_CODE");
            entity.Property(e => e.BuyerUserCode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("BUYER_USER_CODE");
            entity.Property(e => e.CancelDate)
                .HasColumnType("DATE")
                .HasColumnName("CANCEL_DATE");
            entity.Property(e => e.CancelRequisitionNumber)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("CANCEL_REQUISITION_NUMBER");
            entity.Property(e => e.CategoryCode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("CATEGORY_CODE");
            entity.Property(e => e.ChargeClass)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CHARGE_CLASS");
            entity.Property(e => e.CimsNumber)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CIMS_NUMBER");
            entity.Property(e => e.Comments)
                .HasMaxLength(720)
                .IsUnicode(false)
                .HasColumnName("COMMENTS");
            entity.Property(e => e.CompleteFlag)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("COMPLETE_FLAG");
            entity.Property(e => e.ContactCode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("CONTACT_CODE");
            entity.Property(e => e.CountryOfOriginCode)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("COUNTRY_OF_ORIGIN_CODE");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CREATED_BY");
            entity.Property(e => e.CreationDate)
                .HasColumnType("DATE")
                .HasColumnName("CREATION_DATE");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("CURRENCY_CODE");
            entity.Property(e => e.CustomsClearanceFee)
                .HasMaxLength(51)
                .IsUnicode(false)
                .HasColumnName("CUSTOMS_CLEARANCE_FEE");
            entity.Property(e => e.DelayNote)
                .HasMaxLength(450)
                .IsUnicode(false)
                .HasColumnName("DELAY_NOTE");
            entity.Property(e => e.DeliverySlipNumber)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("DELIVERY_SLIP_NUMBER");
            entity.Property(e => e.DocumentsContents)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("DOCUMENTS_CONTENTS");
            entity.Property(e => e.DomesticDeliveryFee)
                .HasMaxLength(51)
                .IsUnicode(false)
                .HasColumnName("DOMESTIC_DELIVERY_FEE");
            entity.Property(e => e.ExpextedPrice)
                .HasColumnType("NUMBER(17,2)")
                .HasColumnName("EXPEXTED_PRICE");
            entity.Property(e => e.FreightFee)
                .HasMaxLength(51)
                .IsUnicode(false)
                .HasColumnName("FREIGHT_FEE");
            entity.Property(e => e.FreightTermsLookupCode)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("FREIGHT_TERMS_LOOKUP_CODE");
            entity.Property(e => e.Himoku)
                .HasMaxLength(18)
                .IsUnicode(false)
                .HasColumnName("HIMOKU");
            entity.Property(e => e.InspectionClass)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("INSPECTION_CLASS");
            entity.Property(e => e.InspectionLocation)
                .HasMaxLength(90)
                .IsUnicode(false)
                .HasColumnName("INSPECTION_LOCATION");
            entity.Property(e => e.InsuranceFee)
                .HasMaxLength(51)
                .IsUnicode(false)
                .HasColumnName("INSURANCE_FEE");
            entity.Property(e => e.InvoiceDate)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasColumnName("INVOICE_DATE");
            entity.Property(e => e.InvoiceNo)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("INVOICE_NO");
            entity.Property(e => e.ItemCode)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasColumnName("ITEM_CODE");
            entity.Property(e => e.ItemDescription)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("ITEM_DESCRIPTION");
            entity.Property(e => e.Kanjo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("KANJO");
            entity.Property(e => e.LastUpdateDate)
                .HasColumnType("DATE")
                .HasColumnName("LAST_UPDATE_DATE");
            entity.Property(e => e.LastUpdateLogin)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("LAST_UPDATE_LOGIN");
            entity.Property(e => e.LastUpdatedBy)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("LAST_UPDATED_BY");
            entity.Property(e => e.LocationCode)
                .HasMaxLength(18)
                .IsUnicode(false)
                .HasColumnName("LOCATION_CODE");
            entity.Property(e => e.ManufacturerCodeFiller)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MANUFACTURER_CODE_FILLER");
            entity.Property(e => e.ManufacturerName)
                .HasMaxLength(180)
                .IsUnicode(false)
                .HasColumnName("MANUFACTURER_NAME");
            entity.Property(e => e.Model)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.NeedByDate)
                .HasColumnType("DATE")
                .HasColumnName("NEED_BY_DATE");
            entity.Property(e => e.OrderNumber)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ORDER_NUMBER");
            entity.Property(e => e.OrderedDate)
                .HasColumnType("DATE")
                .HasColumnName("ORDERED_DATE");
            entity.Property(e => e.OtherExpenses)
                .HasMaxLength(51)
                .IsUnicode(false)
                .HasColumnName("OTHER_EXPENSES");
            entity.Property(e => e.PoLastUpdateDate)
                .HasColumnType("DATE")
                .HasColumnName("PO_LAST_UPDATE_DATE");
            entity.Property(e => e.PoNumberFiller)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("PO_NUMBER_FILLER");
            entity.Property(e => e.PoReqAccetCode)
                .HasMaxLength(27)
                .IsUnicode(false)
                .HasColumnName("PO_REQ_ACCET_CODE");
            entity.Property(e => e.PoReqAssetsSecCode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PO_REQ_ASSETS_SEC_CODE");
            entity.Property(e => e.PoReqBudgetCode)
                .HasMaxLength(33)
                .IsUnicode(false)
                .HasColumnName("PO_REQ_BUDGET_CODE");
            entity.Property(e => e.PoReqHimoku)
                .HasMaxLength(18)
                .IsUnicode(false)
                .HasColumnName("PO_REQ_HIMOKU");
            entity.Property(e => e.PoReqKanjo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("PO_REQ_KANJO");
            entity.Property(e => e.PoReqLocationCode)
                .HasMaxLength(18)
                .IsUnicode(false)
                .HasColumnName("PO_REQ_LOCATION_CODE");
            entity.Property(e => e.PoReqOrderNumber)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PO_REQ_ORDER_NUMBER");
            entity.Property(e => e.PoReqTousei)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("PO_REQ_TOUSEI");
            entity.Property(e => e.PriceIntax)
                .HasMaxLength(51)
                .IsUnicode(false)
                .HasColumnName("PRICE_INTAX");
            entity.Property(e => e.PriceNotax)
                .HasMaxLength(51)
                .IsUnicode(false)
                .HasColumnName("PRICE_NOTAX");
            entity.Property(e => e.PrintClassFiller)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("PRINT_CLASS_FILLER");
            entity.Property(e => e.ProgramApplicationId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PROGRAM_APPLICATION_ID");
            entity.Property(e => e.ProgramId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PROGRAM_ID");
            entity.Property(e => e.ProgramUpdateDate)
                .HasColumnType("DATE")
                .HasColumnName("PROGRAM_UPDATE_DATE");
            entity.Property(e => e.PromisedDate)
                .HasColumnType("DATE")
                .HasColumnName("PROMISED_DATE");
            entity.Property(e => e.PromoNumber)
                .HasMaxLength(33)
                .IsUnicode(false)
                .HasColumnName("PROMO_NUMBER");
            entity.Property(e => e.QuantityAccepted)
                .HasColumnType("NUMBER(17,3)")
                .HasColumnName("QUANTITY_ACCEPTED");
            entity.Property(e => e.QuantityInvoice)
                .HasColumnType("NUMBER(17,3)")
                .HasColumnName("QUANTITY_INVOICE");
            entity.Property(e => e.QuantityOrdered)
                .HasColumnType("NUMBER(17,3)")
                .HasColumnName("QUANTITY_ORDERED");
            entity.Property(e => e.QuantityReceived)
                .HasColumnType("NUMBER(17,3)")
                .HasColumnName("QUANTITY_RECEIVED");
            entity.Property(e => e.QuantityRejected)
                .HasColumnType("NUMBER(17,3)")
                .HasColumnName("QUANTITY_REJECTED");
            entity.Property(e => e.ReceiptLocationName)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("RECEIPT_LOCATION_NAME");
            entity.Property(e => e.ReceiveCloseTolerance)
                .HasPrecision(3)
                .HasColumnName("RECEIVE_CLOSE_TOLERANCE");
            entity.Property(e => e.ReceiverCorporationCode)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("RECEIVER_CORPORATION_CODE");
            entity.Property(e => e.ReqCreationDate)
                .HasColumnType("DATE")
                .HasColumnName("REQ_CREATION_DATE");
            entity.Property(e => e.ReqUomCode)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("REQ_UOM_CODE");
            entity.Property(e => e.RequestId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("REQUEST_ID");
            entity.Property(e => e.RequestQuantity)
                .HasColumnType("NUMBER(17,3)")
                .HasColumnName("REQUEST_QUANTITY");
            entity.Property(e => e.RequesterCorporationCode)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("REQUESTER_CORPORATION_CODE");
            entity.Property(e => e.RequesterInfo)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("REQUESTER_INFO");
            entity.Property(e => e.RequesterMail)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("REQUESTER_MAIL");
            entity.Property(e => e.RequesterSectionCode)
                .HasMaxLength(18)
                .IsUnicode(false)
                .HasColumnName("REQUESTER_SECTION_CODE");
            entity.Property(e => e.RequisitionNumberFiller)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("REQUISITION_NUMBER_FILLER");
            entity.Property(e => e.SendClass)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasColumnName("SEND_CLASS");
            entity.Property(e => e.Situation)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("SITUATION");
            entity.Property(e => e.SituationCode)
                .HasMaxLength(18)
                .IsUnicode(false)
                .HasColumnName("SITUATION_CODE");
            entity.Property(e => e.TaxPer)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("TAX_PER");
            entity.Property(e => e.TaxRateCode)
                .HasMaxLength(450)
                .IsUnicode(false)
                .HasColumnName("TAX_RATE_CODE");
            entity.Property(e => e.TemporaryPrice)
                .HasColumnType("NUMBER(17,2)")
                .HasColumnName("TEMPORARY_PRICE");
            entity.Property(e => e.TemporaryPriceClass)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("TEMPORARY_PRICE_CLASS");
            entity.Property(e => e.TermsId)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TERMS_ID");
            entity.Property(e => e.ThemeId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("THEME_ID");
            entity.Property(e => e.Tousei)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("TOUSEI");
            entity.Property(e => e.TradePoint)
                .HasMaxLength(450)
                .IsUnicode(false)
                .HasColumnName("TRADE_POINT");
            entity.Property(e => e.TradeTerms)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("TRADE_TERMS");
            entity.Property(e => e.UnitPrice)
                .HasColumnType("NUMBER(17,2)")
                .HasColumnName("UNIT_PRICE");
            entity.Property(e => e.UnspscCode)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("UNSPSC_CODE");
            entity.Property(e => e.UomCode)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("UOM_CODE");
            entity.Property(e => e.UseLocationCode)
                .HasMaxLength(18)
                .IsUnicode(false)
                .HasColumnName("USE_LOCATION_CODE");
            entity.Property(e => e.UseLocationName)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("USE_LOCATION_NAME");
            entity.Property(e => e.VendorCode)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("VENDOR_CODE");
            entity.Property(e => e.VendorName)
                .HasMaxLength(240)
                .IsUnicode(false)
                .HasColumnName("VENDOR_NAME");
            entity.Property(e => e.WaybillDate)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasColumnName("WAYBILL_DATE");
            entity.Property(e => e.WaybillNo)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("WAYBILL_NO");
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

        modelBuilder.Entity<VCountModify>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_COUNT_MODIFY");

            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Processmodify)
                .HasColumnType("NUMBER")
                .HasColumnName("PROCESSMODIFY");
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

            entity.Property(e => e.Jigname)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIGNAME");
            entity.Property(e => e.Model)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("MODEL");
        });

        modelBuilder.Entity<VJignetPrPass>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_JIGNET_PR_PASS");

            entity.Property(e => e.Model)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Pass)
                .HasColumnType("NUMBER")
                .HasColumnName("PASS");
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
                .HasMaxLength(20)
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

        modelBuilder.Entity<VRegister>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_REGISTER");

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
            entity.Property(e => e.Jigrank)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("JIGRANK");
            entity.Property(e => e.Jigtype)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("JIGTYPE");
            entity.Property(e => e.Mainsub)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MAINSUB");
            entity.Property(e => e.Modifier)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODIFIER");
            entity.Property(e => e.Modifydate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODIFYDATE");
            entity.Property(e => e.Prepared)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PREPARED");
            entity.Property(e => e.Remarkcenter)
                .HasColumnType("CLOB")
                .HasColumnName("REMARKCENTER");
            entity.Property(e => e.Rev)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("REV");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.Subcatgory)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUBCATGORY");
            entity.Property(e => e.Wccode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WCCODE");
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
                .HasMaxLength(20)
                .IsUnicode(false)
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

        modelBuilder.Entity<VStjigTanaoroshi>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_STJIG_TANAOROSHI");

            entity.Property(e => e.CellInstock)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CELL_INSTOCK");
            entity.Property(e => e.DeptAbbName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("DEPT_ABB_NAME");
            entity.Property(e => e.JigCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_CODE");
            entity.Property(e => e.JigName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIG_NAME");
            entity.Property(e => e.ModelInstock)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL_INSTOCK");
            entity.Property(e => e.StockId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
            entity.Property(e => e.WcInstock)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("WC_INSTOCK");
        });

        modelBuilder.Entity<VStjigTopfail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_STJIG_TOPFAIL");

            entity.Property(e => e.Cell)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CELL");
            entity.Property(e => e.Datecheck)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DATECHECK");
            entity.Property(e => e.Failnumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("FAILNUMBER");
            entity.Property(e => e.Model)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Ngname)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("NGNAME");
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
                .HasMaxLength(500)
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
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CURRENCY_ACTUAL");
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
                .HasMaxLength(20)
                .IsUnicode(false)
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
            entity.Property(e => e.Menu)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("MENU");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.ModelInstock)
                .HasMaxLength(500)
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

        modelBuilder.Entity<ViewComparePc>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VIEW_COMPARE_PC");

            entity.Property(e => e.Detail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DETAIL");
            entity.Property(e => e.Pcname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PCNAME");
        });
        modelBuilder.HasSequence("AUTO_INC").IsCyclic();
        modelBuilder.HasSequence("STJIG_REPAIR_CATEGORY");
        modelBuilder.HasSequence("TEST_AUINC_SEQ");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
