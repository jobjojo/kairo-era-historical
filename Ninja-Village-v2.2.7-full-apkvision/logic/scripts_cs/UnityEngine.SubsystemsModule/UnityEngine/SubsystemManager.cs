using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngine.SubsystemsImplementation;

namespace UnityEngine;

[NativeHeader("Modules/Subsystems/SubsystemManager.h")]
public static class SubsystemManager
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action reloadSubsytemsStarted;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action reloadSubsytemsCompleted;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private static Action beforeReloadSubsystems;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private static Action afterReloadSubsystems;

	private static List<IntegratedSubsystem> s_IntegratedSubsystems;

	private static List<SubsystemWithProvider> s_StandaloneSubsystems;

	private static List<Subsystem> s_DeprecatedSubsystems;

	static SubsystemManager()
	{
	}

	internal static IntegratedSubsystem GetIntegratedSubsystemByPtr(IntPtr ptr)
	{
		return null;
	}

	[RequiredByNativeCode]
	private static void ReloadSubsystemsStarted()
	{
	}

	[RequiredByNativeCode]
	private static void ReloadSubsystemsCompleted()
	{
	}

	[RequiredByNativeCode]
	private static void InitializeIntegratedSubsystem(IntPtr ptr, IntegratedSubsystem subsystem)
	{
	}

	[RequiredByNativeCode]
	private static void ClearSubsystems()
	{
	}

	private static void StaticConstructScriptingClassMap()
	{
	}
}
