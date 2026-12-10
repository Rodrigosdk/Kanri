using Microsoft.EntityFrameworkCore;
using Npgsql;
using Kanri.Domain.Repositories;
using Kanri.Exception;
using Kanri.Exception.Exception;
using Kanri.Exception.Exception.Errors;

namespace Kanri.Infrastructure.DataAccess;

internal class UnitOfWork(KanriDbContext dbContext) : IUnitOfWork
{
    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Outra operação alterou o registro depois que ele foi lido (versão diferente)
            throw new ConflictException(RequestErrors.ConcurrencyConflict,
                ResourcesMessageException.PERSISTENCE_CONCURRENCY_CONFLICT);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
                   { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Rede de segurança: o caso de uso deveria ter checado a duplicidade antes de gravar
            throw new ConflictException(RequestErrors.UniqueViolation, ResourcesMessageException.PERSISTENCE_UNIQUE_VIOLATION);
        }
    }
}
