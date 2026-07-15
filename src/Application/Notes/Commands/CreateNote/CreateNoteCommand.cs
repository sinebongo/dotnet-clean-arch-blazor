using CleanArch.Application.Common.Interfaces;
using CleanArch.Domain.Entities;
using MediatR;

namespace CleanArch.Application.Notes.Commands.CreateNote;

public record CreateNoteCommand(string Title, string Content) : IRequest<Guid>;

public class CreateNoteCommandHandler : IRequestHandler<CreateNoteCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateNoteCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
    {
        var entity = new Note
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Content = request.Content,
            OwnerId = _currentUser.UserId ?? Guid.Empty,
        };

        _context.Notes.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
