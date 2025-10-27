using JobRequestTDM.Models;
using JobRequestTDM.ModelsPdeHT;
using JobRequestTDM.ModelsTdm;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging.Signing;
using NuGet.Protocol;
using NuGet.Protocol.Plugins;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;

namespace JobRequestTDM.Controllers
{
    public class DeliverySlipController : Controller
    {
        private readonly Models.ModelContext TdmDBContext;
        private readonly ModelsPde.ModelContext PdeDBContext;
        private readonly ModelsPdeHT.ModelContext PdeDBHTContext;
        private readonly ModelsPdeActual.ModelContext PdeDBActualContext;
        private readonly IConfiguration config;
        public DeliverySlipController(
            Models.ModelContext TdmDBContext,
            ModelsPde.ModelContext PdeDBContext,
            ModelsPdeHT.ModelContext pdeDBHTContext,
            ModelsPdeActual.ModelContext pdeDBActualContext,
            IConfiguration config)
        {

            this.TdmDBContext = TdmDBContext;
            this.PdeDBContext = PdeDBContext;
            this.PdeDBHTContext = pdeDBHTContext;
            this.PdeDBActualContext = pdeDBActualContext;
            this.config = config;
        }
        public IActionResult Index()
        {
            return View();
        }
        [Authorize]
        public IActionResult Issue()
        {
            return View();
        }
        [Authorize]
        public IActionResult Check()
        {
            return View();
        }
        [Authorize]
        public IActionResult MgrReCheck()
        {
            return View();
        }

        [Authorize]
        public IActionResult GMReCheck()
        {
            return View();
        }

        [Authorize]
        public IActionResult FMReCheck()
        {
            return View();
        }

        [Authorize]
        public IActionResult PresidentReCheck()
        {
            return View();
        }


