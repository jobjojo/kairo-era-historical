namespace System.Security;

[MonoTODO("work in progress - encryption is missing")]
public sealed class SecureString
{
	private const int BlockSize = 16;

	private const int MaxSize = 65536;

	private int length;

	private bool disposed;

	private bool read_only;

	private byte[] data;

	public int Length => 0;

	private void Encrypt()
	{
	}

	private void Decrypt()
	{
	}

	internal byte[] GetBuffer()
	{
		return null;
	}
}
