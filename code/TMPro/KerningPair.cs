// namespace: TMPro
// kind: class
// source: dump.cs lines 391427-391493

public class KerningPair // TypeDefIndex: 7076
{
	// Fields
	[FormerlySerializedAsAttribute] // RVA: 0xE231DC Offset: 0xE231DC VA: 0xE231DC
	[SerializeField] // RVA: 0xE231DC Offset: 0xE231DC VA: 0xE231DC
	private uint m_FirstGlyph; // 0x10
	[SerializeField] // RVA: 0xE23228 Offset: 0xE23228 VA: 0xE23228
	private GlyphValueRecord_Legacy m_FirstGlyphAdjustments; // 0x14
	[FormerlySerializedAsAttribute] // RVA: 0xE23238 Offset: 0xE23238 VA: 0xE23238
	[SerializeField] // RVA: 0xE23238 Offset: 0xE23238 VA: 0xE23238
	private uint m_SecondGlyph; // 0x24
	[SerializeField] // RVA: 0xE23284 Offset: 0xE23284 VA: 0xE23284
	private GlyphValueRecord_Legacy m_SecondGlyphAdjustments; // 0x28
	[FormerlySerializedAsAttribute] // RVA: 0xE23294 Offset: 0xE23294 VA: 0xE23294
	public float xOffset; // 0x38
	internal static KerningPair empty; // 0x0
	[SerializeField] // RVA: 0xE232CC Offset: 0xE232CC VA: 0xE232CC
	private bool m_IgnoreSpacingAdjustments; // 0x3C

	// Properties
	public uint firstGlyph { get; set; }
	public GlyphValueRecord_Legacy firstGlyphAdjustments { get; }
	public uint secondGlyph { get; set; }
	public GlyphValueRecord_Legacy secondGlyphAdjustments { get; }
	public bool ignoreSpacingAdjustments { get; }

	// Methods

	// RVA: 0x14EFDD8 Offset: 0x14EFDD8 VA: 0x14EFDD8
	public uint get_firstGlyph() { }

	// RVA: 0x14EFDE0 Offset: 0x14EFDE0 VA: 0x14EFDE0
	public void set_firstGlyph(uint value) { }

	// RVA: 0x14EFDE8 Offset: 0x14EFDE8 VA: 0x14EFDE8
	public GlyphValueRecord_Legacy get_firstGlyphAdjustments() { }

	// RVA: 0x14EFDF4 Offset: 0x14EFDF4 VA: 0x14EFDF4
	public uint get_secondGlyph() { }

	// RVA: 0x14EFDFC Offset: 0x14EFDFC VA: 0x14EFDFC
	public void set_secondGlyph(uint value) { }

	// RVA: 0x14EFE04 Offset: 0x14EFE04 VA: 0x14EFE04
	public GlyphValueRecord_Legacy get_secondGlyphAdjustments() { }

	// RVA: 0x14EFE10 Offset: 0x14EFE10 VA: 0x14EFE10
	public bool get_ignoreSpacingAdjustments() { }

	// RVA: 0x14EFE18 Offset: 0x14EFE18 VA: 0x14EFE18
	public void .ctor() { }

	// RVA: 0x14EFE48 Offset: 0x14EFE48 VA: 0x14EFE48
	public void .ctor(uint left, uint right, float offset) { }

	// RVA: 0x14EFE94 Offset: 0x14EFE94 VA: 0x14EFE94
	public void .ctor(uint firstGlyph, GlyphValueRecord_Legacy firstGlyphAdjustments, uint secondGlyph, GlyphValueRecord_Legacy secondGlyphAdjustments) { }

	// RVA: 0x14EFF20 Offset: 0x14EFF20 VA: 0x14EFF20
	internal void ConvertLegacyKerningData() { }

	// RVA: 0x14EFF2C Offset: 0x14EFF2C VA: 0x14EFF2C
	private static void .cctor() { }
}

// Namespace: TMPro
[Serializable]
