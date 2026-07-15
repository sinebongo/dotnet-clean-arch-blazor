using CleanArch.Application.Common.Interfaces;
using CleanArch.Domain.Common;
using CleanArch.Domain.Entities;
using CleanArch.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Infrastructure.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, Microsoft.AspNetCore.Identity.IdentityRole<Guid>, Guid>,
        IApplicationDbContext
{
    private readonly ICurrentUserService? _currentUser;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ICurrentUserService? currentUser = null) : base(options)
    {
        _currentUser = currentUser;
    }

    public DbSet<Note> Notes => Set<Note>();
    public DbSet<Identity.RefreshToken> RefreshTokens => Set<Identity.RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        builder.Entity<Identity.RefreshToken>(rt =>
        {
            rt.HasKey(x => x.Id);
            rt.Property(x => x.TokenHash).IsRequired();
            rt.HasIndex(x => x.UserId);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseAuditableEntity<Guid>>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.Created = DateTimeOffset.UtcNow;
                    entry.Entity.CreatedBy = _currentUser?.Email;
                    break;
                case EntityState.Modified:
                    entry.Entity.LastModified = DateTimeOffset.UtcNow;
                    entry.Entity.LastModifiedBy = _currentUser?.Email;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
