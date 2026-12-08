namespace Training.DomainClasses;

public class Alternative<TItem> : BinaryCriteria<TItem>
{
    public Alternative(ICriteria<TItem> leftCriteria, ICriteria<TItem> rightCriteria) : base(leftCriteria, rightCriteria)
    {
    }

    public override bool IsSatisfiedBy(TItem item)
    {
        return _leftCriteria.IsSatisfiedBy(item) || _rightCriteria.IsSatisfiedBy(item);
    }
}