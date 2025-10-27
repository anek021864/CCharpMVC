using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace JobRequestTDM.Controllers
{
    public class ChangeDueController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [Authorize]
        public IActionResult Request()
        {
            return View();
        }
        [Authorize]
        public IActionResult RequesterCheck()
        {
            return View();
        }
        [Authorize]
        public IActionResult RequesterApprove()
        {
            return View();
        }

        
        private readonly Models.ModelContext TdmDBContext;
        private readonly ModelsPde.ModelContext PdeDBContext;
        private readonly ModelsPdeHT.ModelContext PdeDBHTContext;
        private readonly IConfiguration config;
        public ChangeDueController(JobRequestTDM.Models.ModelContext TdmDBContext, 
            ModelsPde.ModelContext PdeDBContext,
             ModelsPdeHT.ModelContext pdeDBHTContext,
            IConfiguration config)
        {
            this.TdmDBContext = TdmDBContext;
            this.PdeDBContext = PdeDBContext;
            this.PdeDBHTContext = pdeDBHTContext;
            this.config = config;
        }

        [HttpPost]
        //[Authorize]
        public async Task<IActionResult> GetDataForChangeDue([FromBody] string JobNumber)
        {
            var changeDue = (from d in TdmDBContext.ChangeDues
                             where d.JobNumber == JobNumber
                             && d.CurrentStatusJob == "0"
                             orderby d.Times descending
                             select d).ToList();

            if (changeDue.Count > 0)
            {
               // var jobRequest = TdmDBContext.JobRequests.Where(j => j.CurrentStatusId =="11").ToList();
                return BadRequest("On Precess Request");
            }
            else
            {
                var jobRequest = TdmDBContext.JobRequests.Where(j => j.CurrentStatusId =="11" && j.JobNumber == JobNumber).ToList();
                return Ok(jobRequest);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetJ3Up()
        {
            AccountController acc = new AccountController(TdmDBContext, PdeDBContext, PdeDBHTContext);
            return Ok(acc.GetMemberJ3Up());
        }

        [HttpPost]
        public async Task<IActionResult> GetManager()
        {
            AccountController acc = new AccountController(TdmDBContext, PdeDBContext, PdeDBHTContext);
            return Ok(acc.GetMemberManager());
        }

        [HttpPost]
        public async Task<IActionResult> GetJ3UpPde()
        {
            var listBand = new List<string>();
            //listBand.Add("J3");
            listBand.Add("J4");


            var listDept= new List<string>();
            listDept.Add("N560");
            listDept.Add("5600");

            var result = PdeDBContext.TStjigMembers.Where(m => listBand.Contains(m.PositionId.ToUpper()) && listDept.Contains(m.Dep) && m.Status=="Approve").ToList();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> GetManagerPde()
        {
            var listBand = new List<string>();
            listBand.Add("M2");
            listBand.Add("M1");


            var listDept = new List<string>();
            listDept.Add("N560");
            listDept.Add("5600");

            var result = PdeDBContext.TStjigMembers.Where(m => listBand.Contains(m.PositionId.ToUpper()) && listDept.Contains(m.Dep) && m.Status == "Approve").ToList();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> RequestChangeDue([FromBody] Models.ChangeDue ChangeDue)
        {
            try
            {
                var arrApprove = ChangeDue.Reason.Split(',');
                var prepare = new Models.ChangeDueApproval
                {
                    ApproveDate = DateTime.Now.ToString("d/M/yyyy"),
                    JobNumber = ChangeDue.JobNumber,
                    Times = ChangeDue.Times,
                    StatusId = ChangeDue.CurrentStatusId,
                    UserId = arrApprove[0]
                };
                var check = new Models.ChangeDueApproval
                {
                    ApproveDate = string.Empty,
                    JobNumber = ChangeDue.JobNumber,
                    Times = ChangeDue.Times,
                    UserId = arrApprove[1],
                    StatusId = (Convert.ToInt32(ChangeDue.CurrentStatusId) + 1).ToString(),
                };
                TdmDBContext.ChangeDueApprovals.Add(prepare);
                TdmDBContext.ChangeDueApprovals.Add(check);
                TdmDBContext.ChangeDues.Add(ChangeDue);
                TdmDBContext.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> RequesterCheckChangeDue([FromBody] Models.ChangeDue ChangeDue)
        {
            try
            {


                var arrApprove = ChangeDue.Reason.Split(',');
                var approve = new Models.ChangeDueApproval
                {
                    ApproveDate = string.Empty,
                    JobNumber = ChangeDue.JobNumber,
                    Times = ChangeDue.Times,
                    StatusId = (Convert.ToInt32(ChangeDue.CurrentStatusId) + 1).ToString(),
                    UserId = arrApprove[1]
                };

                TdmDBContext.ChangeDueApprovals.Add(approve);
                var changeDue = (from d in TdmDBContext.ChangeDues
                                 where d.JobNumber == ChangeDue.JobNumber && d.Times == ChangeDue.Times
                                 select d
                                ).ToList().FirstOrDefault();
                if (changeDue != null)
                {
                    changeDue.CurrentStatusId = ChangeDue.CurrentStatusId;
                }
                var changeDueApproval = (from a in TdmDBContext.ChangeDueApprovals
                                         where a.JobNumber == ChangeDue.JobNumber && a.Times == ChangeDue.Times
                                         && a.StatusId==changeDue.CurrentStatusId
                                         select a).ToList().FirstOrDefault();
                if (changeDueApproval != null)
                {
                    changeDueApproval.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                }
                TdmDBContext.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> RequesterApproveChangeDue([FromBody] Models.ChangeDue ChangeDue)
        {
            try
            {
                var arrApprove = ChangeDue.Reason.Split(',');
                var AcceptApprove = new Models.ChangeDueApproval
                {
                    ApproveDate = string.Empty,
                    JobNumber = ChangeDue.JobNumber,
                    Times = ChangeDue.Times,
                    StatusId = (Convert.ToInt32(ChangeDue.CurrentStatusId) + 1).ToString(),
                    UserId = arrApprove[1]
                };

                TdmDBContext.ChangeDueApprovals.Add(AcceptApprove);
                var changeDue = (from d in TdmDBContext.ChangeDues
                                 where d.JobNumber == ChangeDue.JobNumber && d.Times == ChangeDue.Times
                                 select d
                                ).ToList().FirstOrDefault();
                if (changeDue != null)
                {
                    changeDue.CurrentStatusId = ChangeDue.CurrentStatusId;
                }
                var changeDueApproval = (from a in TdmDBContext.ChangeDueApprovals
                                         where a.JobNumber == ChangeDue.JobNumber && a.Times == ChangeDue.Times
                                         && a.StatusId == changeDue.CurrentStatusId
                                         select a).ToList().FirstOrDefault();
                if (changeDueApproval != null)
                {
                    changeDueApproval.ApproveDate = DateTime.Now.ToString("d/M/yyyy");
                }
                TdmDBContext.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetChangeDue([FromBody] string JobNumber)
        {
            var changeDue = (from d in TdmDBContext.ChangeDues
                             where d.JobNumber == JobNumber
                             && d.CurrentStatusJob == "5"
                             orderby d.Times descending
                             select d).ToList();

            if (changeDue.Count > 0)
            {
                return Ok(changeDue);
            }
            else
            {
                var changeDue1 = (from d in TdmDBContext.ChangeDues
                                 where d.JobNumber == JobNumber
                                 orderby d.Times descending
                                 select d).ToList();
                if (changeDue1.Count > 0)
                {
                    return BadRequest("On Precess Request");
                }
                else 
                {
                    return Ok("null");
                }
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetDataWaitCheckChangeDue([FromBody] string CheckBy)
        {
            var result = (from a in TdmDBContext.ChangeDueApprovals
                          where
                          a.StatusId == "2" && a.UserId == CheckBy && a.ApproveDate == string.Empty
                          join j in TdmDBContext.JobRequests
                          on a.JobNumber equals j.JobNumber
                          join c in TdmDBContext.ChangeDues on new { JobNumber = a.JobNumber,Times =a.Times} equals new { JobNumber = c.JobNumber, Times = c.Times }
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
                              Model3D = j.Model3D,
                              DeliveryDate = j.DeliveryDate,
                              Times = a.Times,
                              DueDateNew = c.DueNew
                          }).ToList();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> GetDataWaitApproveChangeDue([FromBody] string CheckBy)
        {
            var result = (from a in TdmDBContext.ChangeDueApprovals
                          where
                          a.StatusId == "3" && a.UserId == CheckBy && a.ApproveDate == string.Empty
                          join j in TdmDBContext.JobRequests
                          on a.JobNumber equals j.JobNumber
                          join c in TdmDBContext.ChangeDues on new { JobNumber = a.JobNumber, Times = a.Times } equals new { JobNumber = c.JobNumber, Times = c.Times }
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
                              Model3D = j.Model3D,
                              DeliveryDate = j.DeliveryDate,
                              Times = a.Times,
                              DueDateNew = c.DueNew
                          }).ToList();
            return Ok(result);
        }

    }
}
