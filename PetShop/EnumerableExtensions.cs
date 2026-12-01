using System;
using System.Collections.Generic;
using Training.DomainClasses;

public static class EnumerableExtensions
{
    public static IEnumerable<TItem> OneAtATime<TItem>(this IEnumerable<TItem> items)
    {
        foreach (var item in items)
        {
            yield return item;
        }
    }

    public static IEnumerable<TItem> AllThatSatisfy<TItem>(this IEnumerable<TItem> items, Predicate<TItem> condition)
    {
        return  items.AllThatSatisfy(new AnonymousCriteria<TItem>(condition));
    }
    public static IEnumerable<TItem> AllThatSatisfy<TItem>(this IEnumerable<TItem> items, ICriteria<TItem> criterion)
    {
        foreach (var item in items)
        {
            if (criterion.IsSatisfiedBy(item))
                yield return item;
        }
    }
}