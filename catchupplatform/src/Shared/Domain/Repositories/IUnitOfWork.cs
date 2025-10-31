namespace catchupplatform.Shared.Domain.Repositories;

public interface IUnitOfWork
{
    Task CompleteAsync();
}