        [Authorize]
        public IActionResult TdmSendJig()
        {
            return View();
        }
        [Authorize]
        public IActionResult CloseJob1()
        {
            return View();
        }
        [Authorize]
        public IActionResult CloseJob2()
        {
            return View();
        }
        [Authorize]
        public IActionResult InspectionNG()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetDataInspectionNg([FromBody] String IssueNo)
        {

            var RaMembers = PdeDBContext.TStjigMembers.Where(m => m.Status == "Approve").ToList();
            var HtMembers = PdeDBHTContext.TStjigMembers.Where(m => m.Status == "Approve").ToList();
            var ReceiceHistory = TdmDBContext.ReceiveHistories.ToList();

            var result = (from i in ReceiceHistory

                          join RaMember in RaMembers on i.ReceiveBy equals RaMember.Empno into RaMemberJoin
                          from RaMemberResult in RaMemberJoin.DefaultIfEmpty()

                          join HtMember in HtMembers on i.ReceiveBy equals HtMember.Empno into HtMemberJoin
                          from HtMemberResult in HtMemberJoin.DefaultIfEmpty()

                          join RaMember1 in RaMembers on i.InspectionBy equals RaMember1.Empno into RaMemberJoin1
                          from RaMemberResult1 in RaMemberJoin1.DefaultIfEmpty()
                          join HtMember1 in HtMembers on i.InspectionBy equals HtMember1.Empno into HtMemberJoin1
                          from HtMemberResult1 in HtMemberJoin1.DefaultIfEmpty()
                          where i.IssueNo == IssueNo
                          orderby Convert.ToInt32(i.Times) ascending
                          select new
                          {
                              IssueNo = i.IssueNo,
                              ReceiveBy = RaMemberResult?.FirstName ?? HtMemberResult?.FirstName ??"-",
                              ReceiveDate = i.ReceiveDate,
                              InspectionBy = RaMemberResult1?.FirstName ?? HtMemberResult1?.FirstName ??"-",
                              InspectionDate = i.InspectionDate,
                              InspectionResult = i.InspectionResult,
                              Reject = i.Reject
                          }
                          ).ToList();
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> SetToPdeReceive([FromBody] String IssueNo)
        {
            try
            {
                var result = (from i in TdmDBContext.DeliverySlips
                              where i.IssueNo == IssueNo
                              select i)
                              .ToList().FirstOrDefault();
                result.CurrentStatusId = "3";
                TdmDBContext.SaveChanges();
                return Ok();
            }
            catch (Exception ex) {
                return BadRequest(ex.Message);
            }
           
        }

        [HttpPost]
        public async Task<IActionResult> GetApprovalDeliverySlip([FromBody] String IssueNo)
        {
            try
            {
                string format = "d/M/yyyy";
               // var members = PdeDBContext.TStjigMembers.Where(m => m.Status == "Approve").ToList();
              

                var RaMembers = PdeDBContext.TStjigMembers.Where(m => m.Status == "Approve").ToList();
                var HtMembers = PdeDBHTContext.TStjigMembers.Where(m => m.Status == "Approve").ToList();
                var TdmMebers = TdmDBContext.ZLogins.ToList();
                var approvals = TdmDBContext.DeliverySlipApprovals.Where(o => o.IssueNo == IssueNo).OrderBy(n => Convert.ToInt32(n.StatusId)).ToList();
                var jobStatus = TdmDBContext.DeliveryStatuses.ToList();

                var query = (from approval in approvals
                             join RaMember in RaMembers on approval.UserId equals RaMember.Empno into RaMemberJoin
                             from RaMemberResult in RaMemberJoin.DefaultIfEmpty()

                             join HtMember in HtMembers on approval.UserId equals HtMember.Empno into HtMemberJoin
                             from HtMemberResult in HtMemberJoin.DefaultIfEmpty()

                             join TdmMemberTDM in TdmMebers on approval.UserId equals TdmMemberTDM.UserId into memberTDMJoin
                             from TdmMemberResult in memberTDMJoin.DefaultIfEmpty()
                             join jobStatuses in jobStatus on approval.StatusId equals jobStatuses.IdStatus

                             select new
                             {
                                 //Id = approval.StatusId, 
                                 //Name = (member == null ? "[" + memberTDM.Brand + "] " + memberTDM.Firstname + " " + memberTDM.Lastname : "[" + member.PositionId + "] " + member.FirstName + " " + member.LastName),
                                 //FirstName = (member == null ? memberTDM.Firstname : member.FirstName), 
                                 //DateApprove = DateTime.ParseExact(approval.ApproveDate, format, CultureInfo.InvariantCulture).ToString("d-MMM-yyyy"),
                                 //Status = jobStatuses.StatusName,
                                 //Remark = approval.Remark,
                                 //WC = (member == null ? memberTDM.Workcenter : member.Wc)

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

                var process = (from p in TdmDBContext.DeliveryStatuses
                               select p).ToList();

                var result = from p in process
                             join q in query on p.IdStatus equals q.Id into queryJoin
                             from q in queryJoin.DefaultIfEmpty()
                             orderby Convert.ToDouble(p.IdStatus) ascending
                             select new
                             {
                                 Id = p.IdStatus,
                                 Name = q == null ? "-" : "[" + q.Position + "] " + q.FirstName + "  " + q.LastName,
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

        [HttpPost]  
        public async Task<IActionResult> GetDataDeliverySlipDetailForIssue([FromBody] string JobNumber)
        {
            var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == JobNumber).ToList().FirstOrDefault();
            var v306 = (from v in PdeDBContext.V306Pdes
                        where v.WcCode == job.Wcrequest
                        select v).ToList().FirstOrDefault();


            var jobOrder = (from j in TdmDBContext.JobRequests
                            join d in TdmDBContext.DeliverySlips on j.JobNumber equals d.JobNumber into dJoin
                            from d in dJoin.DefaultIfEmpty()
                            where j.JobNumber == JobNumber   
                            select new
                            {
                                JobNumber = j.JobNumber,
                                Model = j.Model,
                                PartName = j.PartName,
                                PartNo = j.PartNo,
                                Qty = j.Qty,
                                Unit = j.Unit,
                                UnitPrice = d == null ?"-" : d.UnitPriceTdm ,
                                Amount = d == null ? "-" : d.AmountTdm ,
                                DeliveryDate = j.DeliveryDate,
                                IssueNo = d == null ? "" : d.IssueNo ,
                                IssueDate = d == null ? "-" : d.IssueDate  ,
                                OrderNumber = j.OrderNo ,
                                ContactPers = j.ContactPers,
                                Division = d == null ? "-" : d.Division,
                                InspectionResult = d == null ? "-" : d.InspectionResult,
                                Remark = d == null ? "-" : d.Remark ,
                                Attention = d == null ? "-" : d.Attention ,
                                DesignCost = j.DesignCost,
                                ChargeWC = j.ChargeWc,
                                AccountCode = j.AccountCode,
                                BudgetCode = j.BudgetCode,
                                Subledger = j.Subledger,
                                EstUnitPrice = j.UnitPrice,
                                TotalCost = j.TotalCost,
                                AmountPde = j.Amount,
                                WCRequest = v306.DeptAbbName
                            }).ToList().FirstOrDefault();


            return Ok(jobOrder);

        }

        [HttpPost]
        public async Task<IActionResult> GetDataDeliverySlipDetail([FromBody] string JobNumber)
        {
            //var jobOrder = TdmDBContext.JobRequests.Where(j => j.JobNumber == JobNumber).ToList().FirstOrDefault();
            //return Ok(jobOrder);


            var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == JobNumber).ToList().FirstOrDefault();
            var v306 = (from v in PdeDBContext.V306Pdes
                        where v.WcCode == job.Wcrequest
                        select v).ToList().FirstOrDefault();



            var delivery = TdmDBContext.DeliverySlips.Where(d=>d.JobNumber == JobNumber).ToList();

            var jobRequest = (from d in delivery
                              join j in TdmDBContext.JobRequests on d.JobNumber equals j.JobNumber
                              select new {
                                  //JobNumber = j.JobNumber,
                                  //Model = j.Model,
                                  //PartName = j.PartName,
                                  //PartNo = j.PartNo,
                                  //Qty = j.Qty,
                                  //Unit = j.Unit,
                                  //UnitPrice = d.UnitPriceTdm,
                                  //Amount = d.AmountTdm,
                                  //DeliveryDate = j.DeliveryDate,
                                  //IssueNo = d.IssueNo,
                                  //IssueDate = d.IssueDate,
                                  //OrderNumber = j.OrderNo,
                                  //ContactPers = d.DivContactName,
                                  //Division = d.Division,
                                  //InspectionResult = d.InspectionResult,
                                  //Remark = d.Remark,
                                  //Attention = d.Attention,
                                  //DesignCost = j.DesignCost, 
                                  //ChargeWC = j.ChargeWc,
                                  //AccountCode = j.AccountCode,
                                  //BudgetCode = j.BudgetCode,
                                  //Subledger = j.Subledger,

                                  JobNumber = j.JobNumber,
                                  Model = j.Model,
                                  PartName = j.PartName,
                                  PartNo = j.PartNo,
                                  Qty = j.Qty,
                                  Unit = j.Unit,
                                  UnitPrice = d == null ? "-" : d.UnitPriceTdm,
                                  Amount = d == null ? "-" : d.AmountTdm,
                                  AmountPde = d == null ? "-" : j.Amount,
                                  DeliveryDate = j.DeliveryDate,
                                  IssueNo = d == null ? "" : d.IssueNo,
                                  IssueDate = d == null ? "-" : d.IssueDate,
                                  OrderNumber = j.OrderNo,
                                  ContactPers = d == null ? "-" : d.DivContactName,
                                  Division = d == null ? "-" : d.Division,
                                  InspectionResult = d == null ? "-" : d.InspectionResult,
                                  Remark = d == null ? "-" : d.Remark,
                                  Attention = d == null ? "-" : d.Attention,
                                  DesignCost = j.DesignCost,
                                  ChargeWC = j.ChargeWc,
                                  AccountCode = j.AccountCode,
                                  BudgetCode = j.BudgetCode,
                                  Subledger = j.Subledger,
                                  EstUnitPrice = j.UnitPrice,
                                  TotalCost = j.TotalCost,
                                  ReasonCostDif = d.ReasonCostDif,
                                  TotalAmount = d.TotalAmount,
                                  DPayWc = d.PayWc,
                                  DAccountCode = d.AccountCode,
                                  DSubledger = d.Subledger,
                                  DBudgetCode = d.BudgetCode,
                                  WCRequest = v306.DeptAbbName

                              }).ToList().FirstOrDefault();


            return Ok(jobRequest);
        }
        [HttpPost]
        //[Authorize]
        public async Task<IActionResult> GetDataDeliverySlip([FromBody] string CurrentStatusId)
        {

            var arrContains = CurrentStatusId.Split(',');
            var delivery = TdmDBContext.DeliverySlips.Where(j => arrContains.Contains(j.CurrentStatusId)).ToList();

            var jobRequest = (from d in delivery
                              join j in TdmDBContext.JobRequests on d.JobNumber equals j.JobNumber
                              select new
                              {
                                  JobNumber = j.JobNumber,
                                  Model = j.Model,
                                  PartName = j.PartName,
                                  PartNo = j.PartNo,
                                  Qty = j.Qty,
                                  Unit = j.Unit,
                                  UnitPrice = j.UnitPrice,
                                  Amount = j.Amount,
                                  DeliveryDate = j.DeliveryDate,
                                  IssueNo = d.IssueNo,
                                  OrderNumber = d.OrderNumber,
                                  Model3D = j.Model3D

                              }).ToList();


            return Ok(jobRequest);
        }


        [HttpPost]
        //[Authorize]
        public async Task<IActionResult> GetDataDeliverySlipWaitFMRecheck([FromBody] string CurrentStatusId)
        {

            var arrContains = CurrentStatusId.Split(',');


            var delivery = (from d in TdmDBContext.DeliverySlips
                       join j in TdmDBContext.JobRequests
                       on d.JobNumber equals j.JobNumber
                       where
                       (arrContains.Contains(d.CurrentStatusId) && ((Convert.ToDouble(d.AmountTdm)+Convert.ToDouble(j.DesignCost)) > 50000) && j.Urgent.ToLower()=="n")
                        || 
                       (arrContains.Contains(d.CurrentStatusId) && j.Urgent.ToLower()=="y" && ((Convert.ToDouble(d.AmountTdm) + Convert.ToDouble(j.DesignCost)) > 50000))
                       select new
                       {
                           d,
                           j
                       }).ToList();

            //var delivery = TdmDBContext.DeliverySlips.Where(j => (arrContains.Contains(j.CurrentStatusId)
            //&& (Convert.ToDouble(j.TotalAmount) > 50000 ) )
            //).ToList();

            var jobRequest = (from d in delivery 
                              select new
                              {
                                  JobNumber = d.j.JobNumber,
                                  Model = d.j.Model,
                                  PartName = d.j.PartName,
                                  PartNo = d.j.PartNo,
                                  Qty = d.j.Qty,
                                  Unit = d.j.Unit,
                                  UnitPrice = d.j.UnitPrice,
                                  Amount = d.j.Amount,
                                  DeliveryDate = d.j.DeliveryDate,
                                  IssueNo = d.d.IssueNo,
                                  OrderNumber = d.d.OrderNumber

                              }).ToList();


            return Ok(jobRequest);
        }


        [HttpPost]
        //[Authorize]
        public async Task<IActionResult> GetDataDeliverySlipWaitPresidentRecheck([FromBody] string CurrentStatusId)
        {

            //var arrContains = CurrentStatusId.Split(',');
            //var delivery = TdmDBContext.DeliverySlips.Where(j => arrContains.Contains(j.CurrentStatusId)
            //&& (Convert.ToDouble(j.TotalAmount) >= 250000) 
            //).ToList();

            var arrContains = CurrentStatusId.Split(',');


            var delivery = (from d in TdmDBContext.DeliverySlips
                            join j in TdmDBContext.JobRequests
                            on d.JobNumber equals j.JobNumber
                            where
                            (arrContains.Contains(d.CurrentStatusId) && ((Convert.ToDouble(d.AmountTdm) + Convert.ToDouble(j.DesignCost)) > 250000))
                            select new
                            {
                                d,
                                j
                            }).ToList();


            var jobRequest = (from d in delivery
                              select new
                              {
                                  JobNumber = d.j.JobNumber,
                                  Model = d.j.Model,
                                  PartName = d.j.PartName,
                                  PartNo = d.j.PartNo,
                                  Qty = d.j.Qty,
                                  Unit = d.j.Unit,
                                  UnitPrice = d.j.UnitPrice,
                                  Amount = d.j.Amount,
                                  DeliveryDate = d.j.DeliveryDate,
                                  IssueNo = d.d.IssueNo,
                                  OrderNumber = d.d.OrderNumber

                              }).ToList();


            return Ok(jobRequest);
        }


        [HttpPost]
        //[Authorize]
        public async Task<IActionResult> GetDataDeliverySlipWaitSendJobToPde([FromBody] string CurrentStatusId)
        {

            var arrContains = CurrentStatusId.Split(',');



            var delivery = (from d in TdmDBContext.DeliverySlips
                       join j in TdmDBContext.JobRequests
                       on d.JobNumber equals j.JobNumber
                       where
                        (d.CurrentStatusId == "2" && d.CostDifStatus == "n" && j.Urgent.ToLower()=="n")
                        ||
                         (d.CurrentStatusId == "2.3" && Convert.ToDouble(d.AmountTdm) + Convert.ToDouble(j.DesignCost) <= 50000 && d.CostDifStatus == "y" )
                        ||
                        (d.CurrentStatusId == "2.4" && (Convert.ToDouble(d.AmountTdm)+ Convert.ToDouble(j.DesignCost) > 50000 && Convert.ToDouble(d.AmountTdm)+ Convert.ToDouble(j.DesignCost) < 250000) && d.CostDifStatus == "y" && j.Urgent.ToLower() == "n")
                        ||
                        (d.CurrentStatusId == "2.5" && Convert.ToDouble(d.AmountTdm)+ Convert.ToDouble(j.DesignCost) >= 250000 && d.CostDifStatus == "y" && j.Urgent.ToLower() == "n")
                        ||
                        (d.CurrentStatusId == "2.4"  && j.Urgent.ToLower() == "y")
                       select new
                       {
                           d,
                           j
                       }).ToList();


            //var delivery = TdmDBContext.DeliverySlips.Where(j =>
            //  (j.CurrentStatusId == "2" && j.CostDifStatus == "n" )
            // ||
            //(j.CurrentStatusId == "2.3" && Convert.ToDouble(j.TotalAmount) <= 50000 && j.CostDifStatus == "y" )
            //||
            //(j.CurrentStatusId == "2.4" && (Convert.ToDouble(j.TotalAmount) > 50000 && Convert.ToDouble(j.TotalAmount) < 250000) && j.CostDifStatus == "y")
            //||
            //  (j.CurrentStatusId == "2.5" && Convert.ToDouble(j.TotalAmount) >= 250000 && j.CostDifStatus == "y")
            //).ToList();

            var jobRequest = (from d in delivery
                              select new
                              {
                                  JobNumber = d.j.JobNumber,
                                  Model = d.j.Model,
                                  PartName = d.j.PartName,
                                  PartNo = d.j.PartNo,
                                  Qty = d.j.Qty,
                                  Unit = d.j.Unit,
                                  UnitPrice = d.j.UnitPrice,
                                  Amount = d.j.Amount,
                                  DeliveryDate = d.j.DeliveryDate,
                                  IssueNo = d.d.IssueNo,
                                  OrderNumber = d.d.OrderNumber

                              }).ToList();


            return Ok(jobRequest);
        }



        [HttpPost]
        //[Authorize]
        public async Task<IActionResult> GetDataWaitSendDeliverySlip([FromBody] string CurrentStatusId)
        {
            //status 2,2.3,2.4,2.5
            var arrContains = CurrentStatusId.Split(',');
            // var delivery = TdmDBContext.DeliverySlips.Where(j => arrContains.Contains(j.CurrentStatusId)).ToList();


            var delivery = TdmDBContext.DeliverySlips.Where(j => (j.CurrentStatusId == "2" && j.CostDifStatus == "n")
            || (j.CurrentStatusId == "2.3" && j.CostDifStatus == "y" && Convert.ToDouble(j.TotalAmount) < 50000)
            || (j.CurrentStatusId == "2.4" && j.CostDifStatus == "y" && Convert.ToDouble(j.TotalAmount) < 250000)
             || (j.CurrentStatusId == "2.5" && j.CostDifStatus == "y" && Convert.ToDouble(j.TotalAmount) >= 250000)
            ).ToList();

            var jobRequest = (from d in delivery
                              join j in TdmDBContext.JobRequests on d.JobNumber equals j.JobNumber
                              select new
                              {
                                  JobNumber = j.JobNumber,
                                  Model = j.Model,
                                  PartName = j.PartName,
                                  PartNo = j.PartNo,
                                  Qty = j.Qty,
                                  Unit = j.Unit,
                                  UnitPrice = j.UnitPrice,
                                  Amount = j.Amount,
                                  DeliveryDate = j.DeliveryDate,
                                  IssueNo = d.IssueNo,
                                  OrderNumber = d.OrderNumber

                              }).ToList();


            return Ok(jobRequest);
        }


        [HttpPost]
        //[Authorize]
        public async Task<IActionResult> GetDataDeliverySlipCostDif([FromBody] string CurrentStatusId)
        {

            var arrContains = CurrentStatusId.Split(',');
            var delivery = TdmDBContext.DeliverySlips.Where(j => arrContains.Contains(j.CurrentStatusId) && j.CostDifStatus=="y").ToList();

            var jobRequest = (from d in delivery
                              join j in TdmDBContext.JobRequests on d.JobNumber equals j.JobNumber
                              select new
                              {
                                  JobNumber = j.JobNumber,
                                  Model = j.Model,
                                  PartName = j.PartName,
                                  PartNo = j.PartNo,
                                  Qty = j.Qty,
                                  Unit = j.Unit,
                                  UnitPrice = j.UnitPrice,
                                  Amount = j.Amount,
                                  DeliveryDate = j.DeliveryDate,
                                  IssueNo = d.IssueNo,
                                  OrderNumber = d.OrderNumber

                              }).ToList();


            return Ok(jobRequest);
        }
        [HttpPost]
        public async Task<IActionResult> Issue([FromBody] Models.DeliverySlip DeliverySlip)
        {
            try
            {
                var deliverySlip = TdmDBContext.DeliverySlips.Where(d => d.IssueNo == DeliverySlip.IssueNo
                && d.CurrentStatusId == "101").ToList().FirstOrDefault();
                if (deliverySlip != null)
                {
                    deliverySlip.UnitPriceTdm = DeliverySlip.UnitPriceTdm;
                    deliverySlip.AmountTdm = DeliverySlip.AmountTdm;
                    deliverySlip.CurrentStatusId = DeliverySlip.CurrentStatusId;
                    deliverySlip.ReasonCostDif = deliverySlip.ReasonCostDif;
                    deliverySlip.TotalAmount = deliverySlip.TotalAmount;

                    var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == DeliverySlip.JobNumber).ToList().FirstOrDefault();
                    var statusId = "12";
                    if (job.Urgent.ToLower() == "y")
                    {
                        statusId = "1011";
                        job.CurrentStatusId = statusId;
                    }
                    else
                    {
                        job.CurrentStatusId = statusId;
                    }

                    var deliveryApproval = TdmDBContext.DeliverySlipApprovals.Where(d=>d.IssueNo == deliverySlip.IssueNo
                    && d.StatusId == deliverySlip.CurrentStatusId).ToList().FirstOrDefault();

                    deliveryApproval.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    deliveryApproval.UserId = DeliverySlip.IssueDelivery;
                    var resultSave = TdmDBContext.SaveChanges();
                    return Ok();
                }
                else
                {
                    TdmDBContext.DeliverySlips.Add(DeliverySlip);
                    var approval = new Models.DeliverySlipApproval
                    {
                        IssueNo = DeliverySlip.IssueNo,
                        StatusId = DeliverySlip.CurrentStatusId,
                        UserId = DeliverySlip.IssueDelivery,
                        ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                        Remark = ""
                    };
                    TdmDBContext.DeliverySlipApprovals.Add(approval);
                    var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == DeliverySlip.JobNumber).ToList().FirstOrDefault();
                    var statusId = "12";
                    if (job.Urgent.ToLower() == "y")
                    {
                       
                        statusId = "1011";
                        job.CurrentStatusId = statusId;
                    }
                    else
                    {
                        job.CurrentStatusId = statusId;
                    }
                    var approval1 = new Models.Approval
                    {
                        UserId = DeliverySlip.IssueDelivery,
                        StatusId = statusId,
                        JobNumber = DeliverySlip.JobNumber,
                        ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                        Remark = ""
                    };
                    TdmDBContext.Approvals.Add(approval1);
                    var resultSave = TdmDBContext.SaveChanges();
                    SendMailRequestCheckDeliverySlip(DeliverySlip.IssueNo);
                    return Ok();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message + " : " + ex.InnerException);
            }
        }

        [HttpPost] 
        [Authorize(Roles = "j3,j4,admin")]
        public async Task<IActionResult> Check([FromBody] Models.DeliverySlip DeliverySlip)
        {
            try
            {
                var deliveryApproval = TdmDBContext.DeliverySlipApprovals.Where(d => d.IssueNo == DeliverySlip.IssueNo
                  && d.StatusId == DeliverySlip.CurrentStatusId).ToList().FirstOrDefault();
                if (deliveryApproval != null)
                {
                    deliveryApproval.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    deliveryApproval.UserId = DeliverySlip.IssueDelivery;
                }
                else
                {
                    var approval = new Models.DeliverySlipApproval
                    {
                        IssueNo = DeliverySlip.IssueNo,
                        StatusId = DeliverySlip.CurrentStatusId,
                        UserId = DeliverySlip.IssueDelivery,
                        ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                        Remark = ""
                    };
                    TdmDBContext.DeliverySlipApprovals.Add(approval);
                }
                
                var job = TdmDBContext.DeliverySlips.Where(j => j.IssueNo == DeliverySlip.IssueNo).ToList().FirstOrDefault();
                var jobRequest = TdmDBContext.JobRequests.Where(j => j.JobNumber == DeliverySlip.JobNumber).ToList().FirstOrDefault();

                //Check Actual cots TDM > Estimate cost TDM
                if (Convert.ToDouble(job.AmountTdm) > Convert.ToDouble(jobRequest.TotalCost))
                {
                    job.CurrentStatusId = DeliverySlip.CurrentStatusId;
                    job.CostDifStatus = "y";
                    TdmDBContext.SaveChanges();
                    SendMailMgrReCheckDeloverySlip(job.IssueNo);
                }
                else
                {
                    job.CurrentStatusId = DeliverySlip.CurrentStatusId;
                    job.CostDifStatus = "n";
                    TdmDBContext.SaveChanges();
                    SendMailRequestSentDeliverySlipToPDE(job.JobNumber);

                }

                if (jobRequest.Wcrequest == "N560" || jobRequest.Wcrequest == "N563")
                {
                    var actualPrice = job.UnitPriceTdm;
                    var jobPde = PdeDBContext.TStjigOrderjigs.Where(j => j.Prnumber == DeliverySlip.JobNumber).ToList().FirstOrDefault();
                    jobPde.ActucPrice = actualPrice;
                    jobPde.CurrencyActual = "THB";
                    jobPde.Status = "ordered";
                    PdeDBContext.SaveChanges();
                }
                else if (jobRequest.Wcrequest == "5600" || jobRequest.Wcrequest == "5603")
                {
                    var actualPrice = job.UnitPriceTdm;
                    var jobPde = PdeDBHTContext.TStjigOrderjigs.Where(j => j.Prnumber == DeliverySlip.JobNumber).ToList().FirstOrDefault();
                    jobPde.ActucPrice = actualPrice;
                    jobPde.CurrencyActual = "THB";
                    jobPde.Status = "ordered";
                    PdeDBHTContext.SaveChanges();

                }
                var resultSave = TdmDBContext.SaveChanges();
               

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message + " : " + ex.InnerException);
            }
        }


        [HttpPost]
        [Authorize(Roles = "m1,admin")]
        public async Task<IActionResult> MgrReCheck([FromBody] Models.DeliverySlip DeliverySlip)
        {
            try
            {
                var deliveryApproval = TdmDBContext.DeliverySlipApprovals.Where(d => d.IssueNo == DeliverySlip.IssueNo
                   && d.StatusId == DeliverySlip.CurrentStatusId).ToList().FirstOrDefault();
                if (deliveryApproval != null)
                {


                    deliveryApproval.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    deliveryApproval.UserId = DeliverySlip.IssueDelivery;
                }
                else
                {
                    var approval = new Models.DeliverySlipApproval
                    {
                        IssueNo = DeliverySlip.IssueNo,
                        StatusId = DeliverySlip.CurrentStatusId,
                        UserId = DeliverySlip.IssueDelivery,
                        ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                        Remark = ""
                    };
                    TdmDBContext.DeliverySlipApprovals.Add(approval);
                }





                var job = TdmDBContext.DeliverySlips.Where(j => j.IssueNo == DeliverySlip.IssueNo).ToList().FirstOrDefault();
                job.CurrentStatusId = DeliverySlip.CurrentStatusId;
                var actualPrice = job.UnitPriceTdm;
                TdmDBContext.SaveChanges();
                SendMailGMReCheckDeloverySlip(job.IssueNo);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message + " : " + ex.InnerException);
            }
        }

