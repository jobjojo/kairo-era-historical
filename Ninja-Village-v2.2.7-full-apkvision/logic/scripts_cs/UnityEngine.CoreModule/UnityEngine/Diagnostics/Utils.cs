using UnityEngine.Bindings;

namespace UnityEngine.Diagnostics;

[NativeHeader("Runtime/Export/Diagnostics/DiagnosticsUtils.bindings.h")]
public static class Utils
{
	[FreeFunction("DiagnosticsUtils_Bindings::ForceCrash", ThrowsException = true)]
	public static void ForceCrash(ForcedCrashCategory crashCategory)
	{
	}
}
