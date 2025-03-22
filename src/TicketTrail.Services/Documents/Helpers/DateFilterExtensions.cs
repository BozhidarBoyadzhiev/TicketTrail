using System;
using System.Linq;
using System.Linq.Expressions;

namespace TicketTrail.Services.Documents.Helpers;

public static class DateFilterExtensions
{
    public static IQueryable<T> ApplyDateRangeFilter<T>(
        this IQueryable<T> query,
        DateTime? startDate,
        DateTime? endDate,
        Expression<Func<T, DateTime?>> dateSelector)
    {
        if (startDate.HasValue || endDate.HasValue)
        {
            var parameter = dateSelector.Parameters[0];
            var member = dateSelector.Body;

            Expression predicate = null!;

            if (startDate.HasValue)
            {
                var startExpression = Expression.GreaterThanOrEqual(
                    member,
                    Expression.Constant(startDate, typeof(DateTime?)));

                predicate = startExpression;
            }

            if (endDate.HasValue)
            {
                var endExpression = Expression.LessThanOrEqual(
                    member,
                    Expression.Constant(endDate, typeof(DateTime?)));

                predicate = predicate == null ? endExpression : Expression.AndAlso(predicate, endExpression);
            }

            var lambda = Expression.Lambda<Func<T, bool>>(predicate, parameter);
            query = query.Where(lambda);
        }

        return query;
    }
}