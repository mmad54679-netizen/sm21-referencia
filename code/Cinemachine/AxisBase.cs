// namespace: Cinemachine
// kind: struct
// source: dump.cs lines 359449-359469

public struct AxisBase // TypeDefIndex: 6231
{
	// Fields
	[NoSaveDuringPlayAttribute] // RVA: 0xE0AABC Offset: 0xE0AABC VA: 0xE0AABC
	[TooltipAttribute] // RVA: 0xE0AABC Offset: 0xE0AABC VA: 0xE0AABC
	public float m_Value; // 0x0
	[TooltipAttribute] // RVA: 0xE0AB08 Offset: 0xE0AB08 VA: 0xE0AB08
	public float m_MinValue; // 0x4
	[TooltipAttribute] // RVA: 0xE0AB40 Offset: 0xE0AB40 VA: 0xE0AB40
	public float m_MaxValue; // 0x8
	[TooltipAttribute] // RVA: 0xE0AB78 Offset: 0xE0AB78 VA: 0xE0AB78
	public bool m_Wrap; // 0xC

	// Methods

	// RVA: 0xF53098 Offset: 0xF53098 VA: 0xF53098
	public void Validate() { }
}

// Namespace: Cinemachine
[Serializable]
