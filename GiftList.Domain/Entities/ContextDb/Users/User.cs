using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.Users.Enums;

namespace GiftList.Domain.Entities.ContextDb.Users;

public class User : AuditableEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Username { get; private set; } = string.Empty;
    public string? MobileNumber { get; private set; }
    public DateOnly? DateOfBirth { get; private set; }
    public string PasswordHash { get; private set; } = string.Empty;
    public string PasswordSalt { get; private set; } = string.Empty;
    public bool IsEmailConfirmed { get; private set; } = false;
    public bool IsMobileConfirmed { get; private set; } = false;
    public UserRole Role { get; private set; }
    public DateTimeOffset? LastPasswordChangedAt { get; private set; }
    public DateTimeOffset? LastLoginAt { get; private set; }
    public ExternalAuthProvider ExternalProvider { get; private set; } = ExternalAuthProvider.None;
    public string? ExternalProviderId { get; private set; }
    public bool IsExternalAccount { get; private set; } = false;
    public bool IsSuspended { get; private set; }
    public DateTimeOffset? SuspendedAt { get; private set; }

    public User() { }

    public User(
        string firstName,
        string lastName,
        string email,
        string username,
        string? mobileNumber,
        DateOnly? dateOfBirth,
        string passwordHash,
        string passwordSalt,
        UserRole role)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Username = username;
        MobileNumber = mobileNumber;
        DateOfBirth = dateOfBirth;
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        Role = role;
    }

    public static User CreateExternal(
        ExternalAuthProvider provider,
        string providerId,
        string email,
        string firstName,
        string lastName,
        UserRole role = UserRole.Registered)
    {
        return new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Username = email,
            ExternalProvider = provider,
            ExternalProviderId = providerId,
            IsExternalAccount = true,
            IsEmailConfirmed = true,
            Role = role
        };
    }

    public void UpdatePersonalInformation(
        string? firstName,
        string? lastName,
        string? email,
        string? mobileNumber,
        DateOnly? dateOfBirth,
        string modifiedBy,
        string? ipAddress)
    {
        FirstName = firstName ?? FirstName;
        LastName = lastName ?? LastName;
        Email = email ?? Email;
        MobileNumber = mobileNumber ?? MobileNumber;
        DateOfBirth = dateOfBirth ?? DateOfBirth;

        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void ChangePassword(string passwordHash, string passwordSalt, string modifiedBy, string? ipAddress)
    {
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        LastPasswordChangedAt = DateTimeOffset.UtcNow;

        SetModificationTracking(modifiedBy, ipAddress);
    }

    // Used when an OAuth login proves email ownership on an account whose password was set by an unverified registrant
    public void RemovePassword(string modifiedBy, string? ipAddress)
    {
        PasswordHash = string.Empty;
        PasswordSalt = string.Empty;
        LastPasswordChangedAt = DateTimeOffset.UtcNow;

        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void SetEmailConfirmed()
    {
        IsEmailConfirmed = true;
    }

    public void SetMobileConfirmed()
    {
        IsMobileConfirmed = true;
    }

    public void UpdateUsername(string username, string modifiedBy, string? ipAddress)
    {
        Username = username;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTimeOffset.UtcNow;
    }

    public void LinkExternalProvider(ExternalAuthProvider provider, string providerId, string modifiedBy, string? ipAddress)
    {
        ExternalProvider = provider;
        ExternalProviderId = providerId;
        IsEmailConfirmed = true; // OAuth proves email ownership
        SetModificationTracking(modifiedBy, ipAddress);
    }
    
    public void Suspend(string modifiedBy, string? ipAddress)
    {
        IsSuspended = true;
        SuspendedAt = DateTimeOffset.UtcNow;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void Reactivate(string modifiedBy, string? ipAddress)
    {
        IsSuspended = false;
        SuspendedAt = null;
        SetModificationTracking(modifiedBy, ipAddress);
    }
}