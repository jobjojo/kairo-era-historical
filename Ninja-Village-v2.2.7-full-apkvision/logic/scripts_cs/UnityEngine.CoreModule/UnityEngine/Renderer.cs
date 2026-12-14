using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[RequireComponent(typeof(Transform))]
[UsedByNativeCode]
[NativeHeader("Runtime/Graphics/Renderer.h")]
public class Renderer : Component
{
	public int sortingLayerID => 0;

	public int sortingOrder => 0;
}