        [HttpPost]
        [Authorize(Roles = "m1,gm")]
        public async Task<IActionResult> GMReCheck([FromBody] Models.DeliverySlip DeliverySlip)
        {
            try
            {
                var deliveryApproval = TdmDBContext.DeliverySlipApprovals.Where(d => d.IssueNo == DeliverySlip.IssueNo
                  && d.StatusId == DeliverySlip.CurrentStatusId).ToList().FirstOrDefault();
                if (deliveryApproval != null)
                {


                    deliveryApproval.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    deliveryApproval.UserId = DeliverySlip.IssueDelivery;
                }
                else
                {
                    var approval = new Models.DeliverySlipApproval
                    {
                        IssueNo = DeliverySlip.IssueNo,
                        StatusId = DeliverySlip.CurrentStatusId,
                        UserId = DeliverySlip.IssueDelivery,
                        ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                        Remark = ""
                    };
                    TdmDBContext.DeliverySlipApprovals.Add(approval);
                }
                var job = TdmDBContext.DeliverySlips.Where(j => j.IssueNo == DeliverySlip.IssueNo).ToList().FirstOrDefault();
                job.CurrentStatusId = DeliverySlip.CurrentStatusId;
                var actualPrice = job.UnitPriceTdm;
                TdmDBContext.SaveChanges();
                SendMailRequestGMRecheckDeliverySlip(job.JobNumber);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message + " : " + ex.InnerException);
            }
        }


