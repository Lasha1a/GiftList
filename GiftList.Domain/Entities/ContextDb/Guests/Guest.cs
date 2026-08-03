using GiftList.Domain.Common.Entities;

namespace GiftList.Domain.Entities.ContextDb.Guests;

public class Guest : AuditableEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public bool IsPhoneConfirmed { get; private set; } = false;

    // Null until the guest is merged into a registered account 
    public Guid? UserId { get; private set; }

    public Guest() { }

    public Guest(string firstName, string lastName, string phone)
    {
        FirstName = firstName;
        LastName = lastName;
        Phone = phone;
    }

    public void SetPhoneConfirmed()
    {
        IsPhoneConfirmed = true;
    }

    public void LinkToUser(Guid userId, string modifiedBy, string? ipAddress)
    {
        UserId = userId;
        SetModificationTracking(modifiedBy, ipAddress);
    }
}