using Training.DomainClasses;

public static class CriteriaExtensions
{
    public static Conjunction<TItem> And<TItem>(this ICriteria<TItem> leftCriteria, ICriteria<TItem> rightCriteria)
    {
        return new Conjunction<TItem>(leftCriteria,rightCriteria);
    }

    public static Alternative<TItem> Or<TItem>(this ICriteria<TItem> leftCriteria, ICriteria<TItem> rightCriteria)
    {
        return new Alternative<TItem>(leftCriteria, rightCriteria);
    }
}