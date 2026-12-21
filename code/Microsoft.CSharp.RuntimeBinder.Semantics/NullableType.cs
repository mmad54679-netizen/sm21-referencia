// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 374171-374200

internal sealed class NullableType : CType // TypeDefIndex: 6667
{
	// Fields
	private AggregateType ats; // 0x30
	public BSYMMGR symmgr; // 0x38
	public TypeManager typeManager; // 0x40
	public CType UnderlyingType; // 0x48

	// Methods

	// RVA: 0x1C5ECE0 Offset: 0x1C5ECE0 VA: 0x1C5ECE0
	public AggregateType GetAts() { }

	// RVA: 0x1C5EF08 Offset: 0x1C5EF08 VA: 0x1C5EF08
	public CType GetUnderlyingType() { }

	// RVA: 0x1C5EF10 Offset: 0x1C5EF10 VA: 0x1C5EF10 Slot: 4
	public override CType StripNubs() { }

	// RVA: 0x1C5EF18 Offset: 0x1C5EF18 VA: 0x1C5EF18 Slot: 5
	public override CType StripNubs(out bool wasNullable) { }

	// RVA: 0x1C5EF28 Offset: 0x1C5EF28 VA: 0x1C5EF28
	public void SetUnderlyingType(CType pType) { }

	// RVA: 0x1C5EF30 Offset: 0x1C5EF30 VA: 0x1C5EF30
	public void .ctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
