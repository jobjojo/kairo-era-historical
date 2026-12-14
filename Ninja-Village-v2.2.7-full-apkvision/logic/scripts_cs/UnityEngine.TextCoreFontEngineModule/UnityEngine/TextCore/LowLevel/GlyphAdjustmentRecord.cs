using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel;

[Serializable]
[UsedByNativeCode]
public struct GlyphAdjustmentRecord
{
	[NativeName("glyphIndex")]
	[SerializeField]
	private uint m_GlyphIndex;

	[SerializeField]
	[NativeName("glyphValueRecord")]
	private GlyphValueRecord m_GlyphValueRecord;

	public uint glyphIndex => 0u;

	public GlyphValueRecord glyphValueRecord => default;
}
