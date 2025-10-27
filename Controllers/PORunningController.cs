using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace JobRequestTDM.Controllers
{
    public class PORunningController : Controller
    {
        private readonly Models.ModelContext TdmDBContext;
        private readonly ModelsPde.ModelContext PdeDBContext;
        private readonly ModelsPdeHT.ModelContext PdeDBHTContext;
        public PORunningController(JobRequestTDM.Models.ModelContext TdmDBContext,
            ModelsPde.ModelContext PdeDBContext,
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
        public IActionResult IssuePO()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> GetDataJobRequestWaitIssuePO([FromBody] string statusID)
        {

      
            var jobRequest = (from j in TdmDBContext.JobRequests
                              where
                               (j.CurrentStatusId == "1009" && j.Urgent.ToLower()=="y")
                               ||
                              (j.CurrentStatusId == "10" && (Convert.ToDouble(j.DesignCost) + Convert.ToDouble(j.TotalCost) <= 50000))
                              ||
                              (j.CurrentStatusId == "10.1") && (Convert.ToDouble(j.DesignCost) + Convert.ToDouble(j.TotalCost) > 50000) && (Convert.ToDouble(j.DesignCost) + Convert.ToDouble(j.TotalCost) <= 250000 )
                              ||
                              (j.CurrentStatusId == "10.2") && (Convert.ToDouble(j.DesignCost) + Convert.ToDouble(j.TotalCost) > 250000)
                              select j).ToList() ;
            return Ok(jobRequest);
        }

        public async Task<IActionResult> POIssue([FromBody] Models.JobRequest _jobrequest)
        {
            try
            {
                var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == _jobrequest.JobNumber).ToList().FirstOrDefault();
                if (job != null)
                {
                    job.CurrentStatusId = _jobrequest.CurrentStatusId;
                    job.OrderNo = _jobrequest.OrderNo;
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

                    // Update status order in pde server
                    string format2 = "d/MM/yyyy";
                    IFormatProvider provider = new CultureInfo("fr-FR");

                    if (job.Wcrequest == "N560" || job.Wcrequest == "N563")
                    {
                        var pdeOrder = PdeDBContext.TStjigOrderjigs.Where(p => p.OrderId == job.OrderId).ToList().FirstOrDefault();
                        if (pdeOrder != null)
                        {
                            pdeOrder.Status = "PO Issue";
                            pdeOrder.Updrawing = _jobrequest.OrderNo;
                            pdeOrder.OrderedDate = DateTime.Now.ToString("d/MM/yyyy");
                            if (job.Urgent.ToLower() == "y")
                            {
                                //pdeOrder.PromisedDate = DateTime.ParseExact(job.DeliveryDate.Replace('-', '/'), format2, CultureInfo.CurrentCulture).ToString("d/MM/yyyy");
                            }
                            else
                            {
                                pdeOrder.PromisedDate = DateTime.ParseExact(job.DeliveryDate.Replace('-', '/'), format2, CultureInfo.CurrentCulture).ToString("d/MM/yyyy");
                            }
                            PdeDBContext.SaveChanges();
                        }
                      
                    }
                    else if (job.Wcrequest == "5600" || job.Wcrequest == "5603")
                    {
                        var pdeOrder = PdeDBHTContext.TStjigOrderjigs.Where(p => p.OrderId == job.OrderId).ToList().FirstOrDefault();
                        if (pdeOrder != null)
                        {
                            pdeOrder.Status = "PO Issue";
                            pdeOrder.Updrawing = _jobrequest.OrderNo;
                            pdeOrder.OrderedDate = DateTime.Now.ToString("d/MM/yyyy");
                            if (job.Urgent.ToLower() == "y")
                            {
                                //pdeOrder.PromisedDate = DateTime.ParseExact(job.DeliveryDate.Replace('-', '/'), format2, CultureInfo.CurrentCulture).ToString("d/MM/yyyy");
                            }
                            else
                            {
                                pdeOrder.PromisedDate = DateTime.ParseExact(job.DeliveryDate.Replace('-', '/'), format2, CultureInfo.CurrentCulture).ToString("d/MM/yyyy");
                            }
                            PdeDBHTContext.SaveChanges();
                        }
                       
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


    }
}
