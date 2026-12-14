using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Runtime/Graphics/Texture.h")]
[UsedByNativeCode]
[NativeHeader("Runtime/Streaming/TextureStreamingManager.h")]
public class Texture : Object
{
	public static readonly int GenerateAllMips;

	public int mipmapCount
	{
		[NativeName("GetMipmapCount")]
		get
		{
			return 0;
		}
	}

	public virtual int width
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual int height
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual bool isReadable => false;

	public TextureWrapMode wrapMode
	{
		[NativeName("GetWrapModeU")]
		get
		{
			return TextureWrapMode.Repeat;
		}
		set
		{
		}
	}

	public FilterMode filterMode
	{
		get
		{
			return FilterMode.Point;
		}
		set
		{
		}
	}

	public Vector2 texelSize
	{
		[NativeName("GetTexelSize")]
		get
		{
			return default;
		}
	}

	internal ColorSpace activeTextureColorSpace
	{
		[VisibleToOtherModules(new string[] { "UnityEngine.UIElementsModule", "Unity.UIElements" })]
		get
		{
			return ColorSpace.Gamma;
		}
	}

	protected Texture()
	{
	}

	private int GetDataWidth()
	{
		return 0;
	}

	private int GetDataHeight()
	{
		return 0;
	}

	[NativeMethod("GetActiveTextureColorSpace")]
	private int Internal_GetActiveTextureColorSpace()
	{
		return 0;
	}

	internal int GetPixelDataSize(int mipLevel, int element = 0)
	{
		return 0;
	}

	internal int GetPixelDataOffset(int mipLevel, int element = 0)
	{
		return 0;
	}

	internal bool ValidateFormat(TextureFormat format)
	{
		return false;
	}

	internal bool ValidateFormat(GraphicsFormat format, FormatUsage usage)
	{
		return false;
	}

	internal UnityException CreateNonReadableException(Texture t)
	{
		return null;
	}

	[SpecialName]
	private void get_texelSize_Injected(out Vector2 ret)
	{
		ret = default;
	}
}
