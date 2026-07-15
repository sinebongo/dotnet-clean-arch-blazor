using CleanArch.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Application.Common.Interfaces;

// Application depends only on this interface, never on EF Core or Infrastructure
// directly — that's what keeps the dependency arrows pointing inward.
public interface IApplicationDbContext
{
    DbSet<Note> Notes { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
