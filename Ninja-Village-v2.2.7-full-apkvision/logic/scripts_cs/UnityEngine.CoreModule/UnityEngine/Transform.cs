using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Runtime/Transform/Transform.h")]
[RequiredByNativeCode]
[NativeHeader("Configuration/UnityConfigure.h")]
[NativeHeader("Runtime/Transform/ScriptBindings/TransformScriptBindings.h")]
public class Transform : Component, IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private Transform outer;

		private int currentIndex;

		public object Current => null;

		internal Enumerator(Transform outer)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	public Vector3 position
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 localPosition
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 forward => default;

	public Quaternion rotation => default;

	public Quaternion localRotation
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 localScale
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Transform parent
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal Transform parentInternal
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Matrix4x4 worldToLocalMatrix => default;

	public Matrix4x4 localToWorldMatrix => default;

	public int childCount
	{
		[NativeMethod("GetChildrenCount")]
		get
		{
			return 0;
		}
	}

	protected Transform()
	{
	}

	private Transform GetParent()
	{
		return null;
	}

	public void SetParent(Transform p)
	{
	}

	[FreeFunction("SetParent", HasExplicitThis = true)]
	public void SetParent(Transform parent, bool worldPositionStays)
	{
	}

	public Vector3 TransformPoint(Vector3 position)
	{
		return default;
	}

	public Vector3 InverseTransformPoint(Vector3 position)
	{
		return default;
	}

	public void SetAsFirstSibling()
	{
	}

	[FreeFunction("Internal_IsChildOrSameTransform", HasExplicitThis = true)]
	public bool IsChildOf([NotNull("ArgumentNullException")] Transform parent)
	{
		return false;
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	[FreeFunction("GetChild", HasExplicitThis = true)]
	[NativeThrows]
	public Transform GetChild(int index)
	{
		return null;
	}

	[SpecialName]
	private void get_position_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_position_Injected(ref Vector3 value)
	{
	}

	[SpecialName]
	private void get_localPosition_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_localPosition_Injected(ref Vector3 value)
	{
	}

	[SpecialName]
	private void get_rotation_Injected(out Quaternion ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_localRotation_Injected(out Quaternion ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_localRotation_Injected(ref Quaternion value)
	{
	}

	[SpecialName]
	private void get_localScale_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_localScale_Injected(ref Vector3 value)
	{
	}

	[SpecialName]
	private void get_worldToLocalMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_localToWorldMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	private void TransformPoint_Injected(ref Vector3 position, out Vector3 ret)
	{
		ret = default;
	}

	private void InverseTransformPoint_Injected(ref Vector3 position, out Vector3 ret)
	{
		ret = default;
	}
}
