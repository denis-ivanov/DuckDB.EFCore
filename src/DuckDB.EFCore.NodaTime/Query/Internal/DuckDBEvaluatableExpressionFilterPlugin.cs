using Microsoft.EntityFrameworkCore.Query;
using NodaTime;
using System.Linq.Expressions;

namespace DuckDB.EFCore.NodaTime.Query.Internal;

/// <summary>
///     Determines whether expressions involving NodaTime can be evaluated by the client.
/// </summary>
public class DuckDBEvaluatableExpressionFilterPlugin : IEvaluatableExpressionFilterPlugin
{
    /// <inheritdoc />
    public bool IsEvaluatableExpression(Expression expression)
    {
        switch (expression)
        {
            case MethodCallExpression methodCallExpression
                when methodCallExpression.Method.DeclaringType == typeof(SystemClock)
                     && methodCallExpression.Method.Name == nameof(SystemClock.GetCurrentInstant):
                return false;

            case MemberExpression memberExpression:
                if (memberExpression.Member.DeclaringType == typeof(SystemClock)
                    && memberExpression.Member.Name == nameof(SystemClock.Instance))
                {
                    return false;
                }

                if (memberExpression.Member.DeclaringType == typeof(DateTimeZoneProviders))
                {
                    return false;
                }

                break;
        }

        return true;
    }
}
