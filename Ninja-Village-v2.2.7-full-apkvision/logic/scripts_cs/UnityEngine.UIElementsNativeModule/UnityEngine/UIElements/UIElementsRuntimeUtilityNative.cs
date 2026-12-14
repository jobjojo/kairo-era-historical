using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.UIElements;

[VisibleToOtherModules(new string[] { "Unity.UIElements" })]
[NativeHeader("Modules/UIElementsNative/UIElementsRuntimeUtilityNative.h")]
internal static class UIElementsRuntimeUtilityNative
{
	internal static Action RepaintOverlayPanelsCallback;

	internal static Action UpdateRuntimePanelsCallback;

	[RequiredByNativeCode]
	public static void RepaintOverlayPanels()
	{
	}

	[RequiredByNativeCode]
	public static void UpdateRuntimePanels()
	{
	}

	public static void RegisterPlayerloopCallback()
	{
	}

	public static void UnregisterPlayerloopCallback()
	{
	}

	public static void VisualElementCreation()
	{
	}
}
