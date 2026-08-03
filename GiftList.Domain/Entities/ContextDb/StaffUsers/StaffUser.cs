using GiftList.Domain.Common.Entities;
using GiftList.Domain.Entities.ContextDb.StaffUsers.Enums;

namespace GiftList.Domain.Entities.ContextDb.StaffUsers;

public class StaffUser : AuditableEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Username { get; private set; } = string.Empty;
    public string? MobileNumber { get; private set; }
    public string PasswordHash { get; private set; } = string.Empty;
    public string PasswordSalt { get; private set; } = string.Empty;
    public bool IsEmailConfirmed { get; private set; } = false;
    public StaffRole Role { get; private set; }
    public DateTimeOffset? LastPasswordChangedAt { get; private set; }
    public DateTimeOffset? LastLoginAt { get; private set; }

    public StaffUser() { }

    public StaffUser(
        string firstName,
        string lastName,
        string email,
        string username,
        string? mobileNumber,
        string passwordHash,
        string passwordSalt,
        StaffRole role)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Username = username;
        MobileNumber = mobileNumber;
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        Role = role;
    }

    public void UpdatePersonalInformation(
        string? firstName,
        string? lastName,
        string? email,
        string? mobileNumber,
        string modifiedBy,
        string? ipAddress)
    {
        FirstName = firstName ?? FirstName;
        LastName = lastName ?? LastName;
        Email = email ?? Email;
        MobileNumber = mobileNumber ?? MobileNumber;

        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void ChangePassword(string passwordHash, string passwordSalt, string modifiedBy, string? ipAddress)
    {
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        LastPasswordChangedAt = DateTimeOffset.UtcNow;

        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void SetEmailConfirmed()
    {
        IsEmailConfirmed = true;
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
}