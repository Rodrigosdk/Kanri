using Microsoft.EntityFrameworkCore;
using Kanri.Infrastructure.DataAccess.Mappings;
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
            throw new ConflictException(ResourcesMessageException.CONCURRENCY_CONFLICT, RequestErrors.ConcurrencyConflict);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception, UserMap.ActiveEmailIndex))
        {
            // Duas operações simultâneas passaram pela verificação de e-mail; o índice barrou a segunda
            throw new ErrorOnValidationException(ResourcesMessageException.USER_ACTIVE_EMAIL_EXISTS);
        }
    }

    private static bool IsUniqueViolation(DbUpdateException exception, string indexName) =>
        exception.InnerException is Npgsql.PostgresException
        {
            SqlState: Npgsql.PostgresErrorCodes.UniqueViolation
        } postgresException &&
        postgresException.ConstraintName == indexName;
}
