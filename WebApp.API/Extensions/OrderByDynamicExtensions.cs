using System.Linq.Expressions;
using System.Reflection;

namespace WebApp.API.Extensions
{
    public static class OrderByDynamicExtensions
    {
        public static IQueryable<T> OrderByDynamic<T>(this IQueryable<T> source, string propertyName, bool ascending = true)
        {
            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, propertyName);
            var lambda = Expression.Lambda(property, parameter);

            string methodName = ascending ? "OrderBy" : "OrderByDescending";

            var result = typeof(Queryable).GetMethods()
                .First(method => method.Name == methodName
                                 && method.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(T), property.Type)
                .Invoke(null, new object[] { source, lambda });

            return (IQueryable<T>)result!;
        }

        // Dùng cho IEnumerable<T> - ví dụ: List<T> hoặc data đã ToList()
        public static IEnumerable<T> OrderByDynamic<T>(this IEnumerable<T> source, string propertyName, bool ascending = true)
        {
            var prop = typeof(T).GetProperty(propertyName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (prop == null) throw new ArgumentException($"Property '{propertyName}' not found on type {typeof(T).Name}");

            return ascending
                ? source.OrderBy(x => prop.GetValue(x, null))
                : source.OrderByDescending(x => prop.GetValue(x, null));
        }
    }
}
