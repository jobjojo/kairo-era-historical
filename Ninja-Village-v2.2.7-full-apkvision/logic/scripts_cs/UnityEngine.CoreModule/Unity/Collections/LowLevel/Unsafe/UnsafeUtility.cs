using System;
using UnityEngine.Bindings;

namespace Unity.Collections.LowLevel.Unsafe;

[NativeHeader("Runtime/Export/Unsafe/UnsafeUtility.bindings.h")]
[StaticAccessor("UnsafeUtility", StaticAccessorType.DoubleColon)]
public static class UnsafeUtility
{
	private struct AlignOfHelper<T> where T : struct
	{
		public byte dummy;

		public T data;
	}

	public unsafe static T ReadArrayElement<T>(void* source, int index)
	{
		return default;
	}

	public unsafe static T ReadArrayElementWithStride<T>(void* source, int index, int stride)
	{
		return default;
	}

	public unsafe static void WriteArrayElement<T>(void* destination, int index, T value)
	{
	}

	public unsafe static void WriteArrayElementWithStride<T>(void* destination, int index, int stride, T value)
	{
	}

	public unsafe static void* AddressOf<T>(ref T output) where T : struct
	{
		return null;
	}

	public static int SizeOf<T>() where T : struct
	{
		return 0;
	}

	public static int EnumToInt<T>(T enumValue) where T : struct, IConvertible
	{
		return 0;
	}

	private static void InternalEnumToInt<T>(ref T enumValue, ref int intValue)
	{
	}

	public static bool EnumEquals<T>(T lhs, T rhs) where T : struct, IConvertible
	{
		return false;
	}

	public static int AlignOf<T>() where T : struct
	{
		return 0;
	}

	[ThreadSafe(ThrowsException = true)]
	public unsafe static void* Malloc(long size, int alignment, Allocator allocator)
	{
		return null;
	}

	[ThreadSafe(ThrowsException = true)]
	public unsafe static void Free(void* memory, Allocator allocator)
	{
	}

	[ThreadSafe(ThrowsException = true)]
	public unsafe static void MemCpy(void* destination, void* source, long size)
	{
	}

	[ThreadSafe(ThrowsException = true)]
	public unsafe static void MemCpyStride(void* destination, int destinationStride, void* source, int sourceStride, int elementSize, int count)
	{
	}

	[ThreadSafe(ThrowsException = true)]
	public unsafe static void MemMove(void* destination, void* source, long size)
	{
	}

	[ThreadSafe(ThrowsException = true)]
	public unsafe static void MemSet(void* destination, byte value, long size)
	{
	}

	public unsafe static void MemClear(void* destination, long size)
	{
	}

	[ThreadSafe(ThrowsException = true)]
	public unsafe static int MemCmp(void* ptr1, void* ptr2, long size)
	{
		return 0;
	}
}
