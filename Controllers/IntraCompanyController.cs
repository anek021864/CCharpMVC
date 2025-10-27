using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.DirectoryServices.ActiveDirectory;
using System.Globalization;

namespace JobRequestTDM.Controllers
{
    public class IntraCompanyController : Controller
    {
        private readonly Models.ModelContext TdmDBContext;
        private readonly ModelsPde.ModelContext PdeDBContext;
        private readonly ModelsPdeHT.ModelContext PdeDBHTContext;
        public IntraCompanyController(JobRequestTDM.Models.ModelContext TdmDBContext
            , ModelsPde.ModelContext PdeDBContext,
            ModelsPdeHT.ModelContext pdeDBHTContext)
        {
            this.TdmDBContext = TdmDBContext;
            this.PdeDBContext = PdeDBContext;
            this.PdeDBHTContext = pdeDBHTContext;
        }
        public IActionResult Index()
        {
            return View();
        }
        [Authorize]
        public IActionResult Accept()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> GetWaitAcceptIntraCompany([FromBody] string statusId)
        {
            var arrStatusId = statusId.Split(",");
            var intra = (from i in TdmDBContext.IntraCompanies
                         join j in TdmDBContext.JobRequests
                         on i.JobNumber equals j.JobNumber
                         join d in TdmDBContext.DeliverySlips on j.JobNumber equals d.JobNumber
                         join s in TdmDBContext.IntraStatuses on i.CurrentStatusId equals s.StatusId into sJoin
                         from s in sJoin.DefaultIfEmpty()
                         where arrStatusId.Contains(i.CurrentStatusId)
                         select new
                         {
                             AccountCodeIntra = i.AccountCode,
                             BudgetCodeIntra = i.BudgetCode,
                             ChargWCIntra = i.ChargWc,
                             ControlNumber = i.ControlNumber,
                             SubledgerIntra = i.Subledger,
                             CurrentStatusId = i.CurrentStatusId,
                             IssueDate = i.IssueDate,
                             IssueNo = i.IssueNo,
                             JobNumber = i.JobNumber,
                             UnitPriceTdm = d.UnitPriceTdm,
                             Status = s == null ? "-" : s.StatusName,
                             PartName = j.PartName,
                             PartNo = j.PartNo,
                             Classify = j.Classify,
                             JobType = j.JobType,
                             Qty = j.Qty,
                             DesignCost = j.DesignCost,
                             UnitPrice = j.UnitPrice,
                             ChargeWC = j.ChargeWc,
                             AccountCode = j.AccountCode,
                             BudgetCode = j.BudgetCode,
                             Subledger = j.Subledger

                         }).ToList();
            return Ok(intra);
        }
        [HttpPost]
        public async Task<IActionResult> GetDetailIntraCompany([FromBody] Models.IntraCompany IntraCompany)
        {
            var intra = (from i in TdmDBContext.IntraCompanies
                         join j in TdmDBContext.JobRequests
                         on i.JobNumber equals j.JobNumber
                         join d in TdmDBContext.DeliverySlips on j.JobNumber equals d.JobNumber
                         join s in TdmDBContext.IntraStatuses on i.CurrentStatusId equals s.StatusId into sJoin
                         from s in sJoin.DefaultIfEmpty()
                         where i.JobNumber == IntraCompany.JobNumber
                         select new
                         {
                             AccountCodeIntra = i.AccountCode,
                             BudgetCodeIntra = i.BudgetCode,
                             ChargWCIntra = i.ChargWc,
                             ControlNumber = i.ControlNumber,
                             SubledgerIntra = i.Subledger,
                             CurrentStatusId = i.CurrentStatusId,
                             IssueDate = i.IssueDate,
                             IssueNo = i.IssueNo,
                             JobNumber = i.JobNumber,
                             UnitPriceTdm = d.UnitPriceTdm,
                             Status = s == null ? "-" : s.StatusName,
                             PartName = j.PartName,
                             PartNo = j.PartNo,
                             Classify = j.Classify,
                             JobType = j.JobType,
                             Qty = j.Qty,
                             DesignCost = j.DesignCost,
                             UnitPrice = j.UnitPrice,
                             ChargeWC = j.ChargeWc,
                             AccountCode = j.AccountCode,
                             BudgetCode = j.BudgetCode,
                             Subledger = j.Subledger,
                             Subject = i.Subject


                         }).ToList().FirstOrDefault();
            return Ok(intra);
        }
        [HttpPost]
        public async Task<IActionResult> ApproveIntraCompany([FromBody] Models.IntraCompany IntraCompany)
        {

            try
            {
                var intra = (from i in TdmDBContext.IntraCompanies
                             where i.ControlNumber.Equals(IntraCompany.ControlNumber)
                             select i).ToList().FirstOrDefault();

                var delivery = (from d in TdmDBContext.DeliverySlips
                                where d.JobNumber == intra.JobNumber
                                select d).ToList().FirstOrDefault();


                if (intra != null)
                {
                    //intra.ChargWc = IntraCompany.ChargWc;
                    //intra.AccountCode = IntraCompany.AccountCode;
                    //intra.Subledger = IntraCompany.Subledger;
                    //intra.BudgetCode = IntraCompany.BudgetCode;
                    intra.CurrentStatusId = IntraCompany.CurrentStatusId;
                    delivery.CurrentStatusId = "3";
                    var intraApproval = new Models.IntraApproval
                    {
                        ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                        ApproveId = IntraCompany.UserId,
                        StatusId = IntraCompany.CurrentStatusId,
                        JobNumber = IntraCompany.JobNumber,
                        Remark = IntraCompany.IssueNo
                    };
                    TdmDBContext.IntraApprovals.Add(intraApproval);
                    TdmDBContext.SaveChanges();
                    return Ok();
                }
                return NotFound("ไม่พบข้อมูล การทำ Intra Company");
            }
            catch (Exception ex)
            {
                var ret = ex.InnerException.Message.ToString();
                return StatusCode(405, ex.Message.ToString() + " <> " + ret);
            }

        }
        [HttpPost]
        public async Task<IActionResult> GetApprovalIntraCompany([FromBody] String JobNumber)
        {
            try
            {
                string format = "d/M/yyyy";
                var members = PdeDBContext.TStjigMembers.Where(m => m.Status == "Approve").ToList();
                var RaMembers = PdeDBContext.TStjigMembers.Where(m => m.Status == "Approve").ToList();
                var HtMembers = PdeDBHTContext.TStjigMembers.Where(m => m.Status == "Approve").ToList();
                var TdmMebers = TdmDBContext.ZLogins.ToList();
                var approvals = TdmDBContext.IntraApprovals.Where(i => i.JobNumber == JobNumber).OrderBy(n => Convert.ToInt32(n.StatusId)).ToList();
                var jobStatus = TdmDBContext.IntraStatuses.ToList();

                // var approvals = TdmDBContext.DeliverySlipApprovals.Where(o => o.IssueNo == IssueNo).OrderBy(n => Convert.ToInt32(n.StatusId)).ToList();
                // var jobStatus = TdmDBContext.DeliveryStatuses.ToList();


                var query = (from approval in approvals
                             join RaMember in RaMembers on approval.ApproveId equals RaMember.Empno into RaMemberJoin
                             from RaMemberResult in RaMemberJoin.DefaultIfEmpty()

                             join HtMember in HtMembers on approval.ApproveId equals HtMember.Empno into HtMemberJoin
                             from HtMemberResult in HtMemberJoin.DefaultIfEmpty()

                             join TdmMemberTDM in TdmMebers on approval.ApproveId equals TdmMemberTDM.UserId into memberTDMJoin
                             from TdmMemberResult in memberTDMJoin.DefaultIfEmpty()
                             join jobStatuses in jobStatus on approval.StatusId equals jobStatuses.StatusId

                             select new
                             {
                                 Id = approval.StatusId,
                                 Name = (HtMemberResult?.FirstName ?? RaMemberResult?.FirstName ?? TdmMemberResult?.Firstname ?? "Not found"),
                                 FirstName = (HtMemberResult?.FirstName ?? RaMemberResult?.FirstName ?? TdmMemberResult?.Firstname ?? "Not found"),
                                 LastName = (HtMemberResult?.LastName ?? RaMemberResult?.LastName ?? TdmMemberResult?.Lastname ?? "Not found"),
                                 Position = (HtMemberResult?.PositionId ?? RaMemberResult?.PositionId ?? TdmMemberResult?.Brand ?? "Not found"),
                                 //Name = member.FirstName + " " + member.LastName,
                                 //Name = (member == null ?"["+ memberTDM.Brand + "] "+ memberTDM.Firstname + " "+memberTDM.Lastname: "[" + member.PositionId + "] " + member.FirstName + " " + member.LastName),
                                 //FirstName = (member == null ? memberTDM.Firstname : member.FirstName ),
                                 //DateApprove = Convert.ToDateTime(approval.ApproveDate).ToString("dd-MMM-yyyy"),
                                 DateApprove = DateTime.ParseExact(approval.ApproveDate, format, CultureInfo.InvariantCulture).ToString("d-MMM-yyyy"),
                                 Status = jobStatuses.StatusName,
                                 Remark = approval.Remark,
                                 //WC=""
                                 WC = (HtMemberResult?.Wc ?? RaMemberResult?.Wc ?? TdmMemberResult?.Workcenter ?? "Not found")
                             }).ToList();

                var process = (from p in TdmDBContext.IntraStatuses
                               select p).ToList();

                var result = from p in process
                             join q in query on p.StatusId equals q.Id into queryJoin
                             from q in queryJoin.DefaultIfEmpty()
                             orderby Convert.ToDouble(p.StatusId) ascending
                             select new
                             {
                                 Id = p.StatusId,
                                 //Name = member.FirstName + " " + member.LastName,
                                 Name = q == null ? "-" : q.Name,
                                 FirstName = (q == null ? "-" : q.FirstName),
                                 DateApprove = (q == null ? "-" : q.DateApprove),
                                 Status = p.StatusName,
                                 Remark = (q == null ? "-" : q.Remark),
                                 WC = (q == null ? "-" : q.WC)
                             };
                if (result != null)
                {
                    return Ok(result);
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                var ret = ex.InnerException.Message.ToString();
                return StatusCode(405, ex.Message.ToString() + " <> " + ret);
            }
        }
    }
}
