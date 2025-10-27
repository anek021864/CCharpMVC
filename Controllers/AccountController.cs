using JobRequestTDM.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace JobRequestTDM.Controllers
{
    public class AccountController : Controller
    {
        private readonly Models.ModelContext TdmDBContext;
        private readonly ModelsPde.ModelContext PdeDBContext;
        private readonly ModelsPdeHT.ModelContext PdeDBHTContext;
        public AccountController(JobRequestTDM.Models.ModelContext TdmDBContext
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
        public IActionResult Login(string ReturnUrl = "/")
        {
            LoginModel objLoginModel = new LoginModel();
            objLoginModel.ReturnUrl = ReturnUrl;
            return View(objLoginModel);
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel objLoginModel)
        {
            if (ModelState.IsValid)
            {
                var user = TdmDBContext.ZLogins.Where(x => x.UserId == objLoginModel.UserName && x.Password == objLoginModel.Password).FirstOrDefault();
                if (user == null)
                {
                    //Add logic here to display some message to user
                    ViewBag.Message = "Invalid Credential";
                    return View(objLoginModel);
                }
                else
                {


                    //A claim is a statement about a subject by an issuer and
                    //represent attributes of the subject that are useful in the context of authentication and authorization operations.
                    var claims = new List<Claim>() {
                    new Claim(ClaimTypes.NameIdentifier,Convert.ToString(user.UserId)),
                    new Claim(ClaimTypes.Name,user.Firstname),
                    new Claim(ClaimTypes.Role,user.Brand.ToLower()),
                    new Claim("EmpNo",user.UserId),
                    new Claim("Brand",user.Brand),
                    new Claim("Dept", user.Dept),
                    new Claim("Name", user.Firstname),
                    new Claim("FullName",user.Gender+" "+ user.Firstname +" " + user.Lastname)};


                    Response.Cookies.Append("empno", user.UserId);
                    Response.Cookies.Append("band", user.Brand);
                    // new Claim("FullName",user.FullName)};

                    //Initialize a new instance of the ClaimsIdentity with the claims and authentication scheme
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    //Initialize a new instance of the ClaimsPrincipal with ClaimsIdentity
                    var principal = new ClaimsPrincipal(identity);
                    //SignInAsync is a Extension method for Sign in a principal for the specified scheme.
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                        principal, new AuthenticationProperties() { IsPersistent = objLoginModel.RememberLogin });
                    // ViewData["empno"] = "021864";
                    return LocalRedirect(objLoginModel.ReturnUrl);
                }
            }
            return View(objLoginModel);
        }
        public async Task<IActionResult> LogOut()
        {
            //SignOutAsync is Extension method for SignOut
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            Response.Cookies.Append("empno", "");
            //Redirect to home page
            return LocalRedirect("/");
        }

        public List<Models.ZLogin> GetMember()
        {
            var listBand = new List<string>();
            listBand.Add("J1");
            listBand.Add("J2");
            var result = TdmDBContext.ZLogins.Where(m => listBand.Contains(m.Brand.ToUpper())).ToList();
            return result;
        }
        public List<Models.ZLogin> GetMemberJ3Up()
        { 
            var listBand = new List<string>();
            listBand.Add("J3");
            listBand.Add("J4");
            var result = TdmDBContext.ZLogins.Where(m => listBand.Contains(m.Brand.ToUpper())).ToList();
            return result;
        }
        public List<Models.ZLogin> GetMemberManager()
        {
            var listBand = new List<string>();
            listBand.Add("M1");
            listBand.Add("M2");
            var result = TdmDBContext.ZLogins.Where(m => listBand.Contains(m.Brand.ToUpper())).ToList();
            return result;
        }
        public List<Models.ZLogin> GetMemberGeneralManager()
        {
            var listBand = new List<string>();
            listBand.Add("GM");        
            var result = TdmDBContext.ZLogins.Where(m => listBand.Contains(m.Brand.ToUpper())).ToList();
            return result;
        }
        public List<Models.ZLogin> GetMemberFactoryManagement()
        {
            var listBand = new List<string>();
            listBand.Add("FM");
            var result = TdmDBContext.ZLogins.Where(m => listBand.Contains(m.Brand.ToUpper())).ToList();
            return result;
        }
        public List<Models.ZLogin> GetMemberPresident()
        {
            var listBand = new List<string>();
            listBand.Add("PRESIDENT");
            var result = TdmDBContext.ZLogins.Where(m => listBand.Contains(m.Brand.ToUpper())).ToList();
            return result;
        }


        public async Task<IActionResult> GetMemberJ4Pde(string Number)
        {
            var listBand = new List<string>();
            listBand.Add("ADMIN");
            listBand.Add("J4");

            var listWc = new List<string>();
            listWc.Add("5600");
            listWc.Add("N560");


            var jobRequest = TdmDBContext.JobRequests.Where(j => j.JobNumber == Number).ToList().FirstOrDefault();
            if (jobRequest.Wcrequest == "N560" || jobRequest.Wcrequest == "N563")
            {
                var result = PdeDBContext.TStjigMembers.Where(m => listWc.Contains(m.Wc.ToUpper()) && listBand.Contains(m.PositionId.ToUpper()) && m.Status == "Approve").ToList();
                return Ok(result);
            }
            else if (jobRequest.Wcrequest == "5600" || jobRequest.Wcrequest == "5603")
            {
                var result = PdeDBHTContext.TStjigMembers.Where(m => listWc.Contains(m.Wc.ToUpper()) && listBand.Contains(m.PositionId.ToUpper()) && m.Status == "Approve").ToList();
                return Ok(result);
            }
            else
            {
                var result = PdeDBContext.TStjigMembers.Where(m => m.Dep == "78").ToList();
                return Ok(result);
            }



          
        }

        public async Task<IActionResult> GetMemberAdminPde(string Number)
        {
            var listBand = new List<string>();
            listBand.Add("ADMIN");
            var listWc = new List<string>();
            listWc.Add("5600");
            listWc.Add("N560");
            var jobRequest = TdmDBContext.JobRequests.Where(j => j.JobNumber == Number).ToList().FirstOrDefault();
            if (jobRequest.Wcrequest == "N560" || jobRequest.Wcrequest == "N563")
            {
                var result = PdeDBContext.TStjigMembers.Where(m => listWc.Contains(m.Wc.ToUpper()) && listBand.Contains(m.PositionId.ToUpper()) &&  m.Status=="Approve").ToList();
                return Ok(result);
            }
            else if (jobRequest.Wcrequest == "5600" || jobRequest.Wcrequest == "5603")
            {
                var result = PdeDBHTContext.TStjigMembers.Where(m => listWc.Contains(m.Wc.ToUpper()) && listBand.Contains(m.PositionId.ToUpper()) && m.Status == "Approve").ToList();
                return Ok(result);
            }
            else
            {
                var result = PdeDBContext.TStjigMembers.Where(m => m.Dep=="78").ToList();
                return Ok(result);
            }

          
        }

        public async Task<IActionResult> GetMemberGMPde(string Number)
        {
            var listBand = new List<string>();
            listBand.Add("GM");
            var listWc = new List<string>();
            listWc.Add("5600");
            listWc.Add("N560");
            var jobRequest = TdmDBContext.JobRequests.Where(j => j.JobNumber == Number).ToList().FirstOrDefault();
            if (jobRequest.Wcrequest == "N560" || jobRequest.Wcrequest == "N563")
            {
                var result = PdeDBContext.TStjigMembers.Where(m => listWc.Contains(m.Wc.ToUpper()) && listBand.Contains(m.PositionId.ToUpper()) && m.Status == "Approve" ).ToList();
                return Ok(result);
            }
            else if (jobRequest.Wcrequest == "5600" || jobRequest.Wcrequest == "5603")
            {
                var result = PdeDBHTContext.TStjigMembers.Where(m => listWc.Contains(m.Wc.ToUpper()) && listBand.Contains(m.PositionId.ToUpper()) && m.Status == "Approve").ToList();
                return Ok(result);
            }
            else
            {
                var result = PdeDBContext.TStjigMembers.Where(m => m.Dep == "78").ToList();
                return Ok(result);
            }


        }

        //public List<ModelsPde.TStjigMember> GetMemberAdminPde_(string Number)
        //{
        //    var listBand = new List<string>();
        //    listBand.Add("ADMIN");

        //    var jobRequest = TdmDBContext.JobRequests.Where(j => j.JobNumber == Number).ToList().FirstOrDefault();
        //    if (jobRequest.Wcrequest == "N560" || jobRequest.Wcrequest == "N563")
        //    {
        //        var result = PdeDBContext.TStjigMembers.Where(m => listBand.Contains(m.PositionId.ToUpper())).ToList();
        //        return result;
        //    }
        //    else if (jobRequest.Wcrequest == "5600" || jobRequest.Wcrequest == "5603")
        //    {
        //        var result = PdeDBHTContext.TStjigMembers.Where(m => listBand.Contains(m.PositionId.ToUpper())).ToList();
        //        return result;
        //    }
        //    else
        //    {
        //        var result = PdeDBContext.TStjigMembers.Where(m => m.Dep == "78").ToList();
        //        return result;
        //    }


        //}
    }
}
