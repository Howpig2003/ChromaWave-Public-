using System.Linq.Expressions;

namespace ChromaWave.Helpers
{
    public static class QueryHelper
    {
        public static IOrderedQueryable<T> OrderByPropertyName<T>(
            this IQueryable<T> source, string propertyName, bool isDesc)
        {
            var propInfo = typeof(T).GetProperty(propertyName);
            if (propInfo == null)
            {
                throw new ArgumentException($"屬性 {propertyName} 不存在於 {typeof(T).Name}");
            }
            // 1. 產生參數 x
            var param = Expression.Parameter(typeof(T), "x");

            // 2. 取得 x.propertyName
            var property = Expression.Property(param, propertyName);

            // 3. 建立 lambda 表達式 x => x.propertyName
            var lambda = Expression.Lambda(property, param);

            // 4. 決定排序方法名稱
            string methodName = isDesc ? "OrderByDescending" : "OrderBy";

            // 5. 用反射找到 Queryable 的 OrderBy/OrderByDescending 方法
            var method = typeof(Queryable).GetMethods()
                .Where(m => m.Name == methodName && m.GetParameters().Length == 2)
                .Single()
                .MakeGenericMethod(typeof(T), property.Type);

            // 6. 執行排序並回傳
            return (IOrderedQueryable<T>)method.Invoke(null, new object[] { source, lambda })!;
        }

        public static (IQueryable<T>,int) Paginate<T>(this IQueryable<T> source, int pageNumber, int pageSize)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;
            int totalPage = (source.Count()-1)/pageSize+1;
            return (source
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize),totalPage);
        }
    }
}
