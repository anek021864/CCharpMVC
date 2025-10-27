using JobRequestTDM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using NuGet.Packaging.Signing;
using NuGet.Protocol;
using System.Data;
using System.Diagnostics;
using System.DirectoryServices.ActiveDirectory;
using System.Globalization;
using System.Linq;
using System.Text;

namespace JobRequestTDM.Controllers
{
    public class Table1Data
    {
        public string FullName { get; set; }
    }

    public class Table2Data
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;


        private readonly Models.ModelContext TdmDBContext;
        private readonly ModelsPde.ModelContext PdeDBContext;
        private readonly ModelsPdeHT.ModelContext PdeDBHTContext;
        private readonly IConfiguration config;
        //public HomeController(JobRequestTDM.Models.ModelContext TdmDBContext, ModelsPde.ModelContext PdeDBContext, IConfiguration config)
        //{

        //    this.TdmDBContext = TdmDBContext;
        //    this.PdeDBContext = PdeDBContext;
        //    this.config = config;
        //}
        public HomeController(ILogger<HomeController> logger,JobRequestTDM.Models.ModelContext TdmDBContext,
            ModelsPde.ModelContext PdeDBContext,
            IConfiguration config, ModelsPdeHT.ModelContext pdeDBHTContext)
        {
            _logger = logger;
            this.TdmDBContext = TdmDBContext;
            this.PdeDBContext = PdeDBContext;
            this.config = config;
            this.PdeDBHTContext = pdeDBHTContext;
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
        public IActionResult Index()
        {
            //SendMailRequestReceiveDeliverySlip("N560/250110-0006");

            List<Table1Data> table1Data = new List<Table1Data>
{
    new Table1Data { FullName = "USB CAMERA ELP-USB8MP02G-L75" },
    new Table1Data { FullName = "CARTRIDGE 9309B001AA PGI-2700 Y ASA" }
};

            List<Table2Data> table2Data = new List<Table2Data>
{
    new Table2Data { FirstName = "USB CAMERA", LastName = "ELP-USB8MP02G-L75" },
    new Table2Data { FirstName = "Jane", LastName = "Smith" },
    new Table2Data { FirstName = "Mike", LastName = "Johnson" }
};
            var joinedData = from t1 in table1Data
                             join t2 in table2Data on t1.FullName equals t2.FirstName + " " + t2.LastName
                             select new
                             {
                                 t1.FullName,
                                 t2.FirstName,
                                 t2.LastName
                             };

          

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public async Task<IActionResult> GetSummaryOfMonth([FromBody] String Year)
        {
            try
            {

                string format = "d/M/yyyy"; 
                IFormatProvider provider = new CultureInfo("fr-FR");
                var approval = TdmDBContext.Approvals.Where(a => a.StatusId == "13").ToList();
                var job = TdmDBContext.JobRequests.ToList();
                var result = (from j in job
                              join a in approval on new { JobNumber = j.JobNumber, CurrentStatus = j.CurrentStatusId }
                              equals new { JobNumber = a.JobNumber, CurrentStatus = a.StatusId }
                              where a.ApproveDate.Contains(Year)
                              select new
                              {
                                  Qty = j.Qty,  
                                  JobType = j.JobType,
                                  //Month = Convert.ToDateTime(a.ApproveDate.Replace('-', '/')).ToString("MM"),
                                  Month = DateTime.ParseExact(a.ApproveDate, format, provider).ToString("MM")
                              }).ToList();


                var result2 = (from r in result
                              group r by r.JobType into g
                              select new
                              {
                                  JobType = g.Key,
                                 
                                 // Qty = g.Sum(a=> a.Month == "01" ? Convert.ToDouble(a.Qty) : 0),
                                  M01 = g.Sum(a => a.Month == "01" ? Convert.ToDouble(a.Qty) : 0),
                                  M02 = g.Sum(a => a.Month == "02" ? Convert.ToDouble(a.Qty) : 0),
                                  M03 = g.Sum(a => a.Month == "03" ? Convert.ToDouble(a.Qty) : 0),
                                  M04 = g.Sum(a => a.Month == "04" ? Convert.ToDouble(a.Qty) : 0),
                                  M05 = g.Sum(a => a.Month == "05" ? Convert.ToDouble(a.Qty) : 0),
                                  M06 = g.Sum(a => a.Month == "06" ? Convert.ToDouble(a.Qty) : 0),
                                  M07 = g.Sum(a => a.Month == "07" ? Convert.ToDouble(a.Qty) : 0),
                                  M08 = g.Sum(a => a.Month == "08" ? Convert.ToDouble(a.Qty) : 0),
                                  M09 = g.Sum(a => a.Month == "09" ? Convert.ToDouble(a.Qty) : 0),
                                  M10 = g.Sum(a => a.Month == "10" ? Convert.ToDouble(a.Qty) : 0),
                                  M11 = g.Sum(a => a.Month == "11" ? Convert.ToDouble(a.Qty) : 0),
                                  M12 = g.Sum(a => a.Month == "12" ? Convert.ToDouble(a.Qty) : 0),


                                  //M01 = g.Count(a => a.Month == "01"),
                                  //M02 = g.Count(a => a.Month == "02"),
                                  //M03 = g.Count(a => a.Month == "03"),
                                  //M04 = g.Count(a => a.Month == "04"),
                                  //M05 = g.Count(a => a.Month == "05"),
                                  //M06 = g.Count(a => a.Month == "06"),
                                  //M07 = g.Count(a => a.Month == "07"),
                                  //M08 = g.Count(a => a.Month == "08"),
                                  //M09 = g.Count(a => a.Month == "09"),
                                  //M10 = g.Count(a => a.Month == "10"),
                                  //M11 = g.Count(a => a.Month == "11"),
                                  //M12 = g.Count(a => a.Month == "12")

                              }).ToList();

                return Ok(result2);
            }
            catch (Exception ex)
            {
               // var ret = ex.InnerException.Message.ToString();
                return StatusCode(405, ex.Message.ToString());
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetSummaryOfYear([FromBody] String Year)
        {
            try
            {
                string format = "d/M/yyyy";
                IFormatProvider provider = new CultureInfo("fr-FR");
                var approval = TdmDBContext.Approvals.Where(a => a.StatusId == "13").ToList();
                var job = TdmDBContext.JobRequests.ToList();
                var result = (from j in job
                              join a in approval on new { JobNumber = j.JobNumber, CurrentStatus = j.CurrentStatusId }
                              equals new { JobNumber = a.JobNumber, CurrentStatus = a.StatusId }
                              where a.ApproveDate.Contains(Year)
                              select new
                              {
                                  Qty = j.Qty,
                                  JobType = j.JobType,
                                  Month = DateTime.ParseExact(a.ApproveDate, format, provider).ToString("MM")
                              }).ToList();


                var result2 = (from r in result
                               group r by r.JobType into g
                               select new
                               {
                                   JobType = g.Key,
                                   Qty = g.Sum(a=> Convert.ToDouble(a.Qty)),

                               }).ToList();
                return Ok(result2);
            }
            catch (Exception ex)
            {
                // var ret = ex.InnerException.Message.ToString();
                return StatusCode(405, ex.Message.ToString());
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetSummaryJobStatus([FromBody] String key)
        {
            try
            {

                var arr = key.Split(',');
                var approval = TdmDBContext.Approvals.Where(a => a.StatusId == arr[0]).ToList();
                var job = TdmDBContext.JobRequests.ToList();
                var result = (from j in job
                              join a in approval on new { JobNumber = j.JobNumber, CurrentStatus = j.CurrentStatusId }
                              equals new { JobNumber = a.JobNumber, CurrentStatus = a.StatusId }
                              where a.ApproveDate.Contains(arr[1])
                              select new
                              {
                                  JobNumber = j.JobNumber,
                              }).ToList();
              
                return Ok(result);
            }
            catch (Exception ex)
            {
                // var ret = ex.InnerException.Message.ToString();
                return StatusCode(405, ex.Message.ToString());
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetDataJobRequestWaitIssuePO([FromBody] string statusID)
        {
            var jobRequest = (from j in TdmDBContext.JobRequests
                              where
                              (j.CurrentStatusId == "10" && (Convert.ToDouble(j.DesignCost) + Convert.ToDouble(j.TotalCost) <= 50000))
                              ||
                              (j.CurrentStatusId == "10.1") && (Convert.ToDouble(j.DesignCost) + Convert.ToDouble(j.TotalCost) > 50000) && (Convert.ToDouble(j.DesignCost) + Convert.ToDouble(j.TotalCost) <= 250000)
                              ||
                              (j.CurrentStatusId == "10.2") && (Convert.ToDouble(j.DesignCost) + Convert.ToDouble(j.TotalCost) > 250000)
                              select j).ToList();
            return Ok(jobRequest);
        }
    }
}
