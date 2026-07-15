using CleanArch.Application.Common.Interfaces;
using CleanArch.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Application.Notes.Queries.GetNotes;

public record GetNotesQuery : IRequest<List<NoteDto>>;

public class GetNotesQueryHandler : IRequestHandler<GetNotesQuery, List<NoteDto>>
{
    private readonly IApplicationDbContext _context;

    public GetNotesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<NoteDto>> Handle(GetNotesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Notes
            .OrderByDescending(n => n.Created)
            .Select(n => new NoteDto
            {
                Id = n.Id,
                Title = n.Title,
                Content = n.Content,
                Created = n.Created
            })
            .ToListAsync(cancellationToken);
    }
}
