namespace UnityEngine.UIElements;

internal class FixedHeightVirtualizationController<T> : VerticalVirtualizationController<T> where T : ReusableCollectionItem, new()
{
	private float resolvedItemHeight => 0f;

	protected override bool VisibleItemPredicate(T i)
	{
		return false;
	}

	public FixedHeightVirtualizationController(BaseVerticalCollectionView collectionView)
		: base((BaseVerticalCollectionView)null)
	{
	}

	public override int GetIndexFromPosition(Vector2 position)
	{
		return 0;
	}

	public override float GetItemHeight(int index)
	{
		return 0f;
	}

	public override void ScrollToItem(int index)
	{
	}

	public override void Resize(Vector2 size, int layoutPass)
	{
	}

	public override void OnScroll(Vector2 scrollOffset)
	{
	}

	internal override T GetOrMakeItem()
	{
		return null;
	}
}
