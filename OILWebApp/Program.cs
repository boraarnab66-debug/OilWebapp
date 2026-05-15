using Microsoft.EntityFrameworkCore;
using OILWebApp.Services;
using OILWebApp.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<OilDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OILDatabase")));

builder.Services.AddScoped<IOilwebOilDepartmentDetail, OilwebOilDepartmentDetailService>();
builder.Services.AddScoped<IOilwebOilDeptEvent, OilwebOilDeptEventService>();
builder.Services.AddScoped<IOilwebOilDeptModule, OilwebOilDeptModuleService>();
builder.Services.AddScoped<IOilwebOilDepartment, OilwebOilDepartmentService>();
builder.Services.AddScoped<IOilwebOilSphere, OilwebOilSphereService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();