        [HttpPost]
        [Authorize(Roles = "admin,fm")]
        public async Task<IActionResult> FMReCheck([FromBody] Models.DeliverySlip DeliverySlip)
        {
            try
            {
                var deliveryApproval = TdmDBContext.DeliverySlipApprovals.Where(d => d.IssueNo == DeliverySlip.IssueNo
                   && d.StatusId == DeliverySlip.CurrentStatusId).ToList().FirstOrDefault();
                if (deliveryApproval != null)
                {


                    deliveryApproval.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    deliveryApproval.UserId = DeliverySlip.IssueDelivery;
                }
                else
                {
                    var approval = new Models.DeliverySlipApproval
                    {
                        IssueNo = DeliverySlip.IssueNo,
                        StatusId = DeliverySlip.CurrentStatusId,
                        UserId = DeliverySlip.IssueDelivery,
                        ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                        Remark = ""
                    };
                    TdmDBContext.DeliverySlipApprovals.Add(approval);
                }
                var deliverySlip = TdmDBContext.DeliverySlips.Where(j => j.IssueNo == DeliverySlip.IssueNo).ToList().FirstOrDefault();
                deliverySlip.CurrentStatusId = DeliverySlip.CurrentStatusId;
                var actualPrice = deliverySlip.UnitPriceTdm;
                TdmDBContext.SaveChanges();

                var _JobRequest = TdmDBContext.JobRequests.Where(j => j.JobNumber == deliverySlip.JobNumber).ToList().FirstOrDefault();
                if (_JobRequest.Urgent.ToLower() == "n")
                {
                    if (Convert.ToDouble(deliverySlip.TotalAmount) > 250000)
                    {
                        SendMailPresidentReCheckDeloverySlip(deliverySlip.IssueNo);
                    }
                    else
                    {
                        SendMailRequestSentDeliverySlipToPDE(deliverySlip.IssueNo);
                    }
                }
                else
                {
                    SendMailRequestSentDeliverySlipToPDE(deliverySlip.IssueNo);
                }
                



                //SendMailGMReCheckDeloverySlip(job.IssueNo);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message + " : " + ex.InnerException);
            }
        }

