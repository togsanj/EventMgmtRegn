using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;
using EventMgmtRegn.Repositories;

namespace EventMgmtRegn.Services;

public class AuthService : IAuthService
{
    private readonly IOrganizationRepository _repo;
    private readonly IFileStorageService _files;

    public AuthService(IOrganizationRepository repo, IFileStorageService files)
    {
        _repo = repo;
        _files = files;
    }

    public async Task<AuthResult> RegisterAsync(RegisterViewModel model)
    {
        var email = model.Email.Trim().ToLower();

        if (await _repo.EmailExistsAsync(email))
            return new AuthResult(false, "An account with this email already exists.");

        string? logoPath = null;
        if (model.Logo is { Length: > 0 })
        {
            try { logoPath = await _files.SaveImageAsync(model.Logo, "logos"); }
            catch (InvalidOperationException ex) { return new AuthResult(false, ex.Message); }
        }

        var org = new Organization
        {
            Name = model.Name.Trim(),
            Email = email,
            Phone = model.Phone.Trim(),
            Description = model.Description?.Trim(),
            LogoPath = logoPath,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
            Role = "Org"
        };

        var newId = await _repo.CreateAsync(org);

        if (newId == -1)   // race condition: kisi aur ne usi pal me yahi email le liya
        {
            _files.Delete(logoPath);   // upload hui file ko safai se hata do
            return new AuthResult(false, "An account with this email already exists.");
        }

        org.Id = newId;
        return new AuthResult(true, Organization: org);
    }

    public async Task<AuthResult> LoginAsync(LoginViewModel model)
    {
        var org = await _repo.GetByEmailAsync(model.Email.Trim());

        if (org is null || !BCrypt.Net.BCrypt.Verify(model.Password, org.PasswordHash))
            return new AuthResult(false, "Invalid email or password.");

        if (org.Role != "Org")
            return new AuthResult(false, "Invalid email or password.");

        if (!org.IsActive)
            return new AuthResult(false, "This account has been deactivated. Please contact support.");

        return new AuthResult(true, Organization: org);
    }
}