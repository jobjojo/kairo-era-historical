namespace UnityEngine.UIElements;

internal class DefaultDragAndDropClient : IDragAndDrop, IDragAndDropData
{
	private StartDragArgs m_StartDragArgs;

	public object userData => null;

	public IDragAndDropData data => null;

	public void StartDrag(StartDragArgs args)
	{
	}
}
