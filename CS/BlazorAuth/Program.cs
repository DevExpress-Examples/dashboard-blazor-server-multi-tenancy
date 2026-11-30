using BlazorAuth;
using BlazorAuth.Areas.Identity;
using BlazorAuth.Data;
using DevExpress.AspNetCore;
using DevExpress.DashboardBlazor;
using DevExpress.DashboardWeb;
using DevExpress.DataAccess.Sql;
using DevExpress.DataAccess.Web;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

IFileProvider fileProvider = builder.Environment.ContentRootFileProvider;
IConfiguration configuration = builder.Configuration;

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddDevExpressControls();
builder.Services.AddRazorPages();

// Register dashboard storages and providers as scoped services.
// In the Blazor circuit, each user connection gets its own instances.
builder.Services.AddScoped<IDataSourceWizardConnectionStringsProvider, CustomConnectionStringProvider>();
builder.Services.AddScoped<IDataSourceStorage, CustomDataSourceStorage>();
builder.Services.AddScoped<IEditableDashboardStorage, CustomDashboardStorage>();
builder.Services.AddScoped<IDBSchemaProviderEx, CustomDBSchemaProvider>();
builder.Services.AddScoped<IDashboardUserProvider, DashboardUserProvider>();
builder.Services.AddScoped<DashboardConfigurator, MultiTenantDashboardConfigurator>();

builder.Services.AddServerSideBlazor();
builder.Services.AddScoped<AuthenticationStateProvider, RevalidatingIdentityAuthenticationStateProvider<IdentityUser>>();
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDevExpressBlazorDashboard();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.UseMigrationsEndPoint();
} else {
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseDevExpressControls();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();