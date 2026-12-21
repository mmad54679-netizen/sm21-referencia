// namespace: UnityEngine.TextCore.LowLevel
// kind: struct
// source: dump.cs lines 296447-296474

public struct GlyphPairAdjustmentRecord // TypeDefIndex: 4693
{
	// Fields
	[NativeNameAttribute] // RVA: 0xDE759C Offset: 0xDE759C VA: 0xDE759C
	[SerializeField] // RVA: 0xDE759C Offset: 0xDE759C VA: 0xDE759C
	private GlyphAdjustmentRecord m_FirstAdjustmentRecord; // 0x0
	[NativeNameAttribute] // RVA: 0xDE75E8 Offset: 0xDE75E8 VA: 0xDE75E8
	[SerializeField] // RVA: 0xDE75E8 Offset: 0xDE75E8 VA: 0xDE75E8
	private GlyphAdjustmentRecord m_SecondAdjustmentRecord; // 0x14
	[SerializeField] // RVA: 0xDE7634 Offset: 0xDE7634 VA: 0xDE7634
	private FontFeatureLookupFlags m_FeatureLookupFlags; // 0x28

	// Properties
	public GlyphAdjustmentRecord firstAdjustmentRecord { get; }
	public GlyphAdjustmentRecord secondAdjustmentRecord { get; }

	// Methods

	// RVA: 0xF6AA04 Offset: 0xF6AA04 VA: 0xF6AA04
	public GlyphAdjustmentRecord get_firstAdjustmentRecord() { }

	// RVA: 0xF6AA18 Offset: 0xF6AA18 VA: 0xF6AA18
	public GlyphAdjustmentRecord get_secondAdjustmentRecord() { }
}

// Namespace: UnityEngine.TextCore.LowLevel
[UsedByNativeCodeAttribute] // RVA: 0xDE6968 Offset: 0xDE6968 VA: 0xDE6968
[FlagsAttribute] // RVA: 0xDE6968 Offset: 0xDE6968 VA: 0xDE6968
