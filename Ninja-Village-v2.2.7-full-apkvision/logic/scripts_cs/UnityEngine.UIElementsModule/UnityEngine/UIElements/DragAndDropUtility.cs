using System;

namespace UnityEngine.UIElements;

internal static class DragAndDropUtility
{
	private static Func<IDragAndDrop> s_MakeClientFunc;

	private static IDragAndDrop s_DragAndDrop;

	public static IDragAndDrop dragAndDrop => null;
}
