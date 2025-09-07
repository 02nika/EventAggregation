using System.Linq.Expressions;

namespace EventAggregation.Shared.Utilities;

public static class DictionaryExpression
{
    public static Expression<Func<T, bool>> BuildFilter<T>(string fieldName, string op, object value)
        where T : IDictionary<string, string>
    {
        var parameter = Expression.Parameter(typeof(T), "x");

        var indexer = typeof(T).GetProperty("Item");
        var property = Expression.Property(parameter, indexer!, Expression.Constant(fieldName));

        var toDoubleMethod = typeof(Convert).GetMethod("ToDouble", new[] { typeof(string) });

        Expression body;

        switch (op.ToLower())
        {
            case "eq":
            case "neq":
            {
                if (double.TryParse(value.ToString(), out var num))
                {
                    var constant = Expression.Constant(num);
                    var converted = Expression.Call(toDoubleMethod!, property);

                    body = op.ToLower() == "eq"
                        ? Expression.Equal(converted, constant)
                        : Expression.NotEqual(converted, constant);
                }
                else
                {
                    var constant = Expression.Constant(value.ToString());
                    body = op.ToLower() == "eq"
                        ? Expression.Equal(property, constant)
                        : Expression.NotEqual(property, constant);
                }
                break;
            }

            case "gt":
            case "lt":
            {
                var constant = Expression.Constant(Convert.ToDouble(value));
                var converted = Expression.Call(toDoubleMethod!, property);

                body = op.ToLower() == "gt"
                    ? Expression.GreaterThan(converted, constant)
                    : Expression.LessThan(converted, constant);
                break;
            }

            default:
                throw new NotSupportedException($"Operator {op} is not supported");
        }

        return Expression.Lambda<Func<T, bool>>(body, parameter);
    }
}