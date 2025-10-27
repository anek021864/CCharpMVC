using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace JobRequestTDM.ModelsPdeActual;

public partial class ModelContext : DbContext
{
    public ModelContext()
    {
    }

    public ModelContext(DbContextOptions<ModelContext> options)
        : base(options)
    {
    }

    public virtual DbSet<MSetting> MSettings { get; set; }

    public virtual DbSet<ProtectUsb> ProtectUsbs { get; set; }

    public virtual DbSet<TBorrowReturnAccessorie> TBorrowReturnAccessories { get; set; }

    public virtual DbSet<TBorrowReturnAcsCatgory> TBorrowReturnAcsCatgories { get; set; }

    public virtual DbSet<TBorrowReturnCad> TBorrowReturnCads { get; set; }

    public virtual DbSet<TBorrowReturnDailyCheck> TBorrowReturnDailyChecks { get; set; }

    public virtual DbSet<TBorrowReturnDailyCover> TBorrowReturnDailyCovers { get; set; }

    public virtual DbSet<TBorrowReturnList> TBorrowReturnLists { get; set; }

    public virtual DbSet<TBorrowReturnMember> TBorrowReturnMembers { get; set; }

    public virtual DbSet<TBorrowReturnPosition> TBorrowReturnPositions { get; set; }

    public virtual DbSet<TBorrowReturnStau> TBorrowReturnStaus { get; set; }

    public virtual DbSet<TCapResult> TCapResults { get; set; }

    public virtual DbSet<TCapSetD> TCapSetDs { get; set; }

    public virtual DbSet<TCapSetH> TCapSetHs { get; set; }

    public virtual DbSet<TCapSum> TCapSums { get; set; }

    public virtual DbSet<TCellSum> TCellSums { get; set; }

    public virtual DbSet<TComboSum> TComboSums { get; set; }

    public virtual DbSet<TEchkResult> TEchkResults { get; set; }

    public virtual DbSet<TEchkSetD> TEchkSetDs { get; set; }

    public virtual DbSet<TEchkSetH> TEchkSetHs { get; set; }

    public virtual DbSet<TFchkResult> TFchkResults { get; set; }

    public virtual DbSet<TFchkSetD> TFchkSetDs { get; set; }

    public virtual DbSet<TFchkSetH> TFchkSetHs { get; set; }

    public virtual DbSet<TIdiResult> TIdiResults { get; set; }

    public virtual DbSet<TIdiSetD> TIdiSetDs { get; set; }

    public virtual DbSet<TIdiSetH> TIdiSetHs { get; set; }

    public virtual DbSet<TIotAdmin> TIotAdmins { get; set; }

    public virtual DbSet<TIotDeleteHistory> TIotDeleteHistories { get; set; }

    public virtual DbSet<TIotLogDelete> TIotLogDeletes { get; set; }

    public virtual DbSet<TIotMaster> TIotMasters { get; set; }

    public virtual DbSet<TIotMasterChecker> TIotMasterCheckers { get; set; }

    public virtual DbSet<TIotModel> TIotModels { get; set; }

    public virtual DbSet<TIotModelSeries> TIotModelSeries { get; set; }

    public virtual DbSet<TJignetCell> TJignetCells { get; set; }

    public virtual DbSet<TJignetChecker> TJignetCheckers { get; set; }

    public virtual DbSet<TJignetControlVersion> TJignetControlVersions { get; set; }

    public virtual DbSet<TJignetHistoryVersion> TJignetHistoryVersions { get; set; }

    public virtual DbSet<TJignetLocationDh> TJignetLocationDhs { get; set; }

    public virtual DbSet<TJignetLog> TJignetLogs { get; set; }

    public virtual DbSet<TJignetMember> TJignetMembers { get; set; }

    public virtual DbSet<TJignetModel> TJignetModels { get; set; }

    public virtual DbSet<TJignetProcess> TJignetProcesses { get; set; }

    public virtual DbSet<TJignetProgramtest> TJignetProgramtests { get; set; }

    public virtual DbSet<TKmkResult> TKmkResults { get; set; }

    public virtual DbSet<TKmkSetD> TKmkSetDs { get; set; }

    public virtual DbSet<TKmkSetH> TKmkSetHs { get; set; }

    public virtual DbSet<TKmkSum> TKmkSums { get; set; }

    public virtual DbSet<TLifetimeControl> TLifetimeControls { get; set; }

    public virtual DbSet<TMainResult> TMainResults { get; set; }

    public virtual DbSet<TMainSetD> TMainSetDs { get; set; }

    public virtual DbSet<TMainSetH> TMainSetHs { get; set; }

    public virtual DbSet<TSoftwareChecker> TSoftwareCheckers { get; set; }

    public virtual DbSet<TSoftwareControl> TSoftwareControls { get; set; }

    public virtual DbSet<TSoftwareControlMac> TSoftwareControlMacs { get; set; }

    public virtual DbSet<TSoftwareLog> TSoftwareLogs { get; set; }

    public virtual DbSet<TSoftwareMacResult> TSoftwareMacResults { get; set; }

    public virtual DbSet<TSoftwareMember> TSoftwareMembers { get; set; }

    public virtual DbSet<TSoftwareModel> TSoftwareModels { get; set; }

    public virtual DbSet<TSoftwareModelMac> TSoftwareModelMacs { get; set; }

    public virtual DbSet<TSoftwareTypeMac> TSoftwareTypeMacs { get; set; }

    public virtual DbSet<TSppResult> TSppResults { get; set; }

    public virtual DbSet<TSppSetD> TSppSetDs { get; set; }

    public virtual DbSet<TSppSetH> TSppSetHs { get; set; }

    public virtual DbSet<TStjigBudget> TStjigBudgets { get; set; }

    public virtual DbSet<TStjigCatgory> TStjigCatgories { get; set; }

    public virtual DbSet<TStjigCell> TStjigCells { get; set; }

    public virtual DbSet<TStjigCenter> TStjigCenters { get; set; }

    public virtual DbSet<TStjigChamp> TStjigChamps { get; set; }

    public virtual DbSet<TStjigCurrency> TStjigCurrencies { get; set; }

    public virtual DbSet<TStjigDebuging> TStjigDebugings { get; set; }

    public virtual DbSet<TStjigHistory> TStjigHistories { get; set; }

    public virtual DbSet<TStjigJiglist> TStjigJiglists { get; set; }

    public virtual DbSet<TStjigMember> TStjigMembers { get; set; }

    public virtual DbSet<TStjigModel> TStjigModels { get; set; }

    public virtual DbSet<TStjigModelName> TStjigModelNames { get; set; }

    public virtual DbSet<TStjigOrderjig> TStjigOrderjigs { get; set; }

    public virtual DbSet<TStjigPosition> TStjigPositions { get; set; }

    public virtual DbSet<TStjigStatuslabel> TStjigStatuslabels { get; set; }

    public virtual DbSet<TStjigStock> TStjigStocks { get; set; }

    public virtual DbSet<TStjigSubcatgory> TStjigSubcatgories { get; set; }

    public virtual DbSet<TStjigSupplier> TStjigSuppliers { get; set; }

    public virtual DbSet<TTool> TTools { get; set; }

    public virtual DbSet<TToolCpq> TToolCpqs { get; set; }

    public virtual DbSet<TToolMember> TToolMembers { get; set; }

    public virtual DbSet<TToolModel> TToolModels { get; set; }

    public virtual DbSet<TToolPrepared> TToolPrepareds { get; set; }

    public virtual DbSet<TWebpage> TWebpages { get; set; }

    public virtual DbSet<TWebpageCount> TWebpageCounts { get; set; }

    public virtual DbSet<TWebpageFormat> TWebpageFormats { get; set; }

    public virtual DbSet<Test20220419> Test20220419s { get; set; }

    public virtual DbSet<TestAuinc> TestAuincs { get; set; }

    public virtual DbSet<TestDesign> TestDesigns { get; set; }

    public virtual DbSet<V306Pde> V306Pdes { get; set; }

    public virtual DbSet<VBrAccessory> VBrAccessories { get; set; }

    public virtual DbSet<VBrMember> VBrMembers { get; set; }

    public virtual DbSet<VChampPdejJigOrder> VChampPdejJigOrders { get; set; }

    public virtual DbSet<VChecksheetLog> VChecksheetLogs { get; set; }

    public virtual DbSet<VCountDebuging> VCountDebugings { get; set; }

    public virtual DbSet<VCountReceived> VCountReceiveds { get; set; }

    public virtual DbSet<VCountSending> VCountSendings { get; set; }

    public virtual DbSet<VCountTotal> VCountTotals { get; set; }

    public virtual DbSet<VCountWaitreceived> VCountWaitreceiveds { get; set; }

    public virtual DbSet<VCountWaitsending> VCountWaitsendings { get; set; }

    public virtual DbSet<VJignetCheckerKmkadj> VJignetCheckerKmkadjs { get; set; }

    public virtual DbSet<VJignetCheckerKmkconfirm> VJignetCheckerKmkconfirms { get; set; }

    public virtual DbSet<VJignetJigname> VJignetJignames { get; set; }

    public virtual DbSet<VJignetPrPass> VJignetPrPasses { get; set; }

    public virtual DbSet<VJoin> VJoins { get; set; }

    public virtual DbSet<VModel> VModels { get; set; }

