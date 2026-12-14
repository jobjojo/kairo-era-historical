using System;

namespace UnityEngine.UIElements;

internal class ListViewDragger : DragEventsProcessor
{
	internal struct DragPosition : IEquatable<DragPosition>
	{
		public int insertAtIndex;

		public ReusableCollectionItem recycledItem;

		public DragAndDropPosition dragAndDropPosition;

		public bool Equals(DragPosition other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}

	private DragPosition m_LastDragPosition;

	private VisualElement m_DragHoverBar;

	protected BaseVerticalCollectionView targetListView => null;

	protected ScrollView targetScrollView => null;

	public ICollectionDragAndDropController dragAndDropController { get; set; }

	public ListViewDragger(BaseVerticalCollectionView listView)
		: base(null)
	{
	}

	protected override bool CanStartDrag(Vector3 pointerPosition)
	{
		return false;
	}

	protected override StartDragArgs StartDrag(Vector3 pointerPosition)
	{
		return null;
	}

	protected override DragVisualMode UpdateDrag(Vector3 pointerPosition)
	{
		return DragVisualMode.None;
	}

	private DragVisualMode GetVisualMode(Vector3 pointerPosition, ref DragPosition dragPosition)
	{
		return DragVisualMode.None;
	}

	protected override void OnDrop(Vector3 pointerPosition)
	{
	}

	internal void HandleDragAndScroll(Vector2 pointerPosition)
	{
	}

	protected void ApplyDragAndDropUI(DragPosition dragPosition)
	{
	}

	protected virtual bool TryGetDragPosition(Vector2 pointerPosition, ref DragPosition dragPosition)
	{
		return false;
	}

	private ListDragAndDropArgs MakeDragAndDropArgs(DragPosition dragPosition)
	{
		return default;
	}

	private void PlaceHoverBarAtElement(VisualElement element)
	{
	}

	private void PlaceHoverBarAt(float top)
	{
	}

	protected override void ClearDragAndDropUI()
	{
	}

	protected ReusableCollectionItem GetRecycledItem(Vector3 pointerPosition)
	{
		return null;
	}
}
