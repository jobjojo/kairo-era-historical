using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations;

[RequiredByNativeCode]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationOffsetPlayable.bindings.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[StaticAccessor("AnimationOffsetPlayableBindings", StaticAccessorType.DoubleColon)]
[NativeHeader("Modules/Animation/Director/AnimationOffsetPlayable.h")]
internal struct AnimationOffsetPlayable : IEquatable<AnimationOffsetPlayable>
{
	private PlayableHandle m_Handle = default;

	private static readonly AnimationOffsetPlayable m_NullPlayable;

	internal AnimationOffsetPlayable(PlayableHandle handle)
	{
	}

	public PlayableHandle GetHandle()
	{
		return default;
	}

	public bool Equals(AnimationOffsetPlayable other)
	{
		return false;
	}
}
