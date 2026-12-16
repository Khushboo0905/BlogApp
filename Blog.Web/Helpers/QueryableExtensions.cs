using System.Linq.Expressions;

namespace Blog.Web.Helpers
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> ApplySorting<T>(
           this IQueryable<T> query,
           string sortColumn,
           string sortDirection)
        {
            if (string.IsNullOrEmpty(sortColumn))
                return query;

            var param = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(param, sortColumn);
            var lambda = Expression.Lambda(property, param);

            string method = sortDirection == "desc"
                ? "OrderByDescending"
                : "OrderBy";

            var result = Expression.Call(
                typeof(Queryable),
                method,
                new Type[] { typeof(T), property.Type },
                query.Expression,
                Expression.Quote(lambda));

            return query.Provider.CreateQuery<T>(result);
        }
    }
}
