using EventMgmtRegn.Data;
using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models;
using EventMgmtRegn.Repositories;
using EventMgmtRegn.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddMemoryCache();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));

// Dependency Injection: interface -> implementation
builder.Services.AddScoped<IDbHelper, DbHelper>();
builder.Services.AddScoped<IOrganizationRepository, OrganizationRepository>();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<IRegistrationRepository, RegistrationRepository>();
builder.Services.AddScoped<ISlugService, SlugService>();
builder.Services.AddScoped<IEventService, EventService>();

builder.Services.AddScoped<ILandingPageRepository, LandingPageRepository>();
builder.Services.AddScoped<IPageSectionRepository, PageSectionRepository>();
builder.Services.AddScoped<ILandingPageService, LandingPageService>();

builder.Services.AddScoped<IFormFieldRepository, FormFieldRepository>();
builder.Services.AddScoped<IFormBuilderService, FormBuilderService>();

builder.Services.AddScoped<ITicketCategoryRepository, TicketCategoryRepository>();
builder.Services.AddScoped<ITicketService, TicketService>();

builder.Services.AddScoped<IPublishingService, PublishingService>();
builder.Services.AddScoped<IPublicEventService, PublicEventService>();

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();

builder.Services.AddScoped<IEventManagementService, EventManagementService>();
builder.Services.AddScoped<IParticipantService, ParticipantService>();

builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IAdminService, AdminService>();

builder.Services.AddSingleton<IQrCodeService, QrCodeService>();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    // Organizations ka login
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.SlidingExpiration = true;

        // Deactivate hui organization ka purana cookie bhi band
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = OrganizationSessionValidator.ValidateAsync
        };
    })
    // Platform admin ka alag login (alag cookie)
    .AddCookie(AdminAuth.Scheme, options =>
    {
        options.Cookie.Name = "EventMgmtRegn.Admin";
        options.LoginPath = "/admin/login";
        options.AccessDeniedPath = "/admin/login";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Koi admin nahi hai to config (Admin:Email, Admin:Password) se bana do
using (var scope = app.Services.CreateScope())
{
    try
    {
        await scope.ServiceProvider.GetRequiredService<IAdminService>()
            .EnsureSeedAdminAsync(app.Configuration["Admin:Email"], app.Configuration["Admin:Password"]);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Admin seeding failed. The app will continue without it.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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