using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Runtime/Misc/PlayerSettings.h")]
[NativeHeader("Runtime/Graphics/QualitySettings.h")]
[StaticAccessor("GetQualitySettings()", StaticAccessorType.Dot)]
public sealed class QualitySettings : Object
{
	public static int vSyncCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static int antiAliasing => 0;

	[NativeProperty("QualitySettingsNames")]
	public static string[] names => null;

	public static ColorSpace activeColorSpace
	{
		[NativeName("GetColorSpace")]
		[StaticAccessor("GetPlayerSettings()", StaticAccessorType.Dot)]
		get
		{
			return ColorSpace.Gamma;
		}
	}

	[NativeName("GetCurrentIndex")]
	public static int GetQualityLevel()
	{
		return 0;
	}
}
