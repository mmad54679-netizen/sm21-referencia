// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 374099-374133

internal sealed class ArrayType : CType // TypeDefIndex: 6663
{
	// Fields
	public int rank; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE11714 Offset: 0xE11714 VA: 0xE11714
	private bool <IsSZArray>k__BackingField; // 0x34
	private CType _pElementType; // 0x38

	// Properties
	public bool IsSZArray { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1246C Offset: 0xE1246C VA: 0xE1246C
	// RVA: 0x1B93E80 Offset: 0x1B93E80 VA: 0x1B93E80
	public bool get_IsSZArray() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1247C Offset: 0xE1247C VA: 0xE1247C
	// RVA: 0x1B93E88 Offset: 0x1B93E88 VA: 0x1B93E88
	public void set_IsSZArray(bool value) { }

	// RVA: 0x1B93E94 Offset: 0x1B93E94 VA: 0x1B93E94
	public CType GetElementType() { }

	// RVA: 0x1B93E9C Offset: 0x1B93E9C VA: 0x1B93E9C
	public void SetElementType(CType pType) { }

	// RVA: 0x1B892C4 Offset: 0x1B892C4 VA: 0x1B892C4
	public CType GetBaseElementType() { }

	// RVA: 0x1B93EA4 Offset: 0x1B93EA4 VA: 0x1B93EA4
	public void .ctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
