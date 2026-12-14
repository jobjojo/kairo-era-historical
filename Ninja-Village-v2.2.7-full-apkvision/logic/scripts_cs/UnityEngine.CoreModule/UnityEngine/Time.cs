using UnityEngine.Bindings;

namespace UnityEngine;

[StaticAccessor("GetTimeManager()", StaticAccessorType.Dot)]
[NativeHeader("Runtime/Input/TimeManager.h")]
public class Time
{
	[NativeProperty("CurTime")]
	public static float time => 0f;

	public static float deltaTime => 0f;

	public static float unscaledTime => 0f;

	public static float fixedUnscaledTime => 0f;

	public static float unscaledDeltaTime => 0f;

	public static float fixedDeltaTime
	{
		set
		{
		}
	}

	[NativeProperty("Realtime")]
	public static float realtimeSinceStartup => 0f;
}
