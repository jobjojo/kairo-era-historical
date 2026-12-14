using System;

namespace UnityEngine.Pool;

public struct PooledObject<T> : IDisposable where T : class
{
	private readonly T m_ToReturn = null;

	private readonly IObjectPool<T> m_Pool = null;

	internal PooledObject(T value, IObjectPool<T> pool)
	{
	}

	void IDisposable.Dispose()
	{
	}
}
