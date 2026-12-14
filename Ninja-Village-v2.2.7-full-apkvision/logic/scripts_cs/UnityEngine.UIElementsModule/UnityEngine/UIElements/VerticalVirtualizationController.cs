using System;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace UnityEngine.UIElements;

internal abstract class VerticalVirtualizationController<T> : CollectionVirtualizationController where T : ReusableCollectionItem, new()
{
	protected BaseVerticalCollectionView m_ListView;

	protected readonly UnityEngine.Pool.ObjectPool<T> m_Pool;

	protected List<T> m_ActiveItems;

	private int m_LastFocusedElementIndex;

	private List<int> m_LastFocusedElementTreeChildIndexes;

	protected int m_FirstVisibleIndex;

	private Func<T, bool> m_VisibleItemPredicateDelegate;

	protected List<T> m_ScrollInsertionList;

	private readonly VisualElement k_EmptyRows;

	public override IEnumerable<ReusableCollectionItem> activeItems => null;

	internal T firstVisibleItem => null;

	internal T lastVisibleItem => null;

	public override int visibleItemCount => 0;

	public override int lastVisibleIndex => 0;

	protected float lastHeight => 0f;

	protected virtual bool VisibleItemPredicate(T i)
	{
		return false;
	}

	protected VerticalVirtualizationController(BaseVerticalCollectionView collectionView)
		: base(null)
	{
	}

	public override void Refresh(bool rebuild)
	{
	}

	protected void Setup(T recycledItem, int newIndex)
	{
	}

	public override void OnFocus(VisualElement leafTarget)
	{
	}

	public override void OnBlur(VisualElement willFocus)
	{
	}

	private void HandleFocus(ReusableCollectionItem recycledItem, int previousIndex)
	{
	}

	public override void UpdateBackground()
	{
	}

	public override void ReplaceActiveItem(int index)
	{
	}

	internal virtual T GetOrMakeItem()
	{
		return null;
	}

	internal virtual void ReleaseItem(int activeItemsIndex)
	{
	}
}
