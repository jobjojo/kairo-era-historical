using System;

namespace UnityEngine.Bindings;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
[VisibleToOtherModules]
internal class NativeThrowsAttribute : Attribute
{
	public bool ThrowsException { set; }
}
