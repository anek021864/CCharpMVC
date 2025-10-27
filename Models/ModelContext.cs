using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace JobRequestTDM.Models;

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

    public virtual DbSet<ChangeDue> ChangeDues { get; set; }

    public virtual DbSet<ChangeDueApproval> ChangeDueApprovals { get; set; }

    public virtual DbSet<ChangeDueStatus> ChangeDueStatuses { get; set; }

    public virtual DbSet<DeliverySlip> DeliverySlips { get; set; }

    public virtual DbSet<DeliverySlipApproval> DeliverySlipApprovals { get; set; }

    public virtual DbSet<DeliveryStatus> DeliveryStatuses { get; set; }

    public virtual DbSet<IntraApproval> IntraApprovals { get; set; }

    public virtual DbSet<IntraCompany> IntraCompanies { get; set; }

    public virtual DbSet<IntraStatus> IntraStatuses { get; set; }

    public virtual DbSet<JobRequest> JobRequests { get; set; }

    public virtual DbSet<JobStatus> JobStatuses { get; set; }

    public virtual DbSet<ReceiveHistory> ReceiveHistories { get; set; }

    public virtual DbSet<UrgentJobStatus> UrgentJobStatuses { get; set; }

    public virtual DbSet<ZLogin> ZLogins { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseOracle("Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=192.168.225.218)(PORT=1521))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=tdmtest)));User ID=tdmtest;Password=tdmtest;Persist Security Info=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("TDMTEST")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<Approval>(entity =>
        {
            entity.HasKey(e => new { e.JobNumber, e.StatusId }).HasName("Approval_PK");

            entity.ToTable("Approval");

            entity.Property(e => e.JobNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StatusId)
                .HasMaxLength(5)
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

        modelBuilder.Entity<ChangeDue>(entity =>
        {
            entity.HasKey(e => new { e.JobNumber, e.Times }).HasName("ChangeDue_PK");

            entity.ToTable("ChangeDue");

            entity.Property(e => e.JobNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Times)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CurrentStatusId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CurrentStatusJob)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DueNew)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DueOld)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Reason)
                .HasMaxLength(400)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ChangeDueApproval>(entity =>
        {
            entity.HasKey(e => new { e.Times, e.JobNumber, e.StatusId }).HasName("ChangeDueApproval_PK");

            entity.ToTable("ChangeDueApproval");

            entity.Property(e => e.Times)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.JobNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StatusId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UserId)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ChangeDueStatus>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ChangeDueStatus");

            entity.Property(e => e.Id)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DeliverySlip>(entity =>
        {
            entity.HasKey(e => e.IssueNo);

            entity.ToTable("DeliverySlip");

            entity.Property(e => e.IssueNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.AccountCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.AmountTdm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AmountTDM");
            entity.Property(e => e.Attention)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.AttentionContactName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BudgetCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CostDifStatus)
                .HasMaxLength(20)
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
            entity.Property(e => e.PayWc)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ReasonCostDif)
                .HasMaxLength(400)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Subledger)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TotalAmount)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UnitPriceTdm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UnitPriceTDM");
        });

        modelBuilder.Entity<DeliverySlipApproval>(entity =>
        {
            entity.HasKey(e => new { e.IssueNo, e.StatusId });

            entity.ToTable("DeliverySlipApproval");

            entity.Property(e => e.IssueNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StatusId)
                .HasMaxLength(4)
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
            entity.Property(e => e.Remark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("REMARK");
            entity.Property(e => e.StatusName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<IntraApproval>(entity =>
        {
            entity.HasKey(e => new { e.JobNumber, e.StatusId }).HasName("IntraApproval_PK");

            entity.ToTable("IntraApproval");

            entity.Property(e => e.JobNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StatusId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ApproveDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ApproveId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<IntraCompany>(entity =>
        {
            entity.HasKey(e => e.ControlNumber).HasName("IntraCompany_PK");

            entity.ToTable("IntraCompany");

            entity.Property(e => e.ControlNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.AccountCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BudgetCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ChargWc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ChargWC");
            entity.Property(e => e.CurrentStatusId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.IssueDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.IssueNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.JobNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Subject)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Subledger)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UserId)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<IntraStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("IntraStatus_PK");

            entity.ToTable("IntraStatus");

            entity.Property(e => e.StatusId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Remark)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.StatusName)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<JobRequest>(entity =>
        {
            entity.HasKey(e => e.JobNumber).HasName("JobRequest_PK");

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
            entity.Property(e => e.ApproveNext)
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
            entity.Property(e => e.Deliverydatetdm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DELIVERYDATETDM");
            entity.Property(e => e.DesignCost)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DueOn)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.EstDueDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.EvidencePhone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.IssueDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.JigType)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.JigTypeRemark)
                .HasMaxLength(2000)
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
            entity.Property(e => e.PhoneDate)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PhoneFrom)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PhoneTo)
                .HasMaxLength(20)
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
            entity.Property(e => e.Psrecheck)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("PSRecheck");
            entity.Property(e => e.Qty)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Ratio)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RemarkReturn)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.Remarkdue)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("REMARKDUE");
            entity.Property(e => e.RequesterAccept)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RequesterAcceptReason)
                .HasMaxLength(400)
                .IsUnicode(false);
            entity.Property(e => e.Result)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUS");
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

        modelBuilder.Entity<ReceiveHistory>(entity =>
        {
            entity.HasKey(e => new { e.IssueNo, e.Times }).HasName("ReceiveHistory_PK");

            entity.ToTable("ReceiveHistory");

            entity.Property(e => e.IssueNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Times)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Accept)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.AttachFile)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.InspectionBy)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.InspectionDate)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.InspectionResult)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Receive)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.ReceiveBy)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ReceiveDate)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Reject)
                .HasMaxLength(4)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UrgentJobStatus>(entity =>
        {
            entity.HasKey(e => e.IdStatus).HasName("UrgentJobStatus_PK");

            entity.ToTable("UrgentJobStatus");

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

        modelBuilder.Entity<ZLogin>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("Z_LOGIN_PK");

            entity.ToTable("Z_LOGIN");

            entity.Property(e => e.UserId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("USER_ID");
            entity.Property(e => e.Brand)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BRAND");
            entity.Property(e => e.Dept)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DEPT");
            entity.Property(e => e.Div)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DIV");
            entity.Property(e => e.Firstname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FIRSTNAME");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("GENDER");
            entity.Property(e => e.Lastname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LASTNAME");
            entity.Property(e => e.Mail)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MAIL");
            entity.Property(e => e.Password)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Picture)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PICTURE");
            entity.Property(e => e.Workcenter)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("WORKCENTER");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
