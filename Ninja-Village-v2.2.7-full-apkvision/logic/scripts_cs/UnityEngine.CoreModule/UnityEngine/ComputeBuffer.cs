using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Runtime/Shaders/GraphicsBuffer.h")]
[NativeHeader("Runtime/Export/Graphics/GraphicsBuffer.bindings.h")]
[NativeClass("GraphicsBuffer")]
[UsedByNativeCode]
public sealed class ComputeBuffer
{
	internal IntPtr m_Ptr;
}
