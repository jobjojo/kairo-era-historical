namespace UnityEngine.UIElements;

internal interface IListDragAndDropArgs
{
	int insertAtIndex { get; }

	IDragAndDropData dragAndDropData { get; }

	DragAndDropPosition dragAndDropPosition { get; }
}
