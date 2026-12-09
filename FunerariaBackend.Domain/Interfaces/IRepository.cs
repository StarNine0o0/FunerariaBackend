using System.Linq.Expressions;

namespace FunerariaBackend.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<T>> ObtenerTodosAsync(CancellationToken ct = default);
    Task<IReadOnlyList<T>> BuscarAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<T> AgregarAsync(T entity, CancellationToken ct = default);
    Task ActualizarAsync(T entity, CancellationToken ct = default);
    Task EliminarAsync(T entity, CancellationToken ct = default);
    Task<bool> ExisteAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<int> ContarAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
}