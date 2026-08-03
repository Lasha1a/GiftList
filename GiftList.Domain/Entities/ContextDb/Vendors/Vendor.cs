using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.Vendors.Enums;

namespace GiftList.Domain.Entities.ContextDb.Vendors;

public class Vendor : AuditableEntity
{
    public string DisplayName { get; private set; } = string.Empty;   // shown to consumers
    public string Email { get; private set; } = string.Empty;
    public string Username { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string PasswordHash { get; private set; } = string.Empty;
    public string PasswordSalt { get; private set; } = string.Empty;
    public bool IsEmailConfirmed { get; private set; } = false;
    public VendorType VendorType { get; private set; }
    public VendorStatus Status { get; private set; } = VendorStatus.Pending;
    public string? LogoUrl { get; private set; }
    public DateTimeOffset? LastLoginAt { get; private set; }

    public Vendor() { }

    public Vendor(
        string displayName,
        string email,
        string username,
        string? phone,
        string passwordHash,
        string passwordSalt,
        VendorType vendorType)
    {
        DisplayName = displayName;
        Email = email;
        Username = username;
        Phone = phone;
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        VendorType = vendorType;
    }

    public void UpdateProfile(string? displayName, string? phone, string? logoUrl, string modifiedBy, string? ipAddress)
    {
        DisplayName = displayName ?? DisplayName;
        Phone = phone ?? Phone;
        LogoUrl = logoUrl ?? LogoUrl;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void ChangePassword(string passwordHash, string passwordSalt, string modifiedBy, string? ipAddress)
    {
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void SetEmailConfirmed() => IsEmailConfirmed = true;

    public void Activate(string modifiedBy, string? ipAddress)
    {
        Status = VendorStatus.Active;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void Suspend(string modifiedBy, string? ipAddress)
    {
        Status = VendorStatus.Suspended;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void RecordLogin() => LastLoginAt = DateTimeOffset.UtcNow;
}