        [HttpPost]
        [Authorize(Roles = "admin,president")]
        public async Task<IActionResult> PresidentReCheck([FromBody] Models.DeliverySlip DeliverySlip)
        {
            try
            {
                var deliveryApproval = TdmDBContext.DeliverySlipApprovals.Where(d => d.IssueNo == DeliverySlip.IssueNo
                  && d.StatusId == DeliverySlip.CurrentStatusId).ToList().FirstOrDefault();
                if (deliveryApproval != null)
                {


                    deliveryApproval.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    deliveryApproval.UserId = DeliverySlip.IssueDelivery;
                }
                else
                {
                    var approval = new Models.DeliverySlipApproval
                    {
                        IssueNo = DeliverySlip.IssueNo,
                        StatusId = DeliverySlip.CurrentStatusId,
                        UserId = DeliverySlip.IssueDelivery,
                        ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                        Remark = ""
                    };
                    TdmDBContext.DeliverySlipApprovals.Add(approval);
                }
                var job = TdmDBContext.DeliverySlips.Where(j => j.IssueNo == DeliverySlip.IssueNo).ToList().FirstOrDefault();
                job.CurrentStatusId = DeliverySlip.CurrentStatusId;
                var actualPrice = job.UnitPriceTdm;
                TdmDBContext.SaveChanges();
                SendMailRequestSentDeliverySlipToPDE(job.IssueNo);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message + " : " + ex.InnerException);
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> SendJobToPde([FromBody] Models.DeliverySlip DeliverySlip)
        {
            try
            {
                var deliveryApproval = TdmDBContext.DeliverySlipApprovals.Where(d => d.IssueNo == DeliverySlip.IssueNo
                   && d.StatusId == DeliverySlip.CurrentStatusId).ToList().FirstOrDefault();
                if (deliveryApproval != null)
                {


                    deliveryApproval.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    deliveryApproval.UserId = DeliverySlip.IssueDelivery;
                }
                else
                {
                    var approval = new Models.DeliverySlipApproval
                    {
                        IssueNo = DeliverySlip.IssueNo,
                        StatusId = DeliverySlip.CurrentStatusId,
                        UserId = DeliverySlip.IssueDelivery,
                        ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                        Remark = ""
                    };
                    TdmDBContext.DeliverySlipApprovals.Add(approval);
                }
                var job = TdmDBContext.DeliverySlips.Where(j => j.IssueNo == DeliverySlip.IssueNo).ToList().FirstOrDefault();
                job.CurrentStatusId = DeliverySlip.CurrentStatusId;
                job.IssueDate = DeliverySlip.IssueDate;
                var actualPrice = job.UnitPriceTdm;
                var jobRequest = TdmDBContext.JobRequests.Where(j => j.JobNumber == DeliverySlip.JobNumber).ToList().FirstOrDefault();
                if (jobRequest.Wcrequest == "N560" || jobRequest.Wcrequest == "N563")
                {
                    var jobPde = PdeDBContext.TStjigOrderjigs.Where(j => j.Prnumber == DeliverySlip.JobNumber).ToList().FirstOrDefault();
                    jobPde.PromisedDate = DeliverySlip.IssueDate;
                    PdeDBContext.SaveChanges();
                }
                else if (jobRequest.Wcrequest == "5600" || jobRequest.Wcrequest == "5603")
                {
                    var jobPde = PdeDBHTContext.TStjigOrderjigs.Where(j => j.Prnumber == DeliverySlip.JobNumber).ToList().FirstOrDefault();
                    jobPde.PromisedDate = DeliverySlip.IssueDate;
                    PdeDBHTContext.SaveChanges();
                }

                TdmDBContext.SaveChanges();
                SendMailRequestReceiveDeliverySlip(job.JobNumber);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message + " : " + ex.InnerException);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CloseJob1([FromBody] Models.DeliverySlip DeliverySlip)
        {
            try
            {
                var deliveryApproval = TdmDBContext.DeliverySlipApprovals.Where(d => d.IssueNo == DeliverySlip.IssueNo
                   && d.StatusId == DeliverySlip.CurrentStatusId).ToList().FirstOrDefault();
                if (deliveryApproval != null)
                {


                    deliveryApproval.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    deliveryApproval.UserId = DeliverySlip.IssueDelivery;
                }
                else
                {
                    var approval = new Models.DeliverySlipApproval
                    {
                        IssueNo = DeliverySlip.IssueNo,
                        StatusId = DeliverySlip.CurrentStatusId,
                        UserId = DeliverySlip.IssueDelivery,
                        ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                        Remark = ""
                    };
                    TdmDBContext.DeliverySlipApprovals.Add(approval);
                }

                var job = TdmDBContext.DeliverySlips.Where(j => j.IssueNo == DeliverySlip.IssueNo).ToList().FirstOrDefault();
                job.CurrentStatusId = DeliverySlip.CurrentStatusId;
                TdmDBContext.SaveChanges();

                var jobRequest = TdmDBContext.JobRequests.Where(j => j.JobNumber == DeliverySlip.JobNumber).ToList().FirstOrDefault();
                if (jobRequest.Wcrequest == "N560" || jobRequest.Wcrequest == "N563")
                {
                    var jobPde = PdeDBContext.TStjigOrderjigs.Where(j => j.Prnumber == DeliverySlip.JobNumber).ToList().FirstOrDefault();
                    if (jobPde != null)
                    {
                        jobPde.ActucPrice = job.UnitPriceTdm;
                        jobPde.CurrencyActual = "THB";
                        PdeDBContext.SaveChanges();
                    };
                }
                else if (jobRequest.Wcrequest == "5600" || jobRequest.Wcrequest == "5603")
                {
                    var jobPde = PdeDBHTContext.TStjigOrderjigs.Where(j => j.Prnumber == DeliverySlip.JobNumber).ToList().FirstOrDefault();
                    if (jobPde != null)
                    {
                        jobPde.ActucPrice = job.UnitPriceTdm;
                        jobPde.CurrencyActual = "THB";
                        PdeDBHTContext.SaveChanges();
                    }
                }
              // SendMailRequestReceiveDeliverySlip(DeliverySlip.IssueNo);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message + " : " + ex.InnerException);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CloseJob2([FromBody] Models.DeliverySlip DeliverySlip)
        {
            try
            {
                var deliveryApproval = TdmDBContext.DeliverySlipApprovals.Where(d => d.IssueNo == DeliverySlip.IssueNo
                   && d.StatusId == DeliverySlip.CurrentStatusId).ToList().FirstOrDefault();
                if (deliveryApproval != null)
                {


                    deliveryApproval.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    deliveryApproval.UserId = DeliverySlip.IssueDelivery;
                }
                else
                {
                    var approval = new Models.DeliverySlipApproval
                    {
                        IssueNo = DeliverySlip.IssueNo,
                        StatusId = DeliverySlip.CurrentStatusId,
                        UserId = DeliverySlip.IssueDelivery,
                        ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                        Remark = ""
                    };
                    TdmDBContext.DeliverySlipApprovals.Add(approval);
                }
                var deliverySlip = TdmDBContext.DeliverySlips.Where(j => j.IssueNo == DeliverySlip.IssueNo).ToList().FirstOrDefault();
                deliverySlip.CurrentStatusId = DeliverySlip.CurrentStatusId;

                var jobRequest = TdmDBContext.JobRequests.Where(j => j.JobNumber == deliverySlip.JobNumber).ToList().FirstOrDefault();

                var cStatus = string.Empty;
                if (jobRequest.Urgent == "Y")
                {
                    cStatus = "1012";
                }
                else
                {
                    cStatus = "13";
                }


                jobRequest.CurrentStatusId = cStatus;

                var approval1 = new Models.Approval
                {
                    UserId = DeliverySlip.IssueDelivery,
                    StatusId = cStatus,
                    JobNumber = jobRequest.JobNumber,
                    ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                    Remark = ""
                };
                TdmDBContext.Approvals.Add(approval1);
                
                //if (jobRequest.Wcrequest == "N560" || jobRequest.Wcrequest == "N563")
                //{
                //    var pdeOrder = PdeDBContext.TStjigOrderjigs.Where(o => o.OrderId == jobRequest.OrderId).ToList().FirstOrDefault();
                //    pdeOrder.Status = "completed_receiving_acceptance";
                //    var resultPdeSave = PdeDBContext.SaveChanges();
                //}
                //else if (jobRequest.Wcrequest == "5600" || jobRequest.Wcrequest == "5603")
                //{
                //    var pdeOrder = PdeDBHTContext.TStjigOrderjigs.Where(o => o.OrderId == jobRequest.OrderId).ToList().FirstOrDefault();
                //    pdeOrder.Status = "completed_receiving_acceptance";
                //    var resultPdeSave = PdeDBHTContext.SaveChanges();
                //}
                var resultSave = TdmDBContext.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message + " : " + ex.InnerException);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Return([FromBody] Models.DeliverySlip DeliverySlip)
        {
            try
            {
                var deliverySlip = TdmDBContext.DeliverySlips.Where(j => j.IssueNo == DeliverySlip.IssueNo).ToList().FirstOrDefault();

                if (deliverySlip != null)
                {
                    deliverySlip.CurrentStatusId = DeliverySlip.CurrentStatusId;
                    var jobRequest = TdmDBContext.JobRequests.Where(j=>j.JobNumber ==deliverySlip.JobNumber).ToList().FirstOrDefault();
                    jobRequest.CurrentStatusId = "11";

                    var approval1 = TdmDBContext.DeliverySlipApprovals.Where(a => a.IssueNo == DeliverySlip.IssueNo && a.StatusId == DeliverySlip.CurrentStatusId).ToList().FirstOrDefault();
                    if (approval1 != null)
                    {
                        approval1.UserId = DeliverySlip.IssueDelivery;
                        approval1.StatusId = DeliverySlip.CurrentStatusId;
                        approval1.IssueNo = DeliverySlip.IssueNo;
                        approval1.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    }
                    else
                    {
                        var approval = new Models.DeliverySlipApproval
                        {
                            UserId = DeliverySlip.IssueDelivery,
                            StatusId = DeliverySlip.CurrentStatusId, 
                            ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                            IssueNo = DeliverySlip.IssueNo,
                            Remark = DeliverySlip.Remark
                        };
                        TdmDBContext.DeliverySlipApprovals.Add(approval);
                    }
                    var resultSave = TdmDBContext.SaveChanges();

                    return Ok();
                }
                else
                {
                    return NotFound("ไม่พบ Job Request");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message + " : " + ex.InnerException);
            }
        }

        private void SendMailRequestCheckDeliverySlip(string Number)
        {
            if (@config["Email:setting"].ToString().ToLower() == "on")
            {

                
                AccountController AccountController = new AccountController(this.TdmDBContext, this.PdeDBContext,this.PdeDBHTContext);
                Mail Mail = new Mail();
                var member = AccountController.GetMemberJ3Up();
                string strMailTo = String.Empty;
                var count = member.Count;
                var index = 0;
                foreach (var item in member)
                {
                    strMailTo += item.Mail;
                    if (index < count - 1)
                    {
                        if (item.Mail != string.Empty)
                        {
                            strMailTo += ",";
                        }
                    }
                    index++;
                }
                StringBuilder sb = new StringBuilder();
                var location = new Uri($"{Request.Scheme}://{Request.Host}");
                string currentUrl = location.AbsoluteUri;

                sb.Remove(0, sb.Length);
                sb.Append("Please confirm the Delivery Slip \r\n");
                sb.Append("Delivery Slip : " + Number + "\r\n");
                sb.Append("\r\n" + currentUrl + "Account/Login?ReturnUrl=%2FDeliverySlip%2FCheck");
                Mail.To = strMailTo;
                Mail.Subject = "[ Job Request TDM ][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request Approve Delivery Slip : " + Number;
                Mail.Body = sb.ToString();
                Mail.Send();
            }

        }
        private void SendMailMgrReCheckDeloverySlip(string Number)
        {
            if (@config["Email:setting"].ToString().ToLower() == "on")
            {
                AccountController AccountController = new AccountController(this.TdmDBContext, this.PdeDBContext, this.PdeDBHTContext);
                Mail Mail = new Mail();
                var member = AccountController.GetMemberManager();
                string strMailTo = String.Empty;
                var count = member.Count;
                var index = 0;
                foreach (var item in member)
                {
                    strMailTo += item.Mail;
                    if (index < count - 1)
                    {
                        if (item.Mail != string.Empty)
                        {
                            strMailTo += ",";
                        }
                    }
                    index++;
                }
                StringBuilder sb = new StringBuilder();
                var location = new Uri($"{Request.Scheme}://{Request.Host}");
                string currentUrl = location.AbsoluteUri;

                sb.Remove(0, sb.Length);
                sb.Append("Please confirm the Delivery Slip \r\n");
                sb.Append("Delivery Slip : " + Number + "\r\n");

                sb.Append("\r\n" + currentUrl + "Account/Login?ReturnUrl=%2FDeliverySlip%2FMgrReCheck");

                Mail.To = strMailTo;
                Mail.Subject = "[ Job Request TDM ][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request Approve Delivery Slip : " + Number;
                Mail.Body = sb.ToString();
                Mail.Send();
            }
        }
        private void SendMailGMReCheckDeloverySlip(string Number)
        {
            if (@config["Email:setting"].ToString().ToLower() == "on")
            {
                AccountController AccountController = new AccountController(this.TdmDBContext, this.PdeDBContext, this.PdeDBHTContext);
                Mail Mail = new Mail();
                var member = AccountController.GetMemberGeneralManager();
                string strMailTo = String.Empty;
                var count = member.Count;
                var index = 0;
                foreach (var item in member)
                {
                    strMailTo += item.Mail;
                    if (index < count - 1)
                    {
                        if (item.Mail != string.Empty)
                        {
                            strMailTo += ",";
                        }
                    }
                    index++;
                }
                StringBuilder sb = new StringBuilder();
                var location = new Uri($"{Request.Scheme}://{Request.Host}");
                string currentUrl = location.AbsoluteUri;

                sb.Remove(0, sb.Length);
                sb.Append("Please confirm the Delivery Slip \r\n");
                sb.Append("Delivery Slip : " + Number + "\r\n");

                sb.Append("\r\n" + currentUrl + "Account/Login?ReturnUrl=%2FDeliverySlip%2FGMReCheck");

                Mail.To = strMailTo;
                Mail.Subject = "[ Job Request TDM ][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request Approve Delivery Slip : " + Number;
                Mail.Body = sb.ToString();
                Mail.Send();
            }
        }

        private void SendMailPresidentReCheckDeloverySlip(string Number)
        {
            if (@config["Email:setting"].ToString().ToLower() == "on")
            {
                AccountController AccountController = new AccountController(this.TdmDBContext, this.PdeDBContext, this.PdeDBHTContext);
                Mail Mail = new Mail();
                var member = AccountController.GetMemberPresident();
                string strMailTo = String.Empty;
                var count = member.Count;
                var index = 0;
                foreach (var item in member)
                {
                    strMailTo += item.Mail;
                    if (index < count - 1)
                    {
                        if (item.Mail != string.Empty)
                        {
                            strMailTo += ",";
                        }
                    }
                    index++;
                }
                StringBuilder sb = new StringBuilder();
                var location = new Uri($"{Request.Scheme}://{Request.Host}");
                string currentUrl = location.AbsoluteUri;

                sb.Remove(0, sb.Length);
                sb.Append("Please confirm the Delivery Slip \r\n");
                sb.Append("Delivery Slip : " + Number + "\r\n");

                sb.Append("\r\n" + currentUrl + "Account/Login?ReturnUrl=%2FDeliverySlip%2FPresidentReCheck");

                Mail.To = strMailTo;
                Mail.Subject = "[ Job Request TDM ][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request Approve Delivery Slip : " + Number;
                Mail.Body = sb.ToString();
                Mail.Send();
            }
        }
        private void SendMailRequestSentDeliverySlipToPDE(string Number)
        {
            if (@config["Email:setting"].ToString().ToLower() == "on")
            {
                AccountController AccountController = new AccountController(this.TdmDBContext, this.PdeDBContext, this.PdeDBHTContext);
                Mail Mail = new Mail();
                var member = AccountController.GetMember();
                string strMailTo = String.Empty;
                var count = member.Count;
                var index = 0;
                foreach (var item in member)
                {
                    strMailTo += item.Mail;
                    if (index < count - 1)
                    {
                        if (item.Mail != string.Empty)
                        {
                            strMailTo += ",";
                        }
                    }
                    index++;
                }
                StringBuilder sb = new StringBuilder();
                var location = new Uri($"{Request.Scheme}://{Request.Host}");
                string currentUrl = location.AbsoluteUri;

                sb.Remove(0, sb.Length);
                sb.Append("Please confirm the Delivery Slip \r\n");
                sb.Append("Delivery Slip : " + Number + "\r\n");
                sb.Append("\r\n" + currentUrl + "Account/Login?ReturnUrl=%2FDeliverySlip%2FTdmSendJig");
                Mail.To = strMailTo;
                Mail.Subject = "[ Job Request TDM ][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request Sent delivery slip to PDE: " + Number;
                Mail.Body = sb.ToString();
                Mail.Send();
            }

        }

        private async void SendMailRequestReceiveDeliverySlip(string Number)
        {
            if (@config["Email:setting"].ToString().ToLower() == "on")
            {
                AccountController AccountController = new AccountController(this.TdmDBContext, this.PdeDBContext, this.PdeDBHTContext);
                Mail Mail = new Mail();
                var result = await AccountController.GetMemberAdminPde(Number);
                if (result is OkObjectResult okObjectResult)
                {
                    var jsonString = okObjectResult.Value.ToJson();

                    var member = JsonSerializer.Deserialize<List<ModelsPde.TStjigMember>>(jsonString);
                    string strMailTo = String.Empty;
                    var count = member.Count;
                    var index = 0;
                    foreach (var item in member)
                    {
                        strMailTo += item.Email;
                        if (index < count - 1)
                        {
                            if (item.Email != string.Empty)
                            {
                                strMailTo += ",";
                            }
                        }
                        index++;
                    }
                    StringBuilder sb = new StringBuilder();
                    var location = new Uri($"{Request.Scheme}://{Request.Host}");
                    string currentUrl = "";
                    if (member[0].Dep.Contains("N"))
                    {
                        currentUrl = @config["PathFile:url-jigId-ra"];
                    }
                    else
                    {
                        currentUrl = @config["PathFile:url-jigId-ht"];
                    }
                    sb.Remove(0, sb.Length);
                    sb.Append("Please confirm the Delivery Slip \r\n");
                    sb.Append("Delivery Slip : " + Number + "\r\n");
                    sb.Append("\r\n" + currentUrl + "?path=View/TDM/ReceiveDeliverySlip.aspx");
                    Mail.To = strMailTo;
                    Mail.Subject = "[ Job Request TDM ][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request Recive Delivery Slip : " + Number;
                    Mail.Body = sb.ToString();
                    Mail.Send();
                }


            }

        }
        private async void SendMailRequestGMRecheckDeliverySlip(string Number)
        {
            if (@config["Email:setting"].ToString().ToLower() == "on")
            {
                AccountController AccountController = new AccountController(this.TdmDBContext, this.PdeDBContext, this.PdeDBHTContext);
                Mail Mail = new Mail();
                var result = await AccountController.GetMemberGMPde(Number);
                if (result is OkObjectResult okObjectResult)
                {
                    var jsonString = okObjectResult.Value.ToJson();

                    var member = JsonSerializer.Deserialize<List<ModelsPde.TStjigMember>>(jsonString);
                    string strMailTo = String.Empty;
                    var count = member.Count;
                    var index = 0;
                    foreach (var item in member)
                    {
                        strMailTo += item.Email;
                        if (index < count - 1)
                        {
                            if (item.Email != string.Empty)
                            {
                                strMailTo += ",";
                            }
                        }
                        index++;
                    }
                    StringBuilder sb = new StringBuilder();
                    var location = new Uri($"{Request.Scheme}://{Request.Host}");
                    string currentUrl = "";
                    if (member[0].Dep.Contains("N"))
                    {
                        currentUrl = @config["PathFile:url-jigId-ra"];
                    }
                    else
                    {
                        currentUrl = @config["PathFile:url-jigId-ht"];
                    }
                    sb.Remove(0, sb.Length);
                    sb.Append("Please confirm the Delivery Slip \r\n");
                    sb.Append("Delivery Slip : " + Number + "\r\n");
                    sb.Append("\r\n" + currentUrl + "?path=View/TDM/ReceiveDeliverySlip.aspx");
                    Mail.To = strMailTo;
                    Mail.Subject = "[ Job Request TDM ][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request Recive Delivery Slip : " + Number;
                    Mail.Body = sb.ToString();
                    Mail.Send();
                }


            }

        }
        private async void SendMailRequestReceiveDeliverySlip_(string Number)
        {
            if (@config["Email:setting"].ToString().ToLower() == "on")
            {
                AccountController AccountController = new AccountController(this.TdmDBContext, this.PdeDBContext,this.PdeDBHTContext);
                Mail Mail = new Mail();
                var result = await AccountController.GetMemberJ4Pde(Number);
                if (result is OkObjectResult okObjectResult)
                {
                    var member = okObjectResult.Value as List<ModelsPde.TStjigMember>;
                    string strMailTo = String.Empty;
                    var count = member.Count;
                    var index = 0;
                    foreach (var item in member)
                    {
                        strMailTo += item.Email;
                        if (index < count - 1)
                        {
                            if (item.Email != string.Empty)
                            {
                                strMailTo += ",";
                            }
                        }
                        index++;
                    }
                    StringBuilder sb = new StringBuilder();
                    var location = new Uri($"{Request.Scheme}://{Request.Host}");
                    string currentUrl = "";
                    if (member[0].Dep.Contains("N"))
                    {
                        currentUrl = @config["PathFile:url-jigId-ra"];
                    }
                    else
                    {
                        currentUrl = @config["PathFile:url-jigId-ht"];
                    }
                    sb.Remove(0, sb.Length);
                    sb.Append("Please confirm the Delivery Slip \r\n");
                    sb.Append("Delivery Slip : " + Number + "\r\n");
                    sb.Append("\r\n" + currentUrl + "?path=View/TDM/ReceiveDeliverySlip.aspx");
                    Mail.To = strMailTo;
                    Mail.Subject = "[ Job Request TDM ][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request Recive Delivery Slip : " + Number;
                    Mail.Body = sb.ToString();
                    Mail.Send();
                }

                 
            }

        }
    }
}
