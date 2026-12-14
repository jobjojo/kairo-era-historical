using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace UnityEngine.UIElements;

internal class StartDragArgs
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly string title;

	private readonly Hashtable m_GenericData;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private IEnumerable<Object> unityObjectReferences;

	public object userData { get; }

	public StartDragArgs(string title, object userData)
	{
	}
}
