using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobRequestTDM.Controllers
{
    public class AdministratorController : Controller
    {

        private readonly Models.ModelContext TdmDBContext;
        private readonly ModelsPde.ModelContext PdeDBContext;
        private readonly ModelsPdeActual.ModelContext PdeActualDBContext;

        public AdministratorController(JobRequestTDM.Models.ModelContext TdmDBContext, ModelsPde.ModelContext PdeDBContext, ModelsPdeActual.ModelContext PdeActualDBContext)
        {
            this.TdmDBContext = TdmDBContext;
            this.PdeDBContext = PdeDBContext;
            this.PdeActualDBContext = PdeActualDBContext;
        }
        [Authorize(Roles = "admin")]
        public IActionResult JobTDM()
        {
            return View();
        }
        [Authorize(Roles = "admin")]
        public IActionResult DeliverySlip()
        {
            return View();
        }
        [Authorize(Roles = "admin")]
        public IActionResult Member()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetDivision()
        {
            var result = (from v in PdeActualDBContext.V306Pdes
                         select new
                         { 
                            DivCode = v.DivCls,
                            DivName = v.DivAbbName
                         }).Distinct().OrderBy(v=>v.DivName);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> GetDepartment([FromBody] string Div)
        {
            var result = (from v in PdeActualDBContext.V306Pdes
                          where v.DivCls == Div
                          select new
                          {
                              DepCode = v.DeptCode,
                              DepName = v.DeptAbbName
                          }).Distinct().OrderBy(v => v.DepName);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> GetWorkCenter([FromBody] string DeptCode)
        {
            var result = (from v in PdeActualDBContext.V306Pdes
                          where v.DeptCode == DeptCode
                          select new
                          {
                              WCCode = v.WcCode,
                              WCName = v.WcAbbName
                          }).Distinct().OrderBy(v => v.WCName);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> GetDataMember([FromBody] string empNo)
        {
            if (empNo == string.Empty)
            {
                var member = TdmDBContext.ZLogins.ToList();
                return Ok(member);
            }
            else
            {
                var member = TdmDBContext.ZLogins.Where(m=>m.UserId == empNo).ToList();
                return Ok(member);
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditMember([FromBody] Models.ZLogin Zlogin)
        {
            var member = (from m in TdmDBContext.ZLogins where
                         m.UserId == Zlogin.UserId
                         select m).ToList().FirstOrDefault();
            try
            {
                if (member != null)
                {
                    member.Firstname = Zlogin.Firstname;
                    member.Lastname = Zlogin.Lastname;
                    member.Gender = Zlogin.Gender;
                    member.Mail = Zlogin.Mail;
                    member.Div = Zlogin.Div;
                    member.Dept = Zlogin.Dept;
                    member.Workcenter = Zlogin.Workcenter;
                    member.Brand = Zlogin.Brand;
                    TdmDBContext.SaveChanges();
                    return Ok();
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
          
        }

        [HttpPost]
        public async Task<IActionResult> AddMember([FromBody] Models.ZLogin Zlogin)
        {
            try
            {
                TdmDBContext.ZLogins.Add(Zlogin);
                TdmDBContext.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> EditOrderNo([FromBody] Models.JobRequest JobRequest)
        {
            var job = (from m in TdmDBContext.JobRequests
                          where
                         m.JobNumber == JobRequest.JobNumber
                          select m).ToList().FirstOrDefault();

            var jobPde = (from m in PdeDBContext.TStjigOrderjigs
                          where
                         m.Prnumber == JobRequest.JobNumber
                          select m).ToList().FirstOrDefault();
            try
            {
                if (job != null && jobPde!=null)
                {
                    job.OrderNo = JobRequest.OrderNo;
                    TdmDBContext.SaveChanges();

                    jobPde.Updrawing = JobRequest.OrderNo;
                    PdeDBContext.SaveChanges();
                    return Ok();
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }

        }

    }
}
