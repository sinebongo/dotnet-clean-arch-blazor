using CleanArch.Domain.Common;

namespace CleanArch.Domain.Entities;

// Example entity — delete this and replace with your real domain model.
// Kept deliberately simple so the full vertical slice (entity -> command ->
// validator -> controller -> Blazor page) is easy to trace end to end.
public class Note : BaseAuditableEntity<Guid>
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public Guid OwnerId { get; set; }
}
