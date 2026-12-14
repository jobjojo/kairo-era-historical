using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Runtime/BaseClasses/TagManager.h")]
[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
[NativeHeader("Runtime/BaseClasses/BitField.h")]
[NativeClass("BitField", "struct BitField;")]
public struct LayerMask
{
	[NativeName("m_Bits")]
	private int m_Mask;

	public static implicit operator int(LayerMask mask)
	{
		return 0;
	}

	public static implicit operator LayerMask(int intVal)
	{
		return default;
	}
}
