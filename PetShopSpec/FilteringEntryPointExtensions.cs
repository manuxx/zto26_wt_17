using System;
using Training.Specificaton;

public static class FilteringEntryPointExtensions
{
    public static ICriteria<TItem> EqualTo<TItem, TProperty>(this FilteringEntryPoint<TItem, TProperty> filteringEntryPoint, TProperty value)
    {
        return new AnonymousCriteria<TItem>(p=> filteringEntryPoint._selector(p).Equals(value));
    }

    public static ICriteria<TItem> GreaterThan<TItem, TProperty>(FilteringEntryPoint<TItem, TProperty> filteringEntryPoint, TProperty value) where TProperty  : IComparable<TProperty>
    {
        return new AnonymousCriteria<TItem>(p => value.CompareTo(filteringEntryPoint._selector(p))<0);
    }
}