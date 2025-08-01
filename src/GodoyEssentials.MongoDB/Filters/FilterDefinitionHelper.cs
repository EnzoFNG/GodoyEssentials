using MongoDB.Bson;
using MongoDB.Driver;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace GodoyEssentials.MongoDB.Filters;

public static class FilterDefinitionHelper
{
    public static FilterDefinition<T> GetEmptyFilter<T>() => Builders<T>.Filter.Empty;

    public static FilterDefinition<T> Like<T>(this FilterDefinition<T> filter, Expression<Func<T, object>> field, string value, FilterAction action = FilterAction.None)
    {
        var regex = new BsonRegularExpression(new Regex(value, RegexOptions.IgnoreCase)); // Insensitive por padrão
        var likeFilter = Builders<T>.Filter.Regex(field, regex);

        return ApplyFilter(filter, likeFilter, action);
    }

    // Greater or Equals Than (>=)
    public static FilterDefinition<T> GreaterOrEqualsThan<T, TField>(this FilterDefinition<T> filter, Expression<Func<T, object>> field, TField value, FilterAction action = FilterAction.None)
    {
        var gteFilter = Builders<T>.Filter.Gte(field, value!);
        return ApplyFilter(filter, gteFilter, action);
    }

    // Lower or Equals Than (<=)
    public static FilterDefinition<T> LowerOrEqualsThan<T, TField>(this FilterDefinition<T> filter, Expression<Func<T, object>> field, TField value, FilterAction action = FilterAction.None)
    {
        var lteFilter = Builders<T>.Filter.Lte(field, value!);
        return ApplyFilter(filter, lteFilter, action);
    }

    // Equals (Sensitive or Insensitive Case)
    public static FilterDefinition<T> Equals<T, TField>(this FilterDefinition<T> filter, Expression<Func<T, object>> field, TField value, bool caseInsensitive = false, FilterAction action = FilterAction.None)
    {
        FilterDefinition<T> eqFilter;

        if (value is string strinGvalue && caseInsensitive)
        {
            // Insensitive case with regex
            var regex = new BsonRegularExpression(new Regex($"^{Regex.Escape(strinGvalue)}$", RegexOptions.IgnoreCase));
            eqFilter = Builders<T>.Filter.Regex(field, regex);
        }
        else
        {
            // Sensitive case or other data types
            eqFilter = Builders<T>.Filter.Eq(field, value!);
        }

        return ApplyFilter(filter, eqFilter, action);
    }

    // Método para aplicar filtros com base na ação especificada
    private static FilterDefinition<T> ApplyFilter<T>(FilterDefinition<T> existingFilter, FilterDefinition<T> newFilter, FilterAction action)
    {
        return action switch
        {
            FilterAction.And => existingFilter == null ? newFilter : Builders<T>.Filter.And(existingFilter, newFilter),
            FilterAction.Or => existingFilter == null ? newFilter : Builders<T>.Filter.Or(existingFilter, newFilter),
            _ => existingFilter ?? newFilter, // Quando ação é None, retorna o filtro existente ou o novo filtro
        };
    }

    // Método When - aplica o filtro apenas se a condição for verdadeira
    public static FilterDefinition<T> When<T>(this FilterDefinition<T> filter, bool condition, FilterDefinition<T> newFilter, FilterAction action = FilterAction.None)
    {
        if (condition)
        {
            return ApplyFilter(filter, newFilter, action);
        }

        return filter;
    }
}