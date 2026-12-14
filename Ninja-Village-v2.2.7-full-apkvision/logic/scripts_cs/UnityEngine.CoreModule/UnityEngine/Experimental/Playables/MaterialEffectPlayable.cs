using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Playables;

[RequiredByNativeCode]
[NativeHeader("Runtime/Export/Director/MaterialEffectPlayable.bindings.h")]
[StaticAccessor("MaterialEffectPlayableBindings", StaticAccessorType.DoubleColon)]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Runtime/Shaders/Director/MaterialEffectPlayable.h")]
public struct MaterialEffectPlayable : IEquatable<MaterialEffectPlayable>
{
	private PlayableHandle m_Handle;

	public PlayableHandle GetHandle()
	{
		return default;
	}

	public bool Equals(MaterialEffectPlayable other)
	{
		return false;
	}
}