    public virtual DbSet<VStjigTopfail> VStjigTopfails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseOracle("Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=PDE-DB-SV)(PORT=1521))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=jigdwh)));User ID=jig;Password=jig;Persist Security Info=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("JIG");

        modelBuilder.Entity<MSetting>(entity =>
        {
            entity.HasKey(e => e.PgType).HasName("M_SETTING_PK");

            entity.ToTable("M_SETTING");

            entity.Property(e => e.PgType)
                .HasMaxLength(1)
                .HasColumnName("PG_TYPE");
            entity.Property(e => e.CntCnt)
                .HasPrecision(3)
                .HasDefaultValueSql("0 ")
                .HasColumnName("CNT_CNT");
            entity.Property(e => e.CntFntCol)
                .HasMaxLength(7)
                .HasColumnName("CNT_FNT_COL");
            entity.Property(e => e.CntScrCol)
                .HasMaxLength(7)
                .HasColumnName("CNT_SCR_COL");
            entity.Property(e => e.CntTime)
                .HasPrecision(4)
                .HasDefaultValueSql("0 ")
                .HasColumnName("CNT_TIME");
            entity.Property(e => e.CodeVer)
                .HasMaxLength(15)
                .HasColumnName("CODE_VER");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.FntCol1)
                .HasMaxLength(7)
                .HasColumnName("FNT_COL1");
            entity.Property(e => e.FntCol2)
                .HasMaxLength(7)
                .HasColumnName("FNT_COL2");
            entity.Property(e => e.FntCol3)
                .HasMaxLength(7)
                .HasColumnName("FNT_COL3");
            entity.Property(e => e.IniVer)
                .HasMaxLength(15)
                .HasColumnName("INI_VER");
            entity.Property(e => e.LimitVer)
                .HasMaxLength(15)
                .HasColumnName("LIMIT_VER");
            entity.Property(e => e.PerRng1)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(3,1)")
                .HasColumnName("PER_RNG1");
            entity.Property(e => e.PerRng2)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(3,1)")
                .HasColumnName("PER_RNG2");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.ScrCol1)
                .HasMaxLength(7)
                .HasColumnName("SCR_COL1");
            entity.Property(e => e.ScrCol2)
                .HasMaxLength(7)
                .HasColumnName("SCR_COL2");
            entity.Property(e => e.ScrCol3)
                .HasMaxLength(7)
                .HasColumnName("SCR_COL3");
            entity.Property(e => e.ScrTime1)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(3,1)")
                .HasColumnName("SCR_TIME1");
            entity.Property(e => e.ScrTime2)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(3,1)")
                .HasColumnName("SCR_TIME2");
            entity.Property(e => e.ScrTime3)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(3,1)")
                .HasColumnName("SCR_TIME3");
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
            entity.Property(e => e.AccessorieDailyCheck)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_DAILY_CHECK");
            entity.Property(e => e.AccessorieName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_NAME");
            entity.Property(e => e.AccessoriePicture)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_PICTURE");
            entity.Property(e => e.AccessorieRemark)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACCESSORIE_REMARK");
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
                .HasMaxLength(50)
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

        modelBuilder.Entity<TBorrowReturnDailyCheck>(entity =>
        {
            entity.HasKey(e => new { e.DailyId, e.ItAsset }).HasName("T_BORROW_RETURN_DAILY_CHEC_PK");

            entity.ToTable("T_BORROW_RETURN_DAILY_CHECK");

            entity.Property(e => e.DailyId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DAILY_ID");
            entity.Property(e => e.ItAsset)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("IT_ASSET");
            entity.Property(e => e.CheckBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_BY");
            entity.Property(e => e.CheckDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_DATE");
            entity.Property(e => e.CheckDay)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_DAY");
            entity.Property(e => e.CheckMonth)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_MONTH");
            entity.Property(e => e.CheckYear)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CHECK_YEAR");
            entity.Property(e => e.Remark)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.Result)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RESULT");
        });

        modelBuilder.Entity<TBorrowReturnDailyCover>(entity =>
        {
            entity.HasKey(e => new { e.Month, e.Year }).HasName("T_BORROW_RETURN_DAILY_COVE_PK");

            entity.ToTable("T_BORROW_RETURN_DAILY_COVER");

            entity.Property(e => e.Month)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MONTH");
            entity.Property(e => e.Year)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("YEAR");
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
            entity.Property(e => e.Place)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PLACE");
            entity.Property(e => e.PrepareBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_BY");
            entity.Property(e => e.PrepareDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PREPARE_DATE");
            entity.Property(e => e.Remark)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.Wc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("WC");
        });

        modelBuilder.Entity<TBorrowReturnList>(entity =>
        {
            entity.HasKey(e => e.BrId).HasName("T_BORROW_RETURN_LIST_PK");

            entity.ToTable("T_BORROW_RETURN_LIST");

            entity.Property(e => e.BrId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BR_ID");
            entity.Property(e => e.AcceptBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACCEPT_BY");
            entity.Property(e => e.AcceptDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ACCEPT_DATE");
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
            entity.Property(e => e.DeleteCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DELETE_CODE");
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
            entity.Property(e => e.ReceiveEqBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RECEIVE_EQ_BY");
            entity.Property(e => e.ReceiveEqDate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RECEIVE_EQ_DATE");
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
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("STATUS_ID");
            entity.Property(e => e.StatusName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STATUS_NAME");
        });

        modelBuilder.Entity<TCapResult>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.CodeVer, e.LimitVer, e.IniVer, e.ResultCd, e.SerialNo, e.ResultTm }).HasName("T_CAP_RESULT_PK");

            entity.ToTable("T_CAP_RESULT");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.CodeVer)
                .HasMaxLength(15)
                .HasColumnName("CODE_VER");
            entity.Property(e => e.LimitVer)
                .HasMaxLength(15)
                .HasColumnName("LIMIT_VER");
            entity.Property(e => e.IniVer)
                .HasMaxLength(15)
                .HasColumnName("INI_VER");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.SerialNo)
                .HasMaxLength(30)
                .HasColumnName("SERIAL_NO");
            entity.Property(e => e.ResultTm)
                .HasMaxLength(8)
                .HasColumnName("RESULT_TM");
            entity.Property(e => e.FailTestIdx)
                .HasPrecision(3)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_TEST_IDX");
            entity.Property(e => e.FailTestNo)
                .HasMaxLength(60)
                .HasColumnName("FAIL_TEST_NO");
            entity.Property(e => e.PassFail)
                .HasMaxLength(10)
                .HasColumnName("PASS_FAIL");
            entity.Property(e => e.ProcessTime)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(7,3)")
                .HasColumnName("PROCESS_TIME");
            entity.Property(e => e.Val001)
                .HasMaxLength(20)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(20)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(20)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(20)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(20)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(20)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(20)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(20)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(20)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(20)
                .HasColumnName("VAL_010");
            entity.Property(e => e.Val011)
                .HasMaxLength(20)
                .HasColumnName("VAL_011");
            entity.Property(e => e.Val012)
                .HasMaxLength(20)
                .HasColumnName("VAL_012");
            entity.Property(e => e.Val013)
                .HasMaxLength(20)
                .HasColumnName("VAL_013");
            entity.Property(e => e.Val014)
                .HasMaxLength(20)
                .HasColumnName("VAL_014");
            entity.Property(e => e.Val015)
                .HasMaxLength(20)
                .HasColumnName("VAL_015");
            entity.Property(e => e.Val016)
                .HasMaxLength(20)
                .HasColumnName("VAL_016");
            entity.Property(e => e.Val017)
                .HasMaxLength(20)
                .HasColumnName("VAL_017");
            entity.Property(e => e.Val018)
                .HasMaxLength(20)
                .HasColumnName("VAL_018");
            entity.Property(e => e.Val019)
                .HasMaxLength(20)
                .HasColumnName("VAL_019");
            entity.Property(e => e.Val020)
                .HasMaxLength(20)
                .HasColumnName("VAL_020");
            entity.Property(e => e.Val021)
                .HasMaxLength(20)
                .HasColumnName("VAL_021");
            entity.Property(e => e.Val022)
                .HasMaxLength(20)
                .HasColumnName("VAL_022");
            entity.Property(e => e.Val023)
                .HasMaxLength(20)
                .HasColumnName("VAL_023");
            entity.Property(e => e.Val024)
                .HasMaxLength(20)
                .HasColumnName("VAL_024");
            entity.Property(e => e.Val025)
                .HasMaxLength(20)
                .HasColumnName("VAL_025");
            entity.Property(e => e.Val026)
                .HasMaxLength(20)
                .HasColumnName("VAL_026");
            entity.Property(e => e.Val027)
                .HasMaxLength(20)
                .HasColumnName("VAL_027");
            entity.Property(e => e.Val028)
                .HasMaxLength(20)
                .HasColumnName("VAL_028");
            entity.Property(e => e.Val029)
                .HasMaxLength(20)
                .HasColumnName("VAL_029");
            entity.Property(e => e.Val030)
                .HasMaxLength(20)
                .HasColumnName("VAL_030");
            entity.Property(e => e.Val031)
                .HasMaxLength(20)
                .HasColumnName("VAL_031");
            entity.Property(e => e.Val032)
                .HasMaxLength(20)
                .HasColumnName("VAL_032");
            entity.Property(e => e.Val033)
                .HasMaxLength(20)
                .HasColumnName("VAL_033");
            entity.Property(e => e.Val034)
                .HasMaxLength(20)
                .HasColumnName("VAL_034");
            entity.Property(e => e.Val035)
                .HasMaxLength(20)
                .HasColumnName("VAL_035");
            entity.Property(e => e.Val036)
                .HasMaxLength(20)
                .HasColumnName("VAL_036");
            entity.Property(e => e.Val037)
                .HasMaxLength(20)
                .HasColumnName("VAL_037");
            entity.Property(e => e.Val038)
                .HasMaxLength(20)
                .HasColumnName("VAL_038");
            entity.Property(e => e.Val039)
                .HasMaxLength(20)
                .HasColumnName("VAL_039");
            entity.Property(e => e.Val040)
                .HasMaxLength(20)
                .HasColumnName("VAL_040");
            entity.Property(e => e.Val041)
                .HasMaxLength(20)
                .HasColumnName("VAL_041");
            entity.Property(e => e.Val042)
                .HasMaxLength(20)
                .HasColumnName("VAL_042");
            entity.Property(e => e.Val043)
                .HasMaxLength(20)
                .HasColumnName("VAL_043");
            entity.Property(e => e.Val044)
                .HasMaxLength(20)
                .HasColumnName("VAL_044");
            entity.Property(e => e.Val045)
                .HasMaxLength(20)
                .HasColumnName("VAL_045");
            entity.Property(e => e.Val046)
                .HasMaxLength(20)
                .HasColumnName("VAL_046");
            entity.Property(e => e.Val047)
                .HasMaxLength(20)
                .HasColumnName("VAL_047");
            entity.Property(e => e.Val048)
                .HasMaxLength(20)
                .HasColumnName("VAL_048");
            entity.Property(e => e.Val049)
                .HasMaxLength(20)
                .HasColumnName("VAL_049");
            entity.Property(e => e.Val050)
                .HasMaxLength(20)
                .HasColumnName("VAL_050");
            entity.Property(e => e.Val051)
                .HasMaxLength(20)
                .HasColumnName("VAL_051");
            entity.Property(e => e.Val052)
                .HasMaxLength(20)
                .HasColumnName("VAL_052");
            entity.Property(e => e.Val053)
                .HasMaxLength(20)
                .HasColumnName("VAL_053");
            entity.Property(e => e.Val054)
                .HasMaxLength(20)
                .HasColumnName("VAL_054");
            entity.Property(e => e.Val055)
                .HasMaxLength(20)
                .HasColumnName("VAL_055");
            entity.Property(e => e.Val056)
                .HasMaxLength(20)
                .HasColumnName("VAL_056");
            entity.Property(e => e.Val057)
                .HasMaxLength(20)
                .HasColumnName("VAL_057");
            entity.Property(e => e.Val058)
                .HasMaxLength(20)
                .HasColumnName("VAL_058");
            entity.Property(e => e.Val059)
                .HasMaxLength(20)
                .HasColumnName("VAL_059");
            entity.Property(e => e.Val060)
                .HasMaxLength(20)
                .HasColumnName("VAL_060");
            entity.Property(e => e.Val061)
                .HasMaxLength(20)
                .HasColumnName("VAL_061");
            entity.Property(e => e.Val062)
                .HasMaxLength(20)
                .HasColumnName("VAL_062");
            entity.Property(e => e.Val063)
                .HasMaxLength(20)
                .HasColumnName("VAL_063");
            entity.Property(e => e.Val064)
                .HasMaxLength(20)
                .HasColumnName("VAL_064");
            entity.Property(e => e.Val065)
                .HasMaxLength(20)
                .HasColumnName("VAL_065");
            entity.Property(e => e.Val066)
                .HasMaxLength(20)
                .HasColumnName("VAL_066");
            entity.Property(e => e.Val067)
                .HasMaxLength(20)
                .HasColumnName("VAL_067");
            entity.Property(e => e.Val068)
                .HasMaxLength(20)
                .HasColumnName("VAL_068");
            entity.Property(e => e.Val069)
                .HasMaxLength(20)
                .HasColumnName("VAL_069");
            entity.Property(e => e.Val070)
                .HasMaxLength(20)
                .HasColumnName("VAL_070");
        });

        modelBuilder.Entity<TCapSetD>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.CodeVer, e.LimitVer, e.IniVer, e.ResultCd }).HasName("T_CAP_SET_D_PK");

            entity.ToTable("T_CAP_SET_D");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.CodeVer)
                .HasMaxLength(15)
                .HasColumnName("CODE_VER");
            entity.Property(e => e.LimitVer)
                .HasMaxLength(15)
                .HasColumnName("LIMIT_VER");
            entity.Property(e => e.IniVer)
                .HasMaxLength(15)
                .HasColumnName("INI_VER");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.Val001)
                .HasMaxLength(60)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(60)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(60)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(60)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(60)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(60)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(60)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(60)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(60)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(60)
                .HasColumnName("VAL_010");
            entity.Property(e => e.Val011)
                .HasMaxLength(60)
                .HasColumnName("VAL_011");
            entity.Property(e => e.Val012)
                .HasMaxLength(60)
                .HasColumnName("VAL_012");
            entity.Property(e => e.Val013)
                .HasMaxLength(60)
                .HasColumnName("VAL_013");
            entity.Property(e => e.Val014)
                .HasMaxLength(60)
                .HasColumnName("VAL_014");
            entity.Property(e => e.Val015)
                .HasMaxLength(60)
                .HasColumnName("VAL_015");
            entity.Property(e => e.Val016)
                .HasMaxLength(60)
                .HasColumnName("VAL_016");
            entity.Property(e => e.Val017)
                .HasMaxLength(60)
                .HasColumnName("VAL_017");
            entity.Property(e => e.Val018)
                .HasMaxLength(60)
                .HasColumnName("VAL_018");
            entity.Property(e => e.Val019)
                .HasMaxLength(60)
                .HasColumnName("VAL_019");
            entity.Property(e => e.Val020)
                .HasMaxLength(60)
                .HasColumnName("VAL_020");
            entity.Property(e => e.Val021)
                .HasMaxLength(60)
                .HasColumnName("VAL_021");
            entity.Property(e => e.Val022)
                .HasMaxLength(60)
                .HasColumnName("VAL_022");
            entity.Property(e => e.Val023)
                .HasMaxLength(60)
                .HasColumnName("VAL_023");
            entity.Property(e => e.Val024)
                .HasMaxLength(60)
                .HasColumnName("VAL_024");
            entity.Property(e => e.Val025)
                .HasMaxLength(60)
                .HasColumnName("VAL_025");
            entity.Property(e => e.Val026)
                .HasMaxLength(60)
                .HasColumnName("VAL_026");
            entity.Property(e => e.Val027)
                .HasMaxLength(60)
                .HasColumnName("VAL_027");
            entity.Property(e => e.Val028)
                .HasMaxLength(60)
                .HasColumnName("VAL_028");
            entity.Property(e => e.Val029)
                .HasMaxLength(60)
                .HasColumnName("VAL_029");
            entity.Property(e => e.Val030)
                .HasMaxLength(60)
                .HasColumnName("VAL_030");
            entity.Property(e => e.Val031)
                .HasMaxLength(60)
                .HasColumnName("VAL_031");
            entity.Property(e => e.Val032)
                .HasMaxLength(60)
                .HasColumnName("VAL_032");
            entity.Property(e => e.Val033)
                .HasMaxLength(60)
                .HasColumnName("VAL_033");
            entity.Property(e => e.Val034)
                .HasMaxLength(60)
                .HasColumnName("VAL_034");
            entity.Property(e => e.Val035)
                .HasMaxLength(60)
                .HasColumnName("VAL_035");
            entity.Property(e => e.Val036)
                .HasMaxLength(60)
                .HasColumnName("VAL_036");
            entity.Property(e => e.Val037)
                .HasMaxLength(60)
                .HasColumnName("VAL_037");
            entity.Property(e => e.Val038)
                .HasMaxLength(60)
                .HasColumnName("VAL_038");
            entity.Property(e => e.Val039)
                .HasMaxLength(60)
                .HasColumnName("VAL_039");
            entity.Property(e => e.Val040)
                .HasMaxLength(60)
                .HasColumnName("VAL_040");
            entity.Property(e => e.Val041)
                .HasMaxLength(60)
                .HasColumnName("VAL_041");
            entity.Property(e => e.Val042)
                .HasMaxLength(60)
                .HasColumnName("VAL_042");
            entity.Property(e => e.Val043)
                .HasMaxLength(60)
                .HasColumnName("VAL_043");
            entity.Property(e => e.Val044)
                .HasMaxLength(60)
                .HasColumnName("VAL_044");
            entity.Property(e => e.Val045)
                .HasMaxLength(60)
                .HasColumnName("VAL_045");
            entity.Property(e => e.Val046)
                .HasMaxLength(60)
                .HasColumnName("VAL_046");
            entity.Property(e => e.Val047)
                .HasMaxLength(60)
                .HasColumnName("VAL_047");
            entity.Property(e => e.Val048)
                .HasMaxLength(60)
                .HasColumnName("VAL_048");
            entity.Property(e => e.Val049)
                .HasMaxLength(60)
                .HasColumnName("VAL_049");
            entity.Property(e => e.Val050)
                .HasMaxLength(60)
                .HasColumnName("VAL_050");
            entity.Property(e => e.Val051)
                .HasMaxLength(60)
                .HasColumnName("VAL_051");
            entity.Property(e => e.Val052)
                .HasMaxLength(60)
                .HasColumnName("VAL_052");
            entity.Property(e => e.Val053)
                .HasMaxLength(60)
                .HasColumnName("VAL_053");
            entity.Property(e => e.Val054)
                .HasMaxLength(60)
                .HasColumnName("VAL_054");
            entity.Property(e => e.Val055)
                .HasMaxLength(60)
                .HasColumnName("VAL_055");
            entity.Property(e => e.Val056)
                .HasMaxLength(60)
                .HasColumnName("VAL_056");
            entity.Property(e => e.Val057)
                .HasMaxLength(60)
                .HasColumnName("VAL_057");
            entity.Property(e => e.Val058)
                .HasMaxLength(60)
                .HasColumnName("VAL_058");
            entity.Property(e => e.Val059)
                .HasMaxLength(60)
                .HasColumnName("VAL_059");
            entity.Property(e => e.Val060)
                .HasMaxLength(60)
                .HasColumnName("VAL_060");
            entity.Property(e => e.Val061)
                .HasMaxLength(60)
                .HasColumnName("VAL_061");
            entity.Property(e => e.Val062)
                .HasMaxLength(60)
                .HasColumnName("VAL_062");
            entity.Property(e => e.Val063)
                .HasMaxLength(60)
                .HasColumnName("VAL_063");
            entity.Property(e => e.Val064)
                .HasMaxLength(60)
                .HasColumnName("VAL_064");
            entity.Property(e => e.Val065)
                .HasMaxLength(60)
                .HasColumnName("VAL_065");
            entity.Property(e => e.Val066)
                .HasMaxLength(60)
                .HasColumnName("VAL_066");
            entity.Property(e => e.Val067)
                .HasMaxLength(60)
                .HasColumnName("VAL_067");
            entity.Property(e => e.Val068)
                .HasMaxLength(60)
                .HasColumnName("VAL_068");
            entity.Property(e => e.Val069)
                .HasMaxLength(60)
                .HasColumnName("VAL_069");
            entity.Property(e => e.Val070)
                .HasMaxLength(60)
                .HasColumnName("VAL_070");
        });

        modelBuilder.Entity<TCapSetH>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.CodeVer, e.LimitVer, e.IniVer, e.ResultCd }).HasName("T_CAP_SET_H_PK");

            entity.ToTable("T_CAP_SET_H");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.CodeVer)
                .HasMaxLength(15)
                .HasColumnName("CODE_VER");
            entity.Property(e => e.LimitVer)
                .HasMaxLength(15)
                .HasColumnName("LIMIT_VER");
            entity.Property(e => e.IniVer)
                .HasMaxLength(15)
                .HasColumnName("INI_VER");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.SetData1)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA1");
            entity.Property(e => e.SetData2)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA2");
            entity.Property(e => e.SetData3)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA3");
            entity.Property(e => e.SetData4)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA4");
            entity.Property(e => e.SetData5)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA5");
            entity.Property(e => e.VerChk)
                .HasMaxLength(1)
                .HasColumnName("VER_CHK");
            entity.Property(e => e.WorkNo)
                .HasMaxLength(20)
                .HasColumnName("WORK_NO");
        });

        modelBuilder.Entity<TCapSum>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt }).HasName("T_CAP_SUM_PK");

            entity.ToTable("T_CAP_SUM");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.CellNm)
                .HasMaxLength(50)
                .HasColumnName("CELL_NM");
            entity.Property(e => e.Fail001)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_001");
            entity.Property(e => e.Fail002)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_002");
            entity.Property(e => e.Fail003)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_003");
            entity.Property(e => e.Fail004)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_004");
            entity.Property(e => e.Fail005)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_005");
            entity.Property(e => e.Fail006)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_006");
            entity.Property(e => e.Fail007)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_007");
            entity.Property(e => e.Fail008)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_008");
            entity.Property(e => e.Fail009)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_009");
            entity.Property(e => e.Fail010)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_010");
            entity.Property(e => e.Fail011)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_011");
            entity.Property(e => e.Fail012)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_012");
            entity.Property(e => e.Fail013)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_013");
            entity.Property(e => e.Fail014)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_014");
            entity.Property(e => e.Fail015)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_015");
            entity.Property(e => e.Fail016)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_016");
            entity.Property(e => e.Fail017)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_017");
            entity.Property(e => e.Fail018)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_018");
            entity.Property(e => e.Fail019)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_019");
            entity.Property(e => e.Fail020)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_020");
            entity.Property(e => e.Fail021)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_021");
            entity.Property(e => e.Fail022)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_022");
            entity.Property(e => e.Fail023)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_023");
            entity.Property(e => e.Fail024)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_024");
            entity.Property(e => e.Fail025)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_025");
            entity.Property(e => e.Fail026)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_026");
            entity.Property(e => e.Fail027)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_027");
            entity.Property(e => e.Fail028)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_028");
            entity.Property(e => e.Fail029)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_029");
            entity.Property(e => e.Fail030)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_030");
            entity.Property(e => e.Fail031)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_031");
            entity.Property(e => e.Fail032)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_032");
            entity.Property(e => e.Fail033)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_033");
            entity.Property(e => e.Fail034)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_034");
            entity.Property(e => e.Fail035)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_035");
            entity.Property(e => e.Fail036)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_036");
            entity.Property(e => e.Fail037)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_037");
            entity.Property(e => e.Fail038)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_038");
            entity.Property(e => e.Fail039)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_039");
            entity.Property(e => e.Fail040)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_040");
            entity.Property(e => e.Fail041)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_041");
            entity.Property(e => e.Fail042)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_042");
            entity.Property(e => e.Fail043)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_043");
            entity.Property(e => e.Fail044)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_044");
            entity.Property(e => e.Fail045)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_045");
            entity.Property(e => e.Fail046)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_046");
            entity.Property(e => e.Fail047)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_047");
            entity.Property(e => e.Fail048)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_048");
            entity.Property(e => e.Fail049)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_049");
            entity.Property(e => e.Fail050)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_050");
            entity.Property(e => e.Fail051)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_051");
            entity.Property(e => e.Fail052)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_052");
            entity.Property(e => e.Fail053)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_053");
            entity.Property(e => e.Fail054)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_054");
            entity.Property(e => e.Fail055)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_055");
            entity.Property(e => e.Fail056)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_056");
            entity.Property(e => e.Fail057)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_057");
            entity.Property(e => e.Fail058)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_058");
            entity.Property(e => e.Fail059)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_059");
            entity.Property(e => e.Fail060)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_060");
            entity.Property(e => e.Fail061)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_061");
            entity.Property(e => e.Fail062)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_062");
            entity.Property(e => e.Fail063)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_063");
            entity.Property(e => e.Fail064)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_064");
            entity.Property(e => e.Fail065)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_065");
            entity.Property(e => e.Fail066)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_066");
            entity.Property(e => e.Fail067)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_067");
            entity.Property(e => e.Fail068)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_068");
            entity.Property(e => e.Fail069)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_069");
            entity.Property(e => e.Fail070)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_070");
            entity.Property(e => e.FailCnt)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_CNT");
            entity.Property(e => e.Fcnt001)
                .HasMaxLength(1)
                .HasColumnName("FCNT_001");
            entity.Property(e => e.Fcnt002)
                .HasMaxLength(1)
                .HasColumnName("FCNT_002");
            entity.Property(e => e.Fcnt003)
                .HasMaxLength(1)
                .HasColumnName("FCNT_003");
            entity.Property(e => e.Fcnt004)
                .HasMaxLength(1)
                .HasColumnName("FCNT_004");
            entity.Property(e => e.Fcnt005)
                .HasMaxLength(1)
                .HasColumnName("FCNT_005");
            entity.Property(e => e.Fcnt006)
                .HasMaxLength(1)
                .HasColumnName("FCNT_006");
            entity.Property(e => e.Fcnt007)
                .HasMaxLength(1)
                .HasColumnName("FCNT_007");
            entity.Property(e => e.Fcnt008)
                .HasMaxLength(1)
                .HasColumnName("FCNT_008");
            entity.Property(e => e.Fcnt009)
                .HasMaxLength(1)
                .HasColumnName("FCNT_009");
            entity.Property(e => e.Fcnt010)
                .HasMaxLength(1)
                .HasColumnName("FCNT_010");
            entity.Property(e => e.Fcnt011)
                .HasMaxLength(1)
                .HasColumnName("FCNT_011");
            entity.Property(e => e.Fcnt012)
                .HasMaxLength(1)
                .HasColumnName("FCNT_012");
            entity.Property(e => e.Fcnt013)
                .HasMaxLength(1)
                .HasColumnName("FCNT_013");
            entity.Property(e => e.Fcnt014)
                .HasMaxLength(1)
                .HasColumnName("FCNT_014");
            entity.Property(e => e.Fcnt015)
                .HasMaxLength(1)
                .HasColumnName("FCNT_015");
            entity.Property(e => e.Fcnt016)
                .HasMaxLength(1)
                .HasColumnName("FCNT_016");
            entity.Property(e => e.Fcnt017)
                .HasMaxLength(1)
                .HasColumnName("FCNT_017");
            entity.Property(e => e.Fcnt018)
                .HasMaxLength(1)
                .HasColumnName("FCNT_018");
            entity.Property(e => e.Fcnt019)
                .HasMaxLength(1)
                .HasColumnName("FCNT_019");
            entity.Property(e => e.Fcnt020)
                .HasMaxLength(1)
                .HasColumnName("FCNT_020");
            entity.Property(e => e.Fcnt021)
                .HasMaxLength(1)
                .HasColumnName("FCNT_021");
            entity.Property(e => e.Fcnt022)
                .HasMaxLength(1)
                .HasColumnName("FCNT_022");
            entity.Property(e => e.Fcnt023)
                .HasMaxLength(1)
                .HasColumnName("FCNT_023");
            entity.Property(e => e.Fcnt024)
                .HasMaxLength(1)
                .HasColumnName("FCNT_024");
            entity.Property(e => e.Fcnt025)
                .HasMaxLength(1)
                .HasColumnName("FCNT_025");
            entity.Property(e => e.Fcnt026)
                .HasMaxLength(1)
                .HasColumnName("FCNT_026");
            entity.Property(e => e.Fcnt027)
                .HasMaxLength(1)
                .HasColumnName("FCNT_027");
            entity.Property(e => e.Fcnt028)
                .HasMaxLength(1)
                .HasColumnName("FCNT_028");
            entity.Property(e => e.Fcnt029)
                .HasMaxLength(1)
                .HasColumnName("FCNT_029");
            entity.Property(e => e.Fcnt030)
                .HasMaxLength(1)
                .HasColumnName("FCNT_030");
            entity.Property(e => e.Fcnt031)
                .HasMaxLength(1)
                .HasColumnName("FCNT_031");
            entity.Property(e => e.Fcnt032)
                .HasMaxLength(1)
                .HasColumnName("FCNT_032");
            entity.Property(e => e.Fcnt033)
                .HasMaxLength(1)
                .HasColumnName("FCNT_033");
            entity.Property(e => e.Fcnt034)
                .HasMaxLength(1)
                .HasColumnName("FCNT_034");
            entity.Property(e => e.Fcnt035)
                .HasMaxLength(1)
                .HasColumnName("FCNT_035");
            entity.Property(e => e.Fcnt036)
                .HasMaxLength(1)
                .HasColumnName("FCNT_036");
            entity.Property(e => e.Fcnt037)
                .HasMaxLength(1)
                .HasColumnName("FCNT_037");
            entity.Property(e => e.Fcnt038)
                .HasMaxLength(1)
                .HasColumnName("FCNT_038");
            entity.Property(e => e.Fcnt039)
                .HasMaxLength(1)
                .HasColumnName("FCNT_039");
            entity.Property(e => e.Fcnt040)
                .HasMaxLength(1)
                .HasColumnName("FCNT_040");
            entity.Property(e => e.Fcnt041)
                .HasMaxLength(1)
                .HasColumnName("FCNT_041");
            entity.Property(e => e.Fcnt042)
                .HasMaxLength(1)
                .HasColumnName("FCNT_042");
            entity.Property(e => e.Fcnt043)
                .HasMaxLength(1)
                .HasColumnName("FCNT_043");
            entity.Property(e => e.Fcnt044)
                .HasMaxLength(1)
                .HasColumnName("FCNT_044");
            entity.Property(e => e.Fcnt045)
                .HasMaxLength(1)
                .HasColumnName("FCNT_045");
            entity.Property(e => e.Fcnt046)
                .HasMaxLength(1)
                .HasColumnName("FCNT_046");
            entity.Property(e => e.Fcnt047)
                .HasMaxLength(1)
                .HasColumnName("FCNT_047");
            entity.Property(e => e.Fcnt048)
                .HasMaxLength(1)
                .HasColumnName("FCNT_048");
            entity.Property(e => e.Fcnt049)
                .HasMaxLength(1)
                .HasColumnName("FCNT_049");
            entity.Property(e => e.Fcnt050)
                .HasMaxLength(1)
                .HasColumnName("FCNT_050");
            entity.Property(e => e.Fcnt051)
                .HasMaxLength(1)
                .HasColumnName("FCNT_051");
            entity.Property(e => e.Fcnt052)
                .HasMaxLength(1)
                .HasColumnName("FCNT_052");
            entity.Property(e => e.Fcnt053)
                .HasMaxLength(1)
                .HasColumnName("FCNT_053");
            entity.Property(e => e.Fcnt054)
                .HasMaxLength(1)
                .HasColumnName("FCNT_054");
            entity.Property(e => e.Fcnt055)
                .HasMaxLength(1)
                .HasColumnName("FCNT_055");
            entity.Property(e => e.Fcnt056)
                .HasMaxLength(1)
                .HasColumnName("FCNT_056");
            entity.Property(e => e.Fcnt057)
                .HasMaxLength(1)
                .HasColumnName("FCNT_057");
            entity.Property(e => e.Fcnt058)
                .HasMaxLength(1)
                .HasColumnName("FCNT_058");
            entity.Property(e => e.Fcnt059)
                .HasMaxLength(1)
                .HasColumnName("FCNT_059");
            entity.Property(e => e.Fcnt060)
                .HasMaxLength(1)
                .HasColumnName("FCNT_060");
            entity.Property(e => e.Fcnt061)
                .HasMaxLength(1)
                .HasColumnName("FCNT_061");
            entity.Property(e => e.Fcnt062)
                .HasMaxLength(1)
                .HasColumnName("FCNT_062");
            entity.Property(e => e.Fcnt063)
                .HasMaxLength(1)
                .HasColumnName("FCNT_063");
            entity.Property(e => e.Fcnt064)
                .HasMaxLength(1)
                .HasColumnName("FCNT_064");
            entity.Property(e => e.Fcnt065)
                .HasMaxLength(1)
                .HasColumnName("FCNT_065");
            entity.Property(e => e.Fcnt066)
                .HasMaxLength(1)
                .HasColumnName("FCNT_066");
            entity.Property(e => e.Fcnt067)
                .HasMaxLength(1)
                .HasColumnName("FCNT_067");
            entity.Property(e => e.Fcnt068)
                .HasMaxLength(1)
                .HasColumnName("FCNT_068");
            entity.Property(e => e.Fcnt069)
                .HasMaxLength(1)
                .HasColumnName("FCNT_069");
            entity.Property(e => e.Fcnt070)
                .HasMaxLength(1)
                .HasColumnName("FCNT_070");
            entity.Property(e => e.Pass001)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_001");
            entity.Property(e => e.Pass002)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_002");
            entity.Property(e => e.Pass003)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_003");
            entity.Property(e => e.Pass004)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_004");
            entity.Property(e => e.Pass005)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_005");
            entity.Property(e => e.Pass006)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_006");
            entity.Property(e => e.Pass007)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_007");
            entity.Property(e => e.Pass008)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_008");
            entity.Property(e => e.Pass009)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_009");
            entity.Property(e => e.Pass010)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_010");
            entity.Property(e => e.Pass011)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_011");
            entity.Property(e => e.Pass012)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_012");
            entity.Property(e => e.Pass013)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_013");
            entity.Property(e => e.Pass014)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_014");
            entity.Property(e => e.Pass015)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_015");
            entity.Property(e => e.Pass016)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_016");
            entity.Property(e => e.Pass017)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_017");
            entity.Property(e => e.Pass018)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_018");
            entity.Property(e => e.Pass019)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_019");
            entity.Property(e => e.Pass020)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_020");
            entity.Property(e => e.Pass021)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_021");
            entity.Property(e => e.Pass022)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_022");
            entity.Property(e => e.Pass023)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_023");
            entity.Property(e => e.Pass024)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_024");
            entity.Property(e => e.Pass025)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_025");
            entity.Property(e => e.Pass026)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_026");
            entity.Property(e => e.Pass027)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_027");
            entity.Property(e => e.Pass028)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_028");
            entity.Property(e => e.Pass029)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_029");
            entity.Property(e => e.Pass030)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_030");
            entity.Property(e => e.Pass031)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_031");
            entity.Property(e => e.Pass032)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_032");
            entity.Property(e => e.Pass033)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_033");
            entity.Property(e => e.Pass034)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_034");
            entity.Property(e => e.Pass035)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_035");
            entity.Property(e => e.Pass036)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_036");
            entity.Property(e => e.Pass037)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_037");
            entity.Property(e => e.Pass038)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_038");
            entity.Property(e => e.Pass039)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_039");
            entity.Property(e => e.Pass040)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_040");
            entity.Property(e => e.Pass041)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_041");
            entity.Property(e => e.Pass042)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_042");
            entity.Property(e => e.Pass043)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_043");
            entity.Property(e => e.Pass044)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_044");
            entity.Property(e => e.Pass045)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_045");
            entity.Property(e => e.Pass046)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_046");
            entity.Property(e => e.Pass047)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_047");
            entity.Property(e => e.Pass048)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_048");
            entity.Property(e => e.Pass049)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_049");
            entity.Property(e => e.Pass050)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_050");
            entity.Property(e => e.Pass051)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_051");
            entity.Property(e => e.Pass052)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_052");
            entity.Property(e => e.Pass053)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_053");
            entity.Property(e => e.Pass054)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_054");
            entity.Property(e => e.Pass055)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_055");
            entity.Property(e => e.Pass056)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_056");
            entity.Property(e => e.Pass057)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_057");
            entity.Property(e => e.Pass058)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_058");
            entity.Property(e => e.Pass059)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_059");
            entity.Property(e => e.Pass060)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_060");
            entity.Property(e => e.Pass061)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_061");
            entity.Property(e => e.Pass062)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_062");
            entity.Property(e => e.Pass063)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_063");
            entity.Property(e => e.Pass064)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_064");
            entity.Property(e => e.Pass065)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_065");
            entity.Property(e => e.Pass066)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_066");
            entity.Property(e => e.Pass067)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_067");
            entity.Property(e => e.Pass068)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_068");
            entity.Property(e => e.Pass069)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_069");
            entity.Property(e => e.Pass070)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_070");
            entity.Property(e => e.PassCnt)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_CNT");
            entity.Property(e => e.PassRatio)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("PASS_RATIO");
            entity.Property(e => e.Ratio001)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_001");
            entity.Property(e => e.Ratio002)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_002");
            entity.Property(e => e.Ratio003)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_003");
            entity.Property(e => e.Ratio004)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_004");
            entity.Property(e => e.Ratio005)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_005");
            entity.Property(e => e.Ratio006)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_006");
            entity.Property(e => e.Ratio007)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_007");
            entity.Property(e => e.Ratio008)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_008");
            entity.Property(e => e.Ratio009)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_009");
            entity.Property(e => e.Ratio010)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_010");
            entity.Property(e => e.Ratio011)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_011");
            entity.Property(e => e.Ratio012)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_012");
            entity.Property(e => e.Ratio013)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_013");
            entity.Property(e => e.Ratio014)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_014");
            entity.Property(e => e.Ratio015)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_015");
            entity.Property(e => e.Ratio016)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_016");
            entity.Property(e => e.Ratio017)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_017");
            entity.Property(e => e.Ratio018)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_018");
            entity.Property(e => e.Ratio019)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_019");
            entity.Property(e => e.Ratio020)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_020");
            entity.Property(e => e.Ratio021)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_021");
            entity.Property(e => e.Ratio022)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_022");
            entity.Property(e => e.Ratio023)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_023");
            entity.Property(e => e.Ratio024)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_024");
            entity.Property(e => e.Ratio025)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_025");
            entity.Property(e => e.Ratio026)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_026");
            entity.Property(e => e.Ratio027)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_027");
            entity.Property(e => e.Ratio028)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_028");
            entity.Property(e => e.Ratio029)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_029");
            entity.Property(e => e.Ratio030)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_030");
            entity.Property(e => e.Ratio031)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_031");
            entity.Property(e => e.Ratio032)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_032");
            entity.Property(e => e.Ratio033)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_033");
            entity.Property(e => e.Ratio034)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_034");
            entity.Property(e => e.Ratio035)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_035");
            entity.Property(e => e.Ratio036)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_036");
            entity.Property(e => e.Ratio037)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_037");
            entity.Property(e => e.Ratio038)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_038");
            entity.Property(e => e.Ratio039)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_039");
            entity.Property(e => e.Ratio040)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_040");
            entity.Property(e => e.Ratio041)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_041");
            entity.Property(e => e.Ratio042)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_042");
            entity.Property(e => e.Ratio043)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_043");
            entity.Property(e => e.Ratio044)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_044");
            entity.Property(e => e.Ratio045)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_045");
            entity.Property(e => e.Ratio046)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_046");
            entity.Property(e => e.Ratio047)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_047");
            entity.Property(e => e.Ratio048)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_048");
            entity.Property(e => e.Ratio049)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_049");
            entity.Property(e => e.Ratio050)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_050");
            entity.Property(e => e.Ratio051)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_051");
            entity.Property(e => e.Ratio052)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_052");
            entity.Property(e => e.Ratio053)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_053");
            entity.Property(e => e.Ratio054)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_054");
            entity.Property(e => e.Ratio055)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_055");
            entity.Property(e => e.Ratio056)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_056");
            entity.Property(e => e.Ratio057)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_057");
            entity.Property(e => e.Ratio058)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_058");
            entity.Property(e => e.Ratio059)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_059");
            entity.Property(e => e.Ratio060)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_060");
            entity.Property(e => e.Ratio061)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_061");
            entity.Property(e => e.Ratio062)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_062");
            entity.Property(e => e.Ratio063)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_063");
            entity.Property(e => e.Ratio064)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_064");
            entity.Property(e => e.Ratio065)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_065");
            entity.Property(e => e.Ratio066)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_066");
            entity.Property(e => e.Ratio067)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_067");
            entity.Property(e => e.Ratio068)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_068");
            entity.Property(e => e.Ratio069)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_069");
            entity.Property(e => e.Ratio070)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_070");
            entity.Property(e => e.Test001)
                .HasMaxLength(60)
                .HasColumnName("TEST_001");
            entity.Property(e => e.Test002)
                .HasMaxLength(60)
                .HasColumnName("TEST_002");
            entity.Property(e => e.Test003)
                .HasMaxLength(60)
                .HasColumnName("TEST_003");
            entity.Property(e => e.Test004)
                .HasMaxLength(60)
                .HasColumnName("TEST_004");
            entity.Property(e => e.Test005)
                .HasMaxLength(60)
                .HasColumnName("TEST_005");
            entity.Property(e => e.Test006)
                .HasMaxLength(60)
                .HasColumnName("TEST_006");
            entity.Property(e => e.Test007)
                .HasMaxLength(60)
                .HasColumnName("TEST_007");
            entity.Property(e => e.Test008)
                .HasMaxLength(60)
                .HasColumnName("TEST_008");
            entity.Property(e => e.Test009)
                .HasMaxLength(60)
                .HasColumnName("TEST_009");
            entity.Property(e => e.Test010)
                .HasMaxLength(60)
                .HasColumnName("TEST_010");
            entity.Property(e => e.Test011)
                .HasMaxLength(60)
                .HasColumnName("TEST_011");
            entity.Property(e => e.Test012)
                .HasMaxLength(60)
                .HasColumnName("TEST_012");
            entity.Property(e => e.Test013)
                .HasMaxLength(60)
                .HasColumnName("TEST_013");
            entity.Property(e => e.Test014)
                .HasMaxLength(60)
                .HasColumnName("TEST_014");
            entity.Property(e => e.Test015)
                .HasMaxLength(60)
                .HasColumnName("TEST_015");
            entity.Property(e => e.Test016)
                .HasMaxLength(60)
                .HasColumnName("TEST_016");
            entity.Property(e => e.Test017)
                .HasMaxLength(60)
                .HasColumnName("TEST_017");
            entity.Property(e => e.Test018)
                .HasMaxLength(60)
                .HasColumnName("TEST_018");
            entity.Property(e => e.Test019)
                .HasMaxLength(60)
                .HasColumnName("TEST_019");
            entity.Property(e => e.Test020)
                .HasMaxLength(60)
                .HasColumnName("TEST_020");
            entity.Property(e => e.Test021)
                .HasMaxLength(60)
                .HasColumnName("TEST_021");
            entity.Property(e => e.Test022)
                .HasMaxLength(60)
                .HasColumnName("TEST_022");
            entity.Property(e => e.Test023)
                .HasMaxLength(60)
                .HasColumnName("TEST_023");
            entity.Property(e => e.Test024)
                .HasMaxLength(60)
                .HasColumnName("TEST_024");
            entity.Property(e => e.Test025)
                .HasMaxLength(60)
                .HasColumnName("TEST_025");
            entity.Property(e => e.Test026)
                .HasMaxLength(60)
                .HasColumnName("TEST_026");
            entity.Property(e => e.Test027)
                .HasMaxLength(60)
                .HasColumnName("TEST_027");
            entity.Property(e => e.Test028)
                .HasMaxLength(60)
                .HasColumnName("TEST_028");
            entity.Property(e => e.Test029)
                .HasMaxLength(60)
                .HasColumnName("TEST_029");
            entity.Property(e => e.Test030)
                .HasMaxLength(60)
                .HasColumnName("TEST_030");
            entity.Property(e => e.Test031)
                .HasMaxLength(60)
                .HasColumnName("TEST_031");
            entity.Property(e => e.Test032)
                .HasMaxLength(60)
                .HasColumnName("TEST_032");
            entity.Property(e => e.Test033)
                .HasMaxLength(60)
                .HasColumnName("TEST_033");
            entity.Property(e => e.Test034)
                .HasMaxLength(60)
                .HasColumnName("TEST_034");
            entity.Property(e => e.Test035)
                .HasMaxLength(60)
                .HasColumnName("TEST_035");
            entity.Property(e => e.Test036)
                .HasMaxLength(60)
                .HasColumnName("TEST_036");
            entity.Property(e => e.Test037)
                .HasMaxLength(60)
                .HasColumnName("TEST_037");
            entity.Property(e => e.Test038)
                .HasMaxLength(60)
                .HasColumnName("TEST_038");
            entity.Property(e => e.Test039)
                .HasMaxLength(60)
                .HasColumnName("TEST_039");
            entity.Property(e => e.Test040)
                .HasMaxLength(60)
                .HasColumnName("TEST_040");
            entity.Property(e => e.Test041)
                .HasMaxLength(60)
                .HasColumnName("TEST_041");
            entity.Property(e => e.Test042)
                .HasMaxLength(60)
                .HasColumnName("TEST_042");
            entity.Property(e => e.Test043)
                .HasMaxLength(60)
                .HasColumnName("TEST_043");
            entity.Property(e => e.Test044)
                .HasMaxLength(60)
                .HasColumnName("TEST_044");
            entity.Property(e => e.Test045)
                .HasMaxLength(60)
                .HasColumnName("TEST_045");
            entity.Property(e => e.Test046)
                .HasMaxLength(60)
                .HasColumnName("TEST_046");
            entity.Property(e => e.Test047)
                .HasMaxLength(60)
                .HasColumnName("TEST_047");
            entity.Property(e => e.Test048)
                .HasMaxLength(60)
                .HasColumnName("TEST_048");
            entity.Property(e => e.Test049)
                .HasMaxLength(60)
                .HasColumnName("TEST_049");
            entity.Property(e => e.Test050)
                .HasMaxLength(60)
                .HasColumnName("TEST_050");
            entity.Property(e => e.Test051)
                .HasMaxLength(60)
                .HasColumnName("TEST_051");
            entity.Property(e => e.Test052)
                .HasMaxLength(60)
                .HasColumnName("TEST_052");
            entity.Property(e => e.Test053)
                .HasMaxLength(60)
                .HasColumnName("TEST_053");
            entity.Property(e => e.Test054)
                .HasMaxLength(60)
                .HasColumnName("TEST_054");
            entity.Property(e => e.Test055)
                .HasMaxLength(60)
                .HasColumnName("TEST_055");
            entity.Property(e => e.Test056)
                .HasMaxLength(60)
                .HasColumnName("TEST_056");
            entity.Property(e => e.Test057)
                .HasMaxLength(60)
                .HasColumnName("TEST_057");
            entity.Property(e => e.Test058)
                .HasMaxLength(60)
                .HasColumnName("TEST_058");
            entity.Property(e => e.Test059)
                .HasMaxLength(60)
                .HasColumnName("TEST_059");
            entity.Property(e => e.Test060)
                .HasMaxLength(60)
                .HasColumnName("TEST_060");
            entity.Property(e => e.Test061)
                .HasMaxLength(60)
                .HasColumnName("TEST_061");
            entity.Property(e => e.Test062)
                .HasMaxLength(60)
                .HasColumnName("TEST_062");
            entity.Property(e => e.Test063)
                .HasMaxLength(60)
                .HasColumnName("TEST_063");
            entity.Property(e => e.Test064)
                .HasMaxLength(60)
                .HasColumnName("TEST_064");
            entity.Property(e => e.Test065)
                .HasMaxLength(60)
                .HasColumnName("TEST_065");
            entity.Property(e => e.Test066)
                .HasMaxLength(60)
                .HasColumnName("TEST_066");
            entity.Property(e => e.Test067)
                .HasMaxLength(60)
                .HasColumnName("TEST_067");
            entity.Property(e => e.Test068)
                .HasMaxLength(60)
                .HasColumnName("TEST_068");
            entity.Property(e => e.Test069)
                .HasMaxLength(60)
                .HasColumnName("TEST_069");
            entity.Property(e => e.Test070)
                .HasMaxLength(60)
                .HasColumnName("TEST_070");
            entity.Property(e => e.TestNo001)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_001");
            entity.Property(e => e.TestNo002)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_002");
            entity.Property(e => e.TestNo003)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_003");
            entity.Property(e => e.TestNo004)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_004");
            entity.Property(e => e.TestNo005)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_005");
            entity.Property(e => e.TestNo006)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_006");
            entity.Property(e => e.TestNo007)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_007");
            entity.Property(e => e.TestNo008)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_008");
            entity.Property(e => e.TestNo009)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_009");
            entity.Property(e => e.TestNo010)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_010");
            entity.Property(e => e.TestNo011)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_011");
            entity.Property(e => e.TestNo012)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_012");
            entity.Property(e => e.TestNo013)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_013");
            entity.Property(e => e.TestNo014)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_014");
            entity.Property(e => e.TestNo015)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_015");
            entity.Property(e => e.TestNo016)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_016");
            entity.Property(e => e.TestNo017)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_017");
            entity.Property(e => e.TestNo018)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_018");
            entity.Property(e => e.TestNo019)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_019");
            entity.Property(e => e.TestNo020)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_020");
            entity.Property(e => e.TestNo021)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_021");
            entity.Property(e => e.TestNo022)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_022");
            entity.Property(e => e.TestNo023)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_023");
            entity.Property(e => e.TestNo024)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_024");
            entity.Property(e => e.TestNo025)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_025");
            entity.Property(e => e.TestNo026)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_026");
            entity.Property(e => e.TestNo027)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_027");
            entity.Property(e => e.TestNo028)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_028");
            entity.Property(e => e.TestNo029)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_029");
            entity.Property(e => e.TestNo030)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_030");
            entity.Property(e => e.TestNo031)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_031");
            entity.Property(e => e.TestNo032)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_032");
            entity.Property(e => e.TestNo033)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_033");
            entity.Property(e => e.TestNo034)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_034");
            entity.Property(e => e.TestNo035)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_035");
            entity.Property(e => e.TestNo036)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_036");
            entity.Property(e => e.TestNo037)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_037");
            entity.Property(e => e.TestNo038)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_038");
            entity.Property(e => e.TestNo039)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_039");
            entity.Property(e => e.TestNo040)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_040");
            entity.Property(e => e.TestNo041)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_041");
            entity.Property(e => e.TestNo042)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_042");
            entity.Property(e => e.TestNo043)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_043");
            entity.Property(e => e.TestNo044)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_044");
            entity.Property(e => e.TestNo045)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_045");
            entity.Property(e => e.TestNo046)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_046");
            entity.Property(e => e.TestNo047)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_047");
            entity.Property(e => e.TestNo048)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_048");
            entity.Property(e => e.TestNo049)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_049");
            entity.Property(e => e.TestNo050)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_050");
            entity.Property(e => e.TestNo051)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_051");
            entity.Property(e => e.TestNo052)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_052");
            entity.Property(e => e.TestNo053)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_053");
            entity.Property(e => e.TestNo054)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_054");
            entity.Property(e => e.TestNo055)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_055");
            entity.Property(e => e.TestNo056)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_056");
            entity.Property(e => e.TestNo057)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_057");
            entity.Property(e => e.TestNo058)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_058");
            entity.Property(e => e.TestNo059)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_059");
            entity.Property(e => e.TestNo060)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_060");
            entity.Property(e => e.TestNo061)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_061");
            entity.Property(e => e.TestNo062)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_062");
            entity.Property(e => e.TestNo063)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_063");
            entity.Property(e => e.TestNo064)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_064");
            entity.Property(e => e.TestNo065)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_065");
            entity.Property(e => e.TestNo066)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_066");
            entity.Property(e => e.TestNo067)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_067");
            entity.Property(e => e.TestNo068)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_068");
            entity.Property(e => e.TestNo069)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_069");
            entity.Property(e => e.TestNo070)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_070");
            entity.Property(e => e.VerChk)
                .HasMaxLength(1)
                .HasColumnName("VER_CHK");
        });

        modelBuilder.Entity<TCellSum>(entity =>
        {
            entity.HasKey(e => new { e.Loc, e.CellNo, e.ResultDt }).HasName("T_CELL_SUM_PK");

            entity.ToTable("T_CELL_SUM");

            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasColumnType("DATE")
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.CellNm)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CELL_NM");
            entity.Property(e => e.FailCnt)
                .HasPrecision(5)
                .HasColumnName("FAIL_CNT");
            entity.Property(e => e.FailCont)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("FAIL_CONT");
            entity.Property(e => e.PassCnt)
                .HasPrecision(5)
                .HasColumnName("PASS_CNT");
            entity.Property(e => e.PassRatio)
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("PASS_RATIO");
        });

        modelBuilder.Entity<TComboSum>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt }).HasName("T_COMBO_SUM_PK");

            entity.ToTable("T_COMBO_SUM");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.CellNm)
                .HasMaxLength(50)
                .HasColumnName("CELL_NM");
            entity.Property(e => e.Fail001)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_001");
            entity.Property(e => e.Fail002)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_002");
            entity.Property(e => e.Fail003)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_003");
            entity.Property(e => e.Fail004)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_004");
            entity.Property(e => e.FailCnt)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_CNT");
            entity.Property(e => e.Fcnt001)
                .HasMaxLength(1)
                .HasColumnName("FCNT_001");
            entity.Property(e => e.Fcnt002)
                .HasMaxLength(1)
                .HasColumnName("FCNT_002");
            entity.Property(e => e.Fcnt003)
                .HasMaxLength(1)
                .HasColumnName("FCNT_003");
            entity.Property(e => e.Fcnt004)
                .HasMaxLength(1)
                .HasColumnName("FCNT_004");
            entity.Property(e => e.Pass001)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_001");
            entity.Property(e => e.Pass002)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_002");
            entity.Property(e => e.Pass003)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_003");
            entity.Property(e => e.Pass004)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_004");
            entity.Property(e => e.PassCnt)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_CNT");
            entity.Property(e => e.PassRatio)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("PASS_RATIO");
            entity.Property(e => e.Ratio001)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_001");
            entity.Property(e => e.Ratio002)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_002");
            entity.Property(e => e.Ratio003)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_003");
            entity.Property(e => e.Ratio004)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_004");
            entity.Property(e => e.Test001)
                .HasMaxLength(60)
                .HasColumnName("TEST_001");
            entity.Property(e => e.Test002)
                .HasMaxLength(60)
                .HasColumnName("TEST_002");
            entity.Property(e => e.Test003)
                .HasMaxLength(60)
                .HasColumnName("TEST_003");
            entity.Property(e => e.Test004)
                .HasMaxLength(60)
                .HasColumnName("TEST_004");
            entity.Property(e => e.TestNo001)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_001");
            entity.Property(e => e.TestNo002)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_002");
            entity.Property(e => e.TestNo003)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_003");
            entity.Property(e => e.TestNo004)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_004");
            entity.Property(e => e.VerChk)
                .HasMaxLength(1)
                .HasColumnName("VER_CHK");
        });

        modelBuilder.Entity<TEchkResult>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.FileName2, e.FileVer2, e.ResultCd, e.SerialNo, e.StrTime, e.FinTime }).HasName("T_ECHK_RESULT_PK");

            entity.ToTable("T_ECHK_RESULT");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.SerialNo)
                .HasMaxLength(30)
                .HasColumnName("SERIAL_NO");
            entity.Property(e => e.StrTime)
                .HasMaxLength(8)
                .HasColumnName("STR_TIME");
            entity.Property(e => e.FinTime)
                .HasMaxLength(10)
                .HasColumnName("FIN_TIME");
            entity.Property(e => e.ChkCell)
                .HasMaxLength(15)
                .HasColumnName("CHK_CELL");
            entity.Property(e => e.ChkGrpNo)
                .HasMaxLength(10)
                .HasColumnName("CHK_GRP_NO");
            entity.Property(e => e.ChkModel)
                .HasMaxLength(10)
                .HasColumnName("CHK_MODEL");
            entity.Property(e => e.ChkPcNo)
                .HasMaxLength(30)
                .HasColumnName("CHK_PC_NO");
            entity.Property(e => e.CntFlg)
                .HasMaxLength(20)
                .HasColumnName("CNT_FLG");
            entity.Property(e => e.DataInfo)
                .HasMaxLength(20)
                .HasColumnName("DATA_INFO");
            entity.Property(e => e.Dest)
                .HasMaxLength(20)
                .HasColumnName("DEST");
            entity.Property(e => e.EtcInfo01)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_01");
            entity.Property(e => e.EtcInfo02)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_02");
            entity.Property(e => e.EtcInfo03)
                .HasMaxLength(30)
                .HasColumnName("ETC_INFO_03");
            entity.Property(e => e.FailTestIdx)
                .HasPrecision(3)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_TEST_IDX");
            entity.Property(e => e.FailTestNo)
                .HasMaxLength(50)
                .HasColumnName("FAIL_TEST_NO");
            entity.Property(e => e.NotCndFlg)
                .HasMaxLength(20)
                .HasColumnName("NOT_CND_FLG");
            entity.Property(e => e.OrdNo)
                .HasMaxLength(20)
                .HasColumnName("ORD_NO");
            entity.Property(e => e.PassFail)
                .HasMaxLength(10)
                .HasColumnName("PASS_FAIL");
            entity.Property(e => e.PreFinTime)
                .HasMaxLength(10)
                .HasColumnName("PRE_FIN_TIME");
            entity.Property(e => e.ProcessTime)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(5,3)")
                .HasColumnName("PROCESS_TIME");
            entity.Property(e => e.RomVer)
                .HasMaxLength(10)
                .HasColumnName("ROM_VER");
            entity.Property(e => e.SerialUsb)
                .HasMaxLength(20)
                .HasColumnName("SERIAL_USB");
            entity.Property(e => e.SupInfo)
                .HasMaxLength(20)
                .HasColumnName("SUP_INFO");
            entity.Property(e => e.Val001)
                .HasMaxLength(20)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(20)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(20)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(20)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(20)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(20)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(20)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(20)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(20)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(20)
                .HasColumnName("VAL_010");
            entity.Property(e => e.Val011)
                .HasMaxLength(20)
                .HasColumnName("VAL_011");
            entity.Property(e => e.Val012)
                .HasMaxLength(20)
                .HasColumnName("VAL_012");
            entity.Property(e => e.Val013)
                .HasMaxLength(20)
                .HasColumnName("VAL_013");
            entity.Property(e => e.Val014)
                .HasMaxLength(20)
                .HasColumnName("VAL_014");
            entity.Property(e => e.Val015)
                .HasMaxLength(20)
                .HasColumnName("VAL_015");
            entity.Property(e => e.Val016)
                .HasMaxLength(20)
                .HasColumnName("VAL_016");
            entity.Property(e => e.Val017)
                .HasMaxLength(20)
                .HasColumnName("VAL_017");
            entity.Property(e => e.Val018)
                .HasMaxLength(20)
                .HasColumnName("VAL_018");
            entity.Property(e => e.Val019)
                .HasMaxLength(20)
                .HasColumnName("VAL_019");
            entity.Property(e => e.Val020)
                .HasMaxLength(20)
                .HasColumnName("VAL_020");
            entity.Property(e => e.Val021)
                .HasMaxLength(20)
                .HasColumnName("VAL_021");
            entity.Property(e => e.Val022)
                .HasMaxLength(20)
                .HasColumnName("VAL_022");
            entity.Property(e => e.Val023)
                .HasMaxLength(20)
                .HasColumnName("VAL_023");
            entity.Property(e => e.Val024)
                .HasMaxLength(20)
                .HasColumnName("VAL_024");
            entity.Property(e => e.Val025)
                .HasMaxLength(20)
                .HasColumnName("VAL_025");
            entity.Property(e => e.Val026)
                .HasMaxLength(20)
                .HasColumnName("VAL_026");
            entity.Property(e => e.Val027)
                .HasMaxLength(20)
                .HasColumnName("VAL_027");
            entity.Property(e => e.Val028)
                .HasMaxLength(20)
                .HasColumnName("VAL_028");
            entity.Property(e => e.Val029)
                .HasMaxLength(20)
                .HasColumnName("VAL_029");
            entity.Property(e => e.Val030)
                .HasMaxLength(20)
                .HasColumnName("VAL_030");
            entity.Property(e => e.Val031)
                .HasMaxLength(20)
                .HasColumnName("VAL_031");
            entity.Property(e => e.Val032)
                .HasMaxLength(20)
                .HasColumnName("VAL_032");
            entity.Property(e => e.Val033)
                .HasMaxLength(20)
                .HasColumnName("VAL_033");
            entity.Property(e => e.Val034)
                .HasMaxLength(20)
                .HasColumnName("VAL_034");
            entity.Property(e => e.Val035)
                .HasMaxLength(20)
                .HasColumnName("VAL_035");
            entity.Property(e => e.Val036)
                .HasMaxLength(20)
                .HasColumnName("VAL_036");
            entity.Property(e => e.Val037)
                .HasMaxLength(20)
                .HasColumnName("VAL_037");
            entity.Property(e => e.Val038)
                .HasMaxLength(20)
                .HasColumnName("VAL_038");
            entity.Property(e => e.Val039)
                .HasMaxLength(20)
                .HasColumnName("VAL_039");
            entity.Property(e => e.Val040)
                .HasMaxLength(20)
                .HasColumnName("VAL_040");
        });

        modelBuilder.Entity<TEchkSetD>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.FileName2, e.FileVer2, e.ResultCd }).HasName("T_ECHK_SET_D_PK");

            entity.ToTable("T_ECHK_SET_D");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.Val001)
                .HasMaxLength(50)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(50)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(50)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(50)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(50)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(50)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(50)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(50)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(50)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(50)
                .HasColumnName("VAL_010");
            entity.Property(e => e.Val011)
                .HasMaxLength(50)
                .HasColumnName("VAL_011");
            entity.Property(e => e.Val012)
                .HasMaxLength(50)
                .HasColumnName("VAL_012");
            entity.Property(e => e.Val013)
                .HasMaxLength(50)
                .HasColumnName("VAL_013");
            entity.Property(e => e.Val014)
                .HasMaxLength(50)
                .HasColumnName("VAL_014");
            entity.Property(e => e.Val015)
                .HasMaxLength(50)
                .HasColumnName("VAL_015");
            entity.Property(e => e.Val016)
                .HasMaxLength(50)
                .HasColumnName("VAL_016");
            entity.Property(e => e.Val017)
                .HasMaxLength(50)
                .HasColumnName("VAL_017");
            entity.Property(e => e.Val018)
                .HasMaxLength(50)
                .HasColumnName("VAL_018");
            entity.Property(e => e.Val019)
                .HasMaxLength(50)
                .HasColumnName("VAL_019");
            entity.Property(e => e.Val020)
                .HasMaxLength(50)
                .HasColumnName("VAL_020");
            entity.Property(e => e.Val021)
                .HasMaxLength(50)
                .HasColumnName("VAL_021");
            entity.Property(e => e.Val022)
                .HasMaxLength(50)
                .HasColumnName("VAL_022");
            entity.Property(e => e.Val023)
                .HasMaxLength(50)
                .HasColumnName("VAL_023");
            entity.Property(e => e.Val024)
                .HasMaxLength(50)
                .HasColumnName("VAL_024");
            entity.Property(e => e.Val025)
                .HasMaxLength(50)
                .HasColumnName("VAL_025");
            entity.Property(e => e.Val026)
                .HasMaxLength(50)
                .HasColumnName("VAL_026");
            entity.Property(e => e.Val027)
                .HasMaxLength(50)
                .HasColumnName("VAL_027");
            entity.Property(e => e.Val028)
                .HasMaxLength(50)
                .HasColumnName("VAL_028");
            entity.Property(e => e.Val029)
                .HasMaxLength(50)
                .HasColumnName("VAL_029");
            entity.Property(e => e.Val030)
                .HasMaxLength(50)
                .HasColumnName("VAL_030");
            entity.Property(e => e.Val031)
                .HasMaxLength(50)
                .HasColumnName("VAL_031");
            entity.Property(e => e.Val032)
                .HasMaxLength(50)
                .HasColumnName("VAL_032");
            entity.Property(e => e.Val033)
                .HasMaxLength(50)
                .HasColumnName("VAL_033");
            entity.Property(e => e.Val034)
                .HasMaxLength(50)
                .HasColumnName("VAL_034");
            entity.Property(e => e.Val035)
                .HasMaxLength(50)
                .HasColumnName("VAL_035");
            entity.Property(e => e.Val036)
                .HasMaxLength(50)
                .HasColumnName("VAL_036");
            entity.Property(e => e.Val037)
                .HasMaxLength(50)
                .HasColumnName("VAL_037");
            entity.Property(e => e.Val038)
                .HasMaxLength(50)
                .HasColumnName("VAL_038");
            entity.Property(e => e.Val039)
                .HasMaxLength(50)
                .HasColumnName("VAL_039");
            entity.Property(e => e.Val040)
                .HasMaxLength(50)
                .HasColumnName("VAL_040");
        });

        modelBuilder.Entity<TEchkSetH>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.FileName2, e.FileVer2, e.ResultCd }).HasName("T_ECHK_SET_H_PK");

            entity.ToTable("T_ECHK_SET_H");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.PgName2)
                .HasMaxLength(50)
                .HasColumnName("PG_NAME2");
            entity.Property(e => e.PgName3)
                .HasMaxLength(50)
                .HasColumnName("PG_NAME3");
            entity.Property(e => e.PgVer2)
                .HasMaxLength(50)
                .HasColumnName("PG_VER2");
            entity.Property(e => e.PgVer3)
                .HasMaxLength(50)
                .HasColumnName("PG_VER3");
            entity.Property(e => e.SetData1)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA1");
            entity.Property(e => e.VerChk)
                .HasMaxLength(1)
                .HasColumnName("VER_CHK");
        });

        modelBuilder.Entity<TFchkResult>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.FileName2, e.FileVer2, e.ResultCd, e.SerialNo, e.StrTime, e.FinTime }).HasName("T_FCHK_RESULT_PK");

            entity.ToTable("T_FCHK_RESULT");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.SerialNo)
                .HasMaxLength(30)
                .HasColumnName("SERIAL_NO");
            entity.Property(e => e.StrTime)
                .HasMaxLength(8)
                .HasColumnName("STR_TIME");
            entity.Property(e => e.FinTime)
                .HasMaxLength(10)
                .HasColumnName("FIN_TIME");
            entity.Property(e => e.ChkCell)
                .HasMaxLength(15)
                .HasColumnName("CHK_CELL");
            entity.Property(e => e.ChkGrpNo)
                .HasMaxLength(10)
                .HasColumnName("CHK_GRP_NO");
            entity.Property(e => e.ChkModel)
                .HasMaxLength(10)
                .HasColumnName("CHK_MODEL");
            entity.Property(e => e.ChkPcNo)
                .HasMaxLength(30)
                .HasColumnName("CHK_PC_NO");
            entity.Property(e => e.CntFlg)
                .HasMaxLength(20)
                .HasColumnName("CNT_FLG");
            entity.Property(e => e.DataInfo)
                .HasMaxLength(20)
                .HasColumnName("DATA_INFO");
            entity.Property(e => e.Dest)
                .HasMaxLength(20)
                .HasColumnName("DEST");
            entity.Property(e => e.EtcInfo01)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_01");
            entity.Property(e => e.EtcInfo02)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_02");
            entity.Property(e => e.EtcInfo03)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_03");
            entity.Property(e => e.FailTestIdx)
                .HasPrecision(3)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_TEST_IDX");
            entity.Property(e => e.FailTestNo)
                .HasMaxLength(50)
                .HasColumnName("FAIL_TEST_NO");
            entity.Property(e => e.NotCndFlg)
                .HasMaxLength(20)
                .HasColumnName("NOT_CND_FLG");
            entity.Property(e => e.OrdNo)
                .HasMaxLength(20)
                .HasColumnName("ORD_NO");
            entity.Property(e => e.PassFail)
                .HasMaxLength(10)
                .HasColumnName("PASS_FAIL");
            entity.Property(e => e.PreFinTime)
                .HasMaxLength(10)
                .HasColumnName("PRE_FIN_TIME");
            entity.Property(e => e.ProcessTime)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(7,3)")
                .HasColumnName("PROCESS_TIME");
            entity.Property(e => e.RomVer)
                .HasMaxLength(10)
                .HasColumnName("ROM_VER");
            entity.Property(e => e.SerialUsb)
                .HasMaxLength(20)
                .HasColumnName("SERIAL_USB");
            entity.Property(e => e.SupInfo)
                .HasMaxLength(20)
                .HasColumnName("SUP_INFO");
            entity.Property(e => e.Val001)
                .HasMaxLength(20)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(20)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(20)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(20)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(20)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(20)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(20)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(20)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(20)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(20)
                .HasColumnName("VAL_010");
            entity.Property(e => e.Val011)
                .HasMaxLength(20)
                .HasColumnName("VAL_011");
            entity.Property(e => e.Val012)
                .HasMaxLength(20)
                .HasColumnName("VAL_012");
            entity.Property(e => e.Val013)
                .HasMaxLength(20)
                .HasColumnName("VAL_013");
            entity.Property(e => e.Val014)
                .HasMaxLength(20)
                .HasColumnName("VAL_014");
            entity.Property(e => e.Val015)
                .HasMaxLength(20)
                .HasColumnName("VAL_015");
            entity.Property(e => e.Val016)
                .HasMaxLength(20)
                .HasColumnName("VAL_016");
            entity.Property(e => e.Val017)
                .HasMaxLength(20)
                .HasColumnName("VAL_017");
            entity.Property(e => e.Val018)
                .HasMaxLength(20)
                .HasColumnName("VAL_018");
            entity.Property(e => e.Val019)
                .HasMaxLength(20)
                .HasColumnName("VAL_019");
            entity.Property(e => e.Val020)
                .HasMaxLength(20)
                .HasColumnName("VAL_020");
            entity.Property(e => e.Val021)
                .HasMaxLength(20)
                .HasColumnName("VAL_021");
            entity.Property(e => e.Val022)
                .HasMaxLength(20)
                .HasColumnName("VAL_022");
            entity.Property(e => e.Val023)
                .HasMaxLength(20)
                .HasColumnName("VAL_023");
            entity.Property(e => e.Val024)
                .HasMaxLength(20)
                .HasColumnName("VAL_024");
            entity.Property(e => e.Val025)
                .HasMaxLength(20)
                .HasColumnName("VAL_025");
            entity.Property(e => e.Val026)
                .HasMaxLength(20)
                .HasColumnName("VAL_026");
            entity.Property(e => e.Val027)
                .HasMaxLength(20)
                .HasColumnName("VAL_027");
            entity.Property(e => e.Val028)
                .HasMaxLength(20)
                .HasColumnName("VAL_028");
            entity.Property(e => e.Val029)
                .HasMaxLength(20)
                .HasColumnName("VAL_029");
            entity.Property(e => e.Val030)
                .HasMaxLength(20)
                .HasColumnName("VAL_030");
            entity.Property(e => e.Val031)
                .HasMaxLength(20)
                .HasColumnName("VAL_031");
            entity.Property(e => e.Val032)
                .HasMaxLength(20)
                .HasColumnName("VAL_032");
            entity.Property(e => e.Val033)
                .HasMaxLength(20)
                .HasColumnName("VAL_033");
            entity.Property(e => e.Val034)
                .HasMaxLength(20)
                .HasColumnName("VAL_034");
            entity.Property(e => e.Val035)
                .HasMaxLength(20)
                .HasColumnName("VAL_035");
            entity.Property(e => e.Val036)
                .HasMaxLength(20)
                .HasColumnName("VAL_036");
            entity.Property(e => e.Val037)
                .HasMaxLength(20)
                .HasColumnName("VAL_037");
            entity.Property(e => e.Val038)
                .HasMaxLength(20)
                .HasColumnName("VAL_038");
            entity.Property(e => e.Val039)
                .HasMaxLength(20)
                .HasColumnName("VAL_039");
            entity.Property(e => e.Val040)
                .HasMaxLength(20)
                .HasColumnName("VAL_040");
        });

        modelBuilder.Entity<TFchkSetD>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.FileName2, e.FileVer2, e.ResultCd }).HasName("T_FCHK_SET_D_PK");

            entity.ToTable("T_FCHK_SET_D");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.Val001)
                .HasMaxLength(60)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(60)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(60)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(60)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(60)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(60)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(60)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(60)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(60)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(60)
                .HasColumnName("VAL_010");
            entity.Property(e => e.Val011)
                .HasMaxLength(60)
                .HasColumnName("VAL_011");
            entity.Property(e => e.Val012)
                .HasMaxLength(60)
                .HasColumnName("VAL_012");
            entity.Property(e => e.Val013)
                .HasMaxLength(60)
                .HasColumnName("VAL_013");
            entity.Property(e => e.Val014)
                .HasMaxLength(60)
                .HasColumnName("VAL_014");
            entity.Property(e => e.Val015)
                .HasMaxLength(60)
                .HasColumnName("VAL_015");
            entity.Property(e => e.Val016)
                .HasMaxLength(60)
                .HasColumnName("VAL_016");
            entity.Property(e => e.Val017)
                .HasMaxLength(60)
                .HasColumnName("VAL_017");
            entity.Property(e => e.Val018)
                .HasMaxLength(60)
                .HasColumnName("VAL_018");
            entity.Property(e => e.Val019)
                .HasMaxLength(60)
                .HasColumnName("VAL_019");
            entity.Property(e => e.Val020)
                .HasMaxLength(60)
                .HasColumnName("VAL_020");
            entity.Property(e => e.Val021)
                .HasMaxLength(60)
                .HasColumnName("VAL_021");
            entity.Property(e => e.Val022)
                .HasMaxLength(60)
                .HasColumnName("VAL_022");
            entity.Property(e => e.Val023)
                .HasMaxLength(60)
                .HasColumnName("VAL_023");
            entity.Property(e => e.Val024)
                .HasMaxLength(60)
                .HasColumnName("VAL_024");
            entity.Property(e => e.Val025)
                .HasMaxLength(60)
                .HasColumnName("VAL_025");
            entity.Property(e => e.Val026)
                .HasMaxLength(60)
                .HasColumnName("VAL_026");
            entity.Property(e => e.Val027)
                .HasMaxLength(60)
                .HasColumnName("VAL_027");
            entity.Property(e => e.Val028)
                .HasMaxLength(60)
                .HasColumnName("VAL_028");
            entity.Property(e => e.Val029)
                .HasMaxLength(60)
                .HasColumnName("VAL_029");
            entity.Property(e => e.Val030)
                .HasMaxLength(60)
                .HasColumnName("VAL_030");
            entity.Property(e => e.Val031)
                .HasMaxLength(60)
                .HasColumnName("VAL_031");
            entity.Property(e => e.Val032)
                .HasMaxLength(60)
                .HasColumnName("VAL_032");
            entity.Property(e => e.Val033)
                .HasMaxLength(60)
                .HasColumnName("VAL_033");
            entity.Property(e => e.Val034)
                .HasMaxLength(60)
                .HasColumnName("VAL_034");
            entity.Property(e => e.Val035)
                .HasMaxLength(60)
                .HasColumnName("VAL_035");
            entity.Property(e => e.Val036)
                .HasMaxLength(60)
                .HasColumnName("VAL_036");
            entity.Property(e => e.Val037)
                .HasMaxLength(60)
                .HasColumnName("VAL_037");
            entity.Property(e => e.Val038)
                .HasMaxLength(60)
                .HasColumnName("VAL_038");
            entity.Property(e => e.Val039)
                .HasMaxLength(60)
                .HasColumnName("VAL_039");
            entity.Property(e => e.Val040)
                .HasMaxLength(60)
                .HasColumnName("VAL_040");
        });

        modelBuilder.Entity<TFchkSetH>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.FileName2, e.FileVer2, e.ResultCd }).HasName("T_FCHK_SET_H_PK");

            entity.ToTable("T_FCHK_SET_H");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.PgName2)
                .HasMaxLength(50)
                .HasColumnName("PG_NAME2");
            entity.Property(e => e.PgName3)
                .HasMaxLength(50)
                .HasColumnName("PG_NAME3");
            entity.Property(e => e.PgVer2)
                .HasMaxLength(50)
                .HasColumnName("PG_VER2");
            entity.Property(e => e.PgVer3)
                .HasMaxLength(50)
                .HasColumnName("PG_VER3");
            entity.Property(e => e.SetData1)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA1");
            entity.Property(e => e.VerChk)
                .HasMaxLength(1)
                .HasColumnName("VER_CHK");
        });

        modelBuilder.Entity<TIdiResult>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.FileName2, e.FileVer2, e.ResultCd, e.SerialNo, e.StrTime, e.FinTime }).HasName("T_IDI_RESULT_PK");

            entity.ToTable("T_IDI_RESULT");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.SerialNo)
                .HasMaxLength(30)
                .HasColumnName("SERIAL_NO");
            entity.Property(e => e.StrTime)
                .HasMaxLength(8)
                .HasColumnName("STR_TIME");
            entity.Property(e => e.FinTime)
                .HasMaxLength(10)
                .HasColumnName("FIN_TIME");
            entity.Property(e => e.ChkCell)
                .HasMaxLength(15)
                .HasColumnName("CHK_CELL");
            entity.Property(e => e.ChkGrpNo)
                .HasMaxLength(10)
                .HasColumnName("CHK_GRP_NO");
            entity.Property(e => e.ChkModel)
                .HasMaxLength(10)
                .HasColumnName("CHK_MODEL");
            entity.Property(e => e.ChkPcNo)
                .HasMaxLength(30)
                .HasColumnName("CHK_PC_NO");
            entity.Property(e => e.CntFlg)
                .HasMaxLength(20)
                .HasColumnName("CNT_FLG");
            entity.Property(e => e.DataInfo)
                .HasMaxLength(20)
                .HasColumnName("DATA_INFO");
            entity.Property(e => e.Dest)
                .HasMaxLength(20)
                .HasColumnName("DEST");
            entity.Property(e => e.EtcInfo01)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_01");
            entity.Property(e => e.EtcInfo02)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_02");
            entity.Property(e => e.EtcInfo03)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_03");
            entity.Property(e => e.FailTestIdx)
                .HasPrecision(3)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_TEST_IDX");
            entity.Property(e => e.FailTestNo)
                .HasMaxLength(50)
                .HasColumnName("FAIL_TEST_NO");
            entity.Property(e => e.NotCndFlg)
                .HasMaxLength(20)
                .HasColumnName("NOT_CND_FLG");
            entity.Property(e => e.OrdNo)
                .HasMaxLength(20)
                .HasColumnName("ORD_NO");
            entity.Property(e => e.PassFail)
                .HasMaxLength(10)
                .HasColumnName("PASS_FAIL");
            entity.Property(e => e.PreFinTime)
                .HasMaxLength(10)
                .HasColumnName("PRE_FIN_TIME");
            entity.Property(e => e.ProcessTime)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(7,3)")
                .HasColumnName("PROCESS_TIME");
            entity.Property(e => e.RomVer)
                .HasMaxLength(10)
                .HasColumnName("ROM_VER");
            entity.Property(e => e.SerialUsb)
                .HasMaxLength(20)
                .HasColumnName("SERIAL_USB");
            entity.Property(e => e.SupInfo)
                .HasMaxLength(20)
                .HasColumnName("SUP_INFO");
            entity.Property(e => e.Val001)
                .HasMaxLength(20)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(20)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(20)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(20)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(20)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(20)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(20)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(20)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(20)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(20)
                .HasColumnName("VAL_010");
            entity.Property(e => e.Val011)
                .HasMaxLength(20)
                .HasColumnName("VAL_011");
            entity.Property(e => e.Val012)
                .HasMaxLength(20)
                .HasColumnName("VAL_012");
            entity.Property(e => e.Val013)
                .HasMaxLength(20)
                .HasColumnName("VAL_013");
            entity.Property(e => e.Val014)
                .HasMaxLength(20)
                .HasColumnName("VAL_014");
            entity.Property(e => e.Val015)
                .HasMaxLength(20)
                .HasColumnName("VAL_015");
            entity.Property(e => e.Val016)
                .HasMaxLength(20)
                .HasColumnName("VAL_016");
            entity.Property(e => e.Val017)
                .HasMaxLength(20)
                .HasColumnName("VAL_017");
            entity.Property(e => e.Val018)
                .HasMaxLength(20)
                .HasColumnName("VAL_018");
            entity.Property(e => e.Val019)
                .HasMaxLength(20)
                .HasColumnName("VAL_019");
            entity.Property(e => e.Val020)
                .HasMaxLength(20)
                .HasColumnName("VAL_020");
            entity.Property(e => e.Val021)
                .HasMaxLength(20)
                .HasColumnName("VAL_021");
            entity.Property(e => e.Val022)
                .HasMaxLength(20)
                .HasColumnName("VAL_022");
            entity.Property(e => e.Val023)
                .HasMaxLength(20)
                .HasColumnName("VAL_023");
            entity.Property(e => e.Val024)
                .HasMaxLength(20)
                .HasColumnName("VAL_024");
            entity.Property(e => e.Val025)
                .HasMaxLength(20)
                .HasColumnName("VAL_025");
            entity.Property(e => e.Val026)
                .HasMaxLength(20)
                .HasColumnName("VAL_026");
            entity.Property(e => e.Val027)
                .HasMaxLength(20)
                .HasColumnName("VAL_027");
            entity.Property(e => e.Val028)
                .HasMaxLength(20)
                .HasColumnName("VAL_028");
            entity.Property(e => e.Val029)
                .HasMaxLength(20)
                .HasColumnName("VAL_029");
            entity.Property(e => e.Val030)
                .HasMaxLength(20)
                .HasColumnName("VAL_030");
            entity.Property(e => e.Val031)
                .HasMaxLength(20)
                .HasColumnName("VAL_031");
            entity.Property(e => e.Val032)
                .HasMaxLength(20)
                .HasColumnName("VAL_032");
            entity.Property(e => e.Val033)
                .HasMaxLength(20)
                .HasColumnName("VAL_033");
            entity.Property(e => e.Val034)
                .HasMaxLength(20)
                .HasColumnName("VAL_034");
            entity.Property(e => e.Val035)
                .HasMaxLength(20)
                .HasColumnName("VAL_035");
            entity.Property(e => e.Val036)
                .HasMaxLength(20)
                .HasColumnName("VAL_036");
            entity.Property(e => e.Val037)
                .HasMaxLength(20)
                .HasColumnName("VAL_037");
            entity.Property(e => e.Val038)
                .HasMaxLength(20)
                .HasColumnName("VAL_038");
            entity.Property(e => e.Val039)
                .HasMaxLength(20)
                .HasColumnName("VAL_039");
            entity.Property(e => e.Val040)
                .HasMaxLength(20)
                .HasColumnName("VAL_040");
            entity.Property(e => e.Val041)
                .HasMaxLength(20)
                .HasColumnName("VAL_041");
            entity.Property(e => e.Val042)
                .HasMaxLength(20)
                .HasColumnName("VAL_042");
            entity.Property(e => e.Val043)
                .HasMaxLength(20)
                .HasColumnName("VAL_043");
            entity.Property(e => e.Val044)
                .HasMaxLength(20)
                .HasColumnName("VAL_044");
            entity.Property(e => e.Val045)
                .HasMaxLength(20)
                .HasColumnName("VAL_045");
            entity.Property(e => e.Val046)
                .HasMaxLength(20)
                .HasColumnName("VAL_046");
            entity.Property(e => e.Val047)
                .HasMaxLength(20)
                .HasColumnName("VAL_047");
            entity.Property(e => e.Val048)
                .HasMaxLength(20)
                .HasColumnName("VAL_048");
            entity.Property(e => e.Val049)
                .HasMaxLength(20)
                .HasColumnName("VAL_049");
            entity.Property(e => e.Val050)
                .HasMaxLength(20)
                .HasColumnName("VAL_050");
            entity.Property(e => e.Val051)
                .HasMaxLength(20)
                .HasColumnName("VAL_051");
            entity.Property(e => e.Val052)
                .HasMaxLength(20)
                .HasColumnName("VAL_052");
            entity.Property(e => e.Val053)
                .HasMaxLength(20)
                .HasColumnName("VAL_053");
            entity.Property(e => e.Val054)
                .HasMaxLength(20)
                .HasColumnName("VAL_054");
            entity.Property(e => e.Val055)
                .HasMaxLength(20)
                .HasColumnName("VAL_055");
            entity.Property(e => e.Val056)
                .HasMaxLength(20)
                .HasColumnName("VAL_056");
            entity.Property(e => e.Val057)
                .HasMaxLength(20)
                .HasColumnName("VAL_057");
            entity.Property(e => e.Val058)
                .HasMaxLength(20)
                .HasColumnName("VAL_058");
            entity.Property(e => e.Val059)
                .HasMaxLength(20)
                .HasColumnName("VAL_059");
            entity.Property(e => e.Val060)
                .HasMaxLength(20)
                .HasColumnName("VAL_060");
            entity.Property(e => e.Val061)
                .HasMaxLength(20)
                .HasColumnName("VAL_061");
            entity.Property(e => e.Val062)
                .HasMaxLength(20)
                .HasColumnName("VAL_062");
            entity.Property(e => e.Val063)
                .HasMaxLength(20)
                .HasColumnName("VAL_063");
            entity.Property(e => e.Val064)
                .HasMaxLength(20)
                .HasColumnName("VAL_064");
            entity.Property(e => e.Val065)
                .HasMaxLength(20)
                .HasColumnName("VAL_065");
            entity.Property(e => e.Val066)
                .HasMaxLength(20)
                .HasColumnName("VAL_066");
            entity.Property(e => e.Val067)
                .HasMaxLength(20)
                .HasColumnName("VAL_067");
            entity.Property(e => e.Val068)
                .HasMaxLength(20)
                .HasColumnName("VAL_068");
            entity.Property(e => e.Val069)
                .HasMaxLength(20)
                .HasColumnName("VAL_069");
            entity.Property(e => e.Val070)
                .HasMaxLength(20)
                .HasColumnName("VAL_070");
            entity.Property(e => e.Val071)
                .HasMaxLength(20)
                .HasColumnName("VAL_071");
            entity.Property(e => e.Val072)
                .HasMaxLength(20)
                .HasColumnName("VAL_072");
            entity.Property(e => e.Val073)
                .HasMaxLength(20)
                .HasColumnName("VAL_073");
            entity.Property(e => e.Val074)
                .HasMaxLength(20)
                .HasColumnName("VAL_074");
            entity.Property(e => e.Val075)
                .HasMaxLength(20)
                .HasColumnName("VAL_075");
            entity.Property(e => e.Val076)
                .HasMaxLength(20)
                .HasColumnName("VAL_076");
            entity.Property(e => e.Val077)
                .HasMaxLength(20)
                .HasColumnName("VAL_077");
            entity.Property(e => e.Val078)
                .HasMaxLength(20)
                .HasColumnName("VAL_078");
            entity.Property(e => e.Val079)
                .HasMaxLength(20)
                .HasColumnName("VAL_079");
            entity.Property(e => e.Val080)
                .HasMaxLength(20)
                .HasColumnName("VAL_080");
            entity.Property(e => e.Val081)
                .HasMaxLength(20)
                .HasColumnName("VAL_081");
            entity.Property(e => e.Val082)
                .HasMaxLength(20)
                .HasColumnName("VAL_082");
            entity.Property(e => e.Val083)
                .HasMaxLength(20)
                .HasColumnName("VAL_083");
            entity.Property(e => e.Val084)
                .HasMaxLength(20)
                .HasColumnName("VAL_084");
            entity.Property(e => e.Val085)
                .HasMaxLength(20)
                .HasColumnName("VAL_085");
            entity.Property(e => e.Val086)
                .HasMaxLength(20)
                .HasColumnName("VAL_086");
            entity.Property(e => e.Val087)
                .HasMaxLength(20)
                .HasColumnName("VAL_087");
            entity.Property(e => e.Val088)
                .HasMaxLength(20)
                .HasColumnName("VAL_088");
            entity.Property(e => e.Val089)
                .HasMaxLength(20)
                .HasColumnName("VAL_089");
            entity.Property(e => e.Val090)
                .HasMaxLength(20)
                .HasColumnName("VAL_090");
            entity.Property(e => e.Val091)
                .HasMaxLength(20)
                .HasColumnName("VAL_091");
            entity.Property(e => e.Val092)
                .HasMaxLength(20)
                .HasColumnName("VAL_092");
            entity.Property(e => e.Val093)
                .HasMaxLength(20)
                .HasColumnName("VAL_093");
            entity.Property(e => e.Val094)
                .HasMaxLength(20)
                .HasColumnName("VAL_094");
            entity.Property(e => e.Val095)
                .HasMaxLength(20)
                .HasColumnName("VAL_095");
            entity.Property(e => e.Val096)
                .HasMaxLength(20)
                .HasColumnName("VAL_096");
            entity.Property(e => e.Val097)
                .HasMaxLength(20)
                .HasColumnName("VAL_097");
            entity.Property(e => e.Val098)
                .HasMaxLength(20)
                .HasColumnName("VAL_098");
            entity.Property(e => e.Val099)
                .HasMaxLength(20)
                .HasColumnName("VAL_099");
            entity.Property(e => e.Val100)
                .HasMaxLength(20)
                .HasColumnName("VAL_100");
            entity.Property(e => e.Val101)
                .HasMaxLength(20)
                .HasColumnName("VAL_101");
            entity.Property(e => e.Val102)
                .HasMaxLength(20)
                .HasColumnName("VAL_102");
            entity.Property(e => e.Val103)
                .HasMaxLength(20)
                .HasColumnName("VAL_103");
            entity.Property(e => e.Val104)
                .HasMaxLength(20)
                .HasColumnName("VAL_104");
            entity.Property(e => e.Val105)
                .HasMaxLength(20)
                .HasColumnName("VAL_105");
            entity.Property(e => e.Val106)
                .HasMaxLength(20)
                .HasColumnName("VAL_106");
            entity.Property(e => e.Val107)
                .HasMaxLength(20)
                .HasColumnName("VAL_107");
            entity.Property(e => e.Val108)
                .HasMaxLength(20)
                .HasColumnName("VAL_108");
            entity.Property(e => e.Val109)
                .HasMaxLength(20)
                .HasColumnName("VAL_109");
            entity.Property(e => e.Val110)
                .HasMaxLength(20)
                .HasColumnName("VAL_110");
            entity.Property(e => e.Val111)
                .HasMaxLength(20)
                .HasColumnName("VAL_111");
            entity.Property(e => e.Val112)
                .HasMaxLength(20)
                .HasColumnName("VAL_112");
            entity.Property(e => e.Val113)
                .HasMaxLength(20)
                .HasColumnName("VAL_113");
            entity.Property(e => e.Val114)
                .HasMaxLength(20)
                .HasColumnName("VAL_114");
            entity.Property(e => e.Val115)
                .HasMaxLength(20)
                .HasColumnName("VAL_115");
            entity.Property(e => e.Val116)
                .HasMaxLength(20)
                .HasColumnName("VAL_116");
            entity.Property(e => e.Val117)
                .HasMaxLength(20)
                .HasColumnName("VAL_117");
            entity.Property(e => e.Val118)
                .HasMaxLength(20)
                .HasColumnName("VAL_118");
            entity.Property(e => e.Val119)
                .HasMaxLength(20)
                .HasColumnName("VAL_119");
            entity.Property(e => e.Val120)
                .HasMaxLength(20)
                .HasColumnName("VAL_120");
            entity.Property(e => e.Val121)
                .HasMaxLength(20)
                .HasColumnName("VAL_121");
            entity.Property(e => e.Val122)
                .HasMaxLength(20)
                .HasColumnName("VAL_122");
            entity.Property(e => e.Val123)
                .HasMaxLength(20)
                .HasColumnName("VAL_123");
            entity.Property(e => e.Val124)
                .HasMaxLength(20)
                .HasColumnName("VAL_124");
            entity.Property(e => e.Val125)
                .HasMaxLength(20)
                .HasColumnName("VAL_125");
            entity.Property(e => e.Val126)
                .HasMaxLength(20)
                .HasColumnName("VAL_126");
            entity.Property(e => e.Val127)
                .HasMaxLength(20)
                .HasColumnName("VAL_127");
            entity.Property(e => e.Val128)
                .HasMaxLength(20)
                .HasColumnName("VAL_128");
            entity.Property(e => e.Val129)
                .HasMaxLength(20)
                .HasColumnName("VAL_129");
            entity.Property(e => e.Val130)
                .HasMaxLength(20)
                .HasColumnName("VAL_130");
            entity.Property(e => e.Val131)
                .HasMaxLength(20)
                .HasColumnName("VAL_131");
            entity.Property(e => e.Val132)
                .HasMaxLength(20)
                .HasColumnName("VAL_132");
            entity.Property(e => e.Val133)
                .HasMaxLength(20)
                .HasColumnName("VAL_133");
            entity.Property(e => e.Val134)
                .HasMaxLength(20)
                .HasColumnName("VAL_134");
            entity.Property(e => e.Val135)
                .HasMaxLength(20)
                .HasColumnName("VAL_135");
            entity.Property(e => e.Val136)
                .HasMaxLength(20)
                .HasColumnName("VAL_136");
            entity.Property(e => e.Val137)
                .HasMaxLength(20)
                .HasColumnName("VAL_137");
            entity.Property(e => e.Val138)
                .HasMaxLength(20)
                .HasColumnName("VAL_138");
            entity.Property(e => e.Val139)
                .HasMaxLength(20)
                .HasColumnName("VAL_139");
            entity.Property(e => e.Val140)
                .HasMaxLength(20)
                .HasColumnName("VAL_140");
            entity.Property(e => e.Val141)
                .HasMaxLength(20)
                .HasColumnName("VAL_141");
            entity.Property(e => e.Val142)
                .HasMaxLength(20)
                .HasColumnName("VAL_142");
            entity.Property(e => e.Val143)
                .HasMaxLength(20)
                .HasColumnName("VAL_143");
            entity.Property(e => e.Val144)
                .HasMaxLength(20)
                .HasColumnName("VAL_144");
            entity.Property(e => e.Val145)
                .HasMaxLength(20)
                .HasColumnName("VAL_145");
            entity.Property(e => e.Val146)
                .HasMaxLength(20)
                .HasColumnName("VAL_146");
            entity.Property(e => e.Val147)
                .HasMaxLength(20)
                .HasColumnName("VAL_147");
            entity.Property(e => e.Val148)
                .HasMaxLength(20)
                .HasColumnName("VAL_148");
            entity.Property(e => e.Val149)
                .HasMaxLength(20)
                .HasColumnName("VAL_149");
            entity.Property(e => e.Val150)
                .HasMaxLength(20)
                .HasColumnName("VAL_150");
            entity.Property(e => e.Val151)
                .HasMaxLength(20)
                .HasColumnName("VAL_151");
            entity.Property(e => e.Val152)
                .HasMaxLength(20)
                .HasColumnName("VAL_152");
            entity.Property(e => e.Val153)
                .HasMaxLength(20)
                .HasColumnName("VAL_153");
            entity.Property(e => e.Val154)
                .HasMaxLength(20)
                .HasColumnName("VAL_154");
            entity.Property(e => e.Val155)
                .HasMaxLength(20)
                .HasColumnName("VAL_155");
            entity.Property(e => e.Val156)
                .HasMaxLength(20)
                .HasColumnName("VAL_156");
            entity.Property(e => e.Val157)
                .HasMaxLength(20)
                .HasColumnName("VAL_157");
            entity.Property(e => e.Val158)
                .HasMaxLength(20)
                .HasColumnName("VAL_158");
            entity.Property(e => e.Val159)
                .HasMaxLength(20)
                .HasColumnName("VAL_159");
            entity.Property(e => e.Val160)
                .HasMaxLength(20)
                .HasColumnName("VAL_160");
            entity.Property(e => e.Val161)
                .HasMaxLength(20)
                .HasColumnName("VAL_161");
            entity.Property(e => e.Val162)
                .HasMaxLength(20)
                .HasColumnName("VAL_162");
            entity.Property(e => e.Val163)
                .HasMaxLength(20)
                .HasColumnName("VAL_163");
            entity.Property(e => e.Val164)
                .HasMaxLength(20)
                .HasColumnName("VAL_164");
            entity.Property(e => e.Val165)
                .HasMaxLength(20)
                .HasColumnName("VAL_165");
            entity.Property(e => e.Val166)
                .HasMaxLength(20)
                .HasColumnName("VAL_166");
            entity.Property(e => e.Val167)
                .HasMaxLength(20)
                .HasColumnName("VAL_167");
            entity.Property(e => e.Val168)
                .HasMaxLength(20)
                .HasColumnName("VAL_168");
            entity.Property(e => e.Val169)
                .HasMaxLength(20)
                .HasColumnName("VAL_169");
            entity.Property(e => e.Val170)
                .HasMaxLength(20)
                .HasColumnName("VAL_170");
            entity.Property(e => e.Val171)
                .HasMaxLength(20)
                .HasColumnName("VAL_171");
            entity.Property(e => e.Val172)
                .HasMaxLength(20)
                .HasColumnName("VAL_172");
            entity.Property(e => e.Val173)
                .HasMaxLength(20)
                .HasColumnName("VAL_173");
            entity.Property(e => e.Val174)
                .HasMaxLength(20)
                .HasColumnName("VAL_174");
            entity.Property(e => e.Val175)
                .HasMaxLength(20)
                .HasColumnName("VAL_175");
            entity.Property(e => e.Val176)
                .HasMaxLength(20)
                .HasColumnName("VAL_176");
            entity.Property(e => e.Val177)
                .HasMaxLength(20)
                .HasColumnName("VAL_177");
            entity.Property(e => e.Val178)
                .HasMaxLength(20)
                .HasColumnName("VAL_178");
            entity.Property(e => e.Val179)
                .HasMaxLength(20)
                .HasColumnName("VAL_179");
            entity.Property(e => e.Val180)
                .HasMaxLength(20)
                .HasColumnName("VAL_180");
            entity.Property(e => e.Val181)
                .HasMaxLength(20)
                .HasColumnName("VAL_181");
            entity.Property(e => e.Val182)
                .HasMaxLength(20)
                .HasColumnName("VAL_182");
            entity.Property(e => e.Val183)
                .HasMaxLength(20)
                .HasColumnName("VAL_183");
            entity.Property(e => e.Val184)
                .HasMaxLength(20)
                .HasColumnName("VAL_184");
            entity.Property(e => e.Val185)
                .HasMaxLength(20)
                .HasColumnName("VAL_185");
            entity.Property(e => e.Val186)
                .HasMaxLength(20)
                .HasColumnName("VAL_186");
            entity.Property(e => e.Val187)
                .HasMaxLength(20)
                .HasColumnName("VAL_187");
            entity.Property(e => e.Val188)
                .HasMaxLength(20)
                .HasColumnName("VAL_188");
            entity.Property(e => e.Val189)
                .HasMaxLength(20)
                .HasColumnName("VAL_189");
            entity.Property(e => e.Val190)
                .HasMaxLength(20)
                .HasColumnName("VAL_190");
            entity.Property(e => e.Val191)
                .HasMaxLength(20)
                .HasColumnName("VAL_191");
            entity.Property(e => e.Val192)
                .HasMaxLength(20)
                .HasColumnName("VAL_192");
            entity.Property(e => e.Val193)
                .HasMaxLength(20)
                .HasColumnName("VAL_193");
            entity.Property(e => e.Val194)
                .HasMaxLength(20)
                .HasColumnName("VAL_194");
            entity.Property(e => e.Val195)
                .HasMaxLength(20)
                .HasColumnName("VAL_195");
            entity.Property(e => e.Val196)
                .HasMaxLength(20)
                .HasColumnName("VAL_196");
            entity.Property(e => e.Val197)
                .HasMaxLength(20)
                .HasColumnName("VAL_197");
            entity.Property(e => e.Val198)
                .HasMaxLength(20)
                .HasColumnName("VAL_198");
            entity.Property(e => e.Val199)
                .HasMaxLength(20)
                .HasColumnName("VAL_199");
            entity.Property(e => e.Val200)
                .HasMaxLength(20)
                .HasColumnName("VAL_200");
            entity.Property(e => e.Val201)
                .HasMaxLength(20)
                .HasColumnName("VAL_201");
            entity.Property(e => e.Val202)
                .HasMaxLength(20)
                .HasColumnName("VAL_202");
            entity.Property(e => e.Val203)
                .HasMaxLength(20)
                .HasColumnName("VAL_203");
            entity.Property(e => e.Val204)
                .HasMaxLength(20)
                .HasColumnName("VAL_204");
            entity.Property(e => e.Val205)
                .HasMaxLength(20)
                .HasColumnName("VAL_205");
            entity.Property(e => e.Val206)
                .HasMaxLength(20)
                .HasColumnName("VAL_206");
            entity.Property(e => e.Val207)
                .HasMaxLength(20)
                .HasColumnName("VAL_207");
            entity.Property(e => e.Val208)
                .HasMaxLength(20)
                .HasColumnName("VAL_208");
            entity.Property(e => e.Val209)
                .HasMaxLength(20)
                .HasColumnName("VAL_209");
            entity.Property(e => e.Val210)
                .HasMaxLength(20)
                .HasColumnName("VAL_210");
            entity.Property(e => e.Val211)
                .HasMaxLength(20)
                .HasColumnName("VAL_211");
            entity.Property(e => e.Val212)
                .HasMaxLength(20)
                .HasColumnName("VAL_212");
            entity.Property(e => e.Val213)
                .HasMaxLength(20)
                .HasColumnName("VAL_213");
            entity.Property(e => e.Val214)
                .HasMaxLength(20)
                .HasColumnName("VAL_214");
            entity.Property(e => e.Val215)
                .HasMaxLength(20)
                .HasColumnName("VAL_215");
            entity.Property(e => e.Val216)
                .HasMaxLength(20)
                .HasColumnName("VAL_216");
            entity.Property(e => e.Val217)
                .HasMaxLength(20)
                .HasColumnName("VAL_217");
            entity.Property(e => e.Val218)
                .HasMaxLength(20)
                .HasColumnName("VAL_218");
            entity.Property(e => e.Val219)
                .HasMaxLength(20)
                .HasColumnName("VAL_219");
            entity.Property(e => e.Val220)
                .HasMaxLength(20)
                .HasColumnName("VAL_220");
            entity.Property(e => e.Val221)
                .HasMaxLength(20)
                .HasColumnName("VAL_221");
            entity.Property(e => e.Val222)
                .HasMaxLength(20)
                .HasColumnName("VAL_222");
            entity.Property(e => e.Val223)
                .HasMaxLength(20)
                .HasColumnName("VAL_223");
            entity.Property(e => e.Val224)
                .HasMaxLength(20)
                .HasColumnName("VAL_224");
            entity.Property(e => e.Val225)
                .HasMaxLength(20)
                .HasColumnName("VAL_225");
            entity.Property(e => e.Val226)
                .HasMaxLength(20)
                .HasColumnName("VAL_226");
            entity.Property(e => e.Val227)
                .HasMaxLength(20)
                .HasColumnName("VAL_227");
            entity.Property(e => e.Val228)
                .HasMaxLength(20)
                .HasColumnName("VAL_228");
            entity.Property(e => e.Val229)
                .HasMaxLength(20)
                .HasColumnName("VAL_229");
            entity.Property(e => e.Val230)
                .HasMaxLength(20)
                .HasColumnName("VAL_230");
            entity.Property(e => e.Val231)
                .HasMaxLength(20)
                .HasColumnName("VAL_231");
            entity.Property(e => e.Val232)
                .HasMaxLength(20)
                .HasColumnName("VAL_232");
            entity.Property(e => e.Val233)
                .HasMaxLength(20)
                .HasColumnName("VAL_233");
            entity.Property(e => e.Val234)
                .HasMaxLength(20)
                .HasColumnName("VAL_234");
            entity.Property(e => e.Val235)
                .HasMaxLength(20)
                .HasColumnName("VAL_235");
            entity.Property(e => e.Val236)
                .HasMaxLength(20)
                .HasColumnName("VAL_236");
            entity.Property(e => e.Val237)
                .HasMaxLength(20)
                .HasColumnName("VAL_237");
            entity.Property(e => e.Val238)
                .HasMaxLength(20)
                .HasColumnName("VAL_238");
            entity.Property(e => e.Val239)
                .HasMaxLength(20)
                .HasColumnName("VAL_239");
            entity.Property(e => e.Val240)
                .HasMaxLength(20)
                .HasColumnName("VAL_240");
            entity.Property(e => e.Val241)
                .HasMaxLength(20)
                .HasColumnName("VAL_241");
            entity.Property(e => e.Val242)
                .HasMaxLength(20)
                .HasColumnName("VAL_242");
            entity.Property(e => e.Val243)
                .HasMaxLength(20)
                .HasColumnName("VAL_243");
            entity.Property(e => e.Val244)
                .HasMaxLength(20)
                .HasColumnName("VAL_244");
            entity.Property(e => e.Val245)
                .HasMaxLength(20)
                .HasColumnName("VAL_245");
            entity.Property(e => e.Val246)
                .HasMaxLength(20)
                .HasColumnName("VAL_246");
            entity.Property(e => e.Val247)
                .HasMaxLength(20)
                .HasColumnName("VAL_247");
            entity.Property(e => e.Val248)
                .HasMaxLength(20)
                .HasColumnName("VAL_248");
            entity.Property(e => e.Val249)
                .HasMaxLength(20)
                .HasColumnName("VAL_249");
            entity.Property(e => e.Val250)
                .HasMaxLength(20)
                .HasColumnName("VAL_250");
            entity.Property(e => e.Val251)
                .HasMaxLength(20)
                .HasColumnName("VAL_251");
            entity.Property(e => e.Val252)
                .HasMaxLength(20)
                .HasColumnName("VAL_252");
            entity.Property(e => e.Val253)
                .HasMaxLength(20)
                .HasColumnName("VAL_253");
            entity.Property(e => e.Val254)
                .HasMaxLength(20)
                .HasColumnName("VAL_254");
            entity.Property(e => e.Val255)
                .HasMaxLength(20)
                .HasColumnName("VAL_255");
            entity.Property(e => e.Val256)
                .HasMaxLength(20)
                .HasColumnName("VAL_256");
            entity.Property(e => e.Val257)
                .HasMaxLength(20)
                .HasColumnName("VAL_257");
            entity.Property(e => e.Val258)
                .HasMaxLength(20)
                .HasColumnName("VAL_258");
            entity.Property(e => e.Val259)
                .HasMaxLength(20)
                .HasColumnName("VAL_259");
            entity.Property(e => e.Val260)
                .HasMaxLength(20)
                .HasColumnName("VAL_260");
            entity.Property(e => e.Val261)
                .HasMaxLength(20)
                .HasColumnName("VAL_261");
            entity.Property(e => e.Val262)
                .HasMaxLength(20)
                .HasColumnName("VAL_262");
            entity.Property(e => e.Val263)
                .HasMaxLength(20)
                .HasColumnName("VAL_263");
            entity.Property(e => e.Val264)
                .HasMaxLength(20)
                .HasColumnName("VAL_264");
            entity.Property(e => e.Val265)
                .HasMaxLength(20)
                .HasColumnName("VAL_265");
            entity.Property(e => e.Val266)
                .HasMaxLength(20)
                .HasColumnName("VAL_266");
            entity.Property(e => e.Val267)
                .HasMaxLength(20)
                .HasColumnName("VAL_267");
            entity.Property(e => e.Val268)
                .HasMaxLength(20)
                .HasColumnName("VAL_268");
            entity.Property(e => e.Val269)
                .HasMaxLength(20)
                .HasColumnName("VAL_269");
            entity.Property(e => e.Val270)
                .HasMaxLength(20)
                .HasColumnName("VAL_270");
            entity.Property(e => e.Val271)
                .HasMaxLength(20)
                .HasColumnName("VAL_271");
            entity.Property(e => e.Val272)
                .HasMaxLength(20)
                .HasColumnName("VAL_272");
            entity.Property(e => e.Val273)
                .HasMaxLength(20)
                .HasColumnName("VAL_273");
            entity.Property(e => e.Val274)
                .HasMaxLength(20)
                .HasColumnName("VAL_274");
            entity.Property(e => e.Val275)
                .HasMaxLength(20)
                .HasColumnName("VAL_275");
            entity.Property(e => e.Val276)
                .HasMaxLength(20)
                .HasColumnName("VAL_276");
            entity.Property(e => e.Val277)
                .HasMaxLength(20)
                .HasColumnName("VAL_277");
            entity.Property(e => e.Val278)
                .HasMaxLength(20)
                .HasColumnName("VAL_278");
            entity.Property(e => e.Val279)
                .HasMaxLength(20)
                .HasColumnName("VAL_279");
            entity.Property(e => e.Val280)
                .HasMaxLength(20)
                .HasColumnName("VAL_280");
            entity.Property(e => e.Val281)
                .HasMaxLength(20)
                .HasColumnName("VAL_281");
            entity.Property(e => e.Val282)
                .HasMaxLength(20)
                .HasColumnName("VAL_282");
            entity.Property(e => e.Val283)
                .HasMaxLength(20)
                .HasColumnName("VAL_283");
            entity.Property(e => e.Val284)
                .HasMaxLength(20)
                .HasColumnName("VAL_284");
            entity.Property(e => e.Val285)
                .HasMaxLength(20)
                .HasColumnName("VAL_285");
            entity.Property(e => e.Val286)
                .HasMaxLength(20)
                .HasColumnName("VAL_286");
            entity.Property(e => e.Val287)
                .HasMaxLength(20)
                .HasColumnName("VAL_287");
            entity.Property(e => e.Val288)
                .HasMaxLength(20)
                .HasColumnName("VAL_288");
            entity.Property(e => e.Val289)
                .HasMaxLength(20)
                .HasColumnName("VAL_289");
            entity.Property(e => e.Val290)
                .HasMaxLength(20)
                .HasColumnName("VAL_290");
            entity.Property(e => e.Val291)
                .HasMaxLength(20)
                .HasColumnName("VAL_291");
            entity.Property(e => e.Val292)
                .HasMaxLength(20)
                .HasColumnName("VAL_292");
            entity.Property(e => e.Val293)
                .HasMaxLength(20)
                .HasColumnName("VAL_293");
            entity.Property(e => e.Val294)
                .HasMaxLength(20)
                .HasColumnName("VAL_294");
            entity.Property(e => e.Val295)
                .HasMaxLength(20)
                .HasColumnName("VAL_295");
            entity.Property(e => e.Val296)
                .HasMaxLength(20)
                .HasColumnName("VAL_296");
            entity.Property(e => e.Val297)
                .HasMaxLength(20)
                .HasColumnName("VAL_297");
            entity.Property(e => e.Val298)
                .HasMaxLength(20)
                .HasColumnName("VAL_298");
            entity.Property(e => e.Val299)
                .HasMaxLength(20)
                .HasColumnName("VAL_299");
            entity.Property(e => e.Val300)
                .HasMaxLength(20)
                .HasColumnName("VAL_300");
            entity.Property(e => e.Val301)
                .HasMaxLength(20)
                .HasColumnName("VAL_301");
            entity.Property(e => e.Val302)
                .HasMaxLength(20)
                .HasColumnName("VAL_302");
            entity.Property(e => e.Val303)
                .HasMaxLength(20)
                .HasColumnName("VAL_303");
            entity.Property(e => e.Val304)
                .HasMaxLength(20)
                .HasColumnName("VAL_304");
            entity.Property(e => e.Val305)
                .HasMaxLength(20)
                .HasColumnName("VAL_305");
            entity.Property(e => e.Val306)
                .HasMaxLength(20)
                .HasColumnName("VAL_306");
            entity.Property(e => e.Val307)
                .HasMaxLength(20)
                .HasColumnName("VAL_307");
            entity.Property(e => e.Val308)
                .HasMaxLength(20)
                .HasColumnName("VAL_308");
            entity.Property(e => e.Val309)
                .HasMaxLength(20)
                .HasColumnName("VAL_309");
            entity.Property(e => e.Val310)
                .HasMaxLength(20)
                .HasColumnName("VAL_310");
            entity.Property(e => e.Val311)
                .HasMaxLength(20)
                .HasColumnName("VAL_311");
            entity.Property(e => e.Val312)
                .HasMaxLength(20)
                .HasColumnName("VAL_312");
            entity.Property(e => e.Val313)
                .HasMaxLength(20)
                .HasColumnName("VAL_313");
            entity.Property(e => e.Val314)
                .HasMaxLength(20)
                .HasColumnName("VAL_314");
            entity.Property(e => e.Val315)
                .HasMaxLength(20)
                .HasColumnName("VAL_315");
            entity.Property(e => e.Val316)
                .HasMaxLength(20)
                .HasColumnName("VAL_316");
            entity.Property(e => e.Val317)
                .HasMaxLength(20)
                .HasColumnName("VAL_317");
            entity.Property(e => e.Val318)
                .HasMaxLength(20)
                .HasColumnName("VAL_318");
            entity.Property(e => e.Val319)
                .HasMaxLength(20)
                .HasColumnName("VAL_319");
            entity.Property(e => e.Val320)
                .HasMaxLength(20)
                .HasColumnName("VAL_320");
        });

        modelBuilder.Entity<TIdiSetD>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.FileName2, e.FileVer2, e.ResultCd }).HasName("T_IDI_SET_D_PK");

            entity.ToTable("T_IDI_SET_D");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.Val001)
                .HasMaxLength(60)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(60)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(60)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(60)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(60)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(60)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(60)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(60)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(60)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(60)
                .HasColumnName("VAL_010");
            entity.Property(e => e.Val011)
                .HasMaxLength(60)
                .HasColumnName("VAL_011");
            entity.Property(e => e.Val012)
                .HasMaxLength(60)
                .HasColumnName("VAL_012");
            entity.Property(e => e.Val013)
                .HasMaxLength(60)
                .HasColumnName("VAL_013");
            entity.Property(e => e.Val014)
                .HasMaxLength(60)
                .HasColumnName("VAL_014");
            entity.Property(e => e.Val015)
                .HasMaxLength(60)
                .HasColumnName("VAL_015");
            entity.Property(e => e.Val016)
                .HasMaxLength(60)
                .HasColumnName("VAL_016");
            entity.Property(e => e.Val017)
                .HasMaxLength(60)
                .HasColumnName("VAL_017");
            entity.Property(e => e.Val018)
                .HasMaxLength(60)
                .HasColumnName("VAL_018");
            entity.Property(e => e.Val019)
                .HasMaxLength(60)
                .HasColumnName("VAL_019");
            entity.Property(e => e.Val020)
                .HasMaxLength(60)
                .HasColumnName("VAL_020");
            entity.Property(e => e.Val021)
                .HasMaxLength(60)
                .HasColumnName("VAL_021");
            entity.Property(e => e.Val022)
                .HasMaxLength(60)
                .HasColumnName("VAL_022");
            entity.Property(e => e.Val023)
                .HasMaxLength(60)
                .HasColumnName("VAL_023");
            entity.Property(e => e.Val024)
                .HasMaxLength(60)
                .HasColumnName("VAL_024");
            entity.Property(e => e.Val025)
                .HasMaxLength(60)
                .HasColumnName("VAL_025");
            entity.Property(e => e.Val026)
                .HasMaxLength(60)
                .HasColumnName("VAL_026");
            entity.Property(e => e.Val027)
                .HasMaxLength(60)
                .HasColumnName("VAL_027");
            entity.Property(e => e.Val028)
                .HasMaxLength(60)
                .HasColumnName("VAL_028");
            entity.Property(e => e.Val029)
                .HasMaxLength(60)
                .HasColumnName("VAL_029");
            entity.Property(e => e.Val030)
                .HasMaxLength(60)
                .HasColumnName("VAL_030");
            entity.Property(e => e.Val031)
                .HasMaxLength(60)
                .HasColumnName("VAL_031");
            entity.Property(e => e.Val032)
                .HasMaxLength(60)
                .HasColumnName("VAL_032");
            entity.Property(e => e.Val033)
                .HasMaxLength(60)
                .HasColumnName("VAL_033");
            entity.Property(e => e.Val034)
                .HasMaxLength(60)
                .HasColumnName("VAL_034");
            entity.Property(e => e.Val035)
                .HasMaxLength(60)
                .HasColumnName("VAL_035");
            entity.Property(e => e.Val036)
                .HasMaxLength(60)
                .HasColumnName("VAL_036");
            entity.Property(e => e.Val037)
                .HasMaxLength(60)
                .HasColumnName("VAL_037");
            entity.Property(e => e.Val038)
                .HasMaxLength(60)
                .HasColumnName("VAL_038");
            entity.Property(e => e.Val039)
                .HasMaxLength(60)
                .HasColumnName("VAL_039");
            entity.Property(e => e.Val040)
                .HasMaxLength(60)
                .HasColumnName("VAL_040");
            entity.Property(e => e.Val041)
                .HasMaxLength(60)
                .HasColumnName("VAL_041");
            entity.Property(e => e.Val042)
                .HasMaxLength(60)
                .HasColumnName("VAL_042");
            entity.Property(e => e.Val043)
                .HasMaxLength(60)
                .HasColumnName("VAL_043");
            entity.Property(e => e.Val044)
                .HasMaxLength(60)
                .HasColumnName("VAL_044");
            entity.Property(e => e.Val045)
                .HasMaxLength(60)
                .HasColumnName("VAL_045");
            entity.Property(e => e.Val046)
                .HasMaxLength(60)
                .HasColumnName("VAL_046");
            entity.Property(e => e.Val047)
                .HasMaxLength(60)
                .HasColumnName("VAL_047");
            entity.Property(e => e.Val048)
                .HasMaxLength(60)
                .HasColumnName("VAL_048");
            entity.Property(e => e.Val049)
                .HasMaxLength(60)
                .HasColumnName("VAL_049");
            entity.Property(e => e.Val050)
                .HasMaxLength(60)
                .HasColumnName("VAL_050");
            entity.Property(e => e.Val051)
                .HasMaxLength(60)
                .HasColumnName("VAL_051");
            entity.Property(e => e.Val052)
                .HasMaxLength(60)
                .HasColumnName("VAL_052");
            entity.Property(e => e.Val053)
                .HasMaxLength(60)
                .HasColumnName("VAL_053");
            entity.Property(e => e.Val054)
                .HasMaxLength(60)
                .HasColumnName("VAL_054");
            entity.Property(e => e.Val055)
                .HasMaxLength(60)
                .HasColumnName("VAL_055");
            entity.Property(e => e.Val056)
                .HasMaxLength(60)
                .HasColumnName("VAL_056");
            entity.Property(e => e.Val057)
                .HasMaxLength(60)
                .HasColumnName("VAL_057");
            entity.Property(e => e.Val058)
                .HasMaxLength(60)
                .HasColumnName("VAL_058");
            entity.Property(e => e.Val059)
                .HasMaxLength(60)
                .HasColumnName("VAL_059");
            entity.Property(e => e.Val060)
                .HasMaxLength(60)
                .HasColumnName("VAL_060");
            entity.Property(e => e.Val061)
                .HasMaxLength(60)
                .HasColumnName("VAL_061");
            entity.Property(e => e.Val062)
                .HasMaxLength(60)
                .HasColumnName("VAL_062");
            entity.Property(e => e.Val063)
                .HasMaxLength(60)
                .HasColumnName("VAL_063");
            entity.Property(e => e.Val064)
                .HasMaxLength(60)
                .HasColumnName("VAL_064");
            entity.Property(e => e.Val065)
                .HasMaxLength(60)
                .HasColumnName("VAL_065");
            entity.Property(e => e.Val066)
                .HasMaxLength(60)
                .HasColumnName("VAL_066");
            entity.Property(e => e.Val067)
                .HasMaxLength(60)
                .HasColumnName("VAL_067");
            entity.Property(e => e.Val068)
                .HasMaxLength(60)
                .HasColumnName("VAL_068");
            entity.Property(e => e.Val069)
                .HasMaxLength(60)
                .HasColumnName("VAL_069");
            entity.Property(e => e.Val070)
                .HasMaxLength(60)
                .HasColumnName("VAL_070");
            entity.Property(e => e.Val071)
                .HasMaxLength(60)
                .HasColumnName("VAL_071");
            entity.Property(e => e.Val072)
                .HasMaxLength(60)
                .HasColumnName("VAL_072");
            entity.Property(e => e.Val073)
                .HasMaxLength(60)
                .HasColumnName("VAL_073");
            entity.Property(e => e.Val074)
                .HasMaxLength(60)
                .HasColumnName("VAL_074");
            entity.Property(e => e.Val075)
                .HasMaxLength(60)
                .HasColumnName("VAL_075");
            entity.Property(e => e.Val076)
                .HasMaxLength(60)
                .HasColumnName("VAL_076");
            entity.Property(e => e.Val077)
                .HasMaxLength(60)
                .HasColumnName("VAL_077");
            entity.Property(e => e.Val078)
                .HasMaxLength(60)
                .HasColumnName("VAL_078");
            entity.Property(e => e.Val079)
                .HasMaxLength(60)
                .HasColumnName("VAL_079");
            entity.Property(e => e.Val080)
                .HasMaxLength(60)
                .HasColumnName("VAL_080");
            entity.Property(e => e.Val081)
                .HasMaxLength(60)
                .HasColumnName("VAL_081");
            entity.Property(e => e.Val082)
                .HasMaxLength(60)
                .HasColumnName("VAL_082");
            entity.Property(e => e.Val083)
                .HasMaxLength(60)
                .HasColumnName("VAL_083");
            entity.Property(e => e.Val084)
                .HasMaxLength(60)
                .HasColumnName("VAL_084");
            entity.Property(e => e.Val085)
                .HasMaxLength(60)
                .HasColumnName("VAL_085");
            entity.Property(e => e.Val086)
                .HasMaxLength(60)
                .HasColumnName("VAL_086");
            entity.Property(e => e.Val087)
                .HasMaxLength(60)
                .HasColumnName("VAL_087");
            entity.Property(e => e.Val088)
                .HasMaxLength(60)
                .HasColumnName("VAL_088");
            entity.Property(e => e.Val089)
                .HasMaxLength(60)
                .HasColumnName("VAL_089");
            entity.Property(e => e.Val090)
                .HasMaxLength(60)
                .HasColumnName("VAL_090");
            entity.Property(e => e.Val091)
                .HasMaxLength(60)
                .HasColumnName("VAL_091");
            entity.Property(e => e.Val092)
                .HasMaxLength(60)
                .HasColumnName("VAL_092");
            entity.Property(e => e.Val093)
                .HasMaxLength(60)
                .HasColumnName("VAL_093");
            entity.Property(e => e.Val094)
                .HasMaxLength(60)
                .HasColumnName("VAL_094");
            entity.Property(e => e.Val095)
                .HasMaxLength(60)
                .HasColumnName("VAL_095");
            entity.Property(e => e.Val096)
                .HasMaxLength(60)
                .HasColumnName("VAL_096");
            entity.Property(e => e.Val097)
                .HasMaxLength(60)
                .HasColumnName("VAL_097");
            entity.Property(e => e.Val098)
                .HasMaxLength(60)
                .HasColumnName("VAL_098");
            entity.Property(e => e.Val099)
                .HasMaxLength(60)
                .HasColumnName("VAL_099");
            entity.Property(e => e.Val100)
                .HasMaxLength(60)
                .HasColumnName("VAL_100");
            entity.Property(e => e.Val101)
                .HasMaxLength(60)
                .HasColumnName("VAL_101");
            entity.Property(e => e.Val102)
                .HasMaxLength(60)
                .HasColumnName("VAL_102");
            entity.Property(e => e.Val103)
                .HasMaxLength(60)
                .HasColumnName("VAL_103");
            entity.Property(e => e.Val104)
                .HasMaxLength(60)
                .HasColumnName("VAL_104");
            entity.Property(e => e.Val105)
                .HasMaxLength(60)
                .HasColumnName("VAL_105");
            entity.Property(e => e.Val106)
                .HasMaxLength(60)
                .HasColumnName("VAL_106");
            entity.Property(e => e.Val107)
                .HasMaxLength(60)
                .HasColumnName("VAL_107");
            entity.Property(e => e.Val108)
                .HasMaxLength(60)
                .HasColumnName("VAL_108");
            entity.Property(e => e.Val109)
                .HasMaxLength(60)
                .HasColumnName("VAL_109");
            entity.Property(e => e.Val110)
                .HasMaxLength(60)
                .HasColumnName("VAL_110");
            entity.Property(e => e.Val111)
                .HasMaxLength(60)
                .HasColumnName("VAL_111");
            entity.Property(e => e.Val112)
                .HasMaxLength(60)
                .HasColumnName("VAL_112");
            entity.Property(e => e.Val113)
                .HasMaxLength(60)
                .HasColumnName("VAL_113");
            entity.Property(e => e.Val114)
                .HasMaxLength(60)
                .HasColumnName("VAL_114");
            entity.Property(e => e.Val115)
                .HasMaxLength(60)
                .HasColumnName("VAL_115");
            entity.Property(e => e.Val116)
                .HasMaxLength(60)
                .HasColumnName("VAL_116");
            entity.Property(e => e.Val117)
                .HasMaxLength(60)
                .HasColumnName("VAL_117");
            entity.Property(e => e.Val118)
                .HasMaxLength(60)
                .HasColumnName("VAL_118");
            entity.Property(e => e.Val119)
                .HasMaxLength(60)
                .HasColumnName("VAL_119");
            entity.Property(e => e.Val120)
                .HasMaxLength(60)
                .HasColumnName("VAL_120");
            entity.Property(e => e.Val121)
                .HasMaxLength(60)
                .HasColumnName("VAL_121");
            entity.Property(e => e.Val122)
                .HasMaxLength(60)
                .HasColumnName("VAL_122");
            entity.Property(e => e.Val123)
                .HasMaxLength(60)
                .HasColumnName("VAL_123");
            entity.Property(e => e.Val124)
                .HasMaxLength(60)
                .HasColumnName("VAL_124");
            entity.Property(e => e.Val125)
                .HasMaxLength(60)
                .HasColumnName("VAL_125");
            entity.Property(e => e.Val126)
                .HasMaxLength(60)
                .HasColumnName("VAL_126");
            entity.Property(e => e.Val127)
                .HasMaxLength(60)
                .HasColumnName("VAL_127");
            entity.Property(e => e.Val128)
                .HasMaxLength(60)
                .HasColumnName("VAL_128");
            entity.Property(e => e.Val129)
                .HasMaxLength(60)
                .HasColumnName("VAL_129");
            entity.Property(e => e.Val130)
                .HasMaxLength(60)
                .HasColumnName("VAL_130");
            entity.Property(e => e.Val131)
                .HasMaxLength(60)
                .HasColumnName("VAL_131");
            entity.Property(e => e.Val132)
                .HasMaxLength(60)
                .HasColumnName("VAL_132");
            entity.Property(e => e.Val133)
                .HasMaxLength(60)
                .HasColumnName("VAL_133");
            entity.Property(e => e.Val134)
                .HasMaxLength(60)
                .HasColumnName("VAL_134");
            entity.Property(e => e.Val135)
                .HasMaxLength(60)
                .HasColumnName("VAL_135");
            entity.Property(e => e.Val136)
                .HasMaxLength(60)
                .HasColumnName("VAL_136");
            entity.Property(e => e.Val137)
                .HasMaxLength(60)
                .HasColumnName("VAL_137");
            entity.Property(e => e.Val138)
                .HasMaxLength(60)
                .HasColumnName("VAL_138");
            entity.Property(e => e.Val139)
                .HasMaxLength(60)
                .HasColumnName("VAL_139");
            entity.Property(e => e.Val140)
                .HasMaxLength(60)
                .HasColumnName("VAL_140");
            entity.Property(e => e.Val141)
                .HasMaxLength(60)
                .HasColumnName("VAL_141");
            entity.Property(e => e.Val142)
                .HasMaxLength(60)
                .HasColumnName("VAL_142");
            entity.Property(e => e.Val143)
                .HasMaxLength(60)
                .HasColumnName("VAL_143");
            entity.Property(e => e.Val144)
                .HasMaxLength(60)
                .HasColumnName("VAL_144");
            entity.Property(e => e.Val145)
                .HasMaxLength(60)
                .HasColumnName("VAL_145");
            entity.Property(e => e.Val146)
                .HasMaxLength(60)
                .HasColumnName("VAL_146");
            entity.Property(e => e.Val147)
                .HasMaxLength(60)
                .HasColumnName("VAL_147");
            entity.Property(e => e.Val148)
                .HasMaxLength(60)
                .HasColumnName("VAL_148");
            entity.Property(e => e.Val149)
                .HasMaxLength(60)
                .HasColumnName("VAL_149");
            entity.Property(e => e.Val150)
                .HasMaxLength(60)
                .HasColumnName("VAL_150");
            entity.Property(e => e.Val151)
                .HasMaxLength(60)
                .HasColumnName("VAL_151");
            entity.Property(e => e.Val152)
                .HasMaxLength(60)
                .HasColumnName("VAL_152");
            entity.Property(e => e.Val153)
                .HasMaxLength(60)
                .HasColumnName("VAL_153");
            entity.Property(e => e.Val154)
                .HasMaxLength(60)
                .HasColumnName("VAL_154");
            entity.Property(e => e.Val155)
                .HasMaxLength(60)
                .HasColumnName("VAL_155");
            entity.Property(e => e.Val156)
                .HasMaxLength(60)
                .HasColumnName("VAL_156");
            entity.Property(e => e.Val157)
                .HasMaxLength(60)
                .HasColumnName("VAL_157");
            entity.Property(e => e.Val158)
                .HasMaxLength(60)
                .HasColumnName("VAL_158");
            entity.Property(e => e.Val159)
                .HasMaxLength(60)
                .HasColumnName("VAL_159");
            entity.Property(e => e.Val160)
                .HasMaxLength(60)
                .HasColumnName("VAL_160");
            entity.Property(e => e.Val161)
                .HasMaxLength(60)
                .HasColumnName("VAL_161");
            entity.Property(e => e.Val162)
                .HasMaxLength(60)
                .HasColumnName("VAL_162");
            entity.Property(e => e.Val163)
                .HasMaxLength(60)
                .HasColumnName("VAL_163");
            entity.Property(e => e.Val164)
                .HasMaxLength(60)
                .HasColumnName("VAL_164");
            entity.Property(e => e.Val165)
                .HasMaxLength(60)
                .HasColumnName("VAL_165");
            entity.Property(e => e.Val166)
                .HasMaxLength(60)
                .HasColumnName("VAL_166");
            entity.Property(e => e.Val167)
                .HasMaxLength(60)
                .HasColumnName("VAL_167");
            entity.Property(e => e.Val168)
                .HasMaxLength(60)
                .HasColumnName("VAL_168");
            entity.Property(e => e.Val169)
                .HasMaxLength(60)
                .HasColumnName("VAL_169");
            entity.Property(e => e.Val170)
                .HasMaxLength(60)
                .HasColumnName("VAL_170");
            entity.Property(e => e.Val171)
                .HasMaxLength(60)
                .HasColumnName("VAL_171");
            entity.Property(e => e.Val172)
                .HasMaxLength(60)
                .HasColumnName("VAL_172");
            entity.Property(e => e.Val173)
                .HasMaxLength(60)
                .HasColumnName("VAL_173");
            entity.Property(e => e.Val174)
                .HasMaxLength(60)
                .HasColumnName("VAL_174");
            entity.Property(e => e.Val175)
                .HasMaxLength(60)
                .HasColumnName("VAL_175");
            entity.Property(e => e.Val176)
                .HasMaxLength(60)
                .HasColumnName("VAL_176");
            entity.Property(e => e.Val177)
                .HasMaxLength(60)
                .HasColumnName("VAL_177");
            entity.Property(e => e.Val178)
                .HasMaxLength(60)
                .HasColumnName("VAL_178");
            entity.Property(e => e.Val179)
                .HasMaxLength(60)
                .HasColumnName("VAL_179");
            entity.Property(e => e.Val180)
                .HasMaxLength(60)
                .HasColumnName("VAL_180");
            entity.Property(e => e.Val181)
                .HasMaxLength(60)
                .HasColumnName("VAL_181");
            entity.Property(e => e.Val182)
                .HasMaxLength(60)
                .HasColumnName("VAL_182");
            entity.Property(e => e.Val183)
                .HasMaxLength(60)
                .HasColumnName("VAL_183");
            entity.Property(e => e.Val184)
                .HasMaxLength(60)
                .HasColumnName("VAL_184");
            entity.Property(e => e.Val185)
                .HasMaxLength(60)
                .HasColumnName("VAL_185");
            entity.Property(e => e.Val186)
                .HasMaxLength(60)
                .HasColumnName("VAL_186");
            entity.Property(e => e.Val187)
                .HasMaxLength(60)
                .HasColumnName("VAL_187");
            entity.Property(e => e.Val188)
                .HasMaxLength(60)
                .HasColumnName("VAL_188");
            entity.Property(e => e.Val189)
                .HasMaxLength(60)
                .HasColumnName("VAL_189");
            entity.Property(e => e.Val190)
                .HasMaxLength(60)
                .HasColumnName("VAL_190");
            entity.Property(e => e.Val191)
                .HasMaxLength(60)
                .HasColumnName("VAL_191");
            entity.Property(e => e.Val192)
                .HasMaxLength(60)
                .HasColumnName("VAL_192");
            entity.Property(e => e.Val193)
                .HasMaxLength(60)
                .HasColumnName("VAL_193");
            entity.Property(e => e.Val194)
                .HasMaxLength(60)
                .HasColumnName("VAL_194");
            entity.Property(e => e.Val195)
                .HasMaxLength(60)
                .HasColumnName("VAL_195");
            entity.Property(e => e.Val196)
                .HasMaxLength(60)
                .HasColumnName("VAL_196");
            entity.Property(e => e.Val197)
                .HasMaxLength(60)
                .HasColumnName("VAL_197");
            entity.Property(e => e.Val198)
                .HasMaxLength(60)
                .HasColumnName("VAL_198");
            entity.Property(e => e.Val199)
                .HasMaxLength(60)
                .HasColumnName("VAL_199");
            entity.Property(e => e.Val200)
                .HasMaxLength(60)
                .HasColumnName("VAL_200");
            entity.Property(e => e.Val201)
                .HasMaxLength(60)
                .HasColumnName("VAL_201");
            entity.Property(e => e.Val202)
                .HasMaxLength(60)
                .HasColumnName("VAL_202");
            entity.Property(e => e.Val203)
                .HasMaxLength(60)
                .HasColumnName("VAL_203");
            entity.Property(e => e.Val204)
                .HasMaxLength(60)
                .HasColumnName("VAL_204");
            entity.Property(e => e.Val205)
                .HasMaxLength(60)
                .HasColumnName("VAL_205");
            entity.Property(e => e.Val206)
                .HasMaxLength(60)
                .HasColumnName("VAL_206");
            entity.Property(e => e.Val207)
                .HasMaxLength(60)
                .HasColumnName("VAL_207");
            entity.Property(e => e.Val208)
                .HasMaxLength(60)
                .HasColumnName("VAL_208");
            entity.Property(e => e.Val209)
                .HasMaxLength(60)
                .HasColumnName("VAL_209");
            entity.Property(e => e.Val210)
                .HasMaxLength(60)
                .HasColumnName("VAL_210");
            entity.Property(e => e.Val211)
                .HasMaxLength(60)
                .HasColumnName("VAL_211");
            entity.Property(e => e.Val212)
                .HasMaxLength(60)
                .HasColumnName("VAL_212");
            entity.Property(e => e.Val213)
                .HasMaxLength(60)
                .HasColumnName("VAL_213");
            entity.Property(e => e.Val214)
                .HasMaxLength(60)
                .HasColumnName("VAL_214");
            entity.Property(e => e.Val215)
                .HasMaxLength(60)
                .HasColumnName("VAL_215");
            entity.Property(e => e.Val216)
                .HasMaxLength(60)
                .HasColumnName("VAL_216");
            entity.Property(e => e.Val217)
                .HasMaxLength(60)
                .HasColumnName("VAL_217");
            entity.Property(e => e.Val218)
                .HasMaxLength(60)
                .HasColumnName("VAL_218");
            entity.Property(e => e.Val219)
                .HasMaxLength(60)
                .HasColumnName("VAL_219");
            entity.Property(e => e.Val220)
                .HasMaxLength(60)
                .HasColumnName("VAL_220");
            entity.Property(e => e.Val221)
                .HasMaxLength(60)
                .HasColumnName("VAL_221");
            entity.Property(e => e.Val222)
                .HasMaxLength(60)
                .HasColumnName("VAL_222");
            entity.Property(e => e.Val223)
                .HasMaxLength(60)
                .HasColumnName("VAL_223");
            entity.Property(e => e.Val224)
                .HasMaxLength(60)
                .HasColumnName("VAL_224");
            entity.Property(e => e.Val225)
                .HasMaxLength(60)
                .HasColumnName("VAL_225");
            entity.Property(e => e.Val226)
                .HasMaxLength(60)
                .HasColumnName("VAL_226");
            entity.Property(e => e.Val227)
                .HasMaxLength(60)
                .HasColumnName("VAL_227");
            entity.Property(e => e.Val228)
                .HasMaxLength(60)
                .HasColumnName("VAL_228");
            entity.Property(e => e.Val229)
                .HasMaxLength(60)
                .HasColumnName("VAL_229");
            entity.Property(e => e.Val230)
                .HasMaxLength(60)
                .HasColumnName("VAL_230");
            entity.Property(e => e.Val231)
                .HasMaxLength(60)
                .HasColumnName("VAL_231");
            entity.Property(e => e.Val232)
                .HasMaxLength(60)
                .HasColumnName("VAL_232");
            entity.Property(e => e.Val233)
                .HasMaxLength(60)
                .HasColumnName("VAL_233");
            entity.Property(e => e.Val234)
                .HasMaxLength(60)
                .HasColumnName("VAL_234");
            entity.Property(e => e.Val235)
                .HasMaxLength(60)
                .HasColumnName("VAL_235");
            entity.Property(e => e.Val236)
                .HasMaxLength(60)
                .HasColumnName("VAL_236");
            entity.Property(e => e.Val237)
                .HasMaxLength(60)
                .HasColumnName("VAL_237");
            entity.Property(e => e.Val238)
                .HasMaxLength(60)
                .HasColumnName("VAL_238");
            entity.Property(e => e.Val239)
                .HasMaxLength(60)
                .HasColumnName("VAL_239");
            entity.Property(e => e.Val240)
                .HasMaxLength(60)
                .HasColumnName("VAL_240");
            entity.Property(e => e.Val241)
                .HasMaxLength(60)
                .HasColumnName("VAL_241");
            entity.Property(e => e.Val242)
                .HasMaxLength(60)
                .HasColumnName("VAL_242");
            entity.Property(e => e.Val243)
                .HasMaxLength(60)
                .HasColumnName("VAL_243");
            entity.Property(e => e.Val244)
                .HasMaxLength(60)
                .HasColumnName("VAL_244");
            entity.Property(e => e.Val245)
                .HasMaxLength(60)
                .HasColumnName("VAL_245");
            entity.Property(e => e.Val246)
                .HasMaxLength(60)
                .HasColumnName("VAL_246");
            entity.Property(e => e.Val247)
                .HasMaxLength(60)
                .HasColumnName("VAL_247");
            entity.Property(e => e.Val248)
                .HasMaxLength(60)
                .HasColumnName("VAL_248");
            entity.Property(e => e.Val249)
                .HasMaxLength(60)
                .HasColumnName("VAL_249");
            entity.Property(e => e.Val250)
                .HasMaxLength(60)
                .HasColumnName("VAL_250");
            entity.Property(e => e.Val251)
                .HasMaxLength(60)
                .HasColumnName("VAL_251");
            entity.Property(e => e.Val252)
                .HasMaxLength(60)
                .HasColumnName("VAL_252");
            entity.Property(e => e.Val253)
                .HasMaxLength(60)
                .HasColumnName("VAL_253");
            entity.Property(e => e.Val254)
                .HasMaxLength(60)
                .HasColumnName("VAL_254");
            entity.Property(e => e.Val255)
                .HasMaxLength(60)
                .HasColumnName("VAL_255");
            entity.Property(e => e.Val256)
                .HasMaxLength(60)
                .HasColumnName("VAL_256");
            entity.Property(e => e.Val257)
                .HasMaxLength(60)
                .HasColumnName("VAL_257");
            entity.Property(e => e.Val258)
                .HasMaxLength(60)
                .HasColumnName("VAL_258");
            entity.Property(e => e.Val259)
                .HasMaxLength(60)
                .HasColumnName("VAL_259");
            entity.Property(e => e.Val260)
                .HasMaxLength(60)
                .HasColumnName("VAL_260");
            entity.Property(e => e.Val261)
                .HasMaxLength(60)
                .HasColumnName("VAL_261");
            entity.Property(e => e.Val262)
                .HasMaxLength(60)
                .HasColumnName("VAL_262");
            entity.Property(e => e.Val263)
                .HasMaxLength(60)
                .HasColumnName("VAL_263");
            entity.Property(e => e.Val264)
                .HasMaxLength(60)
                .HasColumnName("VAL_264");
            entity.Property(e => e.Val265)
                .HasMaxLength(60)
                .HasColumnName("VAL_265");
            entity.Property(e => e.Val266)
                .HasMaxLength(60)
                .HasColumnName("VAL_266");
            entity.Property(e => e.Val267)
                .HasMaxLength(60)
                .HasColumnName("VAL_267");
            entity.Property(e => e.Val268)
                .HasMaxLength(60)
                .HasColumnName("VAL_268");
            entity.Property(e => e.Val269)
                .HasMaxLength(60)
                .HasColumnName("VAL_269");
            entity.Property(e => e.Val270)
                .HasMaxLength(60)
                .HasColumnName("VAL_270");
            entity.Property(e => e.Val271)
                .HasMaxLength(60)
                .HasColumnName("VAL_271");
            entity.Property(e => e.Val272)
                .HasMaxLength(60)
                .HasColumnName("VAL_272");
            entity.Property(e => e.Val273)
                .HasMaxLength(60)
                .HasColumnName("VAL_273");
            entity.Property(e => e.Val274)
                .HasMaxLength(60)
                .HasColumnName("VAL_274");
            entity.Property(e => e.Val275)
                .HasMaxLength(60)
                .HasColumnName("VAL_275");
            entity.Property(e => e.Val276)
                .HasMaxLength(60)
                .HasColumnName("VAL_276");
            entity.Property(e => e.Val277)
                .HasMaxLength(60)
                .HasColumnName("VAL_277");
            entity.Property(e => e.Val278)
                .HasMaxLength(60)
                .HasColumnName("VAL_278");
            entity.Property(e => e.Val279)
                .HasMaxLength(60)
                .HasColumnName("VAL_279");
            entity.Property(e => e.Val280)
                .HasMaxLength(60)
                .HasColumnName("VAL_280");
            entity.Property(e => e.Val281)
                .HasMaxLength(60)
                .HasColumnName("VAL_281");
            entity.Property(e => e.Val282)
                .HasMaxLength(60)
                .HasColumnName("VAL_282");
            entity.Property(e => e.Val283)
                .HasMaxLength(60)
                .HasColumnName("VAL_283");
            entity.Property(e => e.Val284)
                .HasMaxLength(60)
                .HasColumnName("VAL_284");
            entity.Property(e => e.Val285)
                .HasMaxLength(60)
                .HasColumnName("VAL_285");
            entity.Property(e => e.Val286)
                .HasMaxLength(60)
                .HasColumnName("VAL_286");
            entity.Property(e => e.Val287)
                .HasMaxLength(60)
                .HasColumnName("VAL_287");
            entity.Property(e => e.Val288)
                .HasMaxLength(60)
                .HasColumnName("VAL_288");
            entity.Property(e => e.Val289)
                .HasMaxLength(60)
                .HasColumnName("VAL_289");
            entity.Property(e => e.Val290)
                .HasMaxLength(60)
                .HasColumnName("VAL_290");
            entity.Property(e => e.Val291)
                .HasMaxLength(60)
                .HasColumnName("VAL_291");
            entity.Property(e => e.Val292)
                .HasMaxLength(60)
                .HasColumnName("VAL_292");
            entity.Property(e => e.Val293)
                .HasMaxLength(60)
                .HasColumnName("VAL_293");
            entity.Property(e => e.Val294)
                .HasMaxLength(60)
                .HasColumnName("VAL_294");
            entity.Property(e => e.Val295)
                .HasMaxLength(60)
                .HasColumnName("VAL_295");
            entity.Property(e => e.Val296)
                .HasMaxLength(60)
                .HasColumnName("VAL_296");
            entity.Property(e => e.Val297)
                .HasMaxLength(60)
                .HasColumnName("VAL_297");
            entity.Property(e => e.Val298)
                .HasMaxLength(60)
                .HasColumnName("VAL_298");
            entity.Property(e => e.Val299)
                .HasMaxLength(60)
                .HasColumnName("VAL_299");
            entity.Property(e => e.Val300)
                .HasMaxLength(60)
                .HasColumnName("VAL_300");
            entity.Property(e => e.Val301)
                .HasMaxLength(60)
                .HasColumnName("VAL_301");
            entity.Property(e => e.Val302)
                .HasMaxLength(60)
                .HasColumnName("VAL_302");
            entity.Property(e => e.Val303)
                .HasMaxLength(60)
                .HasColumnName("VAL_303");
            entity.Property(e => e.Val304)
                .HasMaxLength(60)
                .HasColumnName("VAL_304");
            entity.Property(e => e.Val305)
                .HasMaxLength(60)
                .HasColumnName("VAL_305");
            entity.Property(e => e.Val306)
                .HasMaxLength(60)
                .HasColumnName("VAL_306");
            entity.Property(e => e.Val307)
                .HasMaxLength(60)
                .HasColumnName("VAL_307");
            entity.Property(e => e.Val308)
                .HasMaxLength(60)
                .HasColumnName("VAL_308");
            entity.Property(e => e.Val309)
                .HasMaxLength(60)
                .HasColumnName("VAL_309");
            entity.Property(e => e.Val310)
                .HasMaxLength(60)
                .HasColumnName("VAL_310");
            entity.Property(e => e.Val311)
                .HasMaxLength(60)
                .HasColumnName("VAL_311");
            entity.Property(e => e.Val312)
                .HasMaxLength(60)
                .HasColumnName("VAL_312");
            entity.Property(e => e.Val313)
                .HasMaxLength(60)
                .HasColumnName("VAL_313");
            entity.Property(e => e.Val314)
                .HasMaxLength(60)
                .HasColumnName("VAL_314");
            entity.Property(e => e.Val315)
                .HasMaxLength(60)
                .HasColumnName("VAL_315");
            entity.Property(e => e.Val316)
                .HasMaxLength(60)
                .HasColumnName("VAL_316");
            entity.Property(e => e.Val317)
                .HasMaxLength(60)
                .HasColumnName("VAL_317");
            entity.Property(e => e.Val318)
                .HasMaxLength(60)
                .HasColumnName("VAL_318");
            entity.Property(e => e.Val319)
                .HasMaxLength(60)
                .HasColumnName("VAL_319");
            entity.Property(e => e.Val320)
                .HasMaxLength(60)
                .HasColumnName("VAL_320");
        });

        modelBuilder.Entity<TIdiSetH>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.FileName2, e.FileVer2, e.ResultCd }).HasName("T_IDI_SET_H_PK");

            entity.ToTable("T_IDI_SET_H");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.PgName2)
                .HasMaxLength(50)
                .HasColumnName("PG_NAME2");
            entity.Property(e => e.PgName3)
                .HasMaxLength(50)
                .HasColumnName("PG_NAME3");
            entity.Property(e => e.PgVer2)
                .HasMaxLength(50)
                .HasColumnName("PG_VER2");
            entity.Property(e => e.PgVer3)
                .HasMaxLength(50)
                .HasColumnName("PG_VER3");
            entity.Property(e => e.SetData1)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA1");
            entity.Property(e => e.VerChk)
                .HasMaxLength(1)
                .HasColumnName("VER_CHK");
        });

        modelBuilder.Entity<TIotAdmin>(entity =>
        {
            entity.HasKey(e => e.Username).HasName("I_IOT_ADMIN_PK");

            entity.ToTable("T_IOT_ADMIN");

            entity.Property(e => e.Username)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USERNAME");
            entity.Property(e => e.Email)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.Password)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
        });

        modelBuilder.Entity<TIotDeleteHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("T_IOT_DELETE_HISTORY_PK");

            entity.ToTable("T_IOT_DELETE_HISTORY");

            entity.Property(e => e.Id)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.EndTime)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("END_TIME");
            entity.Property(e => e.RowsDelete10y)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ROWS_DELETE10Y");
            entity.Property(e => e.RowsDelete1y)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ROWS_DELETE1Y");
            entity.Property(e => e.StartTime)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("START_TIME");
            entity.Property(e => e.Status)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.TactTime)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TACT_TIME");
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
            entity.HasKey(e => e.Id).HasName("T_IOT_MASTER_PK");

            entity.ToTable("T_IOT_MASTER");

            entity.HasIndex(e => new { e.Productiontime, e.ComputerName, e.Model, e.Productionline, e.ProductSn }, "I_MASTER_INDEX");

            entity.Property(e => e.Id)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasColumnName("ID");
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
            entity.Property(e => e.ProcessName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PROCESS_NAME");
        });

        modelBuilder.Entity<TIotModel>(entity =>
        {
            entity.HasKey(e => new { e.Model, e.ProductionLine }).HasName("T_IOT_MODE_PK");

            entity.ToTable("T_IOT_MODEL");

            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.ProductionLine)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PRODUCTION_LINE");
        });

        modelBuilder.Entity<TIotModelSeries>(entity =>
        {
            entity.HasKey(e => e.ModelId).HasName("T_IOT_MODEL_SERIES_PK");

            entity.ToTable("T_IOT_MODEL_SERIES");

            entity.Property(e => e.ModelId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("MODEL_ID");
            entity.Property(e => e.ModelName)
                .HasMaxLength(500)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("MODEL_NAME");
            entity.Property(e => e.ModelSeries)
                .HasMaxLength(20)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("MODEL_SERIES");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("REMARK");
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

            entity.HasIndex(e => e.Datecheck, "I_JIGNET_DATE");

            entity.HasIndex(e => new { e.Model, e.Cell }, "I_JIGNET_LOCATION");

            entity.HasIndex(e => e.Prodserialno, "I_JIGNET_SERNO");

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

        modelBuilder.Entity<TJignetLocationDh>(entity =>
        {
            entity.HasKey(e => e.Wiressno).HasName("T_JIGNET_LOCATION_DH_PK");

            entity.ToTable("T_JIGNET_LOCATION_DH");

            entity.Property(e => e.Wiressno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WIRESSNO");
            entity.Property(e => e.Barcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BARCODE");
            entity.Property(e => e.DateActutor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_ACTUTOR");
            entity.Property(e => e.DateContact)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_CONTACT");
            entity.Property(e => e.Fixasset)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FIXASSET");
            entity.Property(e => e.UpdateBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UPDATE_BY");
        });

        modelBuilder.Entity<TJignetLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("T_JIGNET_LOG_PK");

            entity.ToTable("T_JIGNET_LOG");

            entity.Property(e => e.Id)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Log)
                .HasColumnType("CLOB")
                .HasColumnName("LOG");
        });

        modelBuilder.Entity<TJignetMember>(entity =>
        {
            entity.HasKey(e => e.Empno).HasName("T_JIGNET_MEMBER_PK");

            entity.ToTable("T_JIGNET_MEMBER");

            entity.Property(e => e.Empno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EMPNO");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
        });

        modelBuilder.Entity<TJignetModel>(entity =>
        {
            entity.HasKey(e => e.Model).HasName("T_JIGNET_MODEL_PK");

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

        modelBuilder.Entity<TKmkResult>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.CodeVer, e.LimitVer, e.IniVer, e.ResultCd, e.SerialNo, e.ResultTm }).HasName("T_KMK_RESULT_PK");

            entity.ToTable("T_KMK_RESULT");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.CodeVer)
                .HasMaxLength(15)
                .HasColumnName("CODE_VER");
            entity.Property(e => e.LimitVer)
                .HasMaxLength(15)
                .HasColumnName("LIMIT_VER");
            entity.Property(e => e.IniVer)
                .HasMaxLength(15)
                .HasColumnName("INI_VER");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.SerialNo)
                .HasMaxLength(30)
                .HasColumnName("SERIAL_NO");
            entity.Property(e => e.ResultTm)
                .HasMaxLength(8)
                .HasColumnName("RESULT_TM");
            entity.Property(e => e.FailTestIdx)
                .HasPrecision(3)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_TEST_IDX");
            entity.Property(e => e.FailTestNo)
                .HasMaxLength(60)
                .HasColumnName("FAIL_TEST_NO");
            entity.Property(e => e.PassFail)
                .HasMaxLength(10)
                .HasColumnName("PASS_FAIL");
            entity.Property(e => e.ProcessTime)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(7,3)")
                .HasColumnName("PROCESS_TIME");
            entity.Property(e => e.Val001)
                .HasMaxLength(20)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(20)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(20)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(20)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(20)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(20)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(20)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(20)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(20)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(20)
                .HasColumnName("VAL_010");
            entity.Property(e => e.Val011)
                .HasMaxLength(20)
                .HasColumnName("VAL_011");
            entity.Property(e => e.Val012)
                .HasMaxLength(20)
                .HasColumnName("VAL_012");
            entity.Property(e => e.Val013)
                .HasMaxLength(20)
                .HasColumnName("VAL_013");
            entity.Property(e => e.Val014)
                .HasMaxLength(20)
                .HasColumnName("VAL_014");
            entity.Property(e => e.Val015)
                .HasMaxLength(20)
                .HasColumnName("VAL_015");
            entity.Property(e => e.Val016)
                .HasMaxLength(20)
                .HasColumnName("VAL_016");
            entity.Property(e => e.Val017)
                .HasMaxLength(20)
                .HasColumnName("VAL_017");
            entity.Property(e => e.Val018)
                .HasMaxLength(20)
                .HasColumnName("VAL_018");
            entity.Property(e => e.Val019)
                .HasMaxLength(20)
                .HasColumnName("VAL_019");
            entity.Property(e => e.Val020)
                .HasMaxLength(20)
                .HasColumnName("VAL_020");
            entity.Property(e => e.Val021)
                .HasMaxLength(20)
                .HasColumnName("VAL_021");
            entity.Property(e => e.Val022)
                .HasMaxLength(20)
                .HasColumnName("VAL_022");
            entity.Property(e => e.Val023)
                .HasMaxLength(20)
                .HasColumnName("VAL_023");
            entity.Property(e => e.Val024)
                .HasMaxLength(20)
                .HasColumnName("VAL_024");
            entity.Property(e => e.Val025)
                .HasMaxLength(20)
                .HasColumnName("VAL_025");
            entity.Property(e => e.Val026)
                .HasMaxLength(20)
                .HasColumnName("VAL_026");
            entity.Property(e => e.Val027)
                .HasMaxLength(20)
                .HasColumnName("VAL_027");
            entity.Property(e => e.Val028)
                .HasMaxLength(20)
                .HasColumnName("VAL_028");
            entity.Property(e => e.Val029)
                .HasMaxLength(20)
                .HasColumnName("VAL_029");
            entity.Property(e => e.Val030)
                .HasMaxLength(20)
                .HasColumnName("VAL_030");
            entity.Property(e => e.Val031)
                .HasMaxLength(20)
                .HasColumnName("VAL_031");
            entity.Property(e => e.Val032)
                .HasMaxLength(20)
                .HasColumnName("VAL_032");
            entity.Property(e => e.Val033)
                .HasMaxLength(20)
                .HasColumnName("VAL_033");
            entity.Property(e => e.Val034)
                .HasMaxLength(20)
                .HasColumnName("VAL_034");
            entity.Property(e => e.Val035)
                .HasMaxLength(20)
                .HasColumnName("VAL_035");
            entity.Property(e => e.Val036)
                .HasMaxLength(20)
                .HasColumnName("VAL_036");
            entity.Property(e => e.Val037)
                .HasMaxLength(20)
                .HasColumnName("VAL_037");
            entity.Property(e => e.Val038)
                .HasMaxLength(20)
                .HasColumnName("VAL_038");
            entity.Property(e => e.Val039)
                .HasMaxLength(20)
                .HasColumnName("VAL_039");
            entity.Property(e => e.Val040)
                .HasMaxLength(20)
                .HasColumnName("VAL_040");
            entity.Property(e => e.Val041)
                .HasMaxLength(20)
                .HasColumnName("VAL_041");
            entity.Property(e => e.Val042)
                .HasMaxLength(20)
                .HasColumnName("VAL_042");
            entity.Property(e => e.Val043)
                .HasMaxLength(20)
                .HasColumnName("VAL_043");
            entity.Property(e => e.Val044)
                .HasMaxLength(20)
                .HasColumnName("VAL_044");
            entity.Property(e => e.Val045)
                .HasMaxLength(20)
                .HasColumnName("VAL_045");
            entity.Property(e => e.Val046)
                .HasMaxLength(20)
                .HasColumnName("VAL_046");
            entity.Property(e => e.Val047)
                .HasMaxLength(20)
                .HasColumnName("VAL_047");
            entity.Property(e => e.Val048)
                .HasMaxLength(20)
                .HasColumnName("VAL_048");
            entity.Property(e => e.Val049)
                .HasMaxLength(20)
                .HasColumnName("VAL_049");
            entity.Property(e => e.Val050)
                .HasMaxLength(20)
                .HasColumnName("VAL_050");
            entity.Property(e => e.Val051)
                .HasMaxLength(20)
                .HasColumnName("VAL_051");
            entity.Property(e => e.Val052)
                .HasMaxLength(20)
                .HasColumnName("VAL_052");
            entity.Property(e => e.Val053)
                .HasMaxLength(20)
                .HasColumnName("VAL_053");
            entity.Property(e => e.Val054)
                .HasMaxLength(20)
                .HasColumnName("VAL_054");
            entity.Property(e => e.Val055)
                .HasMaxLength(20)
                .HasColumnName("VAL_055");
            entity.Property(e => e.Val056)
                .HasMaxLength(20)
                .HasColumnName("VAL_056");
            entity.Property(e => e.Val057)
                .HasMaxLength(20)
                .HasColumnName("VAL_057");
            entity.Property(e => e.Val058)
                .HasMaxLength(20)
                .HasColumnName("VAL_058");
            entity.Property(e => e.Val059)
                .HasMaxLength(20)
                .HasColumnName("VAL_059");
            entity.Property(e => e.Val060)
                .HasMaxLength(20)
                .HasColumnName("VAL_060");
            entity.Property(e => e.Val061)
                .HasMaxLength(20)
                .HasColumnName("VAL_061");
            entity.Property(e => e.Val062)
                .HasMaxLength(20)
                .HasColumnName("VAL_062");
            entity.Property(e => e.Val063)
                .HasMaxLength(20)
                .HasColumnName("VAL_063");
            entity.Property(e => e.Val064)
                .HasMaxLength(20)
                .HasColumnName("VAL_064");
            entity.Property(e => e.Val065)
                .HasMaxLength(20)
                .HasColumnName("VAL_065");
            entity.Property(e => e.Val066)
                .HasMaxLength(20)
                .HasColumnName("VAL_066");
            entity.Property(e => e.Val067)
                .HasMaxLength(20)
                .HasColumnName("VAL_067");
            entity.Property(e => e.Val068)
                .HasMaxLength(20)
                .HasColumnName("VAL_068");
            entity.Property(e => e.Val069)
                .HasMaxLength(20)
                .HasColumnName("VAL_069");
            entity.Property(e => e.Val070)
                .HasMaxLength(20)
                .HasColumnName("VAL_070");
        });

        modelBuilder.Entity<TKmkSetD>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.CodeVer, e.LimitVer, e.IniVer, e.ResultCd }).HasName("T_KMK_SET_D_PK");

            entity.ToTable("T_KMK_SET_D");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.CodeVer)
                .HasMaxLength(15)
                .HasColumnName("CODE_VER");
            entity.Property(e => e.LimitVer)
                .HasMaxLength(15)
                .HasColumnName("LIMIT_VER");
            entity.Property(e => e.IniVer)
                .HasMaxLength(15)
                .HasColumnName("INI_VER");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.Val001)
                .HasMaxLength(60)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(60)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(60)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(60)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(60)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(60)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(60)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(60)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(60)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(60)
                .HasColumnName("VAL_010");
            entity.Property(e => e.Val011)
                .HasMaxLength(60)
                .HasColumnName("VAL_011");
            entity.Property(e => e.Val012)
                .HasMaxLength(60)
                .HasColumnName("VAL_012");
            entity.Property(e => e.Val013)
                .HasMaxLength(60)
                .HasColumnName("VAL_013");
            entity.Property(e => e.Val014)
                .HasMaxLength(60)
                .HasColumnName("VAL_014");
            entity.Property(e => e.Val015)
                .HasMaxLength(60)
                .HasColumnName("VAL_015");
            entity.Property(e => e.Val016)
                .HasMaxLength(60)
                .HasColumnName("VAL_016");
            entity.Property(e => e.Val017)
                .HasMaxLength(60)
                .HasColumnName("VAL_017");
            entity.Property(e => e.Val018)
                .HasMaxLength(60)
                .HasColumnName("VAL_018");
            entity.Property(e => e.Val019)
                .HasMaxLength(60)
                .HasColumnName("VAL_019");
            entity.Property(e => e.Val020)
                .HasMaxLength(60)
                .HasColumnName("VAL_020");
            entity.Property(e => e.Val021)
                .HasMaxLength(60)
                .HasColumnName("VAL_021");
            entity.Property(e => e.Val022)
                .HasMaxLength(60)
                .HasColumnName("VAL_022");
            entity.Property(e => e.Val023)
                .HasMaxLength(60)
                .HasColumnName("VAL_023");
            entity.Property(e => e.Val024)
                .HasMaxLength(60)
                .HasColumnName("VAL_024");
            entity.Property(e => e.Val025)
                .HasMaxLength(60)
                .HasColumnName("VAL_025");
            entity.Property(e => e.Val026)
                .HasMaxLength(60)
                .HasColumnName("VAL_026");
            entity.Property(e => e.Val027)
                .HasMaxLength(60)
                .HasColumnName("VAL_027");
            entity.Property(e => e.Val028)
                .HasMaxLength(60)
                .HasColumnName("VAL_028");
            entity.Property(e => e.Val029)
                .HasMaxLength(60)
                .HasColumnName("VAL_029");
            entity.Property(e => e.Val030)
                .HasMaxLength(60)
                .HasColumnName("VAL_030");
            entity.Property(e => e.Val031)
                .HasMaxLength(60)
                .HasColumnName("VAL_031");
            entity.Property(e => e.Val032)
                .HasMaxLength(60)
                .HasColumnName("VAL_032");
            entity.Property(e => e.Val033)
                .HasMaxLength(60)
                .HasColumnName("VAL_033");
            entity.Property(e => e.Val034)
                .HasMaxLength(60)
                .HasColumnName("VAL_034");
            entity.Property(e => e.Val035)
                .HasMaxLength(60)
                .HasColumnName("VAL_035");
            entity.Property(e => e.Val036)
                .HasMaxLength(60)
                .HasColumnName("VAL_036");
            entity.Property(e => e.Val037)
                .HasMaxLength(60)
                .HasColumnName("VAL_037");
            entity.Property(e => e.Val038)
                .HasMaxLength(60)
                .HasColumnName("VAL_038");
            entity.Property(e => e.Val039)
                .HasMaxLength(60)
                .HasColumnName("VAL_039");
            entity.Property(e => e.Val040)
                .HasMaxLength(60)
                .HasColumnName("VAL_040");
            entity.Property(e => e.Val041)
                .HasMaxLength(60)
                .HasColumnName("VAL_041");
            entity.Property(e => e.Val042)
                .HasMaxLength(60)
                .HasColumnName("VAL_042");
            entity.Property(e => e.Val043)
                .HasMaxLength(60)
                .HasColumnName("VAL_043");
            entity.Property(e => e.Val044)
                .HasMaxLength(60)
                .HasColumnName("VAL_044");
            entity.Property(e => e.Val045)
                .HasMaxLength(60)
                .HasColumnName("VAL_045");
            entity.Property(e => e.Val046)
                .HasMaxLength(60)
                .HasColumnName("VAL_046");
            entity.Property(e => e.Val047)
                .HasMaxLength(60)
                .HasColumnName("VAL_047");
            entity.Property(e => e.Val048)
                .HasMaxLength(60)
                .HasColumnName("VAL_048");
            entity.Property(e => e.Val049)
                .HasMaxLength(60)
                .HasColumnName("VAL_049");
            entity.Property(e => e.Val050)
                .HasMaxLength(60)
                .HasColumnName("VAL_050");
            entity.Property(e => e.Val051)
                .HasMaxLength(60)
                .HasColumnName("VAL_051");
            entity.Property(e => e.Val052)
                .HasMaxLength(60)
                .HasColumnName("VAL_052");
            entity.Property(e => e.Val053)
                .HasMaxLength(60)
                .HasColumnName("VAL_053");
            entity.Property(e => e.Val054)
                .HasMaxLength(60)
                .HasColumnName("VAL_054");
            entity.Property(e => e.Val055)
                .HasMaxLength(60)
                .HasColumnName("VAL_055");
            entity.Property(e => e.Val056)
                .HasMaxLength(60)
                .HasColumnName("VAL_056");
            entity.Property(e => e.Val057)
                .HasMaxLength(60)
                .HasColumnName("VAL_057");
            entity.Property(e => e.Val058)
                .HasMaxLength(60)
                .HasColumnName("VAL_058");
            entity.Property(e => e.Val059)
                .HasMaxLength(60)
                .HasColumnName("VAL_059");
            entity.Property(e => e.Val060)
                .HasMaxLength(60)
                .HasColumnName("VAL_060");
            entity.Property(e => e.Val061)
                .HasMaxLength(60)
                .HasColumnName("VAL_061");
            entity.Property(e => e.Val062)
                .HasMaxLength(60)
                .HasColumnName("VAL_062");
            entity.Property(e => e.Val063)
                .HasMaxLength(60)
                .HasColumnName("VAL_063");
            entity.Property(e => e.Val064)
                .HasMaxLength(60)
                .HasColumnName("VAL_064");
            entity.Property(e => e.Val065)
                .HasMaxLength(60)
                .HasColumnName("VAL_065");
            entity.Property(e => e.Val066)
                .HasMaxLength(60)
                .HasColumnName("VAL_066");
            entity.Property(e => e.Val067)
                .HasMaxLength(60)
                .HasColumnName("VAL_067");
            entity.Property(e => e.Val068)
                .HasMaxLength(60)
                .HasColumnName("VAL_068");
            entity.Property(e => e.Val069)
                .HasMaxLength(60)
                .HasColumnName("VAL_069");
            entity.Property(e => e.Val070)
                .HasMaxLength(60)
                .HasColumnName("VAL_070");
        });

        modelBuilder.Entity<TKmkSetH>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.CodeVer, e.LimitVer, e.IniVer, e.ResultCd }).HasName("T_KMK_SET_H_PK");

            entity.ToTable("T_KMK_SET_H");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.CodeVer)
                .HasMaxLength(15)
                .HasColumnName("CODE_VER");
            entity.Property(e => e.LimitVer)
                .HasMaxLength(15)
                .HasColumnName("LIMIT_VER");
            entity.Property(e => e.IniVer)
                .HasMaxLength(15)
                .HasColumnName("INI_VER");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.SetData1)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA1");
            entity.Property(e => e.SetData2)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA2");
            entity.Property(e => e.SetData3)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA3");
            entity.Property(e => e.SetData4)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA4");
            entity.Property(e => e.SetData5)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA5");
            entity.Property(e => e.VerChk)
                .HasMaxLength(1)
                .HasColumnName("VER_CHK");
            entity.Property(e => e.WorkNo)
                .HasMaxLength(20)
                .HasColumnName("WORK_NO");
        });

        modelBuilder.Entity<TKmkSum>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt }).HasName("T_KMK_SUM_PK");

            entity.ToTable("T_KMK_SUM");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.CellNm)
                .HasMaxLength(50)
                .HasColumnName("CELL_NM");
            entity.Property(e => e.Fail001)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_001");
            entity.Property(e => e.Fail002)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_002");
            entity.Property(e => e.Fail003)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_003");
            entity.Property(e => e.Fail004)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_004");
            entity.Property(e => e.Fail005)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_005");
            entity.Property(e => e.Fail006)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_006");
            entity.Property(e => e.Fail007)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_007");
            entity.Property(e => e.Fail008)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_008");
            entity.Property(e => e.Fail009)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_009");
            entity.Property(e => e.Fail010)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_010");
            entity.Property(e => e.Fail011)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_011");
            entity.Property(e => e.Fail012)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_012");
            entity.Property(e => e.Fail013)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_013");
            entity.Property(e => e.Fail014)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_014");
            entity.Property(e => e.Fail015)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_015");
            entity.Property(e => e.Fail016)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_016");
            entity.Property(e => e.Fail017)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_017");
            entity.Property(e => e.Fail018)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_018");
            entity.Property(e => e.Fail019)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_019");
            entity.Property(e => e.Fail020)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_020");
            entity.Property(e => e.Fail021)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_021");
            entity.Property(e => e.Fail022)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_022");
            entity.Property(e => e.Fail023)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_023");
            entity.Property(e => e.Fail024)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_024");
            entity.Property(e => e.Fail025)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_025");
            entity.Property(e => e.Fail026)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_026");
            entity.Property(e => e.Fail027)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_027");
            entity.Property(e => e.Fail028)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_028");
            entity.Property(e => e.Fail029)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_029");
            entity.Property(e => e.Fail030)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_030");
            entity.Property(e => e.Fail031)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_031");
            entity.Property(e => e.Fail032)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_032");
            entity.Property(e => e.Fail033)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_033");
            entity.Property(e => e.Fail034)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_034");
            entity.Property(e => e.Fail035)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_035");
            entity.Property(e => e.Fail036)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_036");
            entity.Property(e => e.Fail037)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_037");
            entity.Property(e => e.Fail038)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_038");
            entity.Property(e => e.Fail039)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_039");
            entity.Property(e => e.Fail040)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_040");
            entity.Property(e => e.Fail041)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_041");
            entity.Property(e => e.Fail042)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_042");
            entity.Property(e => e.Fail043)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_043");
            entity.Property(e => e.Fail044)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_044");
            entity.Property(e => e.Fail045)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_045");
            entity.Property(e => e.Fail046)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_046");
            entity.Property(e => e.Fail047)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_047");
            entity.Property(e => e.Fail048)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_048");
            entity.Property(e => e.Fail049)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_049");
            entity.Property(e => e.Fail050)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_050");
            entity.Property(e => e.Fail051)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_051");
            entity.Property(e => e.Fail052)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_052");
            entity.Property(e => e.Fail053)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_053");
            entity.Property(e => e.Fail054)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_054");
            entity.Property(e => e.Fail055)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_055");
            entity.Property(e => e.Fail056)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_056");
            entity.Property(e => e.Fail057)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_057");
            entity.Property(e => e.Fail058)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_058");
            entity.Property(e => e.Fail059)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_059");
            entity.Property(e => e.Fail060)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_060");
            entity.Property(e => e.Fail061)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_061");
            entity.Property(e => e.Fail062)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_062");
            entity.Property(e => e.Fail063)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_063");
            entity.Property(e => e.Fail064)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_064");
            entity.Property(e => e.Fail065)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_065");
            entity.Property(e => e.Fail066)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_066");
            entity.Property(e => e.Fail067)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_067");
            entity.Property(e => e.Fail068)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_068");
            entity.Property(e => e.Fail069)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_069");
            entity.Property(e => e.Fail070)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_070");
            entity.Property(e => e.FailCnt)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_CNT");
            entity.Property(e => e.Fcnt001)
                .HasMaxLength(1)
                .HasColumnName("FCNT_001");
            entity.Property(e => e.Fcnt002)
                .HasMaxLength(1)
                .HasColumnName("FCNT_002");
            entity.Property(e => e.Fcnt003)
                .HasMaxLength(1)
                .HasColumnName("FCNT_003");
            entity.Property(e => e.Fcnt004)
                .HasMaxLength(1)
                .HasColumnName("FCNT_004");
            entity.Property(e => e.Fcnt005)
                .HasMaxLength(1)
                .HasColumnName("FCNT_005");
            entity.Property(e => e.Fcnt006)
                .HasMaxLength(1)
                .HasColumnName("FCNT_006");
            entity.Property(e => e.Fcnt007)
                .HasMaxLength(1)
                .HasColumnName("FCNT_007");
            entity.Property(e => e.Fcnt008)
                .HasMaxLength(1)
                .HasColumnName("FCNT_008");
            entity.Property(e => e.Fcnt009)
                .HasMaxLength(1)
                .HasColumnName("FCNT_009");
            entity.Property(e => e.Fcnt010)
                .HasMaxLength(1)
                .HasColumnName("FCNT_010");
            entity.Property(e => e.Fcnt011)
                .HasMaxLength(1)
                .HasColumnName("FCNT_011");
            entity.Property(e => e.Fcnt012)
                .HasMaxLength(1)
                .HasColumnName("FCNT_012");
            entity.Property(e => e.Fcnt013)
                .HasMaxLength(1)
                .HasColumnName("FCNT_013");
            entity.Property(e => e.Fcnt014)
                .HasMaxLength(1)
                .HasColumnName("FCNT_014");
            entity.Property(e => e.Fcnt015)
                .HasMaxLength(1)
                .HasColumnName("FCNT_015");
            entity.Property(e => e.Fcnt016)
                .HasMaxLength(1)
                .HasColumnName("FCNT_016");
            entity.Property(e => e.Fcnt017)
                .HasMaxLength(1)
                .HasColumnName("FCNT_017");
            entity.Property(e => e.Fcnt018)
                .HasMaxLength(1)
                .HasColumnName("FCNT_018");
            entity.Property(e => e.Fcnt019)
                .HasMaxLength(1)
                .HasColumnName("FCNT_019");
            entity.Property(e => e.Fcnt020)
                .HasMaxLength(1)
                .HasColumnName("FCNT_020");
            entity.Property(e => e.Fcnt021)
                .HasMaxLength(1)
                .HasColumnName("FCNT_021");
            entity.Property(e => e.Fcnt022)
                .HasMaxLength(1)
                .HasColumnName("FCNT_022");
            entity.Property(e => e.Fcnt023)
                .HasMaxLength(1)
                .HasColumnName("FCNT_023");
            entity.Property(e => e.Fcnt024)
                .HasMaxLength(1)
                .HasColumnName("FCNT_024");
            entity.Property(e => e.Fcnt025)
                .HasMaxLength(1)
                .HasColumnName("FCNT_025");
            entity.Property(e => e.Fcnt026)
                .HasMaxLength(1)
                .HasColumnName("FCNT_026");
            entity.Property(e => e.Fcnt027)
                .HasMaxLength(1)
                .HasColumnName("FCNT_027");
            entity.Property(e => e.Fcnt028)
                .HasMaxLength(1)
                .HasColumnName("FCNT_028");
            entity.Property(e => e.Fcnt029)
                .HasMaxLength(1)
                .HasColumnName("FCNT_029");
            entity.Property(e => e.Fcnt030)
                .HasMaxLength(1)
                .HasColumnName("FCNT_030");
            entity.Property(e => e.Fcnt031)
                .HasMaxLength(1)
                .HasColumnName("FCNT_031");
            entity.Property(e => e.Fcnt032)
                .HasMaxLength(1)
                .HasColumnName("FCNT_032");
            entity.Property(e => e.Fcnt033)
                .HasMaxLength(1)
                .HasColumnName("FCNT_033");
            entity.Property(e => e.Fcnt034)
                .HasMaxLength(1)
                .HasColumnName("FCNT_034");
            entity.Property(e => e.Fcnt035)
                .HasMaxLength(1)
                .HasColumnName("FCNT_035");
            entity.Property(e => e.Fcnt036)
                .HasMaxLength(1)
                .HasColumnName("FCNT_036");
            entity.Property(e => e.Fcnt037)
                .HasMaxLength(1)
                .HasColumnName("FCNT_037");
            entity.Property(e => e.Fcnt038)
                .HasMaxLength(1)
                .HasColumnName("FCNT_038");
            entity.Property(e => e.Fcnt039)
                .HasMaxLength(1)
                .HasColumnName("FCNT_039");
            entity.Property(e => e.Fcnt040)
                .HasMaxLength(1)
                .HasColumnName("FCNT_040");
            entity.Property(e => e.Fcnt041)
                .HasMaxLength(1)
                .HasColumnName("FCNT_041");
            entity.Property(e => e.Fcnt042)
                .HasMaxLength(1)
                .HasColumnName("FCNT_042");
            entity.Property(e => e.Fcnt043)
                .HasMaxLength(1)
                .HasColumnName("FCNT_043");
            entity.Property(e => e.Fcnt044)
                .HasMaxLength(1)
                .HasColumnName("FCNT_044");
            entity.Property(e => e.Fcnt045)
                .HasMaxLength(1)
                .HasColumnName("FCNT_045");
            entity.Property(e => e.Fcnt046)
                .HasMaxLength(1)
                .HasColumnName("FCNT_046");
            entity.Property(e => e.Fcnt047)
                .HasMaxLength(1)
                .HasColumnName("FCNT_047");
            entity.Property(e => e.Fcnt048)
                .HasMaxLength(1)
                .HasColumnName("FCNT_048");
            entity.Property(e => e.Fcnt049)
                .HasMaxLength(1)
                .HasColumnName("FCNT_049");
            entity.Property(e => e.Fcnt050)
                .HasMaxLength(1)
                .HasColumnName("FCNT_050");
            entity.Property(e => e.Fcnt051)
                .HasMaxLength(1)
                .HasColumnName("FCNT_051");
            entity.Property(e => e.Fcnt052)
                .HasMaxLength(1)
                .HasColumnName("FCNT_052");
            entity.Property(e => e.Fcnt053)
                .HasMaxLength(1)
                .HasColumnName("FCNT_053");
            entity.Property(e => e.Fcnt054)
                .HasMaxLength(1)
                .HasColumnName("FCNT_054");
            entity.Property(e => e.Fcnt055)
                .HasMaxLength(1)
                .HasColumnName("FCNT_055");
            entity.Property(e => e.Fcnt056)
                .HasMaxLength(1)
                .HasColumnName("FCNT_056");
            entity.Property(e => e.Fcnt057)
                .HasMaxLength(1)
                .HasColumnName("FCNT_057");
            entity.Property(e => e.Fcnt058)
                .HasMaxLength(1)
                .HasColumnName("FCNT_058");
            entity.Property(e => e.Fcnt059)
                .HasMaxLength(1)
                .HasColumnName("FCNT_059");
            entity.Property(e => e.Fcnt060)
                .HasMaxLength(1)
                .HasColumnName("FCNT_060");
            entity.Property(e => e.Fcnt061)
                .HasMaxLength(1)
                .HasColumnName("FCNT_061");
            entity.Property(e => e.Fcnt062)
                .HasMaxLength(1)
                .HasColumnName("FCNT_062");
            entity.Property(e => e.Fcnt063)
                .HasMaxLength(1)
                .HasColumnName("FCNT_063");
            entity.Property(e => e.Fcnt064)
                .HasMaxLength(1)
                .HasColumnName("FCNT_064");
            entity.Property(e => e.Fcnt065)
                .HasMaxLength(1)
                .HasColumnName("FCNT_065");
            entity.Property(e => e.Fcnt066)
                .HasMaxLength(1)
                .HasColumnName("FCNT_066");
            entity.Property(e => e.Fcnt067)
                .HasMaxLength(1)
                .HasColumnName("FCNT_067");
            entity.Property(e => e.Fcnt068)
                .HasMaxLength(1)
                .HasColumnName("FCNT_068");
            entity.Property(e => e.Fcnt069)
                .HasMaxLength(1)
                .HasColumnName("FCNT_069");
            entity.Property(e => e.Fcnt070)
                .HasMaxLength(1)
                .HasColumnName("FCNT_070");
            entity.Property(e => e.Pass001)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_001");
            entity.Property(e => e.Pass002)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_002");
            entity.Property(e => e.Pass003)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_003");
            entity.Property(e => e.Pass004)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_004");
            entity.Property(e => e.Pass005)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_005");
            entity.Property(e => e.Pass006)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_006");
            entity.Property(e => e.Pass007)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_007");
            entity.Property(e => e.Pass008)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_008");
            entity.Property(e => e.Pass009)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_009");
            entity.Property(e => e.Pass010)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_010");
            entity.Property(e => e.Pass011)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_011");
            entity.Property(e => e.Pass012)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_012");
            entity.Property(e => e.Pass013)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_013");
            entity.Property(e => e.Pass014)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_014");
            entity.Property(e => e.Pass015)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_015");
            entity.Property(e => e.Pass016)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_016");
            entity.Property(e => e.Pass017)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_017");
            entity.Property(e => e.Pass018)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_018");
            entity.Property(e => e.Pass019)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_019");
            entity.Property(e => e.Pass020)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_020");
            entity.Property(e => e.Pass021)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_021");
            entity.Property(e => e.Pass022)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_022");
            entity.Property(e => e.Pass023)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_023");
            entity.Property(e => e.Pass024)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_024");
            entity.Property(e => e.Pass025)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_025");
            entity.Property(e => e.Pass026)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_026");
            entity.Property(e => e.Pass027)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_027");
            entity.Property(e => e.Pass028)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_028");
            entity.Property(e => e.Pass029)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_029");
            entity.Property(e => e.Pass030)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_030");
            entity.Property(e => e.Pass031)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_031");
            entity.Property(e => e.Pass032)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_032");
            entity.Property(e => e.Pass033)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_033");
            entity.Property(e => e.Pass034)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_034");
            entity.Property(e => e.Pass035)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_035");
            entity.Property(e => e.Pass036)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_036");
            entity.Property(e => e.Pass037)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_037");
            entity.Property(e => e.Pass038)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_038");
            entity.Property(e => e.Pass039)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_039");
            entity.Property(e => e.Pass040)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_040");
            entity.Property(e => e.Pass041)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_041");
            entity.Property(e => e.Pass042)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_042");
            entity.Property(e => e.Pass043)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_043");
            entity.Property(e => e.Pass044)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_044");
            entity.Property(e => e.Pass045)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_045");
            entity.Property(e => e.Pass046)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_046");
            entity.Property(e => e.Pass047)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_047");
            entity.Property(e => e.Pass048)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_048");
            entity.Property(e => e.Pass049)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_049");
            entity.Property(e => e.Pass050)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_050");
            entity.Property(e => e.Pass051)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_051");
            entity.Property(e => e.Pass052)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_052");
            entity.Property(e => e.Pass053)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_053");
            entity.Property(e => e.Pass054)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_054");
            entity.Property(e => e.Pass055)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_055");
            entity.Property(e => e.Pass056)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_056");
            entity.Property(e => e.Pass057)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_057");
            entity.Property(e => e.Pass058)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_058");
            entity.Property(e => e.Pass059)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_059");
            entity.Property(e => e.Pass060)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_060");
            entity.Property(e => e.Pass061)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_061");
            entity.Property(e => e.Pass062)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_062");
            entity.Property(e => e.Pass063)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_063");
            entity.Property(e => e.Pass064)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_064");
            entity.Property(e => e.Pass065)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_065");
            entity.Property(e => e.Pass066)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_066");
            entity.Property(e => e.Pass067)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_067");
            entity.Property(e => e.Pass068)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_068");
            entity.Property(e => e.Pass069)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_069");
            entity.Property(e => e.Pass070)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_070");
            entity.Property(e => e.PassCnt)
                .HasPrecision(5)
                .HasDefaultValueSql("0")
                .HasColumnName("PASS_CNT");
            entity.Property(e => e.PassRatio)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("PASS_RATIO");
            entity.Property(e => e.Ratio001)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_001");
            entity.Property(e => e.Ratio002)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_002");
            entity.Property(e => e.Ratio003)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_003");
            entity.Property(e => e.Ratio004)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_004");
            entity.Property(e => e.Ratio005)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_005");
            entity.Property(e => e.Ratio006)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_006");
            entity.Property(e => e.Ratio007)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_007");
            entity.Property(e => e.Ratio008)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_008");
            entity.Property(e => e.Ratio009)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_009");
            entity.Property(e => e.Ratio010)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_010");
            entity.Property(e => e.Ratio011)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_011");
            entity.Property(e => e.Ratio012)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_012");
            entity.Property(e => e.Ratio013)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_013");
            entity.Property(e => e.Ratio014)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_014");
            entity.Property(e => e.Ratio015)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_015");
            entity.Property(e => e.Ratio016)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_016");
            entity.Property(e => e.Ratio017)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_017");
            entity.Property(e => e.Ratio018)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_018");
            entity.Property(e => e.Ratio019)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_019");
            entity.Property(e => e.Ratio020)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_020");
            entity.Property(e => e.Ratio021)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_021");
            entity.Property(e => e.Ratio022)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_022");
            entity.Property(e => e.Ratio023)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_023");
            entity.Property(e => e.Ratio024)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_024");
            entity.Property(e => e.Ratio025)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_025");
            entity.Property(e => e.Ratio026)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_026");
            entity.Property(e => e.Ratio027)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_027");
            entity.Property(e => e.Ratio028)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_028");
            entity.Property(e => e.Ratio029)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_029");
            entity.Property(e => e.Ratio030)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_030");
            entity.Property(e => e.Ratio031)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_031");
            entity.Property(e => e.Ratio032)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_032");
            entity.Property(e => e.Ratio033)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_033");
            entity.Property(e => e.Ratio034)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_034");
            entity.Property(e => e.Ratio035)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_035");
            entity.Property(e => e.Ratio036)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_036");
            entity.Property(e => e.Ratio037)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_037");
            entity.Property(e => e.Ratio038)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_038");
            entity.Property(e => e.Ratio039)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_039");
            entity.Property(e => e.Ratio040)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_040");
            entity.Property(e => e.Ratio041)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_041");
            entity.Property(e => e.Ratio042)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_042");
            entity.Property(e => e.Ratio043)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_043");
            entity.Property(e => e.Ratio044)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_044");
            entity.Property(e => e.Ratio045)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_045");
            entity.Property(e => e.Ratio046)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_046");
            entity.Property(e => e.Ratio047)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_047");
            entity.Property(e => e.Ratio048)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_048");
            entity.Property(e => e.Ratio049)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_049");
            entity.Property(e => e.Ratio050)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_050");
            entity.Property(e => e.Ratio051)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_051");
            entity.Property(e => e.Ratio052)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_052");
            entity.Property(e => e.Ratio053)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_053");
            entity.Property(e => e.Ratio054)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_054");
            entity.Property(e => e.Ratio055)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_055");
            entity.Property(e => e.Ratio056)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_056");
            entity.Property(e => e.Ratio057)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_057");
            entity.Property(e => e.Ratio058)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_058");
            entity.Property(e => e.Ratio059)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_059");
            entity.Property(e => e.Ratio060)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_060");
            entity.Property(e => e.Ratio061)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_061");
            entity.Property(e => e.Ratio062)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_062");
            entity.Property(e => e.Ratio063)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_063");
            entity.Property(e => e.Ratio064)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_064");
            entity.Property(e => e.Ratio065)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_065");
            entity.Property(e => e.Ratio066)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_066");
            entity.Property(e => e.Ratio067)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_067");
            entity.Property(e => e.Ratio068)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_068");
            entity.Property(e => e.Ratio069)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_069");
            entity.Property(e => e.Ratio070)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(4,1)")
                .HasColumnName("RATIO_070");
            entity.Property(e => e.Test001)
                .HasMaxLength(60)
                .HasColumnName("TEST_001");
            entity.Property(e => e.Test002)
                .HasMaxLength(60)
                .HasColumnName("TEST_002");
            entity.Property(e => e.Test003)
                .HasMaxLength(60)
                .HasColumnName("TEST_003");
            entity.Property(e => e.Test004)
                .HasMaxLength(60)
                .HasColumnName("TEST_004");
            entity.Property(e => e.Test005)
                .HasMaxLength(60)
                .HasColumnName("TEST_005");
            entity.Property(e => e.Test006)
                .HasMaxLength(60)
                .HasColumnName("TEST_006");
            entity.Property(e => e.Test007)
                .HasMaxLength(60)
                .HasColumnName("TEST_007");
            entity.Property(e => e.Test008)
                .HasMaxLength(60)
                .HasColumnName("TEST_008");
            entity.Property(e => e.Test009)
                .HasMaxLength(60)
                .HasColumnName("TEST_009");
            entity.Property(e => e.Test010)
                .HasMaxLength(60)
                .HasColumnName("TEST_010");
            entity.Property(e => e.Test011)
                .HasMaxLength(60)
                .HasColumnName("TEST_011");
            entity.Property(e => e.Test012)
                .HasMaxLength(60)
                .HasColumnName("TEST_012");
            entity.Property(e => e.Test013)
                .HasMaxLength(60)
                .HasColumnName("TEST_013");
            entity.Property(e => e.Test014)
                .HasMaxLength(60)
                .HasColumnName("TEST_014");
            entity.Property(e => e.Test015)
                .HasMaxLength(60)
                .HasColumnName("TEST_015");
            entity.Property(e => e.Test016)
                .HasMaxLength(60)
                .HasColumnName("TEST_016");
            entity.Property(e => e.Test017)
                .HasMaxLength(60)
                .HasColumnName("TEST_017");
            entity.Property(e => e.Test018)
                .HasMaxLength(60)
                .HasColumnName("TEST_018");
            entity.Property(e => e.Test019)
                .HasMaxLength(60)
                .HasColumnName("TEST_019");
            entity.Property(e => e.Test020)
                .HasMaxLength(60)
                .HasColumnName("TEST_020");
            entity.Property(e => e.Test021)
                .HasMaxLength(60)
                .HasColumnName("TEST_021");
            entity.Property(e => e.Test022)
                .HasMaxLength(60)
                .HasColumnName("TEST_022");
            entity.Property(e => e.Test023)
                .HasMaxLength(60)
                .HasColumnName("TEST_023");
            entity.Property(e => e.Test024)
                .HasMaxLength(60)
                .HasColumnName("TEST_024");
            entity.Property(e => e.Test025)
                .HasMaxLength(60)
                .HasColumnName("TEST_025");
            entity.Property(e => e.Test026)
                .HasMaxLength(60)
                .HasColumnName("TEST_026");
            entity.Property(e => e.Test027)
                .HasMaxLength(60)
                .HasColumnName("TEST_027");
            entity.Property(e => e.Test028)
                .HasMaxLength(60)
                .HasColumnName("TEST_028");
            entity.Property(e => e.Test029)
                .HasMaxLength(60)
                .HasColumnName("TEST_029");
            entity.Property(e => e.Test030)
                .HasMaxLength(60)
                .HasColumnName("TEST_030");
            entity.Property(e => e.Test031)
                .HasMaxLength(60)
                .HasColumnName("TEST_031");
            entity.Property(e => e.Test032)
                .HasMaxLength(60)
                .HasColumnName("TEST_032");
            entity.Property(e => e.Test033)
                .HasMaxLength(60)
                .HasColumnName("TEST_033");
            entity.Property(e => e.Test034)
                .HasMaxLength(60)
                .HasColumnName("TEST_034");
            entity.Property(e => e.Test035)
                .HasMaxLength(60)
                .HasColumnName("TEST_035");
            entity.Property(e => e.Test036)
                .HasMaxLength(60)
                .HasColumnName("TEST_036");
            entity.Property(e => e.Test037)
                .HasMaxLength(60)
                .HasColumnName("TEST_037");
            entity.Property(e => e.Test038)
                .HasMaxLength(60)
                .HasColumnName("TEST_038");
            entity.Property(e => e.Test039)
                .HasMaxLength(60)
                .HasColumnName("TEST_039");
            entity.Property(e => e.Test040)
                .HasMaxLength(60)
                .HasColumnName("TEST_040");
            entity.Property(e => e.Test041)
                .HasMaxLength(60)
                .HasColumnName("TEST_041");
            entity.Property(e => e.Test042)
                .HasMaxLength(60)
                .HasColumnName("TEST_042");
            entity.Property(e => e.Test043)
                .HasMaxLength(60)
                .HasColumnName("TEST_043");
            entity.Property(e => e.Test044)
                .HasMaxLength(60)
                .HasColumnName("TEST_044");
            entity.Property(e => e.Test045)
                .HasMaxLength(60)
                .HasColumnName("TEST_045");
            entity.Property(e => e.Test046)
                .HasMaxLength(60)
                .HasColumnName("TEST_046");
            entity.Property(e => e.Test047)
                .HasMaxLength(60)
                .HasColumnName("TEST_047");
            entity.Property(e => e.Test048)
                .HasMaxLength(60)
                .HasColumnName("TEST_048");
            entity.Property(e => e.Test049)
                .HasMaxLength(60)
                .HasColumnName("TEST_049");
            entity.Property(e => e.Test050)
                .HasMaxLength(60)
                .HasColumnName("TEST_050");
            entity.Property(e => e.Test051)
                .HasMaxLength(60)
                .HasColumnName("TEST_051");
            entity.Property(e => e.Test052)
                .HasMaxLength(60)
                .HasColumnName("TEST_052");
            entity.Property(e => e.Test053)
                .HasMaxLength(60)
                .HasColumnName("TEST_053");
            entity.Property(e => e.Test054)
                .HasMaxLength(60)
                .HasColumnName("TEST_054");
            entity.Property(e => e.Test055)
                .HasMaxLength(60)
                .HasColumnName("TEST_055");
            entity.Property(e => e.Test056)
                .HasMaxLength(60)
                .HasColumnName("TEST_056");
            entity.Property(e => e.Test057)
                .HasMaxLength(60)
                .HasColumnName("TEST_057");
            entity.Property(e => e.Test058)
                .HasMaxLength(60)
                .HasColumnName("TEST_058");
            entity.Property(e => e.Test059)
                .HasMaxLength(60)
                .HasColumnName("TEST_059");
            entity.Property(e => e.Test060)
                .HasMaxLength(60)
                .HasColumnName("TEST_060");
            entity.Property(e => e.Test061)
                .HasMaxLength(60)
                .HasColumnName("TEST_061");
            entity.Property(e => e.Test062)
                .HasMaxLength(60)
                .HasColumnName("TEST_062");
            entity.Property(e => e.Test063)
                .HasMaxLength(60)
                .HasColumnName("TEST_063");
            entity.Property(e => e.Test064)
                .HasMaxLength(60)
                .HasColumnName("TEST_064");
            entity.Property(e => e.Test065)
                .HasMaxLength(60)
                .HasColumnName("TEST_065");
            entity.Property(e => e.Test066)
                .HasMaxLength(60)
                .HasColumnName("TEST_066");
            entity.Property(e => e.Test067)
                .HasMaxLength(60)
                .HasColumnName("TEST_067");
            entity.Property(e => e.Test068)
                .HasMaxLength(60)
                .HasColumnName("TEST_068");
            entity.Property(e => e.Test069)
                .HasMaxLength(60)
                .HasColumnName("TEST_069");
            entity.Property(e => e.Test070)
                .HasMaxLength(60)
                .HasColumnName("TEST_070");
            entity.Property(e => e.TestNo001)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_001");
            entity.Property(e => e.TestNo002)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_002");
            entity.Property(e => e.TestNo003)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_003");
            entity.Property(e => e.TestNo004)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_004");
            entity.Property(e => e.TestNo005)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_005");
            entity.Property(e => e.TestNo006)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_006");
            entity.Property(e => e.TestNo007)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_007");
            entity.Property(e => e.TestNo008)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_008");
            entity.Property(e => e.TestNo009)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_009");
            entity.Property(e => e.TestNo010)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_010");
            entity.Property(e => e.TestNo011)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_011");
            entity.Property(e => e.TestNo012)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_012");
            entity.Property(e => e.TestNo013)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_013");
            entity.Property(e => e.TestNo014)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_014");
            entity.Property(e => e.TestNo015)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_015");
            entity.Property(e => e.TestNo016)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_016");
            entity.Property(e => e.TestNo017)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_017");
            entity.Property(e => e.TestNo018)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_018");
            entity.Property(e => e.TestNo019)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_019");
            entity.Property(e => e.TestNo020)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_020");
            entity.Property(e => e.TestNo021)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_021");
            entity.Property(e => e.TestNo022)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_022");
            entity.Property(e => e.TestNo023)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_023");
            entity.Property(e => e.TestNo024)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_024");
            entity.Property(e => e.TestNo025)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_025");
            entity.Property(e => e.TestNo026)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_026");
            entity.Property(e => e.TestNo027)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_027");
            entity.Property(e => e.TestNo028)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_028");
            entity.Property(e => e.TestNo029)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_029");
            entity.Property(e => e.TestNo030)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_030");
            entity.Property(e => e.TestNo031)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_031");
            entity.Property(e => e.TestNo032)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_032");
            entity.Property(e => e.TestNo033)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_033");
            entity.Property(e => e.TestNo034)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_034");
            entity.Property(e => e.TestNo035)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_035");
            entity.Property(e => e.TestNo036)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_036");
            entity.Property(e => e.TestNo037)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_037");
            entity.Property(e => e.TestNo038)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_038");
            entity.Property(e => e.TestNo039)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_039");
            entity.Property(e => e.TestNo040)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_040");
            entity.Property(e => e.TestNo041)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_041");
            entity.Property(e => e.TestNo042)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_042");
            entity.Property(e => e.TestNo043)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_043");
            entity.Property(e => e.TestNo044)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_044");
            entity.Property(e => e.TestNo045)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_045");
            entity.Property(e => e.TestNo046)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_046");
            entity.Property(e => e.TestNo047)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_047");
            entity.Property(e => e.TestNo048)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_048");
            entity.Property(e => e.TestNo049)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_049");
            entity.Property(e => e.TestNo050)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_050");
            entity.Property(e => e.TestNo051)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_051");
            entity.Property(e => e.TestNo052)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_052");
            entity.Property(e => e.TestNo053)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_053");
            entity.Property(e => e.TestNo054)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_054");
            entity.Property(e => e.TestNo055)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_055");
            entity.Property(e => e.TestNo056)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_056");
            entity.Property(e => e.TestNo057)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_057");
            entity.Property(e => e.TestNo058)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_058");
            entity.Property(e => e.TestNo059)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_059");
            entity.Property(e => e.TestNo060)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_060");
            entity.Property(e => e.TestNo061)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_061");
            entity.Property(e => e.TestNo062)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_062");
            entity.Property(e => e.TestNo063)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_063");
            entity.Property(e => e.TestNo064)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_064");
            entity.Property(e => e.TestNo065)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_065");
            entity.Property(e => e.TestNo066)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_066");
            entity.Property(e => e.TestNo067)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_067");
            entity.Property(e => e.TestNo068)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_068");
            entity.Property(e => e.TestNo069)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_069");
            entity.Property(e => e.TestNo070)
                .HasMaxLength(60)
                .HasColumnName("TEST_NO_070");
            entity.Property(e => e.VerChk)
                .HasMaxLength(1)
                .HasColumnName("VER_CHK");
        });

        modelBuilder.Entity<TLifetimeControl>(entity =>
        {
            entity.HasKey(e => e.StockId).HasName("T_LIFETIME_CONTROL_PK");

            entity.ToTable("T_LIFETIME_CONTROL");

            entity.Property(e => e.StockId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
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
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("RESET_BY");
            entity.Property(e => e.WifiNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("WIFI_NUMBER");
        });

        modelBuilder.Entity<TMainResult>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.ResultCd, e.SerialNo, e.StrTime, e.FinTime }).HasName("T_MAIN_RESULT_PK");

            entity.ToTable("T_MAIN_RESULT");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.SerialNo)
                .HasMaxLength(30)
                .HasColumnName("SERIAL_NO");
            entity.Property(e => e.StrTime)
                .HasMaxLength(8)
                .HasColumnName("STR_TIME");
            entity.Property(e => e.FinTime)
                .HasMaxLength(10)
                .HasColumnName("FIN_TIME");
            entity.Property(e => e.ChkCell)
                .HasMaxLength(15)
                .HasColumnName("CHK_CELL");
            entity.Property(e => e.ChkGrpNo)
                .HasMaxLength(10)
                .HasColumnName("CHK_GRP_NO");
            entity.Property(e => e.ChkModel)
                .HasMaxLength(10)
                .HasColumnName("CHK_MODEL");
            entity.Property(e => e.ChkPcNo)
                .HasMaxLength(30)
                .HasColumnName("CHK_PC_NO");
            entity.Property(e => e.CntFlg)
                .HasMaxLength(20)
                .HasColumnName("CNT_FLG");
            entity.Property(e => e.DataInfo)
                .HasMaxLength(20)
                .HasColumnName("DATA_INFO");
            entity.Property(e => e.Dest)
                .HasMaxLength(20)
                .HasColumnName("DEST");
            entity.Property(e => e.EtcInfo01)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_01");
            entity.Property(e => e.EtcInfo02)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_02");
            entity.Property(e => e.EtcInfo03)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_03");
            entity.Property(e => e.FailTestIdx)
                .HasPrecision(3)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_TEST_IDX");
            entity.Property(e => e.FailTestNo)
                .HasMaxLength(50)
                .HasColumnName("FAIL_TEST_NO");
            entity.Property(e => e.NotCndFlg)
                .HasMaxLength(20)
                .HasColumnName("NOT_CND_FLG");
            entity.Property(e => e.OrdNo)
                .HasMaxLength(20)
                .HasColumnName("ORD_NO");
            entity.Property(e => e.PassFail)
                .HasMaxLength(10)
                .HasColumnName("PASS_FAIL");
            entity.Property(e => e.PreFinTime)
                .HasMaxLength(10)
                .HasColumnName("PRE_FIN_TIME");
            entity.Property(e => e.ProcessTime)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(7,3)")
                .HasColumnName("PROCESS_TIME");
            entity.Property(e => e.RomVer)
                .HasMaxLength(10)
                .HasColumnName("ROM_VER");
            entity.Property(e => e.SerialUsb)
                .HasMaxLength(20)
                .HasColumnName("SERIAL_USB");
            entity.Property(e => e.SupInfo)
                .HasMaxLength(20)
                .HasColumnName("SUP_INFO");
            entity.Property(e => e.Val001)
                .HasMaxLength(20)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(20)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(20)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(20)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(20)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(20)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(20)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(20)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(20)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(20)
                .HasColumnName("VAL_010");
        });

        modelBuilder.Entity<TMainSetD>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.ResultCd }).HasName("T_MAIN_SET_D_PK");

            entity.ToTable("T_MAIN_SET_D");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.Val001)
                .HasMaxLength(60)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(60)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(60)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(60)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(60)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(60)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(60)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(60)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(60)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(60)
                .HasColumnName("VAL_010");
        });

        modelBuilder.Entity<TMainSetH>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.ResultCd }).HasName("T_MAIN_SET_H_PK");

            entity.ToTable("T_MAIN_SET_H");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.PgName2)
                .HasMaxLength(50)
                .HasColumnName("PG_NAME2");
            entity.Property(e => e.PgName3)
                .HasMaxLength(50)
                .HasColumnName("PG_NAME3");
            entity.Property(e => e.PgVer2)
                .HasMaxLength(50)
                .HasColumnName("PG_VER2");
            entity.Property(e => e.PgVer3)
                .HasMaxLength(50)
                .HasColumnName("PG_VER3");
            entity.Property(e => e.SetData1)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA1");
            entity.Property(e => e.VerChk)
                .HasMaxLength(1)
                .HasColumnName("VER_CHK");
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
            entity.Property(e => e.Destination)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DESTINATION");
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
            entity
                .HasNoKey()
                .ToTable("T_SOFTWARE_CONTROL_MAC");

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
            entity.Property(e => e.IdMac)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ID_MAC");
            entity.Property(e => e.MacFile)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MAC_FILE");
            entity.Property(e => e.ModelMac)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL_MAC");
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
            entity.Property(e => e.TypeMac)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_MAC");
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

        modelBuilder.Entity<TSoftwareMacResult>(entity =>
        {
            entity.HasKey(e => new { e.TypeMac, e.ModelMac, e.IdMac, e.PcName }).HasName("T_SOFTWARE_MAC_RESULT_PK");

            entity.ToTable("T_SOFTWARE_MAC_RESULT");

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
            entity.Property(e => e.PcName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PC_NAME");
            entity.Property(e => e.DateUpdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DATE_UPDATE");
            entity.Property(e => e.Result)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("RESULT");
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
            entity
                .HasNoKey()
                .ToTable("T_SOFTWARE_MODEL_MAC");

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

        modelBuilder.Entity<TSoftwareTypeMac>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_SOFTWARE_TYPE_MAC");

            entity.Property(e => e.TypeId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_ID");
            entity.Property(e => e.TypeName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE_NAME");
        });

        modelBuilder.Entity<TSppResult>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.FileName2, e.FileVer2, e.ResultCd, e.SerialNo, e.StrTime, e.FinTime }).HasName("T_SPP_RESULT_PK");

            entity.ToTable("T_SPP_RESULT");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.SerialNo)
                .HasMaxLength(30)
                .HasColumnName("SERIAL_NO");
            entity.Property(e => e.StrTime)
                .HasMaxLength(8)
                .HasColumnName("STR_TIME");
            entity.Property(e => e.FinTime)
                .HasMaxLength(10)
                .HasColumnName("FIN_TIME");
            entity.Property(e => e.ChkCell)
                .HasMaxLength(15)
                .HasColumnName("CHK_CELL");
            entity.Property(e => e.ChkGrpNo)
                .HasMaxLength(10)
                .HasColumnName("CHK_GRP_NO");
            entity.Property(e => e.ChkModel)
                .HasMaxLength(10)
                .HasColumnName("CHK_MODEL");
            entity.Property(e => e.ChkPcNo)
                .HasMaxLength(30)
                .HasColumnName("CHK_PC_NO");
            entity.Property(e => e.CntFlg)
                .HasMaxLength(20)
                .HasColumnName("CNT_FLG");
            entity.Property(e => e.DataInfo)
                .HasMaxLength(20)
                .HasColumnName("DATA_INFO");
            entity.Property(e => e.Dest)
                .HasMaxLength(20)
                .HasColumnName("DEST");
            entity.Property(e => e.EtcInfo01)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_01");
            entity.Property(e => e.EtcInfo02)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_02");
            entity.Property(e => e.EtcInfo03)
                .HasMaxLength(20)
                .HasColumnName("ETC_INFO_03");
            entity.Property(e => e.FailTestIdx)
                .HasPrecision(3)
                .HasDefaultValueSql("0")
                .HasColumnName("FAIL_TEST_IDX");
            entity.Property(e => e.FailTestNo)
                .HasMaxLength(50)
                .HasColumnName("FAIL_TEST_NO");
            entity.Property(e => e.NotCndFlg)
                .HasMaxLength(20)
                .HasColumnName("NOT_CND_FLG");
            entity.Property(e => e.OrdNo)
                .HasMaxLength(20)
                .HasColumnName("ORD_NO");
            entity.Property(e => e.PassFail)
                .HasMaxLength(10)
                .HasColumnName("PASS_FAIL");
            entity.Property(e => e.PreFinTime)
                .HasMaxLength(10)
                .HasColumnName("PRE_FIN_TIME");
            entity.Property(e => e.ProcessTime)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(7,3)")
                .HasColumnName("PROCESS_TIME");
            entity.Property(e => e.RomVer)
                .HasMaxLength(10)
                .HasColumnName("ROM_VER");
            entity.Property(e => e.SerialUsb)
                .HasMaxLength(20)
                .HasColumnName("SERIAL_USB");
            entity.Property(e => e.SupInfo)
                .HasMaxLength(20)
                .HasColumnName("SUP_INFO");
            entity.Property(e => e.Val001)
                .HasMaxLength(20)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(20)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(20)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(20)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(20)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(20)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(20)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(20)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(20)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(20)
                .HasColumnName("VAL_010");
            entity.Property(e => e.Val011)
                .HasMaxLength(20)
                .HasColumnName("VAL_011");
            entity.Property(e => e.Val012)
                .HasMaxLength(20)
                .HasColumnName("VAL_012");
            entity.Property(e => e.Val013)
                .HasMaxLength(20)
                .HasColumnName("VAL_013");
            entity.Property(e => e.Val014)
                .HasMaxLength(20)
                .HasColumnName("VAL_014");
            entity.Property(e => e.Val015)
                .HasMaxLength(20)
                .HasColumnName("VAL_015");
            entity.Property(e => e.Val016)
                .HasMaxLength(20)
                .HasColumnName("VAL_016");
            entity.Property(e => e.Val017)
                .HasMaxLength(20)
                .HasColumnName("VAL_017");
            entity.Property(e => e.Val018)
                .HasMaxLength(20)
                .HasColumnName("VAL_018");
            entity.Property(e => e.Val019)
                .HasMaxLength(20)
                .HasColumnName("VAL_019");
            entity.Property(e => e.Val020)
                .HasMaxLength(20)
                .HasColumnName("VAL_020");
            entity.Property(e => e.Val021)
                .HasMaxLength(20)
                .HasColumnName("VAL_021");
            entity.Property(e => e.Val022)
                .HasMaxLength(20)
                .HasColumnName("VAL_022");
            entity.Property(e => e.Val023)
                .HasMaxLength(20)
                .HasColumnName("VAL_023");
            entity.Property(e => e.Val024)
                .HasMaxLength(20)
                .HasColumnName("VAL_024");
            entity.Property(e => e.Val025)
                .HasMaxLength(20)
                .HasColumnName("VAL_025");
            entity.Property(e => e.Val026)
                .HasMaxLength(20)
                .HasColumnName("VAL_026");
            entity.Property(e => e.Val027)
                .HasMaxLength(20)
                .HasColumnName("VAL_027");
            entity.Property(e => e.Val028)
                .HasMaxLength(20)
                .HasColumnName("VAL_028");
            entity.Property(e => e.Val029)
                .HasMaxLength(20)
                .HasColumnName("VAL_029");
            entity.Property(e => e.Val030)
                .HasMaxLength(20)
                .HasColumnName("VAL_030");
            entity.Property(e => e.Val031)
                .HasMaxLength(20)
                .HasColumnName("VAL_031");
            entity.Property(e => e.Val032)
                .HasMaxLength(20)
                .HasColumnName("VAL_032");
            entity.Property(e => e.Val033)
                .HasMaxLength(20)
                .HasColumnName("VAL_033");
            entity.Property(e => e.Val034)
                .HasMaxLength(20)
                .HasColumnName("VAL_034");
            entity.Property(e => e.Val035)
                .HasMaxLength(20)
                .HasColumnName("VAL_035");
            entity.Property(e => e.Val036)
                .HasMaxLength(20)
                .HasColumnName("VAL_036");
            entity.Property(e => e.Val037)
                .HasMaxLength(20)
                .HasColumnName("VAL_037");
            entity.Property(e => e.Val038)
                .HasMaxLength(20)
                .HasColumnName("VAL_038");
            entity.Property(e => e.Val039)
                .HasMaxLength(20)
                .HasColumnName("VAL_039");
            entity.Property(e => e.Val040)
                .HasMaxLength(20)
                .HasColumnName("VAL_040");
        });

        modelBuilder.Entity<TSppSetD>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.FileName2, e.FileVer2, e.ResultCd }).HasName("T_SPP_SET_D_PK");

            entity.ToTable("T_SPP_SET_D");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.Val001)
                .HasMaxLength(60)
                .HasColumnName("VAL_001");
            entity.Property(e => e.Val002)
                .HasMaxLength(60)
                .HasColumnName("VAL_002");
            entity.Property(e => e.Val003)
                .HasMaxLength(60)
                .HasColumnName("VAL_003");
            entity.Property(e => e.Val004)
                .HasMaxLength(60)
                .HasColumnName("VAL_004");
            entity.Property(e => e.Val005)
                .HasMaxLength(60)
                .HasColumnName("VAL_005");
            entity.Property(e => e.Val006)
                .HasMaxLength(60)
                .HasColumnName("VAL_006");
            entity.Property(e => e.Val007)
                .HasMaxLength(60)
                .HasColumnName("VAL_007");
            entity.Property(e => e.Val008)
                .HasMaxLength(60)
                .HasColumnName("VAL_008");
            entity.Property(e => e.Val009)
                .HasMaxLength(60)
                .HasColumnName("VAL_009");
            entity.Property(e => e.Val010)
                .HasMaxLength(60)
                .HasColumnName("VAL_010");
            entity.Property(e => e.Val011)
                .HasMaxLength(60)
                .HasColumnName("VAL_011");
            entity.Property(e => e.Val012)
                .HasMaxLength(60)
                .HasColumnName("VAL_012");
            entity.Property(e => e.Val013)
                .HasMaxLength(60)
                .HasColumnName("VAL_013");
            entity.Property(e => e.Val014)
                .HasMaxLength(60)
                .HasColumnName("VAL_014");
            entity.Property(e => e.Val015)
                .HasMaxLength(60)
                .HasColumnName("VAL_015");
            entity.Property(e => e.Val016)
                .HasMaxLength(60)
                .HasColumnName("VAL_016");
            entity.Property(e => e.Val017)
                .HasMaxLength(60)
                .HasColumnName("VAL_017");
            entity.Property(e => e.Val018)
                .HasMaxLength(60)
                .HasColumnName("VAL_018");
            entity.Property(e => e.Val019)
                .HasMaxLength(60)
                .HasColumnName("VAL_019");
            entity.Property(e => e.Val020)
                .HasMaxLength(60)
                .HasColumnName("VAL_020");
            entity.Property(e => e.Val021)
                .HasMaxLength(60)
                .HasColumnName("VAL_021");
            entity.Property(e => e.Val022)
                .HasMaxLength(60)
                .HasColumnName("VAL_022");
            entity.Property(e => e.Val023)
                .HasMaxLength(60)
                .HasColumnName("VAL_023");
            entity.Property(e => e.Val024)
                .HasMaxLength(60)
                .HasColumnName("VAL_024");
            entity.Property(e => e.Val025)
                .HasMaxLength(60)
                .HasColumnName("VAL_025");
            entity.Property(e => e.Val026)
                .HasMaxLength(60)
                .HasColumnName("VAL_026");
            entity.Property(e => e.Val027)
                .HasMaxLength(60)
                .HasColumnName("VAL_027");
            entity.Property(e => e.Val028)
                .HasMaxLength(60)
                .HasColumnName("VAL_028");
            entity.Property(e => e.Val029)
                .HasMaxLength(60)
                .HasColumnName("VAL_029");
            entity.Property(e => e.Val030)
                .HasMaxLength(60)
                .HasColumnName("VAL_030");
            entity.Property(e => e.Val031)
                .HasMaxLength(60)
                .HasColumnName("VAL_031");
            entity.Property(e => e.Val032)
                .HasMaxLength(60)
                .HasColumnName("VAL_032");
            entity.Property(e => e.Val033)
                .HasMaxLength(60)
                .HasColumnName("VAL_033");
            entity.Property(e => e.Val034)
                .HasMaxLength(60)
                .HasColumnName("VAL_034");
            entity.Property(e => e.Val035)
                .HasMaxLength(60)
                .HasColumnName("VAL_035");
            entity.Property(e => e.Val036)
                .HasMaxLength(60)
                .HasColumnName("VAL_036");
            entity.Property(e => e.Val037)
                .HasMaxLength(60)
                .HasColumnName("VAL_037");
            entity.Property(e => e.Val038)
                .HasMaxLength(60)
                .HasColumnName("VAL_038");
            entity.Property(e => e.Val039)
                .HasMaxLength(60)
                .HasColumnName("VAL_039");
            entity.Property(e => e.Val040)
                .HasMaxLength(60)
                .HasColumnName("VAL_040");
        });

        modelBuilder.Entity<TSppSetH>(entity =>
        {
            entity.HasKey(e => new { e.ResultType, e.Loc, e.CellNo, e.ResultDt, e.PgName1, e.PgVer1, e.FileName1, e.FileVer1, e.FileName2, e.FileVer2, e.ResultCd }).HasName("T_SPP_SET_H_PK");

            entity.ToTable("T_SPP_SET_H");

            entity.Property(e => e.ResultType)
                .HasMaxLength(1)
                .HasColumnName("RESULT_TYPE");
            entity.Property(e => e.Loc)
                .HasMaxLength(5)
                .HasColumnName("LOC");
            entity.Property(e => e.CellNo)
                .HasMaxLength(15)
                .HasColumnName("CELL_NO");
            entity.Property(e => e.ResultDt)
                .HasMaxLength(10)
                .HasColumnName("RESULT_DT");
            entity.Property(e => e.PgName1)
                .HasMaxLength(30)
                .HasColumnName("PG_NAME1");
            entity.Property(e => e.PgVer1)
                .HasMaxLength(15)
                .HasColumnName("PG_VER1");
            entity.Property(e => e.FileName1)
                .HasMaxLength(100)
                .HasColumnName("FILE_NAME1");
            entity.Property(e => e.FileVer1)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER1");
            entity.Property(e => e.FileName2)
                .HasMaxLength(50)
                .HasColumnName("FILE_NAME2");
            entity.Property(e => e.FileVer2)
                .HasMaxLength(15)
                .HasColumnName("FILE_VER2");
            entity.Property(e => e.ResultCd)
                .HasMaxLength(1)
                .HasColumnName("RESULT_CD");
            entity.Property(e => e.PgName2)
                .HasMaxLength(50)
                .HasColumnName("PG_NAME2");
            entity.Property(e => e.PgName3)
                .HasMaxLength(50)
                .HasColumnName("PG_NAME3");
            entity.Property(e => e.PgVer2)
                .HasMaxLength(50)
                .HasColumnName("PG_VER2");
            entity.Property(e => e.PgVer3)
                .HasMaxLength(50)
                .HasColumnName("PG_VER3");
            entity.Property(e => e.SetData1)
                .HasMaxLength(50)
                .HasColumnName("SET_DATA1");
            entity.Property(e => e.VerChk)
                .HasMaxLength(1)
                .HasColumnName("VER_CHK");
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
        });

        modelBuilder.Entity<TStjigChamp>(entity =>
        {
            entity.HasKey(e => e.Prnumber).HasName("T_STJIG_CHAMP_PK");

            entity.ToTable("T_STJIG_CHAMP");

            entity.Property(e => e.Prnumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PRNUMBER");
            entity.Property(e => e.Champstatus)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CHAMPSTATUS");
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
            entity.Property(e => e.ExchangeRate)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EXCHANGE_RATE");
            entity.Property(e => e.Updatedate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UPDATEDATE");
        });

        modelBuilder.Entity<TStjigDebuging>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("T_STJIG_DEBUGING");

            entity.Property(e => e.DebugDate)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DEBUG_DATE");
            entity.Property(e => e.DebugMember)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DEBUG_MEMBER");
            entity.Property(e => e.StockId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("STOCK_ID");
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
            entity.Property(e => e.ModleName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MODLE_NAME");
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
            entity.Property(e => e.Checkorderdate)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CHECKORDERDATE");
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
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.Modifyfix)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODIFYFIX");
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
            entity.Property(e => e.RevOrder)
                .HasMaxLength(50)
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
            entity.Property(e => e.Subledger)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUBLEDGER");
            entity.Property(e => e.Supplier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUPPLIER");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TYPE");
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
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CELL_INSTOCK");
            entity.Property(e => e.ComputerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.DateDebuging)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DATE_DEBUGING");
            entity.Property(e => e.DateModify1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DATE_MODIFY");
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
            entity.Property(e => e.Document)
                .HasColumnType("CLOB")
                .HasColumnName("DOCUMENT");
            entity.Property(e => e.Fixasset)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FIXASSET");
            entity.Property(e => e.Jigno)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("JIGNO");
            entity.Property(e => e.Jignumber)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("JIGNUMBER");
            entity.Property(e => e.Location)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOCATION");
            entity.Property(e => e.Macaddress)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MACADDRESS");
            entity.Property(e => e.MemberDebuging)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_DEBUGING");
            entity.Property(e => e.MemberReceive)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_RECEIVE");
            entity.Property(e => e.MemberSending)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MEMBER_SENDING");
            entity.Property(e => e.ModelInstock)
                .HasMaxLength(100)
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
            entity.Property(e => e.Remark)
                .HasColumnType("CLOB")
                .HasColumnName("REMARK");
            entity.Property(e => e.Remarknotuprev)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("REMARKNOTUPREV");
            entity.Property(e => e.RevInstock)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REV_INSTOCK");
            entity.Property(e => e.StatusLabel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS_LABEL");
            entity.Property(e => e.StatusStock)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("STATUS_STOCK");
            entity.Property(e => e.Userinline)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USERINLINE");
            entity.Property(e => e.Userreceive)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USERRECEIVE");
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

        modelBuilder.Entity<Test20220419>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TEST_20220419");

            entity.Property(e => e.Test)
                .HasMaxLength(36)
                .IsUnicode(false)
                .HasColumnName("TEST");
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

        modelBuilder.Entity<TestDesign>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("TEST_DESIGN_PK");

            entity.ToTable("TEST_DESIGN");

            entity.Property(e => e.Id)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.CheckerType)
                .IsRequired()
                .HasPrecision(1)
                .HasDefaultValueSql("-1 ")
                .HasColumnName("CHECKER_TYPE");
            entity.Property(e => e.ChekerName)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("CHEKER_NAME");
            entity.Property(e => e.ComputerName)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("COMPUTER_NAME");
            entity.Property(e => e.Failcode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("FAILCODE");
            entity.Property(e => e.Failname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("FAILNAME");
            entity.Property(e => e.Location)
                .HasPrecision(1)
                .HasDefaultValueSql("-1 ")
                .HasColumnName("LOCATION");
            entity.Property(e => e.Log1)
                .IsUnicode(false)
                .HasColumnName("LOG1");
            entity.Property(e => e.Log2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOG2");
            entity.Property(e => e.Log3)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOG3");
            entity.Property(e => e.Log4)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LOG4");
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.ProductSn)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PRODUCT_SN");
            entity.Property(e => e.ProductionType)
                .HasColumnType("NUMBER")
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
            entity.Property(e => e.Result)
                .HasPrecision(1)
                .HasDefaultValueSql("-1 ")
                .HasColumnName("RESULT");
            entity.Property(e => e.Shift)
                .HasPrecision(1)
                .HasDefaultValueSql("-1 ")
                .HasColumnName("SHIFT");
            entity.Property(e => e.StepType)
                .HasColumnType("NUMBER")
                .HasColumnName("STEP_TYPE");
            entity.Property(e => e.StepVersion)
                .HasColumnType("FLOAT")
                .HasColumnName("STEP_VERSION");
        });

        modelBuilder.Entity<V306Pde>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V306_PDE");

            entity.Property(e => e.DeptAbbName)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("DEPT_ABB_NAME");
            entity.Property(e => e.DeptCode)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("DEPT_CODE");
            entity.Property(e => e.DivAbbName)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("DIV_ABB_NAME");
            entity.Property(e => e.DivCls)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("DIV_CLS");
            entity.Property(e => e.WcAbbName)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("WC_ABB_NAME");
            entity.Property(e => e.WcCode)
                .HasMaxLength(12)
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
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CATGORY_TYPE");
        });

        modelBuilder.Entity<VBrMember>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_BR_MEMBER");

            entity.Property(e => e.DeptAbbName)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("DEPT_ABB_NAME");
            entity.Property(e => e.DeptCode)
                .HasMaxLength(12)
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

        modelBuilder.Entity<VChecksheetLog>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_CHECKSHEET_LOG");

            entity.Property(e => e.Id)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.Log)
                .HasColumnType("CLOB")
                .HasColumnName("LOG");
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
        });

        modelBuilder.Entity<VJignetCheckerKmkadj>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_JIGNET_CHECKER_KMKADJ");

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

        modelBuilder.Entity<VJignetCheckerKmkconfirm>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_JIGNET_CHECKER_KMKCONFIRM");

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
            entity.Property(e => e.Model)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.OrderId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ORDER_ID");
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
            entity.Property(e => e.Supplier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SUPPLIER");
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
        modelBuilder.HasSequence("AUTO_INC").IsCyclic();
        modelBuilder.HasSequence("T_IOT_MODEL_SERIES_SEQ");
        modelBuilder.HasSequence("TEST_AUINC_SEQ");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
