namespace LeoHR.Server.Shared.Models.Filter;

public static class PagingExtensions
{
    /// <remarks>No positive PageSize means no paging. A missing or non-positive PageNumber means page 1.</remarks>
    public static IQueryable<T> Page<T>(this IQueryable<T> query, BaseFilterModel filter)
    {
        if (filter.PageSize is not > 0)
        {
            return query;
        }

        int pageSize = filter.PageSize.Value;
        int pageNumber = filter.PageNumber is > 0 ? filter.PageNumber.Value : 1;
        long offset = (long)(pageNumber - 1) * pageSize;
        return offset > int.MaxValue
            ? query.Take(0)
            : query.Skip((int)offset).Take(pageSize);
    }
}
