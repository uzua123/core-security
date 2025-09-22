using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;
using TsSecurity.Application.DTOs;

namespace TsSecurity.Infrastructure.Extensions
{
    public static class QueryableExtensions
    {
        public static async Task<PaginatedList<T>> ToPaginatedListAsync<T>(
        this IQueryable<T> query,
        int pageNumber,
        int pageSize,
        string? sortField = null,
        int sortOrder = 1,
        string? searchText = null,
        params Expression<Func<T, string>>[] searchableFields) where T : class
        {
            // Búsqueda por texto
            if (!string.IsNullOrWhiteSpace(searchText) && searchableFields != null && searchableFields.Any())
            {
                var parameter = Expression.Parameter(typeof(T), "x");
                Expression? combinedExpression = null;

                foreach (var field in searchableFields)
                {
                    var body = Expression.Invoke(field, parameter);
                    var contains = Expression.Call(
                        body,
                        typeof(string).GetMethod("Contains", new[] { typeof(string) })!,
                        Expression.Constant(searchText, typeof(string))
                    );

                    combinedExpression = combinedExpression == null
                        ? contains
                        : Expression.OrElse(combinedExpression, contains);
                }

                var lambda = Expression.Lambda<Func<T, bool>>(combinedExpression!, parameter);
                query = query.Where(lambda);
            }

            // Ordenamiento dinámico
            if (string.IsNullOrWhiteSpace(sortField))
            {
                // Fallback: ordenar por Id si no se especifica campo
                var parameter = Expression.Parameter(typeof(T), "x");
                var property = typeof(T).GetProperty("Id", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance)
                           ?? typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                      .FirstOrDefault(p => p.Name.Equals("Id", StringComparison.OrdinalIgnoreCase));

                if (property != null)
                {
                    var propertyAccess = Expression.MakeMemberAccess(parameter, property);
                    var orderByExp = Expression.Lambda(propertyAccess, parameter);

                    string methodName = sortOrder == 1 ? "OrderBy" : "OrderByDescending";
                    var resultExp = Expression.Call(
                        typeof(Queryable),
                        methodName,
                        new Type[] { typeof(T), property.PropertyType },
                        query.Expression,
                        Expression.Quote(orderByExp));

                    query = query.Provider.CreateQuery<T>(resultExp);
                }
            }
            else
            {
                var parameter = Expression.Parameter(typeof(T), "x");
                var property = typeof(T).GetProperty(sortField, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (property != null)
                {
                    var propertyAccess = Expression.MakeMemberAccess(parameter, property);
                    var orderByExp = Expression.Lambda(propertyAccess, parameter);

                    string methodName = sortOrder == 1 ? "OrderBy" : "OrderByDescending";
                    var resultExp = Expression.Call(
                        typeof(Queryable),
                        methodName,
                        new Type[] { typeof(T), property.PropertyType },
                        query.Expression,
                        Expression.Quote(orderByExp));

                    query = query.Provider.CreateQuery<T>(resultExp);
                }
            }

            // Paginación
            var count = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedList<T>(items, count, pageNumber, pageSize);
        }

    }
}
