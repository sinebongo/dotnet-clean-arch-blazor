using CleanArch.Application.Common.Interfaces;
using CleanArch.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Application.Notes.Commands.DeleteNote;

public record DeleteNoteCommand(Guid Id) : IRequest;

public class DeleteNoteCommandHandler : IRequestHandler<DeleteNoteCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteNoteCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteNoteCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == request.Id, cancellationToken);

        if (entity is null)
            throw new NotFoundException(nameof(Domain.Entities.Note), request.Id);

        _context.Notes.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
