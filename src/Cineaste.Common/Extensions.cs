using System.Linq.Expressions;

namespace Cineaste.Common;

public static class Extensions
{
    extension<T>(IEnumerable<T?> items)
    {
        public IEnumerable<T> WhereNotNull() =>
            items.Where(item => item != null)!;
    }

    extension<T>(IEnumerable<T?> items)
        where T : struct
    {
        public IEnumerable<T> WhereValueNotNull() =>
            items.Where(item => item.HasValue).Select(item => item!.Value);
    }

    extension(bool antecedent)
    {
        public bool Implies(bool consequent) =>
            !antecedent || consequent;
    }

    extension(Expression expression)
    {
        public string MemberName =>
            expression is LambdaExpression lambda && lambda.Body is MemberExpression member
                ? member.Member.Name
                : throw new NotSupportedException("Non-lambda expressions with member access are not supported");
    }
}
