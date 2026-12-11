using System.ComponentModel.DataAnnotations;
using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models;
using EventMgmtRegn.Models.ViewModels;
using Microsoft.Extensions.Caching.Memory;

namespace EventMgmtRegn.Services;

public class AdminService : IAdminService
{
    private const int PageSize = 20;
    private static readonly string[] Statuses = { "Draft", "Published", "Unpublished", "Cancelled", "TakenDown" };

    // Galat email par bhi BCrypt chalate hain, taaki response time se pata na chale ki admin email sahi hai
    private static readonly string DummyHash = BCrypt.Net.BCrypt.HashPassword("not-a-real-password");

    private readonly IAdminRepository _repo;
    private readonly IMemoryCache _cache;
    private readonly ILogger<AdminService> _logger;

    public AdminService(IAdminRepository repo, IMemoryCache cache, ILogger<AdminService> logger)
    {
        _repo = repo;
        _cache = cache;
        _logger = logger;
    }

    // ---------- Login aur seed ----------

    public async Task<AdminLoginResult> LoginAsync(string email, string password)
    {
        var admin = await _repo.GetAdminByEmailAsync(email.Trim().ToLowerInvariant());
        var valid = BCrypt.Net.BCrypt.Verify(password, admin?.PasswordHash ?? DummyHash);

        if (admin is null || !valid)
            return new AdminLoginResult(false, "Invalid email or password.");
        if (!admin.IsActive)
            return new AdminLoginResult(false, "This admin account is deactivated.");

        return new AdminLoginResult(true, Id: admin.Id, Name: admin.Name, Email: admin.Email);
    }

    // App start par ek baar: koi admin nahi ho to config se bana do
    public async Task EnsureSeedAdminAsync(string? email, string? password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        email = email.Trim().ToLowerInvariant();
        if (!new EmailAddressAttribute().IsValid(email) || password.Length < 8)
        {
            _logger.LogWarning("Admin seeding skipped: Admin:Email must be valid and Admin:Password at least 8 characters.");
            return;
        }

        var result = await _repo.SeedAdminAsync("Platform Admin", email, "0000000000",
            BCrypt.Net.BCrypt.HashPassword(password));

        if (result > 0) _logger.LogInformation("Admin account created for {Email}.", email);
        else if (result == -1) _logger.LogWarning("Admin seeding skipped: {Email} already belongs to an organization.", email);
    }

    // ---------- Dashboard ----------

    public async Task<AdminDashboardViewModel> GetDashboardAsync() => new()
    {
        Stats = await _repo.GetStatsAsync(),
        RecentEvents = await _repo.SearchEventsAsync(new AdminEventQuery { Page = 1, PageSize = 5 })
    };

    // ---------- Organizations ----------

    public async Task<OrganizationsPageViewModel> SearchOrganizationsAsync(OrgFilter filter)
    {
        var q = filter.Q?.Trim();
        if (string.IsNullOrEmpty(q)) q = null; else if (q.Length > 100) q = q[..100];

        var status = filter.Status is "active" or "inactive" ? filter.Status : null;

        var clean = new OrgFilter { Q = q, Status = status, Page = Math.Max(1, filter.Page) };
        var query = new AdminOrgQuery
        {
            Search = q == null ? null : SqlLike.Escape(q),
            Active = status == null ? null : status == "active",
            PageSize = PageSize
        };

        var total = await _repo.CountOrganizationsAsync(query);
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
        clean.Page = Math.Clamp(clean.Page, 1, totalPages);
        query.Page = clean.Page;

        return new OrganizationsPageViewModel
        {
            Filter = clean,
            Rows = total == 0 ? new() : await _repo.SearchOrganizationsAsync(query),
            TotalCount = total,
            PageSize = PageSize,
            TotalPages = totalPages
        };
    }

    public async Task<ServiceResult> SetOrganizationActiveAsync(int organizationId, bool active)
    {
        if (!await _repo.SetOrganizationActiveAsync(organizationId, active))
            return ServiceResult.Missing();

        // Cache hatao, taaki deactivate hote hi organization ka session turant band ho
        _cache.Remove(OrganizationSessionValidator.CacheKey(organizationId));
        return ServiceResult.Ok();
    }

    // ---------- Events ----------

    public async Task<AdminEventsPageViewModel> SearchEventsAsync(AdminEventFilter filter)
    {
        var q = filter.Q?.Trim();
        if (string.IsNullOrEmpty(q)) q = null; else if (q.Length > 100) q = q[..100];

        var status = Statuses.Contains(filter.Status) ? filter.Status : null;

        var clean = new AdminEventFilter { Q = q, Status = status, OrgId = filter.OrgId, Page = Math.Max(1, filter.Page) };
        var query = new AdminEventQuery
        {
            Search = q == null ? null : SqlLike.Escape(q),
            Status = status,
            OrganizationId = filter.OrgId,
            PageSize = PageSize
        };

        var total = await _repo.CountEventsAsync(query);
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
        clean.Page = Math.Clamp(clean.Page, 1, totalPages);
        query.Page = clean.Page;

        return new AdminEventsPageViewModel
        {
            Filter = clean,
            Rows = total == 0 ? new() : await _repo.SearchEventsAsync(query),
            TotalCount = total,
            PageSize = PageSize,
            TotalPages = totalPages
        };
    }

    public async Task<TakedownFormViewModel?> GetTakedownFormAsync(int eventId)
    {
        var ev = await _repo.GetEventAsync(eventId);
        return ev is null
            ? null
            : new TakedownFormViewModel { Id = ev.Id, EventName = ev.Name, OrganizationName = ev.OrganizationName };
    }

    public async Task<ServiceResult> TakedownAsync(TakedownFormViewModel model)
    {
        var ev = await _repo.GetEventAsync(model.Id);
        if (ev is null) return ServiceResult.Missing();
        if (ev.Status == "TakenDown") return ServiceResult.Fail("This event is already taken down.");

        return await _repo.TakedownEventAsync(model.Id, model.Reason.Trim())
            ? ServiceResult.Ok()
            : ServiceResult.Fail("The event could not be taken down.");
    }

    public async Task<ServiceResult> RestoreAsync(int eventId)
    {
        var ev = await _repo.GetEventAsync(eventId);
        if (ev is null) return ServiceResult.Missing();
        if (ev.Status != "TakenDown") return ServiceResult.Fail("Only a taken-down event can be restored.");

        return await _repo.RestoreEventAsync(eventId)
            ? ServiceResult.Ok()
            : ServiceResult.Fail("The event could not be restored.");
    }
}