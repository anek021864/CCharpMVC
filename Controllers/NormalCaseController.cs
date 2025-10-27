using JobRequestTDM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Diagnostics;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging.Signing;
using NuGet.Protocol;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace JobRequestTDM.Controllers
{
    public class NormalCaseController : Controller
    {
        private readonly Models.ModelContext TdmDBContext;
        private readonly ModelsPde.ModelContext PdeDBContext;
        private readonly ModelsPdeHT.ModelContext PdeDBHTContext;
        private readonly IConfiguration config;
        public NormalCaseController(JobRequestTDM.Models.ModelContext TdmDBContext,
            ModelsPde.ModelContext PdeDBContext,
            ModelsPdeHT.ModelContext PdeDBHTContext,
            IConfiguration config)
        {

            this.TdmDBContext = TdmDBContext;
            this.PdeDBContext = PdeDBContext;
            this.PdeDBHTContext = PdeDBHTContext;
            this.config = config;
        }

        public IActionResult Index()
        {
            return View();
        }
        [Authorize]
        public IActionResult EstimateCost()
        {
            //var member = PdeDBContext.TStjigMembers.ToList();
            //Random rnd = new Random();
            //int index = rnd.Next(member.Count);            
            //var result = member[index];




            return View();
        }
        [Authorize]
        public IActionResult MgrCheckJob()
        {
            return View();
        }
        [Authorize]
        public IActionResult GMApproveJob()
        {
            return View();
        }
        public IActionResult PdeConfirm()
        {
            return View();
        }
        [Authorize]
        public IActionResult J3UpCheckJob()
        {
            return View();
        }
        

        [Authorize]
        public IActionResult PORunning()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> GetDataJobRequestWaitPdeComfirm([FromBody] string statusID)
        {
            var arrContains = statusID.Split(',');
            var jobRequest = TdmDBContext.JobRequests.Where(j => arrContains.Contains(j.CurrentStatusId)).ToList();
            return Ok(jobRequest);
        }
        [HttpPost]
        public async Task<IActionResult> GetDataJobRequest([FromBody] string statusID)
        {
            var arrContains = statusID.Split(',');
            var jobRequest = TdmDBContext.JobRequests.Where(j => (arrContains.Contains(j.CurrentStatusId)) 
         
            ).ToList();
            return Ok(jobRequest);
        }
        [HttpPost]
        public async Task<IActionResult> GetDataJobRequestByGM([FromBody] string statusID)
        {
            var arrContains = statusID.Split(',');

            //if (arrContains.Contains("1005"))
            //{
            //    var jobRequest = TdmDBContext.JobRequests.Where(j => j.CurrentStatusId == "1005"
            //    && j.Urgent.ToLower() == "y"
            //    && j.EvidencePhone.ToLower() == "y").ToList();
            //    return Ok(jobRequest);
            //}
            //else {
            //    var jobRequest = TdmDBContext.JobRequests.Where(j => (arrContains.Contains(j.CurrentStatusId))

            //    ).ToList();
            //    return Ok(jobRequest);
            //}

            //var jobRequest1 = TdmDBContext.JobRequests.Where(j => j.CurrentStatusId == "1005"
            //   && j.Urgent.ToLower() == "y"
            //   && j.EvidencePhone.ToLower() == "y").ToList();


            //List<string> statusId = new List<string>();
            //statusId.Add("6");
            //statusId.Add("1006");
            //statusId.Add("1006.1");
            //var jobRequest = (from j in TdmDBContext.JobRequests
            //                  where (j.CurrentStatusId == "1005"
            //    && j.Urgent.ToLower() == "y"
            //    && j.EvidencePhone.ToLower() == "y")
            //    ||
            //    (statusId.Contains(j.CurrentStatusId))
            //                  select j).ToList(); ;


            var result = (from j in TdmDBContext.JobRequests
                          where
                          (j.CurrentStatusId == "6")
                          ||
                          (j.CurrentStatusId == "1006" && Convert.ToDouble(j.Amount) < 50000)
                          ||
                          (j.CurrentStatusId == "1006.1" && Convert.ToDouble(j.Amount) >= 50000)
                          select j
                          ).ToList();


            return Ok(result);



        }


        [HttpPost]
        public async Task<IActionResult> GetDataJobRequestDetail([FromBody] string JobNumber)
        {
            var jobOrder = TdmDBContext.JobRequests.Where(j => j.JobNumber == JobNumber).ToList().FirstOrDefault();
            return Ok(jobOrder);
        }

        [HttpPost]      
        // [Route("GetApprovalDeliverySlip")]
        public async Task<IActionResult> GetApprovalDeliverySlip([FromBody] String IssueNo)
        {
            try
            {
                var members = PdeDBContext.TStjigMembers.ToList();
                var approvals = TdmDBContext.DeliverySlipApprovals.Where(o => o.IssueNo == IssueNo).OrderBy(n => Convert.ToInt32(n.StatusId)).ToList();
                var jobStatus = TdmDBContext.DeliveryStatuses.ToList();


                var query = from approval in approvals
                            join member in members on approval.UserId equals member.Empno
                            join jobStatuses in jobStatus on approval.StatusId equals jobStatuses.IdStatus

                            select new
                            {
                                Id = jobStatuses.IdStatus,
                                Name = member.FirstName + " " + member.LastName,
                                DateApprove = approval.ApproveDate,
                                Status = jobStatuses.StatusName,
                                Remark = approval.Remark
                            };


                if (query != null)
                {
                    return Ok(query);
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
        // [Route("GetApprovalJobRequest")]
        public async Task<IActionResult> GetApprovalJobRequest([FromBody] String JobNumber)
        {
            try
            {
                var RaMembers = PdeDBContext.TStjigMembers.Where(m=>m.Status=="Approve").ToList();
                var HtMembers = PdeDBHTContext.TStjigMembers.Where(m => m.Status == "Approve").ToList();
                var TdmMebers = TdmDBContext.ZLogins.ToList();
                var approvals = TdmDBContext.Approvals.Where(o => o.JobNumber == JobNumber).OrderBy(n => Convert.ToInt32(n.StatusId)).ToList();

                var JobRequest = TdmDBContext.JobRequests.Where(j => j.JobNumber == JobNumber).ToList().FirstOrDefault();
                if (JobRequest.Urgent.ToLower() == "n")
                {
                    var jobStatus = TdmDBContext.JobStatuses.ToList();
                    string format = "d/M/yyyy";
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
                                     Id = approval.StatusId,
                                     Name = (HtMemberResult?.FirstName ?? RaMemberResult?.FirstName ?? TdmMemberResult?.Firstname ?? "Not found"),
                                     FirstName = (HtMemberResult?.FirstName ?? RaMemberResult?.FirstName ?? TdmMemberResult?.Firstname ?? "Not found"),
                                     LastName = (HtMemberResult?.LastName ?? RaMemberResult?.LastName ?? TdmMemberResult?.Lastname ?? "Not found"),
                                     Position = (HtMemberResult?.PositionId ?? RaMemberResult?.PositionId ?? TdmMemberResult?.Brand ?? "Not found"),
                                     DateApprove = DateTime.ParseExact(approval.ApproveDate, format, CultureInfo.InvariantCulture).ToString("d-MMM-yyyy"),
                                     Status = jobStatuses.StatusName,
                                     Remark = approval.Remark,
                                     WC = (HtMemberResult?.Wc ?? RaMemberResult?.Wc ?? TdmMemberResult?.Workcenter ?? "Not found")
                                 }).ToList();
                    var jobTdm = TdmDBContext.JobRequests.Where(j => j.JobNumber == JobNumber && j.CurrentStatusId == "101").ToList().FirstOrDefault();
                    List<string> listProcess = new List<string>();
                    listProcess.Add("1");
                    listProcess.Add("2");
                    listProcess.Add("3");
                    listProcess.Add("4");
                    listProcess.Add("5");
                    listProcess.Add("6");
                    listProcess.Add("10");
                    if (jobTdm != null)
                    {
                        listProcess.Add("10");
                    }
                    var process = (from p in TdmDBContext.JobStatuses
                                   where listProcess.Contains(p.Process)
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
                                     WC = (q == null ? "-" : q.WC),
                                 };

                    if (result != null)
                    {
                        return Ok(result);
                    }
                    return NotFound();
                }
                else
                {
                    var jobStatus = TdmDBContext.UrgentJobStatuses.ToList();
                    string format = "d/M/yyyy";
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
                                     Id = approval.StatusId,
                                     Name = (HtMemberResult?.FirstName ?? RaMemberResult?.FirstName ?? TdmMemberResult?.Firstname ?? "Not found"),
                                     FirstName = (HtMemberResult?.FirstName ?? RaMemberResult?.FirstName ?? TdmMemberResult?.Firstname ?? "Not found"),
                                     LastName = (HtMemberResult?.LastName ?? RaMemberResult?.LastName ?? TdmMemberResult?.Lastname ?? "Not found"),
                                     Position = (HtMemberResult?.PositionId ?? RaMemberResult?.PositionId ?? TdmMemberResult?.Brand ?? "Not found"),
                                     DateApprove = DateTime.ParseExact(approval.ApproveDate, format, CultureInfo.InvariantCulture).ToString("d-MMM-yyyy"),
                                     Status = jobStatuses.StatusName,
                                     Remark = approval.Remark,
                                     WC = (HtMemberResult?.Wc ?? RaMemberResult?.Wc ?? TdmMemberResult?.Workcenter ?? "Not found")
                                 }).ToList();
                    var jobTdm = TdmDBContext.JobRequests.Where(j => j.JobNumber == JobNumber && j.CurrentStatusId == "101").ToList().FirstOrDefault();
                    List<string> listProcess = new List<string>();
                    listProcess.Add("1");
                    listProcess.Add("2");
                    listProcess.Add("3");
                    //listProcess.Add("4");
                    //listProcess.Add("5");
                    //listProcess.Add("6");

                    //if (jobTdm != null)
                    //{
                    //    listProcess.Add("10");
                    //}
                    var process = (from p in TdmDBContext.UrgentJobStatuses
                                   where listProcess.Contains(p.Process)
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
                                     WC = (q == null ? "-" : q.WC),
                                 };

                    if (result != null)
                    {
                        return Ok(result);
                    }
                    return NotFound();
                }
               
            }
            catch (Exception ex)
            {
                return StatusCode(405, ex.Message.ToString());
            }
        }

        //Contact model
        [HttpPost]
        public async Task<IActionResult> TDMPrepare([FromBody] Models.JobRequest _jobrequest)
        {
            try
            {
                var job =  TdmDBContext.JobRequests.Where(j => j.JobNumber == _jobrequest.JobNumber).ToList().FirstOrDefault();

                if (job != null)
                {
                    job.AbilityAdjustment = _jobrequest.AbilityAdjustment;
                    job.AbilityAdjustmentRemark = _jobrequest.AbilityAdjustmentRemark;
                    job.DeliveryDate = _jobrequest.DeliveryDate;
                    job.DueOn = _jobrequest.DueOn;
                    job.DeliveryDateRemark = _jobrequest.DeliveryDateRemark;
                    job.TargetCost = _jobrequest.TargetCost;
                    job.VariableCost = _jobrequest.VariableCost;
                    job.ProcessCost = _jobrequest.ProcessCost;
                    job.TotalCost = _jobrequest.TotalCost;
                    job.Vstarget = _jobrequest.Vstarget;
                    job.Ratio = _jobrequest.Ratio;
                    job.Result = _jobrequest.Result;
                    job.CurrentStatusId = _jobrequest.CurrentStatusId;
                    var approval1= TdmDBContext.Approvals.Where(a=>a.JobNumber==_jobrequest.JobNumber && a.StatusId==_jobrequest.CurrentStatusId).ToList().FirstOrDefault();
                    if (approval1 != null)
                    {
                        approval1.UserId = _jobrequest.Psrecheck;
                        approval1.StatusId = _jobrequest.CurrentStatusId;
                        approval1.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    }
                    else {
                        var approval = new Models.Approval
                        {
                            UserId = _jobrequest.Psrecheck,
                            StatusId = _jobrequest.CurrentStatusId,
                            JobNumber = _jobrequest.JobNumber,
                            ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                            Remark = ""
                        };
                        TdmDBContext.Approvals.Add(approval);
                    }
                    if (job.Wcrequest == "N560" || job.Wcrequest == "N563")
                    {
                        var pdeOrder = PdeDBContext.TStjigOrderjigs.Where(p => p.OrderId == job.OrderId).ToList().FirstOrDefault();
                        if (pdeOrder != null)
                        {
                            pdeOrder.Status = "TDM receive job";
                            PdeDBContext.SaveChanges();
                        }
                        var resultSave = TdmDBContext.SaveChanges();
                    }
                    else if (job.Wcrequest == "5600" || job.Wcrequest == "5603")
                    {
                        var pdeOrder = PdeDBHTContext.TStjigOrderjigs.Where(p => p.OrderId == job.OrderId).ToList().FirstOrDefault();
                        if (pdeOrder != null)
                        {
                            pdeOrder.Status = "TDM receive job";
                            PdeDBHTContext.SaveChanges();
                        }
                        var resultSave = TdmDBContext.SaveChanges();
                    }
                    SendMailRequestCheckEstimate(_jobrequest.JobNumber);
                    return Ok();

                }
                else
                {
                   return NotFound("ไม่พบ Job Request");
                }
            }
            catch (Exception ex) { 
                return BadRequest(ex.Message +" : "+ ex.InnerException);
            }
        }

        [HttpPost]
        //[Authorize(Roles = "j3,j4,m1,admin")]
        public async Task<IActionResult> TDMCheck([FromBody] Models.JobRequest _jobrequest)
        {
            try
            {
                var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == _jobrequest.JobNumber).ToList().FirstOrDefault();

                if (job != null)
                {
                    job.CurrentStatusId = _jobrequest.CurrentStatusId;

                    var approval1 = TdmDBContext.Approvals.Where(a => a.JobNumber == _jobrequest.JobNumber && a.StatusId == _jobrequest.CurrentStatusId).ToList().FirstOrDefault();
                    if (approval1 != null)
                    {
                        approval1.UserId = _jobrequest.Psrecheck;
                        approval1.StatusId = _jobrequest.CurrentStatusId;
                        approval1.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    }
                    else
                    {
                        var approval = new Models.Approval
                        {
                            UserId = _jobrequest.Psrecheck,
                            StatusId = _jobrequest.CurrentStatusId,
                            JobNumber = _jobrequest.JobNumber,
                            ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                            Remark = ""
                        };
                        TdmDBContext.Approvals.Add(approval);
                    }
                    var resultSave = TdmDBContext.SaveChanges();
                    SendMailRequestApproveEstimate(_jobrequest.JobNumber);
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



        [HttpPost]
        //[Authorize(Roles = "j3,j4,m1,admin")]
        public async Task<IActionResult> TDMJ3UpCheckJobUrgent([FromBody] Models.JobRequest _jobrequest)
        {
            try
            {
                var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == _jobrequest.JobNumber).ToList().FirstOrDefault();

                if (job != null)
                {
                    job.CurrentStatusId = _jobrequest.CurrentStatusId;

                    var approval1 = TdmDBContext.Approvals.Where(a => a.JobNumber == _jobrequest.JobNumber && a.StatusId == _jobrequest.CurrentStatusId).ToList().FirstOrDefault();
                    if (approval1 != null)
                    {
                        approval1.UserId = _jobrequest.Psrecheck;
                        approval1.StatusId = _jobrequest.CurrentStatusId;
                        approval1.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    }
                    else
                    {
                        var approval = new Models.Approval
                        {
                            UserId = _jobrequest.Psrecheck,
                            StatusId = _jobrequest.CurrentStatusId,
                            JobNumber = _jobrequest.JobNumber,
                            ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                            Remark = ""
                        };
                        TdmDBContext.Approvals.Add(approval);
                    }
                    var resultSave = TdmDBContext.SaveChanges();
                    SendMailRequestIssuePO(_jobrequest.JobNumber);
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



        [HttpPost]
        //[Authorize(Roles = "j3,j4,m1,admin")]
        public async Task<IActionResult> TDMCheckUrgent([FromBody] Models.JobRequest _jobrequest)
        {
            try
            {
                var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == _jobrequest.JobNumber).ToList().FirstOrDefault();

                if (job != null)
                {
                    job.CurrentStatusId = _jobrequest.CurrentStatusId;

                    var approval1 = TdmDBContext.Approvals.Where(a => a.JobNumber == _jobrequest.JobNumber && a.StatusId == _jobrequest.CurrentStatusId).ToList().FirstOrDefault();
                    if (approval1 != null)
                    {
                        approval1.UserId = _jobrequest.Psrecheck;
                        approval1.StatusId = _jobrequest.CurrentStatusId;
                        approval1.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    }
                    else
                    {
                        var approval = new Models.Approval
                        {
                            UserId = _jobrequest.Psrecheck,
                            StatusId = _jobrequest.CurrentStatusId,
                            JobNumber = _jobrequest.JobNumber,
                            ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                            Remark = ""
                        };
                        TdmDBContext.Approvals.Add(approval);
                    }
                    var resultSave = TdmDBContext.SaveChanges();
                    SendMailRequestJ3UpCheckEstimate(_jobrequest.JobNumber);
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

        [HttpPost]
        [Authorize(Roles = "gm,admin")]
        public async Task<IActionResult> TDMApprove([FromBody] Models.JobRequest _jobrequest)
        {
            try
            {
                var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == _jobrequest.JobNumber).ToList().FirstOrDefault();
                if (job != null)
                {
                    job.CurrentStatusId = _jobrequest.CurrentStatusId;
                    var approval1 = TdmDBContext.Approvals.Where(a => a.JobNumber == _jobrequest.JobNumber && a.StatusId == _jobrequest.CurrentStatusId).ToList().FirstOrDefault();
                    if (approval1 != null)
                    {
                        approval1.UserId = _jobrequest.Psrecheck;
                        approval1.StatusId = _jobrequest.CurrentStatusId;
                        approval1.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    }
                    else
                    {
                        var approval = new Models.Approval
                        {
                            UserId = _jobrequest.Psrecheck,
                            StatusId = _jobrequest.CurrentStatusId,
                            JobNumber = _jobrequest.JobNumber,
                            ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                            Remark = ""
                        };
                        TdmDBContext.Approvals.Add(approval);
                    }


                    if (job.Wcrequest == "N560" || job.Wcrequest == "N563")
                    {
                        var pdeOrder = PdeDBContext.TStjigOrderjigs.Where(p => p.OrderId == job.OrderId).ToList().FirstOrDefault();
                        if (pdeOrder != null)
                        {
                            pdeOrder.Status = "TDM approve job";
                            pdeOrder.ApprovedDate = DateTime.Now.ToString("d/M/yyyy");
                            PdeDBContext.SaveChanges();
                        }
                        var resultSave = TdmDBContext.SaveChanges();
                    }
                    else if (job.Wcrequest == "5600" || job.Wcrequest == "5603")
                    {
                        var pdeOrder = PdeDBHTContext.TStjigOrderjigs.Where(p => p.OrderId == job.OrderId).ToList().FirstOrDefault();
                        if (pdeOrder != null)
                        {
                            pdeOrder.Status = "TDM approve job";
                            pdeOrder.ApprovedDate = DateTime.Now.ToString("d/M/yyyy");
                            PdeDBHTContext.SaveChanges();
                        }
                        var resultSave = TdmDBContext.SaveChanges();
                    }
                    SendMailToPde(_jobrequest.JobNumber);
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


        [HttpPost]
        [Authorize(Roles = "gm,admin")]
        public async Task<IActionResult> TDMApproveUrgent([FromBody] Models.JobRequest _jobrequest)
        {
            try
            {
                var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == _jobrequest.JobNumber).ToList().FirstOrDefault();
                if (job != null)
                {
                    job.CurrentStatusId = _jobrequest.CurrentStatusId;
                    var approval1 = TdmDBContext.Approvals.Where(a => a.JobNumber == _jobrequest.JobNumber && a.StatusId == _jobrequest.CurrentStatusId).ToList().FirstOrDefault();
                    if (approval1 != null)
                    {
                        approval1.UserId = _jobrequest.Psrecheck;
                        approval1.StatusId = _jobrequest.CurrentStatusId;
                        approval1.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                    }
                    else
                    {
                        var approval = new Models.Approval
                        {
                            UserId = _jobrequest.Psrecheck,
                            StatusId = _jobrequest.CurrentStatusId,
                            JobNumber = _jobrequest.JobNumber,
                            ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                            Remark = ""
                        };
                        TdmDBContext.Approvals.Add(approval);
                    }


                    if (job.Wcrequest == "N560" || job.Wcrequest == "N563")
                    {
                        var pdeOrder = PdeDBContext.TStjigOrderjigs.Where(p => p.OrderId == job.OrderId).ToList().FirstOrDefault();
                        if (pdeOrder != null)
                        {
                            pdeOrder.Status = "TDM approve job";
                            pdeOrder.ApprovedDate = DateTime.Now.ToString("d/M/yyyy");
                            PdeDBContext.SaveChanges();
                        }
                        var resultSave = TdmDBContext.SaveChanges();
                    }
                    else if (job.Wcrequest == "5600" || job.Wcrequest == "5603")
                    {
                        var pdeOrder = PdeDBHTContext.TStjigOrderjigs.Where(p => p.OrderId == job.OrderId).ToList().FirstOrDefault();
                        if (pdeOrder != null)
                        {
                            pdeOrder.Status = "TDM approve job";
                            pdeOrder.ApprovedDate = DateTime.Now.ToString("d/M/yyyy");
                            PdeDBHTContext.SaveChanges();
                        }
                        var resultSave = TdmDBContext.SaveChanges();
                    } 
                    SendMailRequestCheckEstimate(_jobrequest.JobNumber);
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

        [HttpPost]
        public async Task<IActionResult> TDMSendBack([FromBody] Models.JobRequest _jobrequest)
        {
            try
            {
                var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == _jobrequest.JobNumber).ToList().FirstOrDefault();

                if (job != null)
                {
                    job.AbilityAdjustment = _jobrequest.AbilityAdjustment;
                    job.AbilityAdjustmentRemark = _jobrequest.AbilityAdjustmentRemark;
                    job.DeliveryDate = _jobrequest.DeliveryDate;
                    job.DueOn = _jobrequest.DueOn;
                    job.DeliveryDateRemark = _jobrequest.DeliveryDateRemark;
                    job.TargetCost = _jobrequest.TargetCost;
                    job.VariableCost = _jobrequest.VariableCost;
                    job.ProcessCost = _jobrequest.ProcessCost;
                    job.TotalCost = _jobrequest.TotalCost;
                    job.Vstarget = _jobrequest.Vstarget;
                    job.Ratio = _jobrequest.Ratio;
                    job.Result = _jobrequest.Result;
                    job.CurrentStatusId = _jobrequest.CurrentStatusId;

                    var approval = new Models.Approval
                    {
                        UserId = _jobrequest.Psrecheck,
                        StatusId = _jobrequest.CurrentStatusId,
                        JobNumber = _jobrequest.JobNumber,
                        ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                        Remark = ""
                    };
                    TdmDBContext.Approvals.Add(approval);
                    var resultSave = TdmDBContext.SaveChanges();

                    if (job.Wcrequest == "N560" || job.Wcrequest == "N563")
                    {
                        var pdeOrder = PdeDBContext.TStjigOrderjigs.Where(o => o.OrderId == job.OrderId).ToList().FirstOrDefault();
                        pdeOrder.Status = "send back";
                        var resultPde = PdeDBContext.SaveChanges();
                    }
                    else if (job.Wcrequest == "5600" || job.Wcrequest == "5603")
                    {
                        var pdeOrder = PdeDBHTContext.TStjigOrderjigs.Where(o => o.OrderId == job.OrderId).ToList().FirstOrDefault();
                        pdeOrder.Status = "send back";
                        var resultPde = PdeDBHTContext.SaveChanges();
                    }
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


        [HttpPost]
        public async Task<IActionResult> ManagementSendBack([FromBody] Models.JobRequest _jobrequest)
        {
            try
            {
                var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == _jobrequest.JobNumber).ToList().FirstOrDefault();

                if (job != null)
                {
                    //job.AbilityAdjustment = _jobrequest.AbilityAdjustment;
                    //job.AbilityAdjustmentRemark = _jobrequest.AbilityAdjustmentRemark;
                    //job.DeliveryDate = _jobrequest.DeliveryDate;
                    //job.DueOn = _jobrequest.DueOn;
                    //job.DeliveryDateRemark = _jobrequest.DeliveryDateRemark;
                    //job.TargetCost = _jobrequest.TargetCost;
                    //job.VariableCost = _jobrequest.VariableCost;
                    //job.ProcessCost = _jobrequest.ProcessCost;
                    //job.TotalCost = _jobrequest.TotalCost;
                    //job.Vstarget = _jobrequest.Vstarget;
                    //job.Ratio = _jobrequest.Ratio;
                    //job.Result = _jobrequest.Result;
                    job.CurrentStatusId = _jobrequest.CurrentStatusId;

                    var approval = new Models.Approval
                    {
                        UserId = _jobrequest.Psrecheck,
                        StatusId = _jobrequest.CurrentStatusId,
                        JobNumber = _jobrequest.JobNumber,
                        ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                        Remark = _jobrequest.RemarkReturn
                    };
                    TdmDBContext.Approvals.Add(approval);
                    var resultSave = TdmDBContext.SaveChanges();

                    if (job.Wcrequest == "N560" || job.Wcrequest == "N563")
                    {
                        var pdeOrder = PdeDBContext.TStjigOrderjigs.Where(o => o.OrderId == job.OrderId).ToList().FirstOrDefault();
                        pdeOrder.Status = "send back";
                        var resultPde = PdeDBContext.SaveChanges();
                    }
                    else if (job.Wcrequest == "5600" || job.Wcrequest == "5603")
                    {
                        var pdeOrder = PdeDBHTContext.TStjigOrderjigs.Where(o => o.OrderId == job.OrderId).ToList().FirstOrDefault();
                        pdeOrder.Status = "send back";
                        var resultPde = PdeDBHTContext.SaveChanges();
                    }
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

        [HttpPost]
        public async Task<IActionResult> TDMReturn([FromBody] Models.JobRequest _jobrequest)
        {
            try
            {
                var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == _jobrequest.JobNumber).ToList().FirstOrDefault();

                if (job != null)
                {
                    //job.AbilityAdjustment = _jobrequest.AbilityAdjustment;
                    //job.AbilityAdjustmentRemark = _jobrequest.AbilityAdjustmentRemark;
                    //job.DeliveryDate = _jobrequest.DeliveryDate;
                    //job.DueOn = _jobrequest.DueOn;
                    //job.DeliveryDateRemark = _jobrequest.DeliveryDateRemark;
                    //job.TargetCost = _jobrequest.TargetCost;
                    //job.VariableCost = _jobrequest.VariableCost;
                    //job.ProcessCost = _jobrequest.ProcessCost;
                    //job.TotalCost = _jobrequest.TotalCost;
                    //job.Vstarget = _jobrequest.Vstarget;
                    //job.Ratio = _jobrequest.Ratio;
                    //job.Result = _jobrequest.Result;
                    job.CurrentStatusId = _jobrequest.CurrentStatusId;


                    var approval1 = TdmDBContext.Approvals.Where(a => a.JobNumber == _jobrequest.JobNumber && a.StatusId == _jobrequest.CurrentStatusId).ToList().FirstOrDefault();
                    if (approval1 != null)
                    {
                        approval1.UserId = _jobrequest.Psrecheck;
                        approval1.StatusId = _jobrequest.CurrentStatusId;
                        approval1.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                        approval1.Remark = _jobrequest.RemarkReturn;
                    }
                    else
                    {
                        var approval = new Models.Approval
                        {
                            UserId = _jobrequest.Psrecheck,
                            StatusId = _jobrequest.CurrentStatusId,
                            JobNumber = _jobrequest.JobNumber,
                            ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                            Remark = _jobrequest.RemarkReturn
                        };
                        TdmDBContext.Approvals.Add(approval);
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

        [HttpPost]
        public async Task<IActionResult> DownloadDrawing([FromBody] String OrderId)
        {
            try
            {
                string[] arrYear = OrderId.Split('-');
                string year = arrYear[1].Substring(0, 4);
                var filePath = @config["PathFile:path"] + @"\Y"+ year + @"\"+ OrderId+@"\dwg_"+OrderId+".pdf";
                return PhysicalFile(filePath, "application/pdf", "drawing");



            }
            catch (Exception ex)
            {
                var ret = ex.InnerException.Message.ToString();
                return StatusCode(405, ex.Message.ToString() + " <> " + ret);
            }
            /*   วิธีเรียกใช้ Api download drawing
            var jsonData1 = JSON.stringify("QC5-3615-A01");
                           // ตั้งค่า options สำหรับการ fetch
                           const options = {
                               method: 'POST',
                               headers: {
                                   'Content-Type': 'application/json'
                               },
                               body: jsonData1 // ข้อมูลที่ต้องการส่ง (ถ้ามี)
                           };

                           // เรียกใช้ fetch เพื่อเรียก API และรอรับ response กลับมา
                           fetch('http://localhost:5246/Process2/DownloadDrawing', options)
                               .then(response => response.blob()) // แปลง response เป็น blob
                               .then(blob => {
                                   // สร้างลิงก์สำหรับดาวน์โหลดไฟล์
                                   const url = window.URL.createObjectURL(blob);

                                   // สร้าง element สำหรับลิงก์ดาวน์โหลด
                                   const downloadLink = document.createElement('a');
                                   downloadLink.href = url;
                                   downloadLink.download = 'drawing.pdf'; // ชื่อไฟล์ที่ต้องการดาวน์โหลด
                                   document.body.appendChild(downloadLink);

                                   // คลิกที่ลิงก์เพื่อดาวน์โหลดไฟล์
                                   downloadLink.click();

                                   // ลบ element ลิงก์ดาวน์โหลดออกจาก DOM
                                   document.body.removeChild(downloadLink);

                                   // ลบ URL object ออกจากหน่วยความจำ
                                   window.URL.revokeObjectURL(url);
                               })
                               .catch(error => {
                                   // แสดงข้อความแจ้งเตือนหรือเกิดข้อผิดพลาดอื่นๆ ที่เกี่ยวข้อง
                               });
            */

        }

        [HttpPost]
        public async Task<IActionResult> DownloadInspection([FromBody] String OrderId)
        {
            try
            {
                string[] arrYear = OrderId.Split('-');
                string year = arrYear[1].Substring(0, 4);
                var filePath = @config["PathFile:path"] + "Y" + year + @"\" + OrderId + @"\insp_" + OrderId + ".pdf";
                return PhysicalFile(filePath, "application/pdf", "inspection");



            }
            catch (Exception ex)
            {
                var ret = ex.InnerException.Message.ToString();
                return StatusCode(405, ex.Message.ToString() + " <> " + ret);
            }
            /*   วิธีเรียกใช้ Api download drawing
            var jsonData1 = JSON.stringify("QC5-3615-A01");
                           // ตั้งค่า options สำหรับการ fetch
                           const options = {
                               method: 'POST',
                               headers: {
                                   'Content-Type': 'application/json'
                               },
                               body: jsonData1 // ข้อมูลที่ต้องการส่ง (ถ้ามี)
                           };

                           // เรียกใช้ fetch เพื่อเรียก API และรอรับ response กลับมา
                           fetch('http://localhost:5246/Process2/DownloadDrawing', options)
                               .then(response => response.blob()) // แปลง response เป็น blob
                               .then(blob => {
                                   // สร้างลิงก์สำหรับดาวน์โหลดไฟล์
                                   const url = window.URL.createObjectURL(blob);

                                   // สร้าง element สำหรับลิงก์ดาวน์โหลด
                                   const downloadLink = document.createElement('a');
                                   downloadLink.href = url;
                                   downloadLink.download = 'drawing.pdf'; // ชื่อไฟล์ที่ต้องการดาวน์โหลด
                                   document.body.appendChild(downloadLink);

                                   // คลิกที่ลิงก์เพื่อดาวน์โหลดไฟล์
                                   downloadLink.click();

                                   // ลบ element ลิงก์ดาวน์โหลดออกจาก DOM
                                   document.body.removeChild(downloadLink);

                                   // ลบ URL object ออกจากหน่วยความจำ
                                   window.URL.revokeObjectURL(url);
                               })
                               .catch(error => {
                                   // แสดงข้อความแจ้งเตือนหรือเกิดข้อผิดพลาดอื่นๆ ที่เกี่ยวข้อง
                               });
            */

        }

        [HttpPost]
        public async Task<IActionResult> DownloadEstimateCost([FromBody] String OrderId)
        {
            try
            {
                string[] arrYear = OrderId.Split('-');
                string year = arrYear[1].Substring(0, 4);
                var filePath = @config["PathFile:path"] + "Y" + year + @"\" + OrderId + @"\est_" + OrderId + ".pdf";
                return PhysicalFile(filePath, "application/pdf", "estimate-cost");

            }
            catch (Exception ex)
            {
                var ret = ex.InnerException.Message.ToString();
                return StatusCode(405, ex.Message.ToString() + " <> " + ret);
            }
            /*   วิธีเรียกใช้ Api download drawing
            var jsonData1 = JSON.stringify("QC5-3615-A01");
                           // ตั้งค่า options สำหรับการ fetch
                           const options = {
                               method: 'POST',
                               headers: {
                                   'Content-Type': 'application/json'
                               },
                               body: jsonData1 // ข้อมูลที่ต้องการส่ง (ถ้ามี)
                           };

                           // เรียกใช้ fetch เพื่อเรียก API และรอรับ response กลับมา
                           fetch('http://localhost:5246/Process2/DownloadDrawing', options)
                               .then(response => response.blob()) // แปลง response เป็น blob
                               .then(blob => {
                                   // สร้างลิงก์สำหรับดาวน์โหลดไฟล์
                                   const url = window.URL.createObjectURL(blob);

                                   // สร้าง element สำหรับลิงก์ดาวน์โหลด
                                   const downloadLink = document.createElement('a');
                                   downloadLink.href = url;
                                   downloadLink.download = 'drawing.pdf'; // ชื่อไฟล์ที่ต้องการดาวน์โหลด
                                   document.body.appendChild(downloadLink);

                                   // คลิกที่ลิงก์เพื่อดาวน์โหลดไฟล์
                                   downloadLink.click();

                                   // ลบ element ลิงก์ดาวน์โหลดออกจาก DOM
                                   document.body.removeChild(downloadLink);

                                   // ลบ URL object ออกจากหน่วยความจำ
                                   window.URL.revokeObjectURL(url);
                               })
                               .catch(error => {
                                   // แสดงข้อความแจ้งเตือนหรือเกิดข้อผิดพลาดอื่นๆ ที่เกี่ยวข้อง
                               });
            */

        }


        [HttpPost]
        public async Task<IActionResult> DownloadMoreAttach([FromBody] String OrderId)
        {
            try
            {
                string[] arrYear = OrderId.Split('-');
                string year = arrYear[1].Substring(0, 4);
                var filePath = @config["PathFile:path"] + "Y" + year + @"\" + OrderId + @"\more_" + OrderId + ".pdf";

                var result = PhysicalFile(filePath, "application/pdf", "estimate-cost");
                return result;

            }
            catch (Exception ex)
            {
                var ret = ex.InnerException.Message.ToString();
                return StatusCode(405, ex.Message.ToString() + " <> " + ret);
            }
          

        }


        private void SendMailRequestCheckEstimate(string JobNumber)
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
                sb.Append("Please confirm the Job request form to TDM \r\n");
                sb.Append("Job Number : " + JobNumber + "\r\n");

                sb.Append("\r\n" + currentUrl + "Account/Login?ReturnUrl=%2FNormalCase%2FMgrCheckJob");

                Mail.To = strMailTo;
                Mail.Subject = "[ Job Request TDM ][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request approve Job : " + JobNumber;
                Mail.Body = sb.ToString();
                Mail.Send();
            }
        }
        private void SendMailRequestApproveEstimate(string JobNumber)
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
                sb.Append("Please confirm the Job request form to TDM \r\n");
                sb.Append("Job Number : " + JobNumber + "\r\n");
                sb.Append("\r\n" + currentUrl + "Account/Login?ReturnUrl=%2FNormalCase%2FGMApproveJob");

                Mail.To = strMailTo;
                Mail.Subject = "[ Job Request TDM ][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request approve Job : " + JobNumber;
                Mail.Body = sb.ToString();
                Mail.Send();
            }
        }

        private void SendMailRequestIssuePO(string JobNumber)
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
                sb.Append("Please confirm the Job request form to TDM \r\n");
                sb.Append("Job Number : " + JobNumber + "\r\n");

                sb.Append("\r\n" + currentUrl + "Account/Login?ReturnUrl=%2FPORunning%2FIssuePO");

                Mail.To = strMailTo;
                Mail.Subject = "[ Job Request TDM ][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request approve Job : " + JobNumber;
                Mail.Body = sb.ToString();
                Mail.Send();
            }
        }


        private void SendMailRequestJ3UpCheckEstimate(string JobNumber)
        {
            if (@config["Email:setting"].ToString().ToLower() == "on")
            {
                AccountController AccountController = new AccountController(this.TdmDBContext, this.PdeDBContext, this.PdeDBHTContext);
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
                sb.Append("Please confirm the Job request form to TDM \r\n");
                sb.Append("Job Number : " + JobNumber + "\r\n");

                sb.Append("\r\n" + currentUrl + "Account/Login?ReturnUrl=%2FNormalCase%2FJ3UpCheckJob");

                Mail.To = strMailTo;
                Mail.Subject = "[ Job Request TDM ][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request approve Job : " + JobNumber;
                Mail.Body = sb.ToString();
                Mail.Send();
            }
        }

        private async void SendMailToPde(string JobNumber)
        {
            if (@config["Email:setting"].ToString().ToLower() == "on")
            {
                AccountController AccountController = new AccountController(this.TdmDBContext, this.PdeDBContext, this.PdeDBHTContext);
                Mail Mail = new Mail();
                var result = await AccountController.GetMemberJ4Pde(JobNumber);
                if (result is OkObjectResult okObjectResult)
                {
                    var jsonString = okObjectResult.Value.ToJson();

                    var member = JsonSerializer.Deserialize<List<ModelsPde.TStjigMember>>(jsonString);
                    string strMailTo = String.Empty;
                    var count = member.Count;
                    var index = 0;
                    foreach (var item in member)
                    {
                        if (item.Email != null && item.Email.ToLower().Contains("@mail.canon"))
                        {
                            strMailTo += item.Email;
                            if (index < count - 1)
                            {
                                if (item.Email != string.Empty)
                                {
                                    strMailTo += ",";
                                }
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
                    sb.Append("Please confirm the Job request form to TDM \r\n");
                    sb.Append("Job Number : " + JobNumber + "\r\n");
                    sb.Append("\r\n" + currentUrl + "?path=View/TDM/ConfirmJob.aspx");

                    Mail.To = strMailTo;
                    Mail.Subject = "[ Job Request TDM ][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request approve Job : " + JobNumber;
                    Mail.Body = sb.ToString();
                    Mail.Send();
                }
            }
        }
    }
}
