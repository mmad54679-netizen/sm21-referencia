// namespace: TMPro
// kind: class
// source: dump.cs lines 391494-391524

public class KerningTable // TypeDefIndex: 7077
{
	// Fields
	public List<KerningPair> kerningPairs; // 0x10

	// Methods

	// RVA: 0x14EFFB4 Offset: 0x14EFFB4 VA: 0x14EFFB4
	public void .ctor() { }

	// RVA: 0x14F0028 Offset: 0x14F0028 VA: 0x14F0028
	public void AddKerningPair() { }

	// RVA: 0x14F0150 Offset: 0x14F0150 VA: 0x14F0150
	public int AddKerningPair(uint first, uint second, float offset) { }

	// RVA: 0x14F0290 Offset: 0x14F0290 VA: 0x14F0290
	public int AddGlyphPairAdjustmentRecord(uint first, GlyphValueRecord_Legacy firstAdjustments, uint second, GlyphValueRecord_Legacy secondAdjustments) { }

	// RVA: 0x14F0410 Offset: 0x14F0410 VA: 0x14F0410
	public void RemoveKerningPair(int left, int right) { }

	// RVA: 0x14F0514 Offset: 0x14F0514 VA: 0x14F0514
	public void RemoveKerningPair(int index) { }

	// RVA: 0x14F057C Offset: 0x14F057C VA: 0x14F057C
	public void SortKerningPairs() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE22E10 Offset: 0xE22E10 VA: 0xE22E10
