
using Microsoft.AspNetCore.Authentication.Cookies;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Negotiate;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();



builder.Services.AddDbContext<JobRequestTDM.Models.ModelContext>(options => options.UseOracle(
builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<JobRequestTDM.ModelsPde.ModelContext>(options => options.UseOracle(
builder.Configuration.GetConnectionString("PdeDBConnection")));

builder.Services.AddDbContext<JobRequestTDM.ModelsPdeHT.ModelContext>(options => options.UseOracle(
builder.Configuration.GetConnectionString("PdeDBConnection")));

builder.Services.AddDbContext<JobRequestTDM.ModelsPdeActual.ModelContext>(options => options.UseOracle(
builder.Configuration.GetConnectionString("PdeDBConnectionActual")));



builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                   .AddCookie(option =>
                   {
                       option.AccessDeniedPath = "/Account/Login";
                       option.LoginPath = "/Account/Login";
                   });
//builder.Services.AddAuthentication()
//        .AddCookie(options =>
//        {
//            options.AccessDeniedPath = "/Account/Login";
//            options.LoginPath = "/Account/Login";
//        });



//builder.Services.AddRazorPages();


// ... other services   



 



//builder.Services.AddAuthentication(IISDefaults.AuthenticationScheme);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
 
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
