using UnityEngine.Bindings;
using UnityEngine.Internal;

namespace UnityEngine;

[StaticAccessor("GetScreenManager()", StaticAccessorType.Dot)]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/WindowLayout.h")]
[NativeHeader("Runtime/Graphics/ScreenManager.h")]
public sealed class Screen
{
	public static int width
	{
		[NativeMethod(Name = "GetWidth", IsThreadSafe = true)]
		get
		{
			return 0;
		}
	}

	public static int height
	{
		[NativeMethod(Name = "GetHeight", IsThreadSafe = true)]
		get
		{
			return 0;
		}
	}

	public static float dpi
	{
		[NativeName("GetDPI")]
		get
		{
			return 0f;
		}
	}

	public static ScreenOrientation orientation
	{
		get
		{
			return ScreenOrientation.Unknown;
		}
		set
		{
		}
	}

	[NativeProperty("ScreenTimeout")]
	public static int sleepTimeout
	{
		set
		{
		}
	}

	public static bool autorotateToPortrait => false;

	public static bool fullScreen
	{
		[NativeName("IsFullscreen")]
		get
		{
			return false;
		}
		[NativeName("RequestSetFullscreenFromScript")]
		set
		{
		}
	}

	private static void RequestOrientation(ScreenOrientation orient)
	{
	}

	private static ScreenOrientation GetScreenOrientation()
	{
		return ScreenOrientation.Unknown;
	}

	[NativeName("GetIsOrientationEnabled")]
	private static bool IsOrientationEnabled(EnabledOrientation orient)
	{
		return false;
	}

	[NativeName("RequestResolution")]
	public static void SetResolution(int width, int height, FullScreenMode fullscreenMode, [DefaultValue("0")] int preferredRefreshRate)
	{
	}

	public static void SetResolution(int width, int height, bool fullscreen, [DefaultValue("0")] int preferredRefreshRate)
	{
	}

	public static void SetResolution(int width, int height, bool fullscreen)
	{
	}
}
