using JobRequestTDM.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using System.Security.Principal;
using System.DirectoryServices;
using JobRequestTDM.ModelsPdeHT;
namespace JobRequestTDM.Controllers
{
    public class ApproveController : Controller
    {
        private readonly Models.ModelContext TdmDBContext;
        private readonly ModelsPde.ModelContext PdeDBContext;
        private readonly ModelsPdeHT.ModelContext PdeDBHTContext;
        private readonly IConfiguration config;


        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _user;
        public ApproveController(JobRequestTDM.Models.ModelContext TdmDBContext, 
            ModelsPde.ModelContext PdeDBContext,
            ModelsPdeHT.ModelContext pdeDBHTContext,
            IConfiguration config)
        {

            this.TdmDBContext = TdmDBContext;
            this.PdeDBContext = PdeDBContext;
            this.PdeDBHTContext = pdeDBHTContext;
            this.config = config;
         
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult J4Approve()
        {
            var arrUserLogin = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Split('\\');
            var userLogin = arrUserLogin[1].ToLower().Replace("j", "");
            userLogin = arrUserLogin[1].ToLower().Replace("c", "");

            var checkAutentication = PdeDBContext.TStjigMembers.Where(x => x.Empno.Contains(userLogin) &&
            (x.PositionId.ToUpper() == "ADMIN"
            || x.PositionId.ToUpper() == "J4")).ToList();
            if (checkAutentication.Count > 0)
            {
                return View();
            }
            else
            {
                return NotFound();
            }
        }
        public IActionResult MgrApprove()
        {
            var arrUserLogin = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Split('\\');
            var userLogin = arrUserLogin[1].ToLower().Replace("j", "");
            userLogin = arrUserLogin[1].ToLower().Replace("c", "");

            var checkAutentication = PdeDBContext.TStjigMembers.Where(x => x.Empno.Contains(userLogin) && 
            (x.PositionId.ToUpper() == "ADMIN"
            || x.PositionId.ToUpper() == "M1" || x.PositionId.ToUpper() == "M2")).ToList();
            if (checkAutentication.Count > 0)
            {
                return View();
            }
            else
            {
                return NotFound();
            }
        }
        public IActionResult GMApprove()
        {
            return View();
            //var arrUserLogin = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Split('\\');
            //var userLogin = arrUserLogin[1].ToLower().Replace("j", "");
            //userLogin = arrUserLogin[1].ToLower().Replace("c", "");

            //var checkAutentication = PdeDBContext.TStjigMembers.Where(x => x.Empno.Contains(userLogin) && (x.PositionId.ToUpper() == "ADMIN" || x.PositionId.ToUpper() == "GM")).ToList();
            //if (checkAutentication.Count > 0)
            //{
            //    return View();
            //}
            //else
            //{
            //    return NotFound();
            //}
        }
        [Authorize(Roles = "fm")]
        public  IActionResult FMApprove()
        {

            return View();
            //var arrUserLogin = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Split('\\');
            //var userLogin = arrUserLogin[1].ToLower().Replace("j", "");
            //userLogin = arrUserLogin[1].ToLower().Replace("c", "");

            //var checkAutentication = TdmDBContext.ZLogins.Where(x => x.UserId == userLogin && (x.Brand.ToUpper() == "ADMIN" || x.Brand.ToUpper() == "FM")).ToList();
            //if (checkAutentication.Count > 0)
            //{
            //    return View();
            //}
            //else
            //{
            //    return NotFound(_user);
            //}
        }
        [Authorize(Roles ="president")]
        public IActionResult PresidentApprove()
        {
            // byte[] bytes = Convert.FromBase64String(id);
            // string decodedString = Encoding.UTF8.GetString(bytes);
            //var arrUserLogin = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Split('\\');
            //var userLogin = arrUserLogin[1].ToLower().Replace("j", "");
            //userLogin = arrUserLogin[1].ToLower().Replace("c", "");

            //var checkAutentication = TdmDBContext.ZLogins.Where(x => x.UserId == userLogin && (x.Brand == "ADMIN" || x.Brand == "PRESIDENT")).ToList();
            //if (checkAutentication.Count > 0)
            //{
            //    return View();
            //}
            //else
            //{
            //    return NotFound();
            //}

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetDataJobRequestWaitPDEAccept([FromBody] string statusID)
        {


            var jobRequest = TdmDBContext.JobRequests.Where(j => j.CurrentStatusId == statusID
            ).ToList();
            return Ok(jobRequest);
        }

        [HttpPost]
        public async Task<IActionResult> GetDataJobRequestWaitFM([FromBody] Models.JobRequest job)
        {
            var arrCurrentStatusId = job.CurrentStatusId.Split(',') ;

            var jobRequest = TdmDBContext.JobRequests.Where(j => (j.CurrentStatusId == arrCurrentStatusId[0] &&
            (Convert.ToDouble(j.DesignCost) + Convert.ToDouble(j.TotalCost) > 50000))
            
            ||(j.CurrentStatusId == arrCurrentStatusId[1] && j.Urgent.ToLower() == "y")   
            && j.EvidencePhone.ToLower() == "n"
            ).ToList();

            if (job.ApproveNext == string.Empty)
            {
                return Ok(jobRequest);
            }
            else
            {
                return Ok(jobRequest.Where(j=>j.ApproveNext== job.ApproveNext));
            }

            
        }




        [HttpPost]
        public async Task<IActionResult> GetDataJobRequestWaitPresident([FromBody] string statusID)
        {
            var jobRequest = TdmDBContext.JobRequests.Where(j => (j.CurrentStatusId == "10.1" &&
            (
                (Convert.ToDouble(j.DesignCost) + Convert.ToDouble(j.TotalCost) > 250000)
               
            )) ||
            (j.CurrentStatusId == "1006" &&
            (
                (Convert.ToDouble(j.DesignCost) + Convert.ToDouble(j.Amount) > 250000)

            ))
            ).ToList();
            return Ok(jobRequest);
        }    

        public async Task<IActionResult> CEOApprove([FromBody] Models.JobRequest _jobrequest)
        {
            try
            {
                var job = TdmDBContext.JobRequests.Where(j => j.JobNumber == _jobrequest.JobNumber).ToList().FirstOrDefault();
                if (job != null)
                {
                    if (job.Urgent.ToLower() == "y")
                    {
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
                        SendMailRequestApproveJobUrgent(job.JobNumber);


                    }
                    else
                    {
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

                        if (_jobrequest.CurrentStatusId == "10.1")
                        {
                            if (Convert.ToDouble(job.DesignCost) + Convert.ToDouble(job.TotalCost) > 250000)
                            {
                                SendMailRequestPresidentApprove(job.JobNumber);
                            }

                        }
                        else
                        {
                            SendMailRequestIssuePO(job.JobNumber);
                        }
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

        private void SendMailRequestPresidentApprove(string JobNumber)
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
                sb.Append("Please confirm the Job request form to TDM \r\n");
                sb.Append("Job Number : " + JobNumber + "\r\n");
                sb.Append("\r\n" + currentUrl + "Approve/PresidentApprove");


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
        private void SendMailRequestApproveJobUrgent(string JobNumber)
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
                sb.Append("\r\n" + currentUrl + "NormalCase/GMApproveJob");


                Mail.To = strMailTo;
                Mail.Subject = "[ Job Request TDM Urgent][ " + DateTime.Now.ToString("dd/MM/yy") + " ] Request approve Job : " + JobNumber;
                Mail.Body = sb.ToString();
                Mail.Send();
            }
        }
    }
}
