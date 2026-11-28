namespace GiftList.Application.Features.Groups.Commands;

public sealed record CreateGroupCommand(string Name) : IRequest<Guid>;

public sealed class CreateGroupCommandValidator : AbstractValidator<CreateGroupCommand>
{
    public CreateGroupCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
    }
}

public sealed class CreateGroupCommandHandler(
    IUnitOfWork unitOfWork,
    IUserContext userContext)
    : IRequestHandler<CreateGroupCommand, Guid>
{
    public async ValueTask<Result<Guid>> Handle(
        CreateGroupCommand command,
        CancellationToken cancellationToken)
    {
        if (userContext.Type != IdentityType.User)
            return Result.Failure<Guid>("Only registered users can create groups.", "Forbidden");

        var joinCode = GenerateJoinCode();

        var group = new Group(userContext.Id, command.Name, joinCode);
        group.SetCreationTracking(userContext.Id.ToString(), userContext.IpAddress);

        await unitOfWork.Repository<Group>().AddAsync(group, cancellationToken);

        // creator joins as Owner
        var ownerMember = new GroupMember(group.Id, userContext.Id, GroupMemberRole.Owner, isPrimary: true);
        ownerMember.SetCreationTracking(userContext.Id.ToString(), userContext.IpAddress);
        await unitOfWork.Repository<GroupMember>().AddAsync(ownerMember, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(group.Id);
    }

    private static string GenerateJoinCode()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // no ambiguous 0/O/1/I
        var bytes = System.Security.Cryptography.RandomNumberGenerator.GetBytes(6);
        return new string(bytes.Select(b => chars[b % chars.Length]).ToArray());
    }
}