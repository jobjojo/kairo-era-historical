namespace UnityEngine.UIElements;

internal abstract class DragEventsProcessor
{
	private enum DragState
	{
		None = 0,
		CanStartDrag = 1,
		Dragging = 2
	}

	private bool m_IsRegistered;

	private DragState m_DragState;

	private Vector3 m_Start;

	internal readonly VisualElement m_Target;

	internal DefaultDragAndDropClient dragAndDropClient;

	internal virtual bool supportsDragEvents => false;

	internal bool useDragEvents => false;

	private bool isEditorContext => false;

	internal DragEventsProcessor(VisualElement target)
	{
	}

	private void RegisterCallbacksFromTarget(AttachToPanelEvent evt)
	{
	}

	private void RegisterCallbacksFromTarget()
	{
	}

	private void UnregisterCallbacksFromTarget(DetachFromPanelEvent evt)
	{
	}

	internal void UnregisterCallbacksFromTarget(bool unregisterPanelEvents = false)
	{
	}

	protected abstract bool CanStartDrag(Vector3 pointerPosition);

	protected abstract StartDragArgs StartDrag(Vector3 pointerPosition);

	protected abstract DragVisualMode UpdateDrag(Vector3 pointerPosition);

	protected abstract void OnDrop(Vector3 pointerPosition);

	protected abstract void ClearDragAndDropUI();

	private void OnPointerDownEvent(PointerDownEvent evt)
	{
	}

	internal void OnPointerUpEvent(PointerUpEvent evt)
	{
	}

	private void OnPointerLeaveEvent(PointerLeaveEvent evt)
	{
	}

	private void OnPointerCancelEvent(PointerCancelEvent evt)
	{
	}

	private void OnPointerMoveEvent(PointerMoveEvent evt)
	{
	}
}
