namespace CharleysNails.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata;
    using Microsoft.EntityFrameworkCore.Metadata.Internal;
    using Microsoft.EntityFrameworkCore.Storage;

    /// <summary>
    /// Builds LINQ predicate expressions for looking up entities by primary key,
    /// used by <see cref="Repositories.EfDeletableEntityRepository{TEntity}"/> to support composite keys.
    /// </summary>
    internal static class EfExpressionHelper
    {
        private static readonly Type StringType = typeof(string);

        // The ValueBuffer indexer is the only indexed property and is read-only, so its get accessor is always present.
        private static readonly MethodInfo ValueBufferGetValueMethod =
            typeof(ValueBuffer).GetRuntimeProperties().Single(p => p.GetIndexParameters().Any()).GetMethod!;

        // EF.Property is a well-known public static method on the EF type, so the declared method is always found.
        private static readonly MethodInfo EfPropertyMethod =
            typeof(EF).GetTypeInfo().GetDeclaredMethod(nameof(Property))!;

        /// <summary>
        /// Builds a lambda predicate <c>e => e.Key1 == id[0] &amp;&amp; e.Key2 == id[1] ...</c>
        /// matching the primary key of <typeparamref name="TEntity"/>.
        /// </summary>
        /// <typeparam name="TEntity">The entity type whose primary key is used.</typeparam>
        /// <param name="dbContext">The context used to look up key metadata.</param>
        /// <param name="id">The key values in primary-key property order.</param>
        public static Expression<Func<TEntity, bool>> BuildByIdPredicate<TEntity>(
            DbContext dbContext,
            object[] id)
            where TEntity : class
        {
            if (id == null)
            {
                throw new ArgumentNullException(nameof(id));
            }

            var entityType = typeof(TEntity);
            var entityParameter = Expression.Parameter(entityType, "e");

            var mappedEntityType = dbContext.Model.FindEntityType(entityType)
                ?? throw new InvalidOperationException($"Type '{entityType.Name}' is not part of the EF Core model.");
            var primaryKey = mappedEntityType.FindPrimaryKey()
                ?? throw new InvalidOperationException($"Entity type '{entityType.Name}' has no primary key defined.");
            var keyProperties = primaryKey.Properties;
            var predicate = BuildPredicate(keyProperties, new ValueBuffer(id), entityParameter);

            return Expression.Lambda<Func<TEntity, bool>>(predicate, entityParameter);
        }

        private static BinaryExpression BuildPredicate(
            IReadOnlyList<IProperty> keyProperties,
            ValueBuffer keyValues,
            ParameterExpression entityParameter)
        {
            var keyValuesConstant = Expression.Constant(keyValues);

            BinaryExpression? predicate = null;
            for (var i = 0; i < keyProperties.Count; i++)
            {
                var property = keyProperties[i];
                var equalsExpression = Expression.Equal(
                    Expression.Call(
                        EfPropertyMethod.MakeGenericMethod(property.ClrType),
                        entityParameter,
                        Expression.Constant(property.Name, StringType)),
                    Expression.Convert(
                        Expression.Call(keyValuesConstant, ValueBufferGetValueMethod, Expression.Constant(i)),
                        property.ClrType));

                predicate = predicate == null ? equalsExpression : Expression.AndAlso(predicate, equalsExpression);
            }

            return predicate
                ?? throw new InvalidOperationException("The primary key has no properties to build a predicate from.");
        }
    }
}
