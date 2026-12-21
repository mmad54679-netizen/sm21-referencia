// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 264593-264632

public struct SortingLayer // TypeDefIndex: 3818
{
	// Fields
	private int m_Id; // 0x0

	// Properties
	public int id { get; }
	public int value { get; }
	public static SortingLayer[] layers { get; }

	// Methods

	// RVA: 0xF558F0 Offset: 0xF558F0 VA: 0xF558F0
	public int get_id() { }

	// RVA: 0xF558F8 Offset: 0xF558F8 VA: 0xF558F8
	public int get_value() { }

	// RVA: 0x23036A0 Offset: 0x23036A0 VA: 0x23036A0
	public static SortingLayer[] get_layers() { }

	[FreeFunctionAttribute] // RVA: 0xDB49C4 Offset: 0xDB49C4 VA: 0xDB49C4
	// RVA: 0x2303778 Offset: 0x2303778 VA: 0x2303778
	private static int[] GetSortingLayerIDsInternal() { }

	[FreeFunctionAttribute] // RVA: 0xDB49FC Offset: 0xDB49FC VA: 0xDB49FC
	// RVA: 0x2303660 Offset: 0x2303660 VA: 0x2303660
	public static int GetLayerValueFromID(int id) { }

	[FreeFunctionAttribute] // RVA: 0xDB4A34 Offset: 0xDB4A34 VA: 0xDB4A34
	// RVA: 0x23037AC Offset: 0x23037AC VA: 0x23037AC
	public static int NameToID(string name) { }

	[FreeFunctionAttribute] // RVA: 0xDB4A6C Offset: 0xDB4A6C VA: 0xDB4A6C
	// RVA: 0x23037EC Offset: 0x23037EC VA: 0x23037EC
	public static string IDToName(int id) { }
}

// Namespace: UnityEngine
[RequiredByNativeCodeAttribute] // RVA: 0xDACFDC Offset: 0xDACFDC VA: 0xDACFDC
