using CQRS.Application.Common.Interfaces;
using CQRS.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CQRS.Persistence.Interceptors
{
    public class AuditableEntitySaveChangesInterceptor : SaveChangesInterceptor
    {
        private readonly ICurrentUserService _currentUserService;

        public AuditableEntitySaveChangesInterceptor(ICurrentUserService currentUserService)
        {
            _currentUserService = currentUserService;
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            ProcessEntries(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            ProcessEntries(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void ProcessEntries(DbContext? context)
        {
            if (context is null) return;

            var now = DateTime.UtcNow;
            var actor = _currentUserService.UserName ?? "system";

            foreach (var entry in context.ChangeTracker.Entries().ToList())
            {

                if (entry.Entity is AuditableEntity auditable)
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditable.CreatedAt = now;
                            auditable.CreatedBy = actor;
                            break;
                        case EntityState.Modified:
                            auditable.UpdatedAt = now;
                            auditable.UpdatedBy = actor;
                            break;
                        case EntityState.Deleted:
                            // Soft delete: flip the flag and let EF persist it as an UPDATE instead of a DELETE.
                            entry.State = EntityState.Modified;
                            auditable.IsDeleted = true;
                            auditable.DeletedAt = now;
                            auditable.DeletedBy = actor;
                            break;
                    }
                }
            }
        }

    }
}
