// namespace: UnityEngine.TextCore
// kind: class
// source: dump.cs lines 296289-296358

public class Glyph // TypeDefIndex: 4689
{
	// Fields
	[NativeNameAttribute] // RVA: 0xDE7258 Offset: 0xDE7258 VA: 0xDE7258
	[SerializeField] // RVA: 0xDE7258 Offset: 0xDE7258 VA: 0xDE7258
	private uint m_Index; // 0x10
	[NativeNameAttribute] // RVA: 0xDE72A4 Offset: 0xDE72A4 VA: 0xDE72A4
	[SerializeField] // RVA: 0xDE72A4 Offset: 0xDE72A4 VA: 0xDE72A4
	private GlyphMetrics m_Metrics; // 0x14
	[SerializeField] // RVA: 0xDE72F0 Offset: 0xDE72F0 VA: 0xDE72F0
	[NativeNameAttribute] // RVA: 0xDE72F0 Offset: 0xDE72F0 VA: 0xDE72F0
	private GlyphRect m_GlyphRect; // 0x28
	[SerializeField] // RVA: 0xDE733C Offset: 0xDE733C VA: 0xDE733C
	[NativeNameAttribute] // RVA: 0xDE733C Offset: 0xDE733C VA: 0xDE733C
	private float m_Scale; // 0x38
	[NativeNameAttribute] // RVA: 0xDE7388 Offset: 0xDE7388 VA: 0xDE7388
	[SerializeField] // RVA: 0xDE7388 Offset: 0xDE7388 VA: 0xDE7388
	private int m_AtlasIndex; // 0x3C

	// Properties
	public uint index { get; set; }
	public GlyphMetrics metrics { get; set; }
	public GlyphRect glyphRect { get; set; }
	public float scale { get; set; }
	public int atlasIndex { get; set; }

	// Methods

	// RVA: 0x2BA5184 Offset: 0x2BA5184 VA: 0x2BA5184
	public uint get_index() { }

	// RVA: 0x2BA518C Offset: 0x2BA518C VA: 0x2BA518C
	public void set_index(uint value) { }

	// RVA: 0x2BA5194 Offset: 0x2BA5194 VA: 0x2BA5194
	public GlyphMetrics get_metrics() { }

	// RVA: 0x2BA51A8 Offset: 0x2BA51A8 VA: 0x2BA51A8
	public void set_metrics(GlyphMetrics value) { }

	// RVA: 0x2BA51BC Offset: 0x2BA51BC VA: 0x2BA51BC
	public GlyphRect get_glyphRect() { }

	// RVA: 0x2BA51C8 Offset: 0x2BA51C8 VA: 0x2BA51C8
	public void set_glyphRect(GlyphRect value) { }

	// RVA: 0x2BA51D0 Offset: 0x2BA51D0 VA: 0x2BA51D0
	public float get_scale() { }

	// RVA: 0x2BA51D8 Offset: 0x2BA51D8 VA: 0x2BA51D8
	public void set_scale(float value) { }

	// RVA: 0x2BA51E0 Offset: 0x2BA51E0 VA: 0x2BA51E0
	public int get_atlasIndex() { }

	// RVA: 0x2BA51E8 Offset: 0x2BA51E8 VA: 0x2BA51E8
	public void set_atlasIndex(int value) { }

	// RVA: 0x2BA51F0 Offset: 0x2BA51F0 VA: 0x2BA51F0
	public void .ctor() { }

	// RVA: 0x2BA5224 Offset: 0x2BA5224 VA: 0x2BA5224
	internal void .ctor(GlyphMarshallingStruct glyphStruct) { }

	// RVA: 0x2BA5294 Offset: 0x2BA5294 VA: 0x2BA5294
	public void .ctor(uint index, GlyphMetrics metrics, GlyphRect glyphRect, float scale, int atlasIndex) { }
}

// Namespace: UnityEngine.TextCore.LowLevel
[FlagsAttribute] // RVA: 0xDE68EC Offset: 0xDE68EC VA: 0xDE68EC
