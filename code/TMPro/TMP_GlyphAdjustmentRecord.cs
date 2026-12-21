// namespace: TMPro
// kind: struct
// source: dump.cs lines 391780-391814

public struct TMP_GlyphAdjustmentRecord // TypeDefIndex: 7088
{
	// Fields
	[SerializeField] // RVA: 0xE2332C Offset: 0xE2332C VA: 0xE2332C
	private uint m_GlyphIndex; // 0x0
	[SerializeField] // RVA: 0xE2333C Offset: 0xE2333C VA: 0xE2333C
	private TMP_GlyphValueRecord m_GlyphValueRecord; // 0x4

	// Properties
	public uint glyphIndex { get; set; }
	public TMP_GlyphValueRecord glyphValueRecord { get; set; }

	// Methods

	// RVA: 0xF30B58 Offset: 0xF30B58 VA: 0xF30B58
	public uint get_glyphIndex() { }

	// RVA: 0xF30B60 Offset: 0xF30B60 VA: 0xF30B60
	public void set_glyphIndex(uint value) { }

	// RVA: 0xF30B68 Offset: 0xF30B68 VA: 0xF30B68
	public TMP_GlyphValueRecord get_glyphValueRecord() { }

	// RVA: 0xF30B74 Offset: 0xF30B74 VA: 0xF30B74
	public void set_glyphValueRecord(TMP_GlyphValueRecord value) { }

	// RVA: 0xF30B80 Offset: 0xF30B80 VA: 0xF30B80
	public void .ctor(uint glyphIndex, TMP_GlyphValueRecord glyphValueRecord) { }

	// RVA: 0xF30B90 Offset: 0xF30B90 VA: 0xF30B90
	internal void .ctor(GlyphAdjustmentRecord adjustmentRecord) { }
}

// Namespace: TMPro
[Serializable]
