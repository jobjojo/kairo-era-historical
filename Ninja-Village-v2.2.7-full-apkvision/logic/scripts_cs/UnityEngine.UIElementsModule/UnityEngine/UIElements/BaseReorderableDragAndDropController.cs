using System.Collections.Generic;

namespace UnityEngine.UIElements;

internal abstract class BaseReorderableDragAndDropController : ICollectionDragAndDropController, IDragAndDropController<IListDragAndDropArgs>, IReorderable
{
	protected readonly BaseVerticalCollectionView m_View;

	protected List<int> m_SelectedIndices;

	public bool enableReordering { get; set; }

	public BaseReorderableDragAndDropController(BaseVerticalCollectionView view)
	{
	}

	public virtual bool CanStartDrag(IEnumerable<int> itemIndices)
	{
		return false;
	}

	public virtual StartDragArgs SetupDragAndDrop(IEnumerable<int> itemIndices, bool skipText = false)
	{
		return null;
	}

	public abstract DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args);

	public abstract void OnDrop(IListDragAndDropArgs args);
}
