// namespace: TMPro
// kind: class
// source: dump.cs lines 391815-391857

public class TMP_GlyphPairAdjustmentRecord // TypeDefIndex: 7089
{
	// Fields
	[SerializeField] // RVA: 0xE2334C Offset: 0xE2334C VA: 0xE2334C
	private TMP_GlyphAdjustmentRecord m_FirstAdjustmentRecord; // 0x10
	[SerializeField] // RVA: 0xE2335C Offset: 0xE2335C VA: 0xE2335C
	private TMP_GlyphAdjustmentRecord m_SecondAdjustmentRecord; // 0x24
	[SerializeField] // RVA: 0xE2336C Offset: 0xE2336C VA: 0xE2336C
	private FontFeatureLookupFlags m_FeatureLookupFlags; // 0x38

	// Properties
	public TMP_GlyphAdjustmentRecord firstAdjustmentRecord { get; set; }
	public TMP_GlyphAdjustmentRecord secondAdjustmentRecord { get; set; }
	public FontFeatureLookupFlags featureLookupFlags { get; set; }

	// Methods

	// RVA: 0x14FFCDC Offset: 0x14FFCDC VA: 0x14FFCDC
	public TMP_GlyphAdjustmentRecord get_firstAdjustmentRecord() { }

	// RVA: 0x14FFCF0 Offset: 0x14FFCF0 VA: 0x14FFCF0
	public void set_firstAdjustmentRecord(TMP_GlyphAdjustmentRecord value) { }

	// RVA: 0x14FFD04 Offset: 0x14FFD04 VA: 0x14FFD04
	public TMP_GlyphAdjustmentRecord get_secondAdjustmentRecord() { }

	// RVA: 0x14FFD18 Offset: 0x14FFD18 VA: 0x14FFD18
	public void set_secondAdjustmentRecord(TMP_GlyphAdjustmentRecord value) { }

	// RVA: 0x14FFD2C Offset: 0x14FFD2C VA: 0x14FFD2C
	public FontFeatureLookupFlags get_featureLookupFlags() { }

	// RVA: 0x14FFD34 Offset: 0x14FFD34 VA: 0x14FFD34
	public void set_featureLookupFlags(FontFeatureLookupFlags value) { }

	// RVA: 0x14FE3E0 Offset: 0x14FE3E0 VA: 0x14FE3E0
	public void .ctor(TMP_GlyphAdjustmentRecord firstAdjustmentRecord, TMP_GlyphAdjustmentRecord secondAdjustmentRecord) { }

	// RVA: 0x14FDE20 Offset: 0x14FDE20 VA: 0x14FDE20
	internal void .ctor(GlyphPairAdjustmentRecord glyphPairAdjustmentRecord) { }
}

// Namespace: TMPro
