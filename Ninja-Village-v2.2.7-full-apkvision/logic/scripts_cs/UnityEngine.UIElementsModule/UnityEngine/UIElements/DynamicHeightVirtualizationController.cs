using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements;

internal class DynamicHeightVirtualizationController<T> : VerticalVirtualizationController<T> where T : ReusableCollectionItem, new()
{
	internal static readonly int InitialAverageHeight;

	private Dictionary<int, float> m_ItemHeightCache;

	private HashSet<int> m_WaitingCache;

	private int m_ForcedFirstVisibleItem;

	private int m_ForcedLastVisibleItem;

	private bool m_StickToBottom;

	private float m_AverageHeight;

	private float m_AccumulatedHeight;

	private float m_StoredPadding;

	private Action m_FillCallback;

	private Action<ReusableCollectionItem> m_GeometryChangedCallback;

	private IVisualElementScheduledItem m_ScheduledItem;

	private Predicate<int> m_IndexOutOfBoundsPredicate;

	public DynamicHeightVirtualizationController(BaseVerticalCollectionView collectionView)
		: base((BaseVerticalCollectionView)null)
	{
	}

	public override void Refresh(bool rebuild)
	{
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

	private bool NeedsFill()
	{
		return false;
	}

	private void Fill()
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

	private int GetFirstVisibleItem(float offset)
	{
		return 0;
	}

	private void UpdateScrollViewContainer(int index, float previousHeight, float newHeight)
	{
	}

	private void ApplyScrollViewUpdate()
	{
	}

	private void OnViewportGeometryChanged(GeometryChangedEvent evt)
	{
	}

	private float GetContentHeight()
	{
		return 0f;
	}

	private float GetContentHeightForIndex(int lastIndex)
	{
		return 0f;
	}

	private void RegisterItemHeight(int index, float height)
	{
	}

	private void UnregisterItemHeight(int index, float height)
	{
	}

	private void OnRecycledItemGeometryChanged(ReusableCollectionItem item)
	{
	}

	internal override T GetOrMakeItem()
	{
		return null;
	}

	public override void ReplaceActiveItem(int index)
	{
	}

	internal override void ReleaseItem(int activeItemsIndex)
	{
	}

	private bool IsIndexOutOfBounds(int i)
	{
		return false;
	}
}
