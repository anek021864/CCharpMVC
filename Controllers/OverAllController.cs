using Microsoft.AspNetCore.Mvc;

namespace JobRequestTDM.Controllers
{
    public class OverAllController : Controller
    {
        private readonly Models.ModelContext TdmDBContext;
        private readonly ModelsPde.ModelContext PdeDBContext;

        public OverAllController(JobRequestTDM.Models.ModelContext TdmDBContext, ModelsPde.ModelContext PdeDBContext)
        {

            this.TdmDBContext = TdmDBContext;
            this.PdeDBContext = PdeDBContext;
        }
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult JobRequest()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetDataJobRequest([FromBody] string statusID)
        {
           

            var jobRequest = from j in TdmDBContext.JobRequests
                             join s in TdmDBContext.JobStatuses on j.CurrentStatusId equals s.IdStatus into sJoin
                             from sR in sJoin.DefaultIfEmpty()
                             
                             join u in TdmDBContext.UrgentJobStatuses on j.CurrentStatusId equals u.IdStatus into uJoin
                             from uR in uJoin.DefaultIfEmpty()

                             select new
                             {
                                 Urgent = j.Urgent,
                                 JobNumber = j.JobNumber,
                                 Model = j.Model,
                                 PartName = j.PartName,
                                 PartNo = j.PartNo,
                                 Qty = j.Qty,
                                 Status = sR.StatusName ?? uR.StatusName ?? "",

                             };
            return Ok(jobRequest);
        }
    }